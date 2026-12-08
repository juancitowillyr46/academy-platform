import { Pressable, View } from "react-native";

import { Text } from "@/shared/ui/text";

import { label, RELATIONSHIP_LABELS, type PlayerGuardian } from "../labels";
import { PhoneButtons } from "./contact-button";

/**
 * A guardian in the player file (board 5): name, relationship and "principal"; call and WhatsApp when the API sends a phone.
 * With `onPress` (OWNER and ADMIN, when the guardian has actions) the name opens its actions.
 */
export function GuardianRow({ guardian, onPress }: { guardian: PlayerGuardian; onPress?: () => void }) {
  const relation = [label(RELATIONSHIP_LABELS, guardian.relationship), guardian.isPrimary ? "principal" : null]
    .filter(Boolean)
    .join(", ");

  return (
    <View className="min-h-14 flex-row items-center gap-3 py-2">
      <Pressable
        accessibilityRole={onPress ? "button" : undefined}
        accessibilityLabel={onPress ? `Acciones de ${guardian.fullName}` : undefined}
        disabled={!onPress}
        onPress={onPress}
        className="min-h-11 flex-1 justify-center gap-0.5 active:opacity-60"
      >
        <Text variant="name">{guardian.fullName}</Text>
        <Text variant="label" tone="muted">
          {relation}
        </Text>
      </Pressable>
      {guardian.phone ? <PhoneButtons name={guardian.fullName} phone={guardian.phone} /> : null}
    </View>
  );
}
