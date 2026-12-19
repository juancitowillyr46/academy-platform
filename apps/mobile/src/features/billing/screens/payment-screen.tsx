import { moneyText, reversesPayments, shortDate } from "@academy-platform/domain";
import { useState } from "react";
import { Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { Button, ButtonText } from "@/shared/ui/button";
import { BackIcon } from "@/shared/ui/icons";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { MoneyRow } from "../components/money-row";
import { ReversePaymentSheet } from "../components/reverse-payment-sheet";
import { METHOD_LABELS, paymentDateText } from "../labels";
import { personName } from "../overdue-text";
import { usePayment, type PaymentDetail } from "../payments-api";

// Payment detail (boards 15d and 15e, HU-05.10), from any list of payments. Only OWNER and ADMIN reverse it.
export function PaymentScreen({ paymentId }: { paymentId: string }) {
  const { data: payment, error, refetch } = usePayment(paymentId);
  return (
    <SafeAreaView testID="payment-screen" className="flex-1 bg-background">
      <View className="h-14 flex-row items-center px-3">
        <Pressable accessibilityRole="button" accessibilityLabel="Volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
          <BackIcon />
        </Pressable>
      </View>
      {payment ? <Detail payment={payment} /> : error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : <LoadingState />}
    </SafeAreaView>
  );
}

function Detail({ payment }: { payment: PaymentDetail }) {
  const canReverse = reversesPayments(useActiveTenant((state) => state.tenant?.role));
  const [reversing, setReversing] = useState(false);
  const { reversal } = payment;
  const openReceipt = () => router.push(`/payments/${payment.id}/receipt`);

  return (
    <ScrollView contentContainerClassName="grow gap-5 px-5 pb-8">
      <View className="gap-2">
        <Text variant="title" accessibilityRole="header">
          Pago de {personName(payment.payer.fullName)}
        </Text>
        <Text variant="amount">{moneyText(payment.amount)}</Text>
        <View className={`min-h-5.5 justify-center self-start rounded-full px-3 ${reversal ? "bg-danger-soft" : "bg-primary-soft"}`}>
          <Text variant="label" className={`font-bold ${reversal ? "text-danger" : "text-primary"}`}>
            {reversal ? "Revertido" : "Confirmado"}
          </Text>
        </View>
      </View>

      <View className="gap-3">
        <Field name="Recibo de caja" value={`N.º ${payment.receiptCode}`} />
        <Field name="Fecha" value={paymentDateText(payment)} />
        <Field name="Medio de pago" value={[METHOD_LABELS[payment.method], payment.reference].filter(Boolean).join(" · ")} />
        <Field name="Registrado por" value={personName(payment.registeredByName)} />
        {reversal ? <Field name="Revertido por" value={`${personName(reversal.reversedByName)}, el ${shortDate(reversal.reversedAt)}: ${reversal.reason}`} /> : null}
      </View>

      <View className="gap-1">
        <Text variant="section" accessibilityRole="header">
          Se aplicó a
        </Text>
        {payment.allocations.map((allocation) => (
          <MoneyRow key={allocation.chargeId} title={allocation.description} detail={personName(allocation.playerName)} amount={allocation.amount} />
        ))}
      </View>

      <View className="min-h-4 grow" />
      <View className="gap-2">
        <Button onPress={openReceipt}>
          <ButtonText>Ver y compartir recibo</ButtonText>
        </Button>
        {canReverse && !reversal ? (
          <Button variant="danger" onPress={() => setReversing(true)}>
            <ButtonText>Revertir pago</ButtonText>
          </Button>
        ) : null}
      </View>

      {reversing ? (
        <ReversePaymentSheet
          payment={payment}
          onClose={() => setReversing(false)}
          onReversed={() => {
            setReversing(false);
            openReceipt();
          }}
        />
      ) : null}
    </ScrollView>
  );
}

function Field({ name, value }: { name: string; value: string }) {
  return (
    <View className="gap-0.5">
      <Text variant="label" tone="muted">
        {name}
      </Text>
      <Text variant="name">{value}</Text>
    </View>
  );
}
