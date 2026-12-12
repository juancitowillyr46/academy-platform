import type { components } from "@academy-platform/api-client";
import { useQuery } from "@tanstack/react-query";

import { api } from "@/shared/api/api";
import { useActiveTenant } from "@/shared/tenant/active-tenant";

import { billingKey, CATALOG_PAGE_SIZE, fail, useBillingChange, type BillingPeriod } from "./api";

type Schemas = components["schemas"];

export interface PackageItem {
  conceptId: string;
  conceptName: string;
  billingPeriod: BillingPeriod;
  /** `null` = the list price of the concept. */
  price: number | null;
  listPrice: number;
  promoMonths: number | null;
  quantity: number;
}

export interface Package {
  id: string;
  name: string;
  description: string | null;
  validFrom: string | null;
  validTo: string | null;
  isActive: boolean;
  items: PackageItem[];
}

/** The whole package: saving replaces its data and items. */
export interface PackageInput {
  name: string;
  description: string | null;
  validFrom: string | null;
  validTo: string | null;
  items: { conceptId: string; price: number | null; promoMonths: number | null; quantity: number }[];
}

const optionalNumber = (value: unknown) => (value === null || value === undefined ? null : Number(value));

export function usePackages() {
  const tenantId = useActiveTenant((state) => state.tenant?.tenantId);
  return useQuery({
    queryKey: [...billingKey(tenantId), "packages"],
    queryFn: async (): Promise<Package[]> => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/enrollment-packages", { params: { query: { pageSize: CATALOG_PAGE_SIZE } } });
      if (error || !data) return fail(error);
      return data.items.map((item: Schemas["PackageResponse"]) => ({
        id: item.id,
        name: item.name,
        description: item.description ?? null,
        validFrom: item.validFrom ?? null,
        validTo: item.validTo ?? null,
        isActive: item.isActive,
        items: item.items.map((line: Schemas["PackageItemResponse"]) => ({
          conceptId: line.conceptId,
          conceptName: line.conceptName,
          billingPeriod: line.billingPeriod as BillingPeriod,
          price: optionalNumber(line.price),
          listPrice: Number(line.listPrice),
          promoMonths: optionalNumber(line.promoMonths),
          quantity: Number(line.quantity),
        })),
      }));
    },
  });
}

export const useCreatePackage = () =>
  useBillingChange((body: PackageInput) => api.POST("/api/v1/tenants/{tenantId}/enrollment-packages", { body: { ...body, isActive: true } }));

export const useReplacePackage = () =>
  useBillingChange(({ packageId, ...body }: PackageInput & { packageId: string }) =>
    api.PATCH("/api/v1/tenants/{tenantId}/enrollment-packages/{packageId}", { params: { path: { packageId } }, body: { ...body, isActive: null } }),
  );

export const useActivatePackage = () =>
  useBillingChange(({ packageId, isActive }: { packageId: string; isActive: boolean }) =>
    api.PATCH("/api/v1/tenants/{tenantId}/enrollment-packages/{packageId}", {
      params: { path: { packageId } },
      body: { name: null, description: null, validFrom: null, validTo: null, items: null, isActive },
    }),
  );

export const useDeletePackage = () =>
  useBillingChange((packageId: string) => api.DELETE("/api/v1/tenants/{tenantId}/enrollment-packages/{packageId}", { params: { path: { packageId } } }));
