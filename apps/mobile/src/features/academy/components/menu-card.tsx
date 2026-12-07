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

// List of rows (board 18): white like the rows of "Miembros", rows of at least 60 with title and detail, each over a surface line.
export function MenuCard({ rows }: { rows: MenuRow[] }) {
  return (
    <View>
      {rows.map((row) => (
        <Pressable
          key={row.title}
          accessibilityRole="button"
          accessibilityLabel={row.detail ? `${row.title}. ${row.detail}` : row.title}
          onPress={row.onPress}
          className="min-h-15 flex-row items-center gap-3 border-b border-surface py-2.5 active:opacity-60"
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
