import { Pressable, View } from "react-native";

import { ChevronIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

import { ageAndYear, label, listName, STATUS_LABELS, type PlayerListItem } from "../labels";

/** A player in Buscar (6.5 list row): initials (the photo arrives with its own story), name, age and birth year; the status only when not active. The missing consent is a filter, not a warning (HU-02.19). */
export function PlayerRow({ player, onPress }: { player: PlayerListItem; onPress: () => void }) {
  const detail = ageAndYear(player);

  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={listName(player)}
      onPress={onPress}
      className="min-h-14 flex-row items-center gap-3 py-3 active:opacity-60"
    >
      <View aria-hidden className="h-10 w-10 items-center justify-center rounded-full bg-primary-soft">
        <Text variant="label" className="font-extrabold text-primary">
          {`${player.firstName.trim().charAt(0)}${player.lastName.trim().charAt(0)}`.toUpperCase()}
        </Text>
      </View>
      <View className="flex-1 gap-1">
        <Text variant="name">{listName(player)}</Text>
        {detail ? (
          <Text variant="label" tone="muted">
            {detail}
          </Text>
        ) : null}
      </View>
      {player.status !== "ACTIVE" ? <StatusTag status={player.status} /> : null}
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
