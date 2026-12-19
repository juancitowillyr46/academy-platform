import { shortMoneyText } from "@academy-platform/domain";
import { Pressable, View } from "react-native";
import { router } from "expo-router";

import { ChevronIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

import type { MonthlySummary } from "../api";
import { collectedPercent, monthName } from "../collections";

/** What came in this month, how much of what is due in it is paid and what is overdue from before (board 3). */
export function CollectionsSection({ summary }: { summary: MonthlySummary }) {
  const month = monthName(summary.month);
  const percent = collectedPercent(summary.paid, summary.due);
  return (
    <View className="gap-3 rounded-block bg-surface p-4">
      <View>
        <Text variant="section" accessibilityRole="header">
          Recaudo de {month}
        </Text>
        <Text variant="amount" className="mt-2">
          {shortMoneyText(summary.received)}
        </Text>
        <Text variant="label" tone="muted">
          recibido en el mes
        </Text>
      </View>
      {percent !== null ? (
        <View className="gap-2">
          <View className="h-2 overflow-hidden rounded-full bg-neutral">
            <View className="h-2 bg-primary" style={{ width: `${percent}%` }} />
          </View>
          <View className="flex-row gap-2">
            <Text variant="label" tone="muted" className="flex-1">
              {shortMoneyText(summary.paid)} de {shortMoneyText(summary.due)} que vencen en {month}
            </Text>
            <Text variant="label" className="font-bold">
              {percent}
              {"\u00a0%"}
            </Text>
          </View>
        </View>
      ) : null}
      {summary.overdueBefore > 0 ? (
        <Pressable
          accessibilityRole="button"
          onPress={() => router.navigate("/charges")}
          className="-mb-2 min-h-11 flex-row items-center gap-2 border-t border-neutral active:opacity-60"
        >
          <Text className="flex-1 text-body-sm">Vencido de meses anteriores</Text>
          <Text className="text-body-sm font-semibold text-danger">{shortMoneyText(summary.overdueBefore)}</Text>
          <ChevronIcon tone="textMuted" size={18} />
        </Pressable>
      ) : null}
    </View>
  );
}
