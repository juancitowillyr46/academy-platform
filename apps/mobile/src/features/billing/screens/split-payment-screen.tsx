import { isValidAllocation, moneyInput, moneyText } from "@academy-platform/domain";
import { useEffect, useState } from "react";
import { BackHandler, View } from "react-native";

import { FormScreen } from "@/shared/ui/form-screen";
import { Input } from "@/shared/ui/input";
import { Text } from "@/shared/ui/text";

import { DebtsByPlayer } from "../components/debts-by-player";
import { amountOf } from "../labels";
import type { Debt } from "../payments-api";

interface SplitPaymentScreenProps {
  payerName: string;
  amount: number;
  debts: readonly Debt[];
  /** The split in use, in the order of `debts`. */
  initial: readonly number[];
  onUse: (amounts: number[]) => void;
  onBack: () => void;
}

// Board 15b "Repartir el pago" (HU-05.10): the amount of each charge, by hand. A step of "Registrar pago", not a route.
export function SplitPaymentScreen({ payerName, amount, debts, initial, onUse, onBack }: SplitPaymentScreenProps) {
  const [texts, setTexts] = useState(() => initial.map((value) => moneyInput(String(value))));
  const amounts = texts.map(amountOf);

  // The system's "back" returns to the payment instead of closing it.
  useEffect(() => {
    const subscription = BackHandler.addEventListener("hardwareBackPress", () => {
      onBack();
      return true;
    });
    return () => subscription.remove();
  }, [onBack]);

  return (
    <FormScreen
      testID="split-payment-screen"
      title="Repartir el pago"
      subtitle={`${payerName} paga ${moneyText(amount)}.`}
      onBack={onBack}
      submitLabel="Usar este reparto"
      submitDisabled={!isValidAllocation(amount, debts.map((debt) => debt.balance), amounts)}
      onSubmit={() => onUse(amounts)}
    >
      <DebtsByPlayer debts={debts}>
        {(debt, index) => (
          <View className="min-h-16 flex-row items-center gap-3 border-b border-surface py-2">
            <View className="min-w-0 flex-1 gap-0.5">
              <Text variant="name">{debt.description}</Text>
              <Text variant="label" tone={amounts[index]! > debt.balance ? "default" : "muted"} className={amounts[index]! > debt.balance ? "text-danger" : undefined}>
                Debe {moneyText(debt.balance)}
              </Text>
            </View>
            <View className="w-36">
              <Input
                label={`Valor para ${debt.description}`}
                hideLabel
                prefix="$"
                keyboardType="number-pad"
                textAlign="right"
                selectTextOnFocus
                value={texts[index]}
                onChangeText={(text) => setTexts(texts.map((old, other) => (other === index ? moneyInput(text) : old)))}
              />
            </View>
          </View>
        )}
      </DebtsByPlayer>
      <View className="gap-1">
        <View className="flex-row flex-wrap justify-between gap-x-3">
          <Text variant="name">Repartido</Text>
          <Text variant="name">
            {moneyText(amounts.reduce((sum, value) => sum + value, 0))} de {moneyText(amount)}
          </Text>
        </View>
        <Text variant="label" tone="muted">
          Debe sumar lo que paga, y ningún cobro puede recibir más de lo que debe.
        </Text>
      </View>
    </FormScreen>
  );
}
