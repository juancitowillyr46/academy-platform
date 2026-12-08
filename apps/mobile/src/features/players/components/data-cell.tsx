import { View } from "react-native";

import { Text } from "@/shared/ui/text";

/**
 * Boards 5 and 10: one per row, label above and value below; an empty value says "Sin registrar" in gray, never blank (HU-02.19).
 * `action` goes on the right (call, WhatsApp, email).
 */
export function DataCell({ name, value, action }: { name: string; value: string | null | undefined; action?: React.ReactNode }) {
  return (
    <View className="min-h-12 flex-row items-center gap-2">
      <View className="flex-1 gap-0.5">
        <Text variant="label" tone="muted">
          {name}
        </Text>
        {value ? <Text variant="name">{value}</Text> : <Text tone="muted">Sin registrar</Text>}
      </View>
      {action}
    </View>
  );
}
