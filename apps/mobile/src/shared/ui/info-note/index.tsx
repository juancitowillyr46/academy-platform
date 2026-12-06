import { View } from "react-native";

import { InfoIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

// Informative note of 6.5: muted label text after an info icon. Not for the hint right under a field.
export function InfoNote({ children, className }: { children: string; className?: string }) {
  return (
    <View className={`flex-row items-start gap-2 ${className ?? ""}`}>
      <View className="pt-px">
        <InfoIcon tone="textMuted" size={16} />
      </View>
      <Text variant="label" tone="muted" className="flex-1">
        {children}
      </Text>
    </View>
  );
}
