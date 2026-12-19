import type { components } from "@academy-platform/api-client";
import { seesCollections } from "@academy-platform/domain";
import { useQuery } from "@tanstack/react-query";

import { api } from "@/shared/api/api";
import { ProblemError } from "@/shared/api/problem-error";
import { playersKey } from "@/shared/api/query-keys";
import { useActiveTenant } from "@/shared/tenant/active-tenant";

export type MonthlySummary = components["schemas"]["MonthlySummaryResponse"];
export type PlayersSummary = components["schemas"]["PlayersSummaryResponse"];

/** The players of the academy and, for who sees it, the month's collection (HU-05.07). */
export function useHomeSummary() {
  const tenant = useActiveTenant((state) => state.tenant);
  const withCollections = seesCollections(tenant?.role);
  return useQuery({
    // Under the players key, so a change to a player, a charge or a payment refreshes the home too.
    queryKey: [...playersKey(tenant?.tenantId), "home", withCollections],
    queryFn: async () => {
      const [players, collections] = await Promise.all([loadPlayers(), withCollections ? loadCollections() : null]);
      return { players, collections };
    },
  });
}

async function loadPlayers(): Promise<PlayersSummary> {
  const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/players/summary");
  if (error || !data) throw new ProblemError(error ?? null);
  return data;
}

async function loadCollections(): Promise<MonthlySummary> {
  const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/payments/monthly-summary");
  if (error || !data) throw new ProblemError(error ?? null);
  return data;
}
