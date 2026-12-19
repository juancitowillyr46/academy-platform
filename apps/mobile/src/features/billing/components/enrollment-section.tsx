import type { components } from "@academy-platform/api-client";
import { dayText, handlesMoney, moneyText, toUserMessage } from "@academy-platform/domain";
import { useEffect } from "react";
import { Pressable, View } from "react-native";
import { router } from "expo-router";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { Button, ButtonText } from "@/shared/ui/button";
import { LoadingState } from "@/shared/ui/screen-state";
import { CheckIcon, ChevronIcon, WalletIcon } from "@/shared/ui/icons";
import { SectionTitle } from "@/shared/ui/section-title";
import { Text } from "@/shared/ui/text";

import { useEnrollment, type Enrollment } from "../enrollment-api";
import { countText } from "../labels";
import { useBillingNotice } from "../notice";

type Balance = components["schemas"]["PlayerBalance"];

const NOTICE_MS = 4000;

interface EnrollmentSectionProps {
  playerId: string;
  /** Only an active player is enrolled or charged (HU-04.03). */
  active: boolean;
  /** What the player owes; null for VIEWER. */
  balance: Balance | null;
}

// "Inscripción" of the player file: a card of fixed size that says the player is enrolled (boards 5, 5f and 5c, HU-04.12).
// What is charged is in its detail. What is owed goes below, also for a player who is not active (HU-05.09). VIEWER does not see it.
export function EnrollmentSection({ playerId, active, balance }: EnrollmentSectionProps) {
  const canCharge = handlesMoney(useActiveTenant((state) => state.tenant?.role));
  const { data: enrollment, error, refetch } = useEnrollment(playerId, canCharge);

  const notice = useBillingNotice((state) => state.notice);
  const clearNotice = useBillingNotice((state) => state.clear);
  useEffect(() => {
    if (!notice) return;
    const timer = setTimeout(clearNotice, NOTICE_MS);
    return () => clearTimeout(timer);
  }, [notice, clearNotice]);

  const owes = balance !== null && balance.pendingCount > 0;
  // Without enrollment, a player who is not active only shows what they owe.
  const showsEnrollment = enrollment !== null || active;
  if (!canCharge || (!showsEnrollment && !owes)) return null;

  return (
    <View className="gap-3">
      <SectionTitle title="Inscripción" />
      {notice ? (
        <View role="status" className="rounded-field bg-primary-soft px-4 py-3">
          <Text variant="name" className="text-primary">
            {notice}
          </Text>
        </View>
      ) : null}
      {enrollment === undefined ? (
        error ? (
          <Pressable accessibilityRole="button" onPress={() => void refetch()} className="min-h-11 justify-center active:opacity-60">
            <Text className="text-danger">{toUserMessage(problemOf(error))} Toca para reintentar.</Text>
          </Pressable>
        ) : (
          <LoadingState />
        )
      ) : showsEnrollment ? (
        <View className="gap-2">
          <EnrollmentCard enrollment={enrollment} onPress={enrollment?.hasCharges ? () => router.push(`/players/${playerId}/enrollment`) : undefined} />
          {!enrollment?.hasCharges && active ? (
            <Button onPress={() => router.push(`/players/${playerId}/charges/assign`)}>
              <ButtonText>Asignar cobros</ButtonText>
            </Button>
          ) : null}
        </View>
      ) : null}
      {balance && (owes || enrollment?.hasCharges) ? <BalanceCard balance={balance} onPress={() => router.push(`/players/${playerId}/movements`)} /> : null}
      {owes ? (
        <Button onPress={() => router.push(`/payments/new?playerId=${playerId}`)}>
          <ButtonText>Registrar pago</ButtonText>
        </Button>
      ) : null}
    </View>
  );
}

function BalanceCard({ balance, onPress }: { balance: Balance; onPress: () => void }) {
  const overdue = balance.overdueCount > 0 ? `, ${countText(balance.overdueCount, "vencido", "vencidos")}` : "";
  const detail = balance.pendingCount > 0 ? `${countText(balance.pendingCount, "cobro", "cobros")}${overdue}` : "Sin cobros pendientes";
  return (
    <Pressable accessibilityRole="button" onPress={onPress} className="min-h-16 flex-row items-center gap-3 rounded-block bg-surface px-4 py-3 active:opacity-60">
      <View aria-hidden className="h-9 w-9 items-center justify-center rounded-icon bg-background">
        <WalletIcon size={20} tone="primary" />
      </View>
      <View className="flex-1 gap-0.5">
        <View className="flex-row flex-wrap items-center justify-between gap-x-3">
          <Text variant="name">Pendiente por pagar</Text>
          <Text variant="section" className={balance.pendingCount > 0 ? "text-danger" : undefined}>
            {moneyText(balance.pending)}
          </Text>
        </View>
        <Text variant="label" tone="muted">
          {detail} · Ver movimientos
        </Text>
      </View>
      <ChevronIcon size={20} tone="textMuted" />
    </Pressable>
  );
}

/** Without charges there is nothing to open. */
function EnrollmentCard({ enrollment, onPress }: { enrollment: Enrollment | null; onPress?: () => void }) {
  const detail = !enrollment?.hasCharges
    ? "Sin cobros asignados"
    : enrollment.packageName
      ? `Paquete ${enrollment.packageName}`
      : enrollment.concepts.length === 1
        ? "1 concepto"
        : `${enrollment.concepts.length} conceptos`;
  return (
    <Pressable
      accessibilityRole={onPress ? "button" : undefined}
      disabled={!onPress}
      onPress={onPress}
      className="min-h-16 flex-row items-center gap-3 rounded-block bg-surface px-4 py-3 active:opacity-60"
    >
      <View aria-hidden className="h-9 w-9 items-center justify-center rounded-icon bg-background">
        <CheckIcon size={20} tone="primary" />
      </View>
      <View className="flex-1 gap-0.5">
        <Text variant="name" numberOfLines={1}>{enrollment ? `Inscrito desde ${dayText(enrollment.startDate)}` : "Sin inscripción"}</Text>
        <Text variant="label" tone="muted" numberOfLines={1}>
          {detail}
        </Text>
      </View>
      {onPress ? <ChevronIcon size={20} tone="textMuted" /> : null}
    </Pressable>
  );
}
