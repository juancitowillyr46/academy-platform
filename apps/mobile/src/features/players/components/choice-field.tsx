import { Pressable, View } from "react-native";

import { Text } from "@/shared/ui/text";

interface ChoiceFieldProps {
  label: string;
  options: readonly { value: string; label: string }[];
  value: string | null;
  onChange: (value: string) => void;
  error?: string;
  hint?: string;
}

// A short closed list as pills (6.5): the chosen one is `primary`, the rest `surface`; at least 44 high.
export function ChoiceField({ label, options, value, onChange, error, hint }: ChoiceFieldProps) {
  return (
    <View className="gap-2" accessibilityRole="radiogroup" accessibilityLabel={label}>
      <Text variant="label" className="font-semibold">
        {label}
      </Text>
      <View className="flex-row flex-wrap gap-2">
        {options.map((option) => {
          const selected = option.value === value;
          return (
            <Pressable
              key={option.value}
              accessibilityRole="radio"
              accessibilityState={{ selected }}
              accessibilityLabel={option.label}
              onPress={() => onChange(option.value)}
              className={`min-h-11 justify-center rounded-full px-4 active:opacity-70 ${selected ? "bg-primary" : "bg-surface"} ${error ? "border-2 border-danger" : ""}`}
            >
              <Text variant="name" className={selected ? "text-on-primary" : undefined}>
                {option.label}
              </Text>
            </Pressable>
          );
        })}
      </View>
      {hint ? (
        <Text variant="label" tone="muted">
          {hint}
        </Text>
      ) : null}
      {error ? (
        <Text variant="label" className="text-danger">
          {error}
        </Text>
      ) : null}
    </View>
  );
}
