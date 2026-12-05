import { useQuery } from "@tanstack/react-query";

import { api } from "@/shared/api/api";
import { ProblemError } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";

export interface HomeCounts {
  activePlayers: number;
  /** Active players without an active GENERAL consent; `null` for VIEWER, who cannot read consents. */
  withoutConsent: number | null;
}

/** The home numbers: `totalCount` of the player search with `pageSize=1` (HU-02.15). */
export function useHomeCounts() {
  const tenant = useActiveTenant((state) => state.tenant);
  const seesConsents = tenant?.role !== "VIEWER";
  return useQuery({
    // Under the players key, so any change to a player refreshes the home too.
    queryKey: ["players", tenant?.tenantId, "home", seesConsents],
    queryFn: async (): Promise<HomeCounts> => {
      const count = async (withoutConsent: boolean) => {
        const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/players", {
          params: { query: { status: "ACTIVE", withoutConsent: withoutConsent || undefined, pageSize: 1 } },
        });
        if (error || !data) throw new ProblemError(error ?? null);
        return data.totalCount;
      };
      const [activePlayers, withoutConsent] = await Promise.all([count(false), seesConsents ? count(true) : Promise.resolve(null)]);
      return { activePlayers, withoutConsent };
    },
  });
}
