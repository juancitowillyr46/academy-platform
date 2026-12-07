import { View } from "react-native";

import { InfoIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

// Informative note of 6.5: muted label text after an info icon. Several notes in a row go as paragraphs under one icon.
// Not for the hint right under a field.
export function InfoNote({ children, className }: { children: string | readonly string[]; className?: string }) {
  const paragraphs = typeof children === "string" ? [children] : children;
  return (
    <View className={`flex-row items-start gap-2 ${className ?? ""}`}>
      <View className="pt-px">
        <InfoIcon tone="textMuted" size={16} />
      </View>
      <View className="flex-1 gap-2">
        {paragraphs.map((paragraph) => (
          <Text key={paragraph} variant="label" tone="muted">
            {paragraph}
          </Text>
        ))}
      </View>
    </View>
  );
}
