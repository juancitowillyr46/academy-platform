import { Pressable, View } from "react-native";

import { CheckIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

interface ChoiceFieldProps {
  label: string;
  /** Adds " *" to the label (6.5); the form says once what it means. */
  required?: boolean;
  options: readonly { value: string; label: string }[];
  value: string | null;
  onChange: (value: string) => void;
  error?: string;
  hint?: string;
}

// Option selector of the design system (6.5): pills 48 high; the chosen one is `primary-soft` with a 2 px `primary` border and a check.
export function ChoiceField({ label, required = false, options, value, onChange, error, hint }: ChoiceFieldProps) {
  return (
    <View className="gap-2" accessibilityRole="radiogroup" accessibilityLabel={label}>
      <Text variant="label" className="font-semibold">
        {required ? `${label} *` : label}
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
              className={`min-h-12 flex-row items-center gap-1.5 rounded-full border-2 px-4 active:opacity-70 ${selected ? "border-primary bg-primary-soft" : error ? "border-danger bg-surface" : "border-transparent bg-surface"}`}
            >
              {selected ? <CheckIcon tone="primary" size={16} /> : null}
              <Text variant="name" className={selected ? "text-primary" : undefined}>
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
