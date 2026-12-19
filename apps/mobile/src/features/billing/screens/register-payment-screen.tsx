import { allocatePayment, allocationState, moneyInput, moneyText } from "@academy-platform/domain";
import { useCallback, useRef, useState } from "react";
import { View } from "react-native";
import { router } from "expo-router";

import { problemOf } from "@/shared/api/problem-error";
import { Button, ButtonText } from "@/shared/ui/button";
import { ChoiceField } from "@/shared/ui/choice-field";
import { DateField } from "@/shared/ui/date-field";
import { FormScreen } from "@/shared/ui/form-screen";
import { CheckIcon } from "@/shared/ui/icons";
import { Input } from "@/shared/ui/input";
import { PickerSheet } from "@/shared/ui/picker-sheet";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import type { PaymentMethod } from "../charges-api";
import { DebtsByPlayer } from "../components/debts-by-player";
import { MoneyRow } from "../components/money-row";
import { saveErrorText } from "../errors";
import { amountOf, METHOD_LABELS, today } from "../labels";
import { personName } from "../overdue-text";
import { usePaymentDebts, useRegisterPayment, type NewPayment, type PaymentDebts, type PaymentSource } from "../payments-api";
import { SplitPaymentScreen } from "./split-payment-screen";

// In the order of board 15.
const METHODS = (["CASH", "NEQUI", "DAVIPLATA", "TRANSFER", "CARD"] as const satisfies readonly PaymentMethod[]).map((value) => ({ value, label: METHOD_LABELS[value] }));

/** The API refused the payment because what is owed is no longer what the screen shows. */
const DEBTS_CHANGED = ["ALLOCATION_EXCEEDS_BALANCE", "CHARGE_ALREADY_PAID", "PAYER_NOT_LINKED", "RESOURCE_NOT_FOUND"];

const randomId = () => "xxxxxxxx-xxxx-4xxx-8xxx-xxxxxxxxxxxx".replace(/x/g, () => Math.floor(Math.random() * 16).toString(16));

// Board 15 "Registrar pago" (HU-05.10), from the file of a player or of a guardian.
export function RegisterPaymentScreen({ source }: { source: PaymentSource }) {
  const { data, error, refetch } = usePaymentDebts(source);
  if (data && data.debts.length > 0) return <PaymentForm {...data} onDebtsChanged={() => void refetch()} />;
  return (
    <FormScreen testID="register-payment-screen" title="Registrar pago" backArrow>
      {data ? (
        <EmptyState full icon={<CheckIcon tone="primary" />} message="No tiene cobros pendientes" />
      ) : error ? (
        <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} />
      ) : (
        <LoadingState />
      )}
    </FormScreen>
  );
}

