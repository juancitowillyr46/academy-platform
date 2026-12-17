import { useState } from "react";
import { Pressable, View } from "react-native";

import { DownIcon } from "@/shared/ui/icons";
import { Input } from "@/shared/ui/input";
import { PickerSheet, type PickerOption } from "@/shared/ui/picker-sheet";
import { Text } from "@/shared/ui/text";

type DocumentFieldProps = Omit<React.ComponentProps<typeof Input>, "label" | "hideLabel" | "required"> & {
  /** "Documento" or "Documento del acudiente". */
  label: string;
  required?: boolean;
  options: readonly PickerOption[];
  /** Code of the chosen type. */
  type: string;
  onTypeChange: (type: string) => void;
  typeError?: string;
};

// Document of a person (6.5, boards 8, 9 and 11): the type and the number in one row. The type shows its short
// name and opens the sheet of board 11b.
export function DocumentField({ label, required = false, options, type, onTypeChange, typeError, ...number }: DocumentFieldProps) {
  const [open, setOpen] = useState(false);
  const chosen = options.find((option) => option.value === type);
  const short = chosen?.detail ?? chosen?.label ?? "Elegir";
  return (
    <View className="gap-2">
      <Text variant="label" className="font-semibold">
        {required ? `${label} *` : label}
      </Text>
      <View className="flex-row items-start gap-2">
        <Pressable
          accessibilityRole="button"
          accessibilityLabel={`Tipo de documento: ${short}. Cambiar`}
          onPress={() => setOpen(true)}
          className={`h-13 min-w-23 flex-row items-center justify-between gap-1.5 rounded-field border-2 bg-surface pr-3 pl-4 active:opacity-70 ${typeError ? "border-danger" : "border-transparent"}`}
        >
          <Text className="font-semibold">{short}</Text>
          <DownIcon tone="textMuted" size={18} />
        </Pressable>
        <View className="flex-1">
          <Input label="Número de documento" hideLabel placeholder="Sin puntos ni espacios" autoCapitalize="characters" autoCorrect={false} {...number} />
        </View>
      </View>
      {typeError ? (
        <Text variant="label" className="text-danger">
          {typeError}
        </Text>
      ) : null}
      <PickerSheet open={open} title="Tipo de documento" selected={type || null} options={options} onSelect={onTypeChange} onClose={() => setOpen(false)} />
    </View>
  );
}
