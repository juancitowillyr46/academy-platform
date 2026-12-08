import { useQuery } from "@tanstack/react-query";

import { api } from "@/shared/api/api";
import { ProblemError } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";

export interface HomeCounts {
  activePlayers: number;
}

/** The home number: `totalCount` of the player search with `pageSize=1` (HU-02.15). */
export function useHomeCounts() {
  const tenant = useActiveTenant((state) => state.tenant);
  return useQuery({
    // Under the players key, so any change to a player refreshes the home too.
    queryKey: ["players", tenant?.tenantId, "home"],
    queryFn: async (): Promise<HomeCounts> => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/players", {
        params: { query: { status: "ACTIVE", pageSize: 1 } },
      });
      if (error || !data) throw new ProblemError(error ?? null);
      return { activePlayers: data.totalCount };
    },
  });
}
