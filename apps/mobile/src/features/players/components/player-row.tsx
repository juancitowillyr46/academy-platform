import { Pressable, View } from "react-native";

import { AlertIcon, ChevronIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

import { ageText, label, STATUS_LABELS, type PlayerListItem } from "../labels";

/** A player in Buscar (6.5 list row): name, age and primary guardian, status and the missing consent warning. */
export function PlayerRow({ player, onPress }: { player: PlayerListItem; onPress: () => void }) {
  const detail = [ageText(player.age), player.primaryGuardianName ? `acudiente ${player.primaryGuardianName}` : null]
    .filter(Boolean)
    .join(", ");

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={player.fullName}
      onPress={onPress}
      className="min-h-14 flex-row items-center gap-3 py-3 active:opacity-60"
    >
      <View className="flex-1 gap-1">
        <Text variant="name">{player.fullName}</Text>
        {detail ? (
          <Text variant="label" tone="muted">
            {detail}
          </Text>
        ) : null}
        {player.hasActiveConsent === false ? (
          <View className="flex-row items-center gap-1">
            <AlertIcon tone="warning" size={14} />
            <Text variant="label" className="font-semibold text-warning">
              Falta autorización de datos
            </Text>
          </View>
        ) : null}
      </View>
      <StatusTag status={player.status} />
      <ChevronIcon tone="textMuted" size={18} />
    </Pressable>
  );
}

/** Status tag (6.5): Activo in `primary-soft`, the rest in `surface`. */
export function StatusTag({ status }: { status: unknown }) {
  const active = status === "ACTIVE";
  return (
    <View className={`h-5.5 justify-center rounded-full px-3 ${active ? "bg-primary-soft" : "bg-surface"}`}>
      <Text variant="label" className={`font-bold ${active ? "text-primary" : "text-text-muted"}`}>
        {label(STATUS_LABELS, status)}
      </Text>
    </View>
  );
}
