import type { components } from "@academy-platform/api-client";
import { useInfiniteQuery, useQuery, useQueryClient } from "@tanstack/react-query";
import { useCallback } from "react";

import { api } from "@/shared/api/api";
import { useActiveTenant } from "@/shared/tenant/active-tenant";

import { billingKey, fail, type ConceptCategory } from "./api";

type Schemas = components["schemas"];

// The OpenAPI does not list the enum values yet (HU-00.12): the screens use these codes.
export type ChargeStatus = "PENDING" | "PARTIAL" | "PAID" | "VOID";
export type PaymentMethod = "CASH" | "TRANSFER" | "NEQUI" | "DAVIPLATA" | "CARD";
export type PaymentStatus = "CONFIRMED" | "REVERSED";

export interface PaymentCodes {
  method: PaymentMethod;
  status: PaymentStatus;
}

export type Charge = Omit<Schemas["ChargeListItem"], "status"> & { status: ChargeStatus };
export type Payment = Omit<Schemas["PaymentListItem"], keyof PaymentCodes> & PaymentCodes;
export type OverdueGuardian = Omit<Schemas["OverdueGuardianListItem"], "players"> & {
  players: { playerId: string; firstName: string | null; categories: ConceptCategory[] }[];
};
export type AccountStatement = Omit<Schemas["AccountStatementResponse"], "recentPayments"> & {
  recentPayments: (Omit<Schemas["StatementPayment"], keyof PaymentCodes> & PaymentCodes)[];
};

const PAGE_SIZE = 20;

/** What is owed and what was paid; under `billingKey`, so a change in charges refreshes it too. */
export const moneyKey = (tenantId: string | undefined) => [...billingKey(tenantId), "money"] as const;

export const useTenantId =() => useActiveTenant((state) => state.tenant?.tenantId);

/** Asks again for everything on screen, without repeating a request already on its way. */
export function useRefreshMoney() {
  const queryClient = useQueryClient();
  const tenantId = useTenantId();
  return useCallback(() => {
    void queryClient.invalidateQueries({ queryKey: moneyKey(tenantId) }, { cancelRefetch: false });
  }, [queryClient, tenantId]);
}

interface Page {
  items: unknown[];
  page: number;
  totalPages: number;
}

/** A long list, page by page. `TItem` is the item with its codes typed. */
function useMoneyList<TItem>(key: readonly unknown[], load: (page: { page: number; pageSize: number }) => Promise<{ data?: Page; error?: unknown }>) {
  const tenantId = useTenantId();
  return useInfiniteQuery({
    queryKey: [...moneyKey(tenantId), ...key],
    initialPageParam: 1,
    queryFn: async ({ pageParam }) => {
      const { data, error } = await load({ page: pageParam, pageSize: PAGE_SIZE });
      return error || !data ? fail(error) : data;
    },
    getNextPageParam: (last) => (last.page < last.totalPages ? last.page + 1 : undefined),
    select: (result) => result.pages.flatMap((page) => page.items) as TItem[],
  });
}

export const useOverdueGuardians = () =>
  useMoneyList<OverdueGuardian>(["overdue"], (page) => api.GET("/api/v1/tenants/{tenantId}/charges/overdue-by-guardian", { params: { query: page } }));

/** What the player owes, oldest first; or every charge that is not void, newest first. */
export const usePlayerCharges = (playerId: string, all: boolean) =>
  useMoneyList<Charge>(["charges", playerId, all], (page) =>
    api.GET("/api/v1/tenants/{tenantId}/charges", {
      params: { query: { playerId, ...(all ? { status: "PENDING,PARTIAL,PAID", newestFirst: true } : {}), ...page } },
    }),
  );

/** Payments of a day, or what was applied to a player; latest first. */
export const usePayments = (filter: { paidOn: string } | { playerId: string }) =>
  useMoneyList<Payment>(["payments", filter], (page) => api.GET("/api/v1/tenants/{tenantId}/payments", { params: { query: { ...filter, ...page } } }));

/** What the academy has overdue and what it received today, on its own calendar day. */
export function useMoneySummary() {
  const tenantId = useTenantId();
  return useQuery({
    queryKey: [...moneyKey(tenantId), "summary"],
    queryFn: async () => {
      const overdue = await api.GET("/api/v1/tenants/{tenantId}/charges/summary");
      if (overdue.error || !overdue.data) return fail(overdue.error);
      const received = await api.GET("/api/v1/tenants/{tenantId}/payments/summary", { params: { query: { paidOn: overdue.data.today } } });
      if (received.error || !received.data) return fail(received.error);
      return { ...overdue.data, received: received.data.total, paymentsCount: received.data.count };
    },
  });
}

export function useAccountStatement(guardianId: string, enabled: boolean) {
  const tenantId = useTenantId();
  return useQuery({
    queryKey: [...moneyKey(tenantId), "statement", guardianId],
    enabled,
    queryFn: async () => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement", { params: { path: { guardianId } } });
      return error || !data ? fail(error) : (data as AccountStatement);
    },
  });
}
