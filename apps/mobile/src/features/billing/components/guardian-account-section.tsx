import { dayText, handlesMoney, moneyText } from "@academy-platform/domain";
import { useState } from "react";
import { View } from "react-native";
import { router } from "expo-router";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { Button, ButtonText } from "@/shared/ui/button";
import { CheckIcon } from "@/shared/ui/icons";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useAccountStatement, type AccountStatement } from "../charges-api";
import { dueText, METHOD_LABELS } from "../labels";
import { personName } from "../overdue-text";
import { Chips } from "./chips";
import { MoneyRow, PaymentRow } from "./money-row";

// What the guardian answers for and their last payments, one list at a time, in the guardian file (boards 10 and 10c, HU-05.09). VIEWER does not see it.
export function GuardianAccountSection({ guardianId }: { guardianId: string }) {
  const seesMoney = handlesMoney(useActiveTenant((state) => state.tenant?.role));
  const { data: statement, error, refetch } = useAccountStatement(guardianId, seesMoney);
  const [tab, setTab] = useState<"pending" | "payments">("pending");

  if (!seesMoney) return null;
  if (error) return <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} />;
  if (!statement) return <LoadingState />;

  const { totals, players, recentPayments } = statement;
  const pendingCount = players.reduce((count, player) => count + player.charges.length, 0);
  return (
    <>
      <View className="gap-1.5 rounded-block bg-surface p-4">
        <Text variant="section" accessibilityRole="header">
          Lo que debe
        </Text>
        <Text variant="amount">{moneyText(totals.pending)}</Text>
        {totals.overdue > 0 ? <Text className="font-bold text-danger">{moneyText(totals.overdue)} vencido</Text> : null}
        {totals.pending > 0 ? (
          <Button className="mt-2" onPress={() => router.push(`/payments/new?guardianId=${guardianId}`)}>
            <ButtonText>Registrar pago</ButtonText>
          </Button>
        ) : null}
      </View>

      <View className="gap-2">
        <Chips
          options={[
            { value: "pending", label: `Pendientes (${pendingCount})` },
            { value: "payments", label: "Últimos pagos" },
          ]}
          value={tab}
          onChange={setTab}
        />
        {tab === "pending" ? <PendingCharges players={players} /> : <RecentPayments payments={recentPayments} />}
      </View>
    </>
  );
}

function PendingCharges({ players }: Pick<AccountStatement, "players">) {
  if (players.length === 0) return <EmptyState icon={<CheckIcon tone="primary" />} message="No tiene cobros pendientes" />;
  return players.map((player) => (
    <View key={player.playerId} className="pt-2">
      <Text variant="label" tone="muted" className="font-bold">
        {player.playerId ? personName(player.fullName) : "Sin jugador"}
      </Text>
      {player.charges.map((charge) => (
        <MoneyRow
          key={charge.id}
          title={charge.description}
          detail={dueText(charge)}
          amount={charge.balance}
          tone={charge.isOverdue ? "danger" : undefined}
          note={charge.paid > 0 ? `de ${moneyText(charge.amount)}` : undefined}
        />
      ))}
    </View>
  ));
}

function RecentPayments({ payments }: { payments: AccountStatement["recentPayments"] }) {
  if (payments.length === 0) return <EmptyState icon={<CheckIcon tone="primary" />} message="Aún no tiene pagos" />;
  return (
    <View>
      {payments.map((payment) => (
        <PaymentRow
          key={payment.id}
          id={payment.id}
          title={dayText(payment.paidOn)}
          detail={`${METHOD_LABELS[payment.method]} · ${payment.concepts.join(", ")}`}
          amount={payment.amount}
          status={payment.status}
        />
      ))}
    </View>
  );
}
