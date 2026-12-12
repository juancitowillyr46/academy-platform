import type { ApiProblem } from "@academy-platform/domain";
import type { components } from "@academy-platform/api-client";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";

import { api } from "@/shared/api/api";
import { ProblemError } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";

type Schemas = components["schemas"];

// The OpenAPI does not list the enum values yet (HU-00.12): the screens use these codes.
export type ConceptCategory = "MONTHLY_FEE" | "ENROLLMENT_FEE" | "UNIFORM" | "TOURNAMENT" | "OTHER";
export type BillingPeriod = "MONTHLY" | "ONCE";

export interface Concept {
  id: string;
  name: string;
  category: ConceptCategory;
  billingPeriod: BillingPeriod;
  defaultPrice: number;
  isActive: boolean;
}

export interface NewConcept {
  name: string;
  category: ConceptCategory;
  billingPeriod: BillingPeriod;
  defaultPrice: number;
}

// The largest page the API gives (6.2): an academy's catalog fits in one.
export const CATALOG_PAGE_SIZE = 100;

/** Concepts and packages share it: a package shows the name and list price of its concepts. */
export const billingKey = (tenantId: string | undefined) => ["billing", tenantId] as const;

export const fail = (error: unknown): never => {
  throw new ProblemError((error as Partial<ApiProblem> | undefined) ?? null);
};

export function useConcepts() {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: [...billingKey(tenantId), "concepts"],
    queryFn: async (): Promise<Concept[]> => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/billing-concepts", { params: { query: { pageSize: CATALOG_PAGE_SIZE } } });
      if (error || !data) return fail(error);
      return data.items.map((item: Schemas["ConceptResponse"]) => ({
        id: item.id,
        name: item.name,
        category: item.category as ConceptCategory,
        billingPeriod: item.billingPeriod as BillingPeriod,
        defaultPrice: Number(item.defaultPrice),
        isActive: item.isActive,
      }));
    },
  });
}

export function useBillingChange<T>(change: (input: T) => Promise<{ error?: unknown; response: Response }>) {
  const queryClient = useQueryClient();
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useMutation({
    mutationFn: async (input: T) => {
      const { error, response } = await change(input);
      if (!response.ok) fail(error);
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: billingKey(tenantId) }),
  });
}

export const useCreateConcept = () =>
  useBillingChange((body: NewConcept) => api.POST("/api/v1/tenants/{tenantId}/billing-concepts", { body: { ...body, isActive: true } }));

/** Only what is sent changes. */
export const useChangeConcept = () =>
  useBillingChange(({ conceptId, ...changes }: Partial<NewConcept> & { conceptId: string; isActive?: boolean }) =>
    api.PATCH("/api/v1/tenants/{tenantId}/billing-concepts/{conceptId}", {
      params: { path: { conceptId } },
      body: {
        name: changes.name ?? null,
        category: changes.category ?? null,
        billingPeriod: changes.billingPeriod ?? null,
        defaultPrice: changes.defaultPrice ?? null,
        isActive: changes.isActive ?? null,
      },
    }),
  );

export const useDeleteConcept = () =>
  useBillingChange((conceptId: string) => api.DELETE("/api/v1/tenants/{tenantId}/billing-concepts/{conceptId}", { params: { path: { conceptId } } }));
