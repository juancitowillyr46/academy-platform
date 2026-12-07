import { useState } from "react";
import { FlatList, KeyboardAvoidingView, Modal, Platform, Pressable, TextInput, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";

import { Button, ButtonText } from "@/shared/ui/button";
import { CheckIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

export interface PickerOption {
  value: string;
  label: string;
  detail?: string;
}

interface PickerSheetProps {
  open: boolean;
  title: string;
  selected: string | null;
  /** Fixed options (with more than 10, the sheet adds a search field), or a search over a long list (municipalities). */
  options?: readonly PickerOption[];
  search?: (text: string) => PickerOption[];
  searchHint?: string;
  onSelect: (value: string) => void;
  onClose: () => void;
  /** Several options (HU-02.05): each tap marks or unmarks one, and "Listo" returns them all. `selected` and `onSelect` are not used. */
  multiple?: { selected: readonly string[]; onDone: (values: string[]) => void };
}

/** Options from which the sheet shows a search field (6.5, HU-02.19). */
export const SEARCH_FROM = 11;

const fold = (text: string) => text.normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase().trim();

/** Options whose label or detail contains the text, without accents or case. */
export function filterOptions(options: readonly PickerOption[], text: string): PickerOption[] {
  const wanted = fold(text);
  return wanted ? options.filter((option) => fold(`${option.label} ${option.detail ?? ""}`).includes(wanted)) : [...options];
}

// List of a selector (6.5): a sheet from the bottom, shared by every form; a long list starts with a search field.
export function PickerSheet({ open, title, selected, options, search: searchList, searchHint, onSelect, onClose, multiple }: PickerSheetProps) {
  const insets = useSafeAreaInsets();
  const [text, setText] = useState("");
  // The marks of a multiple list while the sheet is open; null until the first tap, so it starts from what is saved.
  const [draft, setDraft] = useState<string[] | null>(null);
  const marked = draft ?? multiple?.selected ?? [];
  const search = searchList ?? ((options?.length ?? 0) >= SEARCH_FROM ? (value: string) => filterOptions(options ?? [], value) : undefined);
  const items = search ? search(text) : (options ?? []);
  const close = () => {
    setText("");
    setDraft(null);
    onClose();
  };

  return (
    <Modal visible={open} transparent animationType="slide" onRequestClose={close}>
      <KeyboardAvoidingView className="flex-1 justify-end" behavior={Platform.OS === "ios" ? "padding" : undefined}>
        <Pressable accessibilityLabel="Cerrar" className="absolute inset-0 bg-text opacity-40" onPress={close} />
        <View accessibilityViewIsModal className={`gap-3 rounded-t-block bg-background px-6 pt-7 ${search ? "h-4/5" : ""}`} style={{ paddingBottom: insets.bottom + 24 }}>
          <Text variant="section" accessibilityRole="header">
            {title}
          </Text>
          {search ? (
            <TextInput
              accessibilityLabel={`Buscar ${title.toLowerCase()}`}
              placeholder="Buscar"
              value={text}
              onChangeText={setText}
              autoFocus
              autoCorrect={false}
              className="h-13 rounded-field bg-surface px-4 text-body font-regular text-text"
            />
          ) : null}
          {search && !text.trim() && searchHint ? (
            <Text variant="label" tone="muted">
              {searchHint}
            </Text>
          ) : null}
          {search && text.trim() && items.length === 0 ? (
            <Text variant="label" tone="muted">
              No encontramos ese nombre.
            </Text>
          ) : null}
          <FlatList
            className={search ? "flex-1" : undefined}
            data={items}
            keyExtractor={(item) => item.value}
            keyboardShouldPersistTaps="handled"
            renderItem={({ item }) => {
              const chosen = multiple ? marked.includes(item.value) : item.value === selected;
              return (
                <Pressable
                  accessibilityRole="button"
                  accessibilityState={{ selected: chosen }}
                  accessibilityLabel={item.detail ? `${item.label}, ${item.detail}` : item.label}
                  onPress={() => {
                    if (multiple) {
                      setDraft(chosen ? marked.filter((value) => value !== item.value) : [...marked, item.value]);
                      return;
                    }
                    onSelect(item.value);
                    close();
                  }}
                  className="min-h-13 flex-row items-center gap-3 border-b border-surface py-2 active:opacity-60"
                >
                  <View className="flex-1 gap-0.5">
                    <Text variant="name" className={chosen ? "text-primary" : undefined}>
                      {item.label}
                    </Text>
                    {item.detail ? (
                      <Text variant="label" tone="muted">
                        {item.detail}
                      </Text>
                    ) : null}
                  </View>
                  {chosen ? <CheckIcon tone="primary" size={18} /> : null}
                </Pressable>
              );
            }}
          />
          {multiple ? (
            <Button
              onPress={() => {
                multiple.onDone([...marked]);
                close();
              }}
            >
              <ButtonText>Listo</ButtonText>
            </Button>
          ) : (
            <Button variant="secondary" onPress={close}>
              <ButtonText>Cerrar</ButtonText>
            </Button>
          )}
        </View>
      </KeyboardAvoidingView>
    </Modal>
  );
}
