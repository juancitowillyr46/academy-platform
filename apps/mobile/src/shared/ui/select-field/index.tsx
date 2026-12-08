import { useState } from "react";
import { Pressable, View } from "react-native";

import { DownIcon } from "@/shared/ui/icons";
import { PickerSheet, type PickerOption } from "@/shared/ui/picker-sheet";
import { Text } from "@/shared/ui/text";

interface SelectFieldProps {
  label: string;
  /** Adds " *" to the label (6.5); the form says once what it means. */
  required?: boolean;
  /** Text of the chosen option; the placeholder shows while there is none. */
  value: string | null;
  placeholder?: string;
  error?: string;
  editable?: boolean;
  onPress: () => void;
}

// Field that opens a list (6.5): looks like a text field, height 52, with a down arrow; the list opens in a sheet.
export function SelectField({ label, required = false, value, placeholder = "Elegir", error, editable = true, onPress }: SelectFieldProps) {
  return (
    <View className={`gap-2 ${editable ? "" : "opacity-50"}`}>
      <Text variant="label" className="font-semibold">
        {required ? `${label} *` : label}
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

interface OptionFieldProps {
  label: string;
  required?: boolean;
  /** Title of the sheet when the label is not enough ("Es su" → "Parentesco"). */
  sheetTitle?: string;
  options: readonly PickerOption[];
  /** Code of the chosen option, or `null`/empty when none. */
  value: string | null;
  onChange: (value: string) => void;
  error?: string;
  editable?: boolean;
}

/** A list of options in a form (6.5, board 11b): the one-line field and its shared sheet, searchable from 11 options. */
export function OptionField({ label, sheetTitle, required = false, options, value, onChange, error, editable = true }: OptionFieldProps) {
  const [open, setOpen] = useState(false);
  const chosen = options.find((option) => option.value === value);
  return (
    <>
      <SelectField label={label} required={required} value={chosen?.label ?? null} error={error} editable={editable} onPress={() => setOpen(true)} />
      <PickerSheet open={open} title={sheetTitle ?? label} selected={value || null} options={options} onSelect={onChange} onClose={() => setOpen(false)} />
    </>
  );
}

interface MultiOptionFieldProps {
  label: string;
  sheetTitle?: string;
  options: readonly PickerOption[];
  /** Codes of the chosen options. */
  values: readonly string[];
  onChange: (values: string[]) => void;
  /** Shown when nothing is chosen. */
  emptyText: string;
  error?: string;
  editable?: boolean;
}

/** Several options of a list (HU-02.05): the field shows them joined ("Volante, Delantero"); the sheet closes with "Listo". */
export function MultiOptionField({ label, sheetTitle, options, values, onChange, emptyText, error, editable = true }: MultiOptionFieldProps) {
  const [open, setOpen] = useState(false);
  // In the order of the list, whatever the order they were tapped in.
  const chosen = options.filter((option) => values.includes(option.value)).map((option) => option.label);
  return (
    <>
      <SelectField label={label} value={chosen.length > 0 ? chosen.join(", ") : emptyText} error={error} editable={editable} onPress={() => setOpen(true)} />
      <PickerSheet
        open={open}
        title={sheetTitle ?? label}
        selected={null}
        options={options}
        onSelect={() => undefined}
        onClose={() => setOpen(false)}
        multiple={{ selected: values, onDone: (marked) => onChange(options.filter((option) => marked.includes(option.value)).map((option) => option.value)) }}
      />
    </>
  );
}
