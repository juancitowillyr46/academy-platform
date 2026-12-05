import { useQuery } from "@tanstack/react-query";

import { api } from "@/shared/api/api";
import { useSession } from "@/shared/auth/session";

import type { ActiveTenant, MemberRole } from "./active-tenant";

const ROLES: readonly MemberRole[] = ["OWNER", "ADMIN", "STAFF", "VIEWER"];

// The OpenAPI does not list MemberRole's values yet (HU-00.12): unknown values become null.
function toRole(value: unknown): MemberRole | null {
  return ROLES.find((role) => role === value) ?? null;
}

/** The user's academies (`GET /api/v1/me/tenants`), shaped as the active academy. */
export function useMyTenants() {
  const { session } = useSession();
  return useQuery({
    queryKey: ["me", "tenants", session?.user.id],
    enabled: session !== null,
    queryFn: async (): Promise<ActiveTenant[]> => {
      const { data, error } = await api.GET("/api/v1/me/tenants");
      if (error || !data) throw error ?? new Error("Empty response from /api/v1/me/tenants.");
      return data.map((tenant) => ({
        tenantId: tenant.tenantId,
        displayName: tenant.branding.displayName,
        role: toRole(tenant.role),
        primaryColor: tenant.branding.primaryColor,
      }));
    },
  });
}
