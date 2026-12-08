import { View } from "react-native";

import { Text } from "@/shared/ui/text";

interface SectionTitleProps {
  /** An icon of `@/shared/ui/icons` with `tone="primary"` and `size={18}`. */
  icon?: React.ReactNode;
  title: string;
  /** Optional text button on the right ("Agregar"). */
  action?: React.ReactNode;
  /** Optional detail on the right ("23 jugadores"). */
  detail?: string;
}

// Section title of the design system (6.5): optional 18 icon in a 30 `primary-soft` box (the files have none), 16 / 700 text, optional action on the right.
export function SectionTitle({ icon, title, action, detail }: SectionTitleProps) {
  return (
    <View className="min-h-11 flex-row items-center gap-3">
      {icon ? (
        <View aria-hidden className="h-7.5 w-7.5 items-center justify-center rounded-icon bg-primary-soft">
          {icon}
        </View>
      ) : null}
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
