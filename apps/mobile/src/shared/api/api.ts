import { getAccessToken, signOut } from "@/shared/auth/session";

import { createApiClient } from "./client";

/** The app's API client: the session token on every call; a 401 ends the session (HU-10.03). */
export const api = createApiClient({
  baseUrl: process.env.EXPO_PUBLIC_API_URL ?? "",
  getToken: getAccessToken,
  // The active academy arrives with HU-10.05.
  getTenantId: () => null,
  onUnauthorized: () => {
    void signOut({ ended: true });
  },
});
