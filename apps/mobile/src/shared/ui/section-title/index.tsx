import { View } from "react-native";

import { Text } from "@/shared/ui/text";

interface SectionTitleProps {
  title: string;
  /** Optional text button on the right ("Agregar"). */
  action?: React.ReactNode;
  /** Optional short text on the right, such as a count ("4 activos"). */
  detail?: string;
}

// Section title of the design system (6.5): 16 / 700 text, no icon, optional action on the right.
export function SectionTitle({ title, action, detail }: SectionTitleProps) {
  return (
    <View className="min-h-11 flex-row items-center gap-3">
      <Text variant="section" accessibilityRole="header" className="flex-1">
        {title}
      </Text>
      {detail ? (
        <Text variant="label" tone="muted">
          {detail}
        </Text>
      ) : null}
      {action}
    </View>
  );
}
