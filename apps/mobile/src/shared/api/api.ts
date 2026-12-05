import { getAccessToken, signOut } from "@/shared/auth/session";
import { getActiveTenantId } from "@/shared/tenant/active-tenant";

import { createApiClient } from "./client";

/** The app's API client: the session token on every call; the active academy in tenant routes (HU-10.05); a 401 ends the session (HU-10.03). */
export const api = createApiClient({
  baseUrl: process.env.EXPO_PUBLIC_API_URL ?? "",
  getToken: getAccessToken,
  getTenantId: getActiveTenantId,
  onUnauthorized: () => {
    void signOut({ ended: true });
  },
});
