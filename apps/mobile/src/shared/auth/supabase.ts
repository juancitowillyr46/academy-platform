import { createClient } from "@supabase/supabase-js";
import { AppState, Platform } from "react-native";

import { chunkedSecureStore } from "./chunked-secure-store";

// Only public values reach the app: the URL and the anon key, never the service_role key (B1).
const url = process.env.EXPO_PUBLIC_SUPABASE_URL;
const anonKey = process.env.EXPO_PUBLIC_SUPABASE_ANON_KEY;
if (!url || !anonKey) {
  throw new Error("EXPO_PUBLIC_SUPABASE_URL and EXPO_PUBLIC_SUPABASE_ANON_KEY are required (see .env.example).");
}

export const supabase = createClient(url, anonKey, {
  auth: {
    // The web build is only for checking styles: it keeps the session in localStorage (the default).
    storage: Platform.OS === "web" ? undefined : chunkedSecureStore,
    autoRefreshToken: true,
    persistSession: true,
    detectSessionInUrl: false,
  },
});

// Refresh the token only while the app is in the foreground; on return, an expired token is renewed.
if (Platform.OS !== "web") {
  AppState.addEventListener("change", (state) => {
    if (state === "active") supabase.auth.startAutoRefresh();
    else supabase.auth.stopAutoRefresh();
  });
}
