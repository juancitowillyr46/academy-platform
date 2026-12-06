import { Modal, Pressable, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";

import { Button, ButtonText } from "@/shared/ui/button";
import { Text } from "@/shared/ui/text";

// Confirmation of the design system (6.5): a sheet from the bottom with a title, the consequence
// in one sentence, the action and "Cancelar". The action is `danger` only when it deletes or voids.
interface ConfirmDialogProps {
  open: boolean;
  title: string;
  message: string;
  confirmLabel: string;
  /** "Cancelar" unless the action itself is a cancellation ("Cancelar invitación"). */
  cancelLabel?: string;
  danger?: boolean;
  onConfirm: () => void;
  onCancel: () => void;
}

export function ConfirmDialog({ open, title, message, confirmLabel, cancelLabel = "Cancelar", danger = false, onConfirm, onCancel }: ConfirmDialogProps) {
  const insets = useSafeAreaInsets();

  return (
    <Modal visible={open} transparent animationType="slide" onRequestClose={onCancel}>
      <View className="flex-1 justify-end">
        <Pressable accessibilityLabel="Cancelar" className="absolute inset-0 bg-text opacity-40" onPress={onCancel} />
        <View
          accessibilityViewIsModal
          className="gap-3 rounded-t-block bg-background px-6 pt-7"
          style={{ paddingBottom: insets.bottom + 24 }}
        >
          <Text variant="section" accessibilityRole="header">
            {title}
          </Text>
          <Text tone="muted">{message}</Text>
          <Button variant={danger ? "danger" : "primary"} className="mt-2" onPress={onConfirm}>
            <ButtonText>{confirmLabel}</ButtonText>
          </Button>
          <Button variant="secondary" onPress={onCancel}>
            <ButtonText>{cancelLabel}</ButtonText>
          </Button>
        </View>
      </View>
    </Modal>
  );
}
