import { Fragment, type ReactNode } from "react";
import { View } from "react-native";

import { Text } from "@/shared/ui/text";

import { personName } from "../overdue-text";
import type { Debt } from "../payments-api";

/** The charges of a payment under the name of each player; `index` is the place of the debt in the list (boards 15 and 15b). */
export function DebtsByPlayer({ debts, children }: { debts: readonly Debt[]; children: (debt: Debt, index: number) => ReactNode }) {
  return [...new Set(debts.map((debt) => debt.playerId))].map((playerId) => (
    <View key={playerId}>
      <Text variant="label" tone="muted" className="font-bold">
        {personName(debts.find((debt) => debt.playerId === playerId)!.playerName)}
      </Text>
      {debts.map((debt, index) => (debt.playerId === playerId ? <Fragment key={debt.chargeId}>{children(debt, index)}</Fragment> : null))}
    </View>
  ));
}
