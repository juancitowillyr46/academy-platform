import { dayText, handlesMoney, moneyText } from "@academy-platform/domain";
import { View } from "react-native";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { CheckIcon } from "@/shared/ui/icons";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { SectionTitle } from "@/shared/ui/section-title";
import { Text } from "@/shared/ui/text";

import { useAccountStatement } from "../charges-api";
import { dueText, METHOD_LABELS } from "../labels";
import { personName } from "../overdue-text";
import { MoneyRow, PaymentRow } from "./money-row";

// What the guardian answers for and their last payments, in the guardian file (board 10, HU-05.09). VIEWER does not see it.
export function GuardianAccountSection({ guardianId }: { guardianId: string }) {
  const seesMoney = handlesMoney(useActiveTenant((state) => state.tenant?.role));
  const { data: statement, error, refetch } = useAccountStatement(guardianId, seesMoney);

  if (!seesMoney) return null;
  if (error) return <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} />;
  if (!statement) return <LoadingState />;

  const { totals, players, recentPayments } = statement;
  return (
    <>
      <View className="gap-1.5 rounded-block bg-surface p-4">
        <Text variant="section" accessibilityRole="header">
          Lo que debe
        </Text>
        <Text variant="amount">{moneyText(totals.pending)}</Text>
        {totals.overdue > 0 ? <Text className="font-bold text-danger">{moneyText(totals.overdue)} vencido</Text> : null}
      </View>

      <View>
        <SectionTitle title="Cobros pendientes" />
        {players.length === 0 ? <EmptyState icon={<CheckIcon tone="primary" />} message="No tiene cobros pendientes" /> : null}
        {players.map((player) => (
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
        ))}
      </View>

      <View>
        <SectionTitle title="Últimos pagos" />
        {recentPayments.length === 0 ? <EmptyState icon={<CheckIcon tone="primary" />} message="Aún no tiene pagos" /> : null}
        {recentPayments.map((payment) => (
          <PaymentRow
            key={payment.id}
            title={dayText(payment.paidOn)}
            detail={`${METHOD_LABELS[payment.method]} · ${payment.concepts.join(", ")}`}
            amount={payment.amount}
            status={payment.status}
          />
        ))}
      </View>
    </>
  );
}
