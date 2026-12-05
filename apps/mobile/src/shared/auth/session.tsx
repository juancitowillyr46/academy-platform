import type { Session } from "@supabase/supabase-js";
import { createContext, useContext, useEffect, useState, type ReactNode } from "react";

import { queryClient } from "@/shared/api/query-client";
import { clearActiveTenant } from "@/shared/tenant/active-tenant";

import { supabase } from "./supabase";

interface SessionState {
  session: Session | null;
  /** True until the stored session has been read. */
  isLoading: boolean;
  /** True when the last sign-out came from the server (a 401), not from the user. */
  sessionEnded: boolean;
}

const SessionContext = createContext<SessionState>({ session: null, isLoading: true, sessionEnded: false });

let pendingSignOut: Promise<void> | null = null;
let endedByServer = false;

export function signIn(email: string, password: string) {
  return supabase.auth.signInWithPassword({ email, password });
}

/**
 * Signs out once even if several calls arrive together (e.g. many 401s), and clears the
 * cached server data so the next user never sees it. `scope: "local"` signs out even offline.
 */
export function signOut({ ended = false }: { ended?: boolean } = {}): Promise<void> {
  if (ended) endedByServer = true;
  pendingSignOut ??= supabase.auth
    .signOut({ scope: "local" })
    .then(() => queryClient.clear())
    .finally(() => {
      pendingSignOut = null;
    });
  return pendingSignOut;
}

/** Access token of the current session; supabase-js renews an expired one before returning it. */
export async function getAccessToken(): Promise<string | null> {
  const { data } = await supabase.auth.getSession();
  return data.session?.access_token ?? null;
}

export function SessionProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<SessionState>({ session: null, isLoading: true, sessionEnded: false });

  useEffect(() => {
    const { data } = supabase.auth.onAuthStateChange((event, session) => {
      // The next user of this phone never inherits the academy.
      if (event === "SIGNED_OUT") void clearActiveTenant({ signedOut: true });
      setState((previous) => {
        if (event === "SIGNED_OUT") {
          const sessionEnded = endedByServer;
          endedByServer = false;
          return { session: null, isLoading: false, sessionEnded };
        }
        return { session, isLoading: false, sessionEnded: session ? false : previous.sessionEnded };
      });
    });
    return () => data.subscription.unsubscribe();
  }, []);

  return <SessionContext.Provider value={state}>{children}</SessionContext.Provider>;
}

export function useSession() {
  return useContext(SessionContext);
}
