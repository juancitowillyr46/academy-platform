import { Linking, Pressable, View } from "react-native";

import { ChatIcon, PhoneIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

import { label, RELATIONSHIP_LABELS, type PlayerGuardian } from "../labels";

/** A guardian in the player file: name, relationship and "principal"; call and WhatsApp when the API sends a phone. */
export function GuardianRow({ guardian }: { guardian: PlayerGuardian }) {
  const relation = [label(RELATIONSHIP_LABELS, guardian.relationship), guardian.isPrimary ? "principal" : null]
    .filter(Boolean)
    .join(", ");

  return (
    <View className="min-h-14 flex-row items-center gap-3 py-2">
      <View className="h-10 w-10 items-center justify-center rounded-full bg-primary-soft">
        <Text variant="label" className="font-bold text-primary">
          {initials(guardian.fullName)}
        </Text>
      </View>
      <View className="flex-1 gap-0.5">
        <Text variant="name">{guardian.fullName}</Text>
        <Text variant="label" tone="muted">
          {relation}
        </Text>
      </View>
      {guardian.phone ? (
        <>
          <ContactButton label={`Llamar a ${guardian.fullName}`} onPress={() => void Linking.openURL(`tel:${guardian.phone}`)}>
            <PhoneIcon tone="primary" size={20} />
          </ContactButton>
          <ContactButton
            label={`Escribir por WhatsApp a ${guardian.fullName}`}
            onPress={() => void Linking.openURL(`https://wa.me/${guardian.phone!.replace(/\D/g, "")}`)}
          >
            <ChatIcon tone="primary" size={20} />
          </ContactButton>
        </>
      ) : null}
    </View>
  );
}

function ContactButton({ label: accessibilityLabel, onPress, children }: { label: string; onPress: () => void; children: React.ReactNode }) {
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={accessibilityLabel}
      onPress={onPress}
      className="h-11 w-11 items-center justify-center rounded-full bg-surface active:opacity-60"
    >
      {children}
    </Pressable>
  );
}

function initials(name: string): string {
  return name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((word) => word[0]!.toUpperCase())
    .join("");
}
