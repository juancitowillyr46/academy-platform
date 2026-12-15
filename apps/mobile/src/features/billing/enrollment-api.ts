import type { components } from "@academy-platform/api-client";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import { api } from "@/shared/api/api";
import { playersKey } from "@/shared/api/query-keys";
import { useActiveTenant } from "@/shared/tenant/active-tenant";

import { billingKey, fail } from "./api";

type Schemas = components["schemas"];

export interface Enrollment {
  id: string;
  startDate: string;
  billingDay: number;
  packageName: string | null;
  /** Names of what is charged, monthly or once (HU-04.12). */
  concepts: string[];
  /** Monthly items or charges that are not void. */
  hasCharges: boolean;
  /** Monthly concepts; the price already counts the quantity. */
  recurringItems: { id: string; name: string; price: number }[];
  charges: { id: string; description: string; amount: number }[];
}

/** The open enrollment of the player, or `null` when there is none (404). */
export function useEnrollment(playerId: string, enabled = true) {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: [...billingKey(tenantId), "enrollment", playerId],
    enabled,
    queryFn: async (): Promise<Enrollment | null> => {
      const { data, error, response } = await api.GET("/api/v1/tenants/{tenantId}/players/{playerId}/enrollment", {
        params: { path: { playerId } },
      });
      if (response.status === 404) return null;
      if (error || !data) return fail(error);
      return {
        id: data.id,
        startDate: data.startDate,
        billingDay: Number(data.billingDay),
        packageName: data.packageName ?? null,
        concepts: data.concepts,
        hasCharges: data.charges.length > 0 || data.recurringItems.length > 0,
        recurringItems: data.recurringItems.map((item: Schemas["RecurringItemResponse"]) => ({ id: item.id, name: item.name, price: Number(item.price) })),
        charges: data.charges.map((charge: Schemas["ChargeResponse"]) => ({ id: charge.id, description: charge.description, amount: Number(charge.amount) })),
      };
    },
  });
}

/** A package or loose concepts, never both. */
export interface ChargeChoice {
  packageId: string | null;
  items: { conceptId: string }[] | null;
  billingDay: number;
  startDate: string;
}

/** Charges change the file and the "Sin cobros" filter of the search. */
function useEnrollmentChange<T>(change: (input: T) => Promise<{ error?: unknown; response: Response }>) {
  const queryClient = useQueryClient();
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useMutation({
    mutationFn: async (input: T) => {
      const { error, response } = await change(input);
      if (!response.ok) fail(error);
    },
    // Also after a failure: someone else may have changed them, or the answer was lost.
    onSettled: () =>
      Promise.all([
        queryClient.invalidateQueries({ queryKey: billingKey(tenantId) }),
        queryClient.invalidateQueries({ queryKey: playersKey(tenantId) }),
      ]),
  });
}

/** Enrolls a player who has no enrollment; with one, assigns its charges. */
export const useAssignCharges = () =>
  useEnrollmentChange(({ playerId, enrollmentId, choice }: { playerId: string; enrollmentId: string | null; choice: ChargeChoice }) =>
    enrollmentId
      ? api.POST("/api/v1/tenants/{tenantId}/enrollments/{enrollmentId}/charges", { params: { path: { enrollmentId } }, body: choice })
      : api.POST("/api/v1/tenants/{tenantId}/enrollments", { body: { playerId, ...choice } }),
  );

export const useRemoveCharges = () =>
  useEnrollmentChange(({ enrollmentId, reason }: { enrollmentId: string; reason: string }) =>
    api.POST("/api/v1/tenants/{tenantId}/enrollments/{enrollmentId}/charges/void", { params: { path: { enrollmentId } }, body: { reason } }),
  );
