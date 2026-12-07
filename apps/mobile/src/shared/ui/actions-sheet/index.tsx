import { Modal, Pressable, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";

import { Button, ButtonText } from "@/shared/ui/button";
import { Text } from "@/shared/ui/text";

export interface SheetAction<T> {
  title: string;
  detail: string;
  danger?: boolean;
  action: T;
}

interface ActionsSheetProps<T> {
  open: boolean;
  title: string;
  subtitle: string;
  /** Initials in a circle before the title (board 21b); none in the player file. */
  initials?: string;
  actions: SheetAction<T>[];
  onSelect: (action: T) => void;
  onClose: () => void;
}

// Bottom action sheet (6.5, boards 6 and 21b): a list row opens it on tap; each action has its consequence below.
export function ActionsSheet<T>({ open, title, subtitle, initials, actions, onSelect, onClose }: ActionsSheetProps<T>) {
  const insets = useSafeAreaInsets();
  return (
    <Modal visible={open} transparent animationType="slide" onRequestClose={onClose}>
      <View className="flex-1 justify-end">
        <Pressable accessibilityLabel="Cerrar" className="absolute inset-0 bg-text opacity-40" onPress={onClose} />
        <View accessibilityViewIsModal className="gap-1 rounded-t-block bg-background px-6 pt-7" style={{ paddingBottom: insets.bottom + 24 }}>
          <View className="mb-3 flex-row items-center gap-3">
            {initials ? (
              <View className="h-10 w-10 items-center justify-center rounded-full bg-primary-soft">
                <Text variant="label" className="font-bold text-primary">
                  {initials}
                </Text>
              </View>
            ) : null}
            <View className="flex-1">
              <Text variant="section" accessibilityRole="header">
                {title}
              </Text>
              <Text variant="label" tone="muted">
                {subtitle}
              </Text>
            </View>
          </View>
          {actions.map((item) => (
            <Pressable
              key={item.title}
              accessibilityRole="button"
              accessibilityLabel={item.title}
              onPress={() => onSelect(item.action)}
              className="min-h-14 justify-center gap-0.5 py-2 active:opacity-60"
            >
              <Text variant="name" className={item.danger ? "text-danger" : undefined}>
                {item.title}
              </Text>
              <Text variant="label" tone="muted">
                {item.detail}
              </Text>
            </Pressable>
          ))}
          <Button variant="secondary" className="mt-3" onPress={onClose}>
            <ButtonText>Cerrar</ButtonText>
          </Button>
        </View>
      </View>
    </Modal>
  );
}
