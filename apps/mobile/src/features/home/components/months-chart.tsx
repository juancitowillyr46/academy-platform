import { shortMoneyText } from "@academy-platform/domain";
import { View } from "react-native";

import { Text } from "@/shared/ui/text";

import type { MonthlySummary } from "../api";
import { monthName } from "../collections";

const MAX_HEIGHT = 72;
const MIN_HEIGHT = 2;

/** What came in each of the last six months; the last one, in course, stands out (board 3). */
export function MonthsChart({ months }: { months: MonthlySummary["months"] }) {
  const highest = Math.max(...months.map((month) => month.received), 1);
  return (
    <View className="gap-3">
      <Text variant="section" accessibilityRole="header">
        Últimos 6 meses
      </Text>
      <View className="flex-row items-end gap-2">
        {months.map(({ month, received }, index) => {
          const current = index === months.length - 1;
          const name = monthName(month);
          const textClass = current ? "font-bold" : "text-text-muted";
          return (
            <View key={month} accessible accessibilityLabel={`${name}, ${shortMoneyText(received)}`} className="flex-1 gap-1">
              <Text variant="tab" numberOfLines={1} adjustsFontSizeToFit className={`text-center ${textClass}`}>
                {shortMoneyText(received)}
              </Text>
              <View
                className={`rounded-icon ${current ? "bg-primary" : "bg-neutral"}`}
                style={{ height: Math.max(MIN_HEIGHT, (received / highest) * MAX_HEIGHT) }}
              />
              <Text variant="tab" className={`text-center ${textClass}`}>
                {name.slice(0, 3)}
              </Text>
            </View>
          );
        })}
      </View>
    </View>
  );
}
