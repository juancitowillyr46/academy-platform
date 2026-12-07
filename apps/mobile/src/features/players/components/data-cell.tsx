import { View } from "react-native";

import { Text } from "@/shared/ui/text";

/** Board 5: label above, value below, two per row; an empty value says "Sin registrar" in gray, never blank (HU-02.19). */
export function DataCell({ name, value, wide = false }: { name: string; value: string | null | undefined; wide?: boolean }) {
  return (
    <View className={`${wide ? "w-full" : "w-1/2"} gap-0.5 pr-3`}>
      <Text variant="label" tone="muted">
        {name}
      </Text>
      {value ? <Text variant="name">{value}</Text> : <Text tone="muted">Sin registrar</Text>}
    </View>
  );
}