function PaymentForm({ debts, payers, onDebtsChanged }: PaymentDebts & { onDebtsChanged: () => void }) {
  const register = useRegisterPayment();
  const [payerId, setPayerId] = useState(payers[0]!.id);
  const [choosingPayer, setChoosingPayer] = useState(false);
  const [amountText, setAmountText] = useState("");
  /** A split by hand; without one, the oldest debt goes first. */
  const [split, setSplit] = useState<number[] | null>(null);
  const [splitting, setSplitting] = useState(false);
  const [method, setMethod] = useState<string | null>(null);
  const [reference, setReference] = useState("");
  const [paidOn, setPaidOn] = useState(today);
  const [formError, setFormError] = useState<string | null>(null);
  /** The last payment sent: the same one again keeps its key, so a lost answer never registers it twice. */
  const attempt = useRef<{ key: string; content: string } | null>(null);
  const closeSplit = useCallback(() => setSplitting(false), []);

  const payerName = personName((payers.find((payer) => payer.id === payerId) ?? payers[0]!).name);
  const balances = debts.map((debt) => debt.balance);
  const owed = balances.reduce((sum, balance) => sum + balance, 0);
  const amount = amountOf(amountText);
  const amounts = split ?? allocatePayment(amount, balances);
  const validAmount = amount > 0 && amount <= owed;
  const limit = `Debe ${moneyText(owed)}. No se puede recibir más.`;

  const submit = () => {
    const payment: NewPayment = {
      payerGuardianId: payerId,
      amount,
      method,
      reference: reference.trim() || null,
      paidOn,
      notes: null,
      allocations: debts.map((debt, index) => ({ chargeId: debt.chargeId, amount: amounts[index]! })).filter((allocation) => allocation.amount > 0),
    };
    const content = JSON.stringify(payment);
    if (attempt.current?.content !== content) attempt.current = { key: randomId(), content };
    setFormError(null);
    register.mutate(
      { key: attempt.current.key, payment },
      {
        onSuccess: ({ id }) => router.replace(`/payments/${id}/receipt?registered=1`),
        onError: (failure) => {
          setFormError(saveErrorText(failure));
          if (!DEBTS_CHANGED.includes(problemOf(failure)?.code ?? "")) return;
          setSplit(null);
          onDebtsChanged();
        },
      },
    );
  };

  if (splitting) {
    return (
      <SplitPaymentScreen
        payerName={payerName}
        amount={amount}
        debts={debts}
        initial={amounts}
        onUse={(chosen) => {
          setSplit(chosen);
          closeSplit();
        }}
        onBack={closeSplit}
      />
    );
  }

  return (
    <FormScreen
      testID="register-payment-screen"
      title="Registrar pago"
      backArrow
      requiredNote
      submitLabel={validAmount ? `Registrar pago de ${moneyText(amount)}` : "Registrar pago"}
      submitting={register.isPending}
      submitDisabled={!validAmount || !method}
      formError={formError}
      onSubmit={submit}
    >
      <View className="min-h-11 flex-row flex-wrap items-center gap-x-1">
        <Text tone="muted">Paga {payerName}.</Text>
        {payers.length > 1 ? (
          <Button variant="text" accessibilityLabel="Cambiar quién paga" onPress={() => setChoosingPayer(true)}>
            <ButtonText>Cambiar</ButtonText>
          </Button>
        ) : null}
      </View>

      <View className="gap-2">
        <Input
          label="¿Cuánto paga?"
          required
          large
          prefix="$"
          keyboardType="number-pad"
          value={amountText}
          onChangeText={(text) => {
            setAmountText(moneyInput(text));
            setSplit(null);
          }}
          error={amount > owed ? limit : undefined}
        />
        {amount > owed ? null : (
          <Text variant="label" tone="muted">
            {limit}
          </Text>
        )}
      </View>

      <View className="gap-2">
        <Text variant="section" accessibilityRole="header">
          Así se aplica
        </Text>
        <Text variant="label" tone="muted">
          {split ? "Como lo repartiste." : "De la deuda más vieja a la más nueva."}
        </Text>
        <DebtsByPlayer debts={debts}>
          {(debt, index) => <MoneyRow title={debt.description} detail={resultText(amounts[index]!, debt.balance)} amount={amounts[index]!} />}
        </DebtsByPlayer>
        {debts.length > 1 ? (
          <Button variant="text" className="self-start" isDisabled={!validAmount} onPress={() => setSplitting(true)}>
            <ButtonText>Repartir de otra forma</ButtonText>
          </Button>
        ) : null}
      </View>

      <ChoiceField label="Medio de pago" required options={METHODS} value={method} onChange={setMethod} />
      <Input label="Referencia" value={reference} onChangeText={setReference} maxLength={100} autoCorrect={false} />
      <DateField label="Fecha" required value={paidOn} onChange={setPaidOn} maximumDate={new Date()} />

      <PickerSheet
        open={choosingPayer}
        title="¿Quién paga?"
        selected={payerId}
        options={payers.map((payer) => ({ value: payer.id, label: personName(payer.name) }))}
        onSelect={setPayerId}
        onClose={() => setChoosingPayer(false)}
      />
    </FormScreen>
  );
}

function resultText(amount: number, balance: number): string {
  const state = allocationState(amount, balance);
  if (state === "PAID") return "Queda pagado";
  return state === "PARTIAL" ? `Abono; quedan ${moneyText(balance - amount)}` : "Sigue pendiente";
}
