import { Pressable, View } from "react-native";

import { Text } from "@/shared/ui/text";

interface ChipsProps<T extends string> {
  options: readonly { value: T; label: string }[];
  value: T;
  onChange: (value: T) => void;
}

/** Views of one list, one at a time (boards 6, 10 and 14). */
export function Chips<T extends string>({ options, value, onChange }: ChipsProps<T>) {
  return (
    <View role="tablist" className="flex-row flex-wrap gap-2">
      {options.map((option) => {
        const selected = option.value === value;
        return (
          <Pressable
            key={option.value}
            accessibilityRole="tab"
            accessibilityState={{ selected }}
            onPress={() => onChange(option.value)}
            className={`min-h-11 justify-center rounded-full border-2 px-4 active:opacity-70 ${selected ? "border-primary bg-primary-soft" : "border-surface bg-surface"}`}
          >
            <Text variant="name">{option.label}</Text>
          </Pressable>
        );
      })}
    </View>
  );
}
