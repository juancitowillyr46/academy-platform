import { phoneInput } from "@academy-platform/domain";
import { forwardRef, useState, type ComponentRef } from "react";
import { TextInput, View, type TextInputProps } from "react-native";
import Svg, { Rect } from "react-native-svg";

import { Text } from "@/shared/ui/text";

// Text field of the design system (6.5): label above, height 52, radius 14, `surface` fill, no border;
// focused: 2 px `primary` border; with an error: 2 px `danger` border and the message below with an icon.
type InputProps = Omit<TextInputProps, "className"> & {
  label: string;
  /** Adds " *" to the label (6.5); the form says once what it means. */
  required?: boolean;
  /** When the field shares a label drawn outside (the document row); `label` still names it. */
  hideLabel?: boolean;
  error?: string;
  /** Colombian phone: flat flag and a fixed "+57" before the value (6.5). */
  colombianPhone?: boolean;
  /** Fixed text before the value, such as "$" in a price. */
  prefix?: string;
  /** The amount of a payment: taller and with the `amount` type (board 15). */
  large?: boolean;
};

// Drawn instead of the emoji, which each system renders with its own relief.
const ColombiaFlag = () => (
  <Svg width={22} height={15} viewBox="0 0 22 15">
    <Rect width={22} height={7.5} fill="#FCD116" />
    <Rect y={7.5} width={22} height={3.75} fill="#003893" />
    <Rect y={11.25} width={22} height={3.75} fill="#CE1126" />
  </Svg>
);

export const Input = forwardRef<ComponentRef<typeof TextInput>, InputProps>(function Input(
  { label, required = false, hideLabel = false, error, colombianPhone = false, prefix, large = false, onFocus, onBlur, onChangeText, maxLength, editable = true, ...props },
  ref,
) {
  const [focused, setFocused] = useState(false);
  const border = error ? "border-2 border-danger" : focused ? "border-2 border-primary" : "border-2 border-transparent";

  return (
    <View className={`gap-2 ${editable ? "" : "opacity-50"}`}>
      {hideLabel ? null : (
        <Text variant="label" className="font-semibold">
          {required ? `${label} *` : label}
        </Text>
      )}
      <View className={`${large ? "h-16" : "h-13"} flex-row items-center gap-2 rounded-field bg-surface px-4 ${border}`}>
        {colombianPhone ? (
          <View aria-hidden className="flex-row items-center gap-2">
            <ColombiaFlag />
            <Text className="font-semibold">+57</Text>
          </View>
        ) : null}
        {prefix ? (
          <Text aria-hidden variant={large ? "title" : "body"} tone="muted">
            {prefix}
          </Text>
        ) : null}
        <TextInput
          ref={ref}
          // A Colombian phone is grouped as it is typed (6.5); the form strips the space when it sends.
          onChangeText={colombianPhone && onChangeText ? (text) => onChangeText(phoneInput(text)) : onChangeText}
          maxLength={colombianPhone ? undefined : maxLength}
          accessibilityLabel={label}
          editable={editable}
          aria-invalid={error ? true : undefined}
          className={`h-full flex-1 text-text ${large ? "text-amount font-extrabold" : "text-body font-regular"}`}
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
