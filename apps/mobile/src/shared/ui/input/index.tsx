import { forwardRef, useState, type ComponentRef } from "react";
import { TextInput, View, type TextInputProps } from "react-native";

import { Text } from "@/shared/ui/text";

// Text field of the design system (6.5): label above, height 52, radius 14, `surface` fill, no border;
// focused: 2 px `primary` border; with an error: 2 px `danger` border and the message below with an icon.
type InputProps = Omit<TextInputProps, "className"> & {
  label: string;
  /** Adds " *" to the label (6.5); the form says once what it means. */
  required?: boolean;
  error?: string;
  /** Fixed text before the value, such as the phone's "🇨🇴 +57" (6.5). */
  prefix?: string;
};

export const Input = forwardRef<ComponentRef<typeof TextInput>, InputProps>(function Input(
  { label, required = false, error, prefix, onFocus, onBlur, editable = true, ...props },
  ref,
) {
  const [focused, setFocused] = useState(false);
  const border = error ? "border-2 border-danger" : focused ? "border-2 border-primary" : "border-2 border-transparent";

  return (
    <View className={`gap-2 ${editable ? "" : "opacity-50"}`}>
      <Text variant="label" className="font-semibold">
        {required ? `${label} *` : label}
      </Text>
      <View className={`h-13 flex-row items-center gap-2 rounded-field bg-surface px-4 ${border}`}>
        {prefix ? (
          <Text aria-hidden className="font-semibold">
            {prefix}
          </Text>
        ) : null}
        <TextInput
          ref={ref}
          accessibilityLabel={label}
          editable={editable}
          aria-invalid={error ? true : undefined}
          className="h-full flex-1 text-body font-regular text-text"
          onFocus={(event) => {
            setFocused(true);
            onFocus?.(event);
          }}
          onBlur={(event) => {
            setFocused(false);
            onBlur?.(event);
          }}
          {...props}
        />
      </View>
      {error ? (
        <View className="flex-row items-center gap-2">
          <View aria-hidden className="h-4 w-4 items-center justify-center rounded-full bg-danger">
            <Text variant="label" className="font-bold text-on-primary">
              !
            </Text>
          </View>
          <Text variant="label" className="text-danger">
            {error}
          </Text>
        </View>
      ) : null}
    </View>
  );
});
