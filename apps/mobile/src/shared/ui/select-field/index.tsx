import { Pressable, View } from "react-native";

import { DownIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

interface SelectFieldProps {
  label: string;
  /** Text of the chosen option; the placeholder shows while there is none. */
  value: string | null;
  placeholder?: string;
  error?: string;
  editable?: boolean;
  onPress: () => void;
}

// Field that opens a list (6.5): looks like a text field, height 52, with a down arrow; the list opens in a sheet.
export function SelectField({ label, value, placeholder = "Elegir", error, editable = true, onPress }: SelectFieldProps) {
  return (
    <View className={`gap-2 ${editable ? "" : "opacity-50"}`}>
      <Text variant="label" className="font-semibold">
        {label}
      </Text>
      <Pressable
        accessibilityRole="button"
        accessibilityLabel={`${label}: ${value ?? placeholder}`}
        accessibilityState={{ disabled: !editable }}
        disabled={!editable}
        onPress={onPress}
        className={`h-13 flex-row items-center gap-2 rounded-field border-2 bg-surface pr-3 pl-4 active:opacity-70 ${error ? "border-danger" : "border-transparent"}`}
      >
        <Text className={`flex-1 ${value ? "" : "text-text-muted"}`} numberOfLines={1}>
          {value ?? placeholder}
        </Text>
        <DownIcon tone="textMuted" size={18} />
      </Pressable>
      {error ? (
        <Text variant="label" className="text-danger">
          {error}
        </Text>
      ) : null}
    </View>
  );
}
