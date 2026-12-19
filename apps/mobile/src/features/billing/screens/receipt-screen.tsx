import type { components } from "@academy-platform/api-client";
import { moneyText, shortDate } from "@academy-platform/domain";
import { Pressable, ScrollView, View } from "react-native";
import { router, useFocusEffect } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { Button, ButtonSpinner, ButtonText } from "@/shared/ui/button";
import { BackIcon, CheckIcon } from "@/shared/ui/icons";
import { InfoNote } from "@/shared/ui/info-note";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useRefreshMoney } from "../charges-api";
import { METHOD_LABELS, paymentDateText } from "../labels";
import { personName } from "../overdue-text";
import { usePayment, useReceiptIssuer, useShareReceipt, type PaymentDetail } from "../payments-api";

interface ReceiptScreenProps {
  paymentId: string;
  /** Right after registering it: says so, and "Listo" returns to the file. */
  registered: boolean;
}

// Receipt on screen (boards 15c and 15f, HU-05.10): the PDF is downloaded only to share it.
export function ReceiptScreen({ paymentId, registered }: ReceiptScreenProps) {
  const payment = usePayment(paymentId);
  const issuer = useReceiptIssuer();
  const share = useShareReceipt();
  // Back from "Datos legales", the receipt is already there.
  useFocusEffect(useRefreshMoney());

  const ready = payment.data && issuer.data !== undefined;
  const error = payment.error ?? issuer.error;
  return (
    <SafeAreaView testID="receipt-screen" className="flex-1 bg-background">
      {registered ? null : (
        <View className="h-14 flex-row items-center px-3">
          <Pressable accessibilityRole="button" accessibilityLabel="Volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
            <BackIcon />
          </Pressable>
        </View>
      )}
      <ScrollView contentContainerClassName={`grow gap-3 px-5 pb-8 ${registered ? "pt-5" : ""}`}>
        {registered ? (
          <View role="status" className="min-h-11 flex-row items-center gap-2 rounded-field bg-primary-soft px-4 py-3">
            <CheckIcon tone="primary" size={20} />
            <Text variant="name" className="flex-1 text-primary">
              {payment.data && issuer.data ? `Pago de ${moneyText(payment.data.amount)} registrado` : "Pago registrado"}
            </Text>
          </View>
        ) : null}
        {ready ? (
          <>
            {payment.data.reversal ? <VoidNotice reversal={payment.data.reversal} /> : null}
            {issuer.data ? <Receipt payment={payment.data} issuer={issuer.data} /> : <MissingLegalData />}
          </>
        ) : error ? (
          <ErrorState
            problem={problemOf(error)}
            onRetry={() => {
              void payment.refetch();
              void issuer.refetch();
            }}
          />
        ) : (
          <LoadingState />
        )}
        <View className="min-h-4 grow" />
        {share.error ? (
          <View role="alert" className="rounded-field bg-danger-soft px-4 py-3">
            <Text className="text-danger">No pudimos descargar el recibo. Revisa tu conexión e intenta de nuevo.</Text>
          </View>
        ) : null}
        {payment.data && issuer.data ? (
          <Button isDisabled={share.isPending} onPress={() => share.mutate(payment.data)}>
            {share.isPending ? <ButtonSpinner /> : null}
            <ButtonText>{payment.data.reversal ? "Compartir recibo anulado" : "Compartir recibo"}</ButtonText>
          </Button>
        ) : null}
        {registered ? (
          <Button variant="text" onPress={() => router.back()}>
            <ButtonText>Listo</ButtonText>
          </Button>
        ) : null}
      </ScrollView>
    </SafeAreaView>
  );
}

/** Only the owner completes the legal data (HU-01.07), so only the owner gets the link. */
function MissingLegalData() {
  const isOwner = useActiveTenant((state) => state.tenant?.role === "OWNER");
  return (
    <View className="gap-3 rounded-block bg-surface p-4">
      <InfoNote>Para compartir recibos, el administrador(a) principal debe completar los datos legales.</InfoNote>
      {isOwner ? (
        <Button variant="secondary" onPress={() => router.push("/academy/legal")}>
          <ButtonText>Datos legales</ButtonText>
        </Button>
      ) : null}
    </View>
  );
}

function VoidNotice({ reversal }: { reversal: NonNullable<PaymentDetail["reversal"]> }) {
  const author = reversal.reversedByName ? ` por ${reversal.reversedByName}` : "";
  return (
    <View role="status" className="gap-0.5 rounded-field bg-danger-soft px-4 py-3">
      <Text variant="section" className="text-danger">
        RECIBO ANULADO
      </Text>
      <Text variant="label" className="text-danger">
        El {shortDate(reversal.reversedAt)}
        {author}: {reversal.reason}
      </Text>
    </View>
  );
}

function Receipt({ payment, issuer }: { payment: PaymentDetail; issuer: components["schemas"]["ReceiptIssuerResponse"] }) {
  const isVoid = payment.reversal !== null;
  return (
    <View accessibilityLabel="Recibo" className="gap-2.5 rounded-block bg-surface p-4">
      <View className="gap-0.5">
        <Text variant="section">{issuer.displayName}</Text>
        <Text variant="label" tone="muted">
          {issuer.legalName} · {issuer.taxId}
        </Text>
      </View>
      <Line />
      <Row name="Recibo de caja" value={`N.º ${payment.receiptCode}`} />
      <Row name="Fecha" value={paymentDateText(payment)} />
      <Row name="Recibido de" value={personName(payment.payer.fullName)} />
      <Row name="Medio de pago" value={METHOD_LABELS[payment.method]} />
      {payment.reference ? <Row name="Referencia" value={payment.reference} /> : null}
      <Line />
      <View className="flex-row flex-wrap items-baseline justify-between gap-x-3">
        <Text variant="label" tone="muted">
          Valor recibido
        </Text>
        <Text variant="amount" className={isVoid ? "line-through" : undefined}>
          {moneyText(payment.amount)}
        </Text>
      </View>
      <Line />
      {payment.allocations.map((allocation) => (
        <View key={allocation.chargeId} className="flex-row justify-between gap-3">
          <View className="min-w-0 flex-1">
            <Text variant="label" className="font-semibold">
              {personName(allocation.playerName)} · {allocation.description}
            </Text>
            <Text variant="label" tone="muted">
              Saldo: {moneyText(allocation.balanceAfter)}
            </Text>
          </View>
          <Text variant="label">{moneyText(allocation.amount)}</Text>
        </View>
      ))}
      <Line />
      {isVoid ? null : <Row name="Total que queda pendiente" value={moneyText(payment.pendingAfter)} />}
      <Row name="Registrado por" value={personName(payment.registeredByName)} />
      <View className="pt-1">
        {issuer.footer ? (
          <Text variant="label" tone="muted" className="text-center">
            {issuer.footer}
          </Text>
        ) : null}
        <Text variant="label" tone="muted" className="text-center">
          Este documento no es factura de venta.
        </Text>
      </View>
    </View>
  );
}

const Line = () => <View className="h-px bg-neutral" />;

function Row({ name, value }: { name: string; value: string }) {
  return (
    <View className="flex-row justify-between gap-3">
      <Text variant="label" tone="muted">
        {name}
      </Text>
      <Text variant="label" className="flex-1 text-right font-semibold">
        {value}
      </Text>
    </View>
  );
}
