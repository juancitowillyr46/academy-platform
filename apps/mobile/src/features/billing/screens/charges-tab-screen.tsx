import { dayText, shortMoneyText, timeText } from "@academy-platform/domain";
import { useState } from "react";
import { View } from "react-native";
import { router, useFocusEffect } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useMoneySummary, useOverdueGuardians, usePayments, useRefreshMoney } from "../charges-api";
import { Chips } from "../components/chips";
import { MoneyList } from "../components/money-list";
import { MoneyRow, PaymentRow } from "../components/money-row";
import { countText, METHOD_LABELS } from "../labels";
import { daysText, overdueText, personName } from "../overdue-text";

const VIEWS = [
  { value: "overdue", label: "Vencidos" },
  { value: "today", label: "Pagos de hoy" },
] as const;

// Tab "Cobros" (boards 14 and 14b, HU-05.09). "Today" is the day of the academy, as the API gives it.
export function ChargesTabScreen() {
  const [view, setView] = useState<(typeof VIEWS)[number]["value"]>("overdue");
  const { data: summary, error, refetch } = useMoneySummary();

  // The tab stays mounted: coming back to it shows what changed, also the day.
  useFocusEffect(useRefreshMoney());

  return (
    <SafeAreaView testID="charges-tab-screen" edges={["top"]} className="flex-1 bg-background">
      <View className="gap-4 px-5 pt-4 pb-3">
        <Text variant="title" accessibilityRole="header">
          Cobros
        </Text>
        {summary && !error ? (
          <>
            <View className="flex-row gap-3 rounded-block bg-surface p-4">
              <Total amount={summary.overdue} detail={`vencido, ${countText(summary.overdueGuardians, "acudiente", "acudientes")}`} danger={summary.overdue > 0} />
              <Total amount={summary.received} detail={`recibido hoy, ${countText(summary.paymentsCount, "pago", "pagos")}`} />
            </View>
            <Chips options={VIEWS} value={view} onChange={setView} />
          </>
        ) : null}
      </View>
      {error ? (
        <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} />
      ) : !summary ? (
        <LoadingState />
      ) : view === "overdue" ? (
        <OverdueGuardians today={summary.today} />
      ) : (
        <PaymentsOfDay day={summary.today} />
      )}
    </SafeAreaView>
  );
}

function Total({ amount, detail, danger = false }: { amount: number; detail: string; danger?: boolean }) {
  return (
    <View className="flex-1 gap-0.5">
      <Text variant="title" className={danger ? "text-danger" : undefined}>
        {shortMoneyText(amount)}
      </Text>
      <Text variant="label" tone="muted">
        {detail}
      </Text>
    </View>
  );
}

function OverdueGuardians({ today }: { today: string }) {
  return (
    <MoneyList
      query={useOverdueGuardians()}
      keyOf={(guardian) => guardian.guardianId}
      caption="El que más debe primero"
      emptyMessage="No hay cobros vencidos"
      renderItem={(guardian) => (
        <MoneyRow
          title={personName(guardian.fullName)}
          detail={overdueText(guardian.players)}
          amount={guardian.overdue}
          tone="danger"
          note={daysText(guardian.oldestDueDate, today)}
          onPress={() => router.push(`/guardians/${guardian.guardianId}`)}
        />
      )}
    />
  );
}

function PaymentsOfDay({ day }: { day: string }) {
  return (
    <MoneyList
      query={usePayments({ paidOn: day })}
      keyOf={(payment) => payment.id}
      caption={`${dayText(day)}, del más reciente al más antiguo`}
      emptyMessage="Hoy no hay pagos registrados"
      renderItem={(payment) => (
        <PaymentRow
          id={payment.id}
          title={personName(payment.payerName)}
          detail={`${timeText(payment.registeredAt)} · ${METHOD_LABELS[payment.method]}`}
          amount={payment.amount}
          status={payment.status}
        />
      )}
    />
  );
}
