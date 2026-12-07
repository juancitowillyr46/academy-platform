import { Pressable, View } from "react-native";

import { ChevronIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

/** A row of Buscar and of the guardian file (6.5 list row): name, a detail line and a chevron. */
export function ListRow({ title, detail, onPress }: { title: string; detail: string; onPress: () => void }) {
  return (
    <Pressable accessibilityRole="button" accessibilityLabel={`${title}, ${detail}`} onPress={onPress} className="min-h-14 flex-row items-center gap-3 py-2 active:opacity-60">
      <View className="flex-1 gap-0.5">
        <Text variant="name">{title}</Text>
        <Text variant="label" tone="muted">
          {detail}
        </Text>
      </View>
      <ChevronIcon tone="textMuted" size={18} />
    </Pressable>
  );
}
