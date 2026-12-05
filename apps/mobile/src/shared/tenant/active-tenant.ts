import * as SecureStore from "expo-secure-store";
import { Platform } from "react-native";
import { create } from "zustand";

export type MemberRole = "OWNER" | "ADMIN" | "STAFF" | "VIEWER";

export interface ActiveTenant {
  tenantId: string;
  displayName: string;
  role: MemberRole | null;
  primaryColor: string | null;
}

interface ActiveTenantState {
  tenant: ActiveTenant | null;
  /** True once the stored academy has been read for the current user. */
  hydrated: boolean;
  /** Owner of the stored academy: another user never inherits it. */
  userId: string | null;
}

const STORAGE_KEY = "active-tenant";

// The web build is only for checking styles: it keeps the academy in localStorage.
const storage =
  Platform.OS === "web"
    ? {
        get: async () => globalThis.localStorage?.getItem(STORAGE_KEY) ?? null,
        set: async (value: string) => globalThis.localStorage?.setItem(STORAGE_KEY, value),
        remove: async () => globalThis.localStorage?.removeItem(STORAGE_KEY),
      }
    : {
        get: () => SecureStore.getItemAsync(STORAGE_KEY),
        set: (value: string) => SecureStore.setItemAsync(STORAGE_KEY, value),
        remove: () => SecureStore.deleteItemAsync(STORAGE_KEY),
      };

/** Active academy (6.5: app state in Zustand, never server data). `getTenantId` reads it outside React. */
export const useActiveTenant = create<ActiveTenantState>(() => ({ tenant: null, hydrated: false, userId: null }));

/** Reads the stored academy; it is used only if it belongs to the signed-in user. */
export async function hydrateActiveTenant(userId: string): Promise<void> {
  let tenant: ActiveTenant | null = null;
  try {
    const stored = await storage.get();
    const parsed = stored ? (JSON.parse(stored) as { userId?: string; tenant?: ActiveTenant }) : null;
    if (parsed?.userId === userId && parsed.tenant) tenant = parsed.tenant;
    else if (parsed) await storage.remove();
  } catch {
    tenant = null;
  }
  useActiveTenant.setState({ tenant, hydrated: true, userId });
}

export async function selectActiveTenant(tenant: ActiveTenant): Promise<void> {
  const { userId } = useActiveTenant.getState();
  useActiveTenant.setState({ tenant });
  if (userId) await storage.set(JSON.stringify({ userId, tenant }));
}

/** Forgets the active academy (sign-out, change of academy, or lost access). */
export async function clearActiveTenant({ signedOut = false } = {}): Promise<void> {
  useActiveTenant.setState(signedOut ? { tenant: null, hydrated: false, userId: null } : { tenant: null });
  await storage.remove();
}

export function getActiveTenantId(): string | null {
  return useActiveTenant.getState().tenant?.tenantId ?? null;
}
