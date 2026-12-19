import type { components } from "@academy-platform/api-client";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { File, Paths } from "expo-file-system";
import { shareAsync } from "expo-sharing";

import { api } from "@/shared/api/api";
import { playersKey } from "@/shared/api/query-keys";
import { getAccessToken } from "@/shared/auth/session";
import { getActiveTenantId } from "@/shared/tenant/active-tenant";

import { billingKey, fail } from "./api";
import { moneyKey, useTenantId, type PaymentCodes } from "./charges-api";

type Schemas = components["schemas"];

export type PaymentDetail = Omit<Schemas["PaymentResponse"], keyof PaymentCodes> & PaymentCodes;
export type NewPayment = Schemas["RegisterPaymentRequest"];

/** Where "Registrar pago" was opened: the file of a player or of a guardian. */
export type PaymentSource = { playerId: string } | { guardianId: string };

export interface Debt {
  chargeId: string;
  description: string;
  balance: number;
  dueDate: string;
  playerId: string;
  playerName: string | null;
}

export interface Payer {
  id: string;
  name: string | null;
}

export interface PaymentDebts {
  /** Oldest first, also among siblings. */
  debts: Debt[];
  /** The responsible guardian first; then the guardians linked to every one of those players, so any of them can pay it all. */
  payers: Payer[];
}

async function read<T>(request: Promise<{ data?: T; error?: unknown }>): Promise<T> {
  const { data, error } = await request;
  return error || !data ? fail(error) : data;
}

/** Who answers for the oldest charge of the player, or `null` when nothing is owed. */
async function responsibleFor(playerId: string): Promise<string | null> {
  const oldest = await read(api.GET("/api/v1/tenants/{tenantId}/charges", { params: { query: { playerId, page: 1, pageSize: 1 } } }));
  return oldest.items[0]?.responsibleGuardianId ?? null;
}

async function loadDebts(source: PaymentSource): Promise<PaymentDebts> {
  const guardianId = "guardianId" in source ? source.guardianId : await responsibleFor(source.playerId);
  if (!guardianId) return { debts: [], payers: [] };

  const statement = await read(api.GET("/api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement", { params: { path: { guardianId } } }));
  const debts = statement.players
    .flatMap(({ playerId, fullName, charges }) =>
      playerId ? charges.map(({ id, description, balance, dueDate }) => ({ chargeId: id, description, balance, dueDate, playerId, playerName: fullName })) : [],
    )
    .sort((a, b) => a.dueDate.localeCompare(b.dueDate));

  const players = await Promise.all(
    [...new Set(debts.map((debt) => debt.playerId))].map((playerId) => read(api.GET("/api/v1/tenants/{tenantId}/players/{playerId}", { params: { path: { playerId } } }))),
  );
  const others = (players[0]?.guardians ?? []).filter(
    ({ id }) => id !== guardianId && players.every((player) => player.guardians.some((guardian) => guardian.id === id)),
  );
  return { debts, payers: [{ id: guardianId, name: statement.guardian.fullName }, ...others.map(({ id, fullName }) => ({ id, name: fullName }))] };
}

/**
 * What can be paid and by whom, asked once each time the form opens. It never refreshes by itself: if the answer of a
 * payment is lost, the form must send exactly the same payment again, and new balances would change it.
 */
export function usePaymentDebts(source: PaymentSource) {
  const tenantId = useTenantId();
  return useQuery({
    queryKey: ["payment-debts", tenantId, source],
    staleTime: Infinity,
    gcTime: 0,
    queryFn: () => loadDebts(source),
  });
}

/** Payments change what is owed, also in the player file. Not awaited: the screen goes on without the new data. */
function useRefreshAfterPayment() {
  const queryClient = useQueryClient();
  const tenantId = useTenantId();
  return () => {
    void queryClient.invalidateQueries({ queryKey: billingKey(tenantId) });
    void queryClient.invalidateQueries({ queryKey: playersKey(tenantId) });
  };
}

/** `key` is the same in every retry of a payment, so it is registered once. */
export function useRegisterPayment() {
  return useMutation({
    mutationFn: ({ key, payment }: { key: string; payment: NewPayment }) =>
      read(api.POST("/api/v1/tenants/{tenantId}/payments", { params: { header: { "Idempotency-Key": key } }, body: payment })),
    onSuccess: useRefreshAfterPayment(),
  });
}

export function useReversePayment(paymentId: string) {
  return useMutation({
    mutationFn: (reason: string) =>
      read(api.POST("/api/v1/tenants/{tenantId}/payments/{paymentId}/reverse", { params: { path: { paymentId } }, body: { reason } })),
    // Also after a failure: someone else may have reversed it, or the answer was lost.
    onSettled: useRefreshAfterPayment(),
  });
}

export function usePayment(paymentId: string) {
  const tenantId = useTenantId();
  return useQuery({
    queryKey: [...moneyKey(tenantId), "payment", paymentId],
    queryFn: async () => (await read(api.GET("/api/v1/tenants/{tenantId}/payments/{paymentId}", { params: { path: { paymentId } } }))) as PaymentDetail,
  });
}

/** The academy as its receipts show it, or `null` without legal data (409). */
export function useReceiptIssuer() {
  const tenantId = useTenantId();
  return useQuery({
    queryKey: [...moneyKey(tenantId), "receipt-issuer"],
    queryFn: async () => {
      const { data, error } = await api.GET("/api/v1/tenants/{tenantId}/receipt-issuer");
      if (error?.code === "LEGAL_PROFILE_REQUIRED") return null;
      return error || !data ? fail(error) : data;
    },
  });
}

/** Downloads the PDF, always again because a reversal changes it, and opens the system menu to send it. */
export function useShareReceipt() {
  return useMutation({
    mutationFn: async ({ id, receiptCode }: Pick<PaymentDetail, "id" | "receiptCode">) => {
      const url = `${process.env.EXPO_PUBLIC_API_URL}/api/v1/tenants/${getActiveTenantId()}/payments/${id}/receipt`;
      const file = await File.downloadFileAsync(url, new File(Paths.cache, `receipt-${receiptCode}.pdf`), {
        headers: { Authorization: `Bearer ${await getAccessToken()}` },
        idempotent: true,
      });
      await shareAsync(file.uri, { mimeType: "application/pdf", UTI: "com.adobe.pdf" });
    },
  });
}
