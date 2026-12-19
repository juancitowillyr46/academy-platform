import { Pressable, View } from "react-native";
import { router } from "expo-router";

import { Text } from "@/shared/ui/text";

import type { PlayersSummary } from "../api";

/** The active players (boards 3, 3b and 3c). VIEWER gets no `upToDate` nor `overdue`: they are not shown. */
export function PlayersSection({ summary }: { summary: PlayersSummary }) {
  return (
    <View className="gap-3 rounded-block bg-surface p-4">
      <Text variant="section" accessibilityRole="header">
        Jugadores
      </Text>
      <View className="flex-row gap-3">
        <Stat value={summary.active} label="activos" onPress={() => router.navigate("/search")} />
        <Stat value={summary.joinedThisMonth} label="nuevos este mes" />
      </View>
      {summary.upToDate !== null && summary.overdue !== null ? (
        <View className="flex-row gap-3">
          <Stat value={summary.upToDate} label="al día" />
          <Stat value={summary.overdue} label="con pagos vencidos" danger={summary.overdue > 0} onPress={() => router.navigate("/charges")} />
        </View>
      ) : null}
    </View>
  );
}

function Stat({ value, label, danger = false, onPress }: { value: number; label: string; danger?: boolean; onPress?: () => void }) {
  return (
    <Pressable accessible accessibilityRole={onPress ? "button" : undefined} disabled={!onPress} onPress={onPress} className="min-h-12 flex-1 active:opacity-60">
      <Text variant="title" className={danger ? "text-danger" : undefined}>
        {value}
      </Text>
      <Text variant="label" tone="muted">
        {label}
      </Text>
    </Pressable>
  );
}
