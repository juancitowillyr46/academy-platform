import { Pressable, View } from "react-native";

import { ChevronIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

export interface MenuRow {
  title: string;
  detail?: string;
  danger?: boolean;
  /** Without a chevron: the row asks before acting ("Salir"). */
  noChevron?: boolean;
  onPress: () => void;
}

// Card of rows (board 18): `surface` block, rows of at least 60 with title and detail, separated by a background line.
export function MenuCard({ rows }: { rows: MenuRow[] }) {
  return (
    <View className="rounded-block bg-surface px-4">
      {rows.map((row, index) => (
        <Pressable
          key={row.title}
          accessibilityRole="button"
          accessibilityLabel={row.detail ? `${row.title}. ${row.detail}` : row.title}
          onPress={row.onPress}
          className={`min-h-15 flex-row items-center gap-3 py-2.5 active:opacity-60 ${index < rows.length - 1 ? "border-b border-background" : ""}`}
        >
          <View className="flex-1 gap-0.5">
            <Text variant="name" className={row.danger ? "text-danger" : undefined}>
              {row.title}
            </Text>
            {row.detail ? (
              <Text variant="label" tone="muted">
                {row.detail}
              </Text>
            ) : null}
          </View>
          {row.noChevron ? null : <ChevronIcon tone="textMuted" size={18} />}
        </Pressable>
      ))}
    </View>
  );
}
