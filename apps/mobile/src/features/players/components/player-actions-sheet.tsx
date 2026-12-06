import { Modal, Pressable, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";

import { Button, ButtonText } from "@/shared/ui/button";
import { Text } from "@/shared/ui/text";

import type { PlayerGuardian } from "../labels";

export type PlayerAction =
  | { kind: "edit" }
  | { kind: "makePrimary"; guardian: PlayerGuardian }
  | { kind: "unlink"; guardian: PlayerGuardian }
  | { kind: "delete" };

export interface SheetAction {
  title: string;
  detail: string;
  danger?: boolean;
  action: PlayerAction;
}

interface ActionsSheetProps {
  open: boolean;
  title: string;
  subtitle: string;
  actions: SheetAction[];
  onSelect: (action: PlayerAction) => void;
  onClose: () => void;
}

// Bottom sheet of the player file (board 6), only for OWNER and ADMIN: "Más" has the player's actions,
// a guardian's row has that guardian's actions (decision of 2026-12-06).
export function ActionsSheet({ open, title, subtitle, actions, onSelect, onClose }: ActionsSheetProps) {
  const insets = useSafeAreaInsets();
  return (
    <Modal visible={open} transparent animationType="slide" onRequestClose={onClose}>
      <View className="flex-1 justify-end">
        <Pressable accessibilityLabel="Cerrar" className="absolute inset-0 bg-text opacity-40" onPress={onClose} />
        <View accessibilityViewIsModal className="gap-1 rounded-t-block bg-background px-6 pt-7" style={{ paddingBottom: insets.bottom + 24 }}>
          <Text variant="section" accessibilityRole="header">
            {title}
          </Text>
          <Text variant="label" tone="muted" className="mb-3">
            {subtitle}
          </Text>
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

/** "Más": what is done to the player. */
export const playerActions = (playerName: string): SheetAction[] => [
  { title: "Editar datos", detail: "Nombres, documento, fecha de nacimiento o estado", action: { kind: "edit" } },
  {
    title: `Borrar a ${playerName.split(" ")[0]}`,
    detail: "Solo si se registró por error. No se puede con autorización vigente",
    danger: true,
    action: { kind: "delete" },
  },
];

/** A guardian's row: make primary (when not) and unlink. The primary guardian has no actions. */
export function guardianActions(guardian: PlayerGuardian, guardians: PlayerGuardian[]): SheetAction[] {
  if (guardian.isPrimary) return [];
  const primary = guardians.find((item) => item.isPrimary);
  return [
    {
      title: "Hacer principal",
      detail: primary ? `${primary.fullName.split(" ")[0]} deja de recibir los avisos como principal` : "Recibe los avisos como principal",
      action: { kind: "makePrimary", guardian },
    },
    {
      title: "Quitar como acudiente",
      detail: "Sus datos siguen registrados en la academia",
      danger: true,
      action: { kind: "unlink", guardian },
    },
  ];
}
