import { Modal, Pressable, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";

import { Button, ButtonText } from "@/shared/ui/button";
import { Text } from "@/shared/ui/text";

import type { PlayerGuardian } from "../labels";

export type PlayerAction =
  | { kind: "correct" }
  | { kind: "makePrimary"; guardian: PlayerGuardian }
  | { kind: "unlink"; guardian: PlayerGuardian }
  | { kind: "delete" };

interface PlayerActionsSheetProps {
  open: boolean;
  playerName: string;
  subtitle: string;
  guardians: PlayerGuardian[];
  onSelect: (action: PlayerAction) => void;
  onClose: () => void;
}

// "Más" of the player file (board 6): only for OWNER and ADMIN.
export function PlayerActionsSheet({ open, playerName, subtitle, guardians, onSelect, onClose }: PlayerActionsSheetProps) {
  const insets = useSafeAreaInsets();
  const primary = guardians.find((guardian) => guardian.isPrimary);
  const others = guardians.filter((guardian) => !guardian.isPrimary);
  const firstName = playerName.split(" ")[0];

  return (
    <Modal visible={open} transparent animationType="slide" onRequestClose={onClose}>
      <View className="flex-1 justify-end">
        <Pressable accessibilityLabel="Cerrar" className="absolute inset-0 bg-text opacity-40" onPress={onClose} />
        <View accessibilityViewIsModal className="gap-1 rounded-t-block bg-background px-6 pt-7" style={{ paddingBottom: insets.bottom + 24 }}>
          <Text variant="section" accessibilityRole="header">
            {playerName}
          </Text>
          <Text variant="label" tone="muted" className="mb-3">
            {subtitle}
          </Text>
          <ActionRow
            title="Corregir datos"
            detail="Nombres, documento, fecha de nacimiento o estado"
            onPress={() => onSelect({ kind: "correct" })}
          />
          {others.map((guardian) => (
            <ActionRow
              key={`primary-${guardian.id}`}
              title={`Hacer principal a ${guardian.fullName.split(" ")[0]}`}
              detail={primary ? `${primary.fullName.split(" ")[0]} deja de recibir los avisos como principal` : "Recibe los avisos como principal"}
              onPress={() => onSelect({ kind: "makePrimary", guardian })}
            />
          ))}
          {others.map((guardian) => (
            <ActionRow
              key={`unlink-${guardian.id}`}
              title={`Quitar a ${guardian.fullName.split(" ")[0]} como acudiente`}
              detail="Sus datos siguen registrados en la academia"
              onPress={() => onSelect({ kind: "unlink", guardian })}
            />
          ))}
          <ActionRow
            danger
            title={`Borrar a ${firstName}`}
            detail="Solo si se registró por error. No se puede con autorización vigente"
            onPress={() => onSelect({ kind: "delete" })}
          />
          <Button variant="secondary" className="mt-3" onPress={onClose}>
            <ButtonText>Cerrar</ButtonText>
          </Button>
        </View>
      </View>
    </Modal>
  );
}

function ActionRow({ title, detail, danger = false, onPress }: { title: string; detail: string; danger?: boolean; onPress: () => void }) {
  return (
    <Pressable accessibilityRole="button" accessibilityLabel={title} onPress={onPress} className="min-h-14 justify-center gap-0.5 py-2 active:opacity-60">
      <Text variant="name" className={danger ? "text-danger" : undefined}>
        {title}
      </Text>
      <Text variant="label" tone="muted">
        {detail}
      </Text>
    </Pressable>
  );
}
