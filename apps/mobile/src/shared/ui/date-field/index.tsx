import { dayText } from "@academy-platform/domain";
import { useState } from "react";
import { Modal, Platform, Pressable, useColorScheme, View } from "react-native";
import DateTimePicker, { DateTimePickerAndroid, type DateTimePickerEvent } from "@react-native-community/datetimepicker";
import { useSafeAreaInsets } from "react-native-safe-area-context";

import { useThemeColor } from "@/shared/theme/colors";
import { Button, ButtonText } from "@/shared/ui/button";
import { CalendarIcon, CloseIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

interface DateFieldProps {
  label: string;
  /** Adds " *" to the label (6.5); the form says once what it means. */
  required?: boolean;
  /** `yyyy-MM-dd` (dates have no time zone, 6.2), or `null` when empty. */
  value: string | null;
  onChange: (value: string) => void;
  /** For an optional date: a × empties it. */
  onClear?: () => void;
  error?: string;
  /** Latest date that can be chosen; birth dates use today. */
  maximumDate?: Date;
  minimumDate?: Date;
}

/** `2016-05-14` → a local `Date` at midnight, so the calendar shows that same day. */
const toDate = (value: string) => {
  const [year, month, day] = value.split("-").map(Number);
  return new Date(year!, month! - 1, day!);
};

const toValue = (date: Date) =>
  `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}-${String(date.getDate()).padStart(2, "0")}`;

// Date field of the design system (6.5): looks like a text field and shows DD/MM/AAAA; tapping it opens the system calendar.
// Android opens its own dialog; iOS shows the inline calendar in a bottom sheet with "Listo".
export function DateField({ label, required = false, value, onChange, onClear, error, maximumDate, minimumDate }: DateFieldProps) {
  const display = value ? dayText(value) : null;
  const [open, setOpen] = useState(false);
  const [draft, setDraft] = useState<Date>(() => (value ? toDate(value) : (maximumDate ?? new Date())));
  const primary = useThemeColor("primary");
  const scheme = useColorScheme() === "dark" ? "dark" : "light";
  const insets = useSafeAreaInsets();
  const initial = value ? toDate(value) : (maximumDate ?? new Date());

  const show = () => {
    if (Platform.OS === "android") {
      DateTimePickerAndroid.open({
        value: initial,
        mode: "date",
        maximumDate,
        minimumDate,
        onChange: (event: DateTimePickerEvent, date?: Date) => {
          if (event.type === "set" && date) onChange(toValue(date));
        },
      });
      return;
    }
    setDraft(initial);
    setOpen(true);
  };

  const border = error ? "border-2 border-danger" : "border-2 border-transparent";

  return (
    <View className="gap-2">
      <Text variant="label" className="font-semibold">
        {required ? `${label} *` : label}
      </Text>
      <Pressable
        accessibilityRole="button"
        accessibilityLabel={`${label}: ${display ?? "sin fecha"}. Elegir en el calendario`}
        aria-invalid={error ? true : undefined}
        onPress={show}
        className={`h-13 flex-row items-center justify-between rounded-field bg-surface px-4 active:opacity-80 ${border}`}
      >
        <Text className={value ? undefined : "text-text-muted"}>{display ?? "DD/MM/AAAA"}</Text>
        {onClear && value ? (
          <Pressable accessibilityRole="button" accessibilityLabel={`Quitar ${label.toLowerCase()}`} hitSlop={12} onPress={onClear} className="active:opacity-60">
            <CloseIcon tone="textMuted" size={18} />
          </Pressable>
        ) : (
          <CalendarIcon tone="textMuted" size={20} />
        )}
      </Pressable>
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

      {Platform.OS === "ios" ? (
        <Modal visible={open} transparent animationType="slide" onRequestClose={() => setOpen(false)}>
          <View className="flex-1 justify-end">
            <Pressable accessibilityLabel="Cerrar" className="absolute inset-0 bg-text opacity-40" onPress={() => setOpen(false)} />
            <View accessibilityViewIsModal className="gap-3 rounded-t-block bg-background px-4 pt-5" style={{ paddingBottom: insets.bottom + 16 }}>
              <Text variant="section" accessibilityRole="header" className="px-2">
                {label}
              </Text>
              <DateTimePicker
                value={draft}
                mode="date"
                display="inline"
                locale="es-CO"
                accentColor={primary}
                themeVariant={scheme}
                maximumDate={maximumDate}
                minimumDate={minimumDate}
                onChange={(_event: DateTimePickerEvent, date?: Date) => {
                  if (date) setDraft(date);
                }}
              />
              <Button
                onPress={() => {
                  onChange(toValue(draft));
                  setOpen(false);
                }}
              >
                <ButtonText>Listo</ButtonText>
              </Button>
            </View>
          </View>
        </Modal>
      ) : null}
    </View>
  );
}
