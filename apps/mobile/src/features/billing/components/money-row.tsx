import { moneyText } from "@academy-platform/domain";
import type { ReactNode } from "react";
import { Pressable, View } from "react-native";
import { router } from "expo-router";

import { Text } from "@/shared/ui/text";

import type { PaymentStatus } from "../charges-api";

const TONES = { danger: "text-danger", muted: "text-text-muted" };

interface MoneyRowProps {
  title: string;
  detail: string;
  amount: number;
  /** `danger` is only for what is overdue (6.5). */
  tone?: keyof typeof TONES;
  /** Under the amount: "35 días", "Revertido" or a status tag. */
  note?: ReactNode;
  onPress?: () => void;
}

/** A charge, a payment or a guardian with its amount on the right (boards 6, 6b, 10, 14 and 14b). */
export function MoneyRow({ title, detail, amount, tone, note, onPress }: MoneyRowProps) {
  return (
    <Pressable
      accessibilityRole={onPress ? "button" : undefined}
      disabled={!onPress}
      onPress={onPress}
      className="min-h-15 flex-row items-center gap-3 border-b border-surface py-2 active:opacity-60"
    >
      <View className="min-w-0 flex-1 gap-0.5">
        <Text variant="name">{title}</Text>
        <Text variant="label" tone="muted">
          {detail}
        </Text>
      </View>
      <View className="items-end gap-0.5">
        <Text variant="name" className={tone && TONES[tone]}>
          {moneyText(amount)}
        </Text>
        {typeof note === "string" ? (
          <Text variant="label" tone="muted">
            {note}
          </Text>
        ) : (
          note
        )}
      </View>
    </Pressable>
  );
}

/** A payment that opens its detail. A reversed one stays in the list, marked. */
export function PaymentRow({ id, status, ...row }: { id: string; title: string; detail: string; amount: number; status: PaymentStatus }) {
  const reversed = status === "REVERSED" ? ({ tone: "muted", note: "Revertido" } as const) : undefined;
  return <MoneyRow {...row} {...reversed} onPress={() => router.push(`/payments/${id}`)} />;
}
