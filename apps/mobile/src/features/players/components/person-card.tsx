import { phoneText } from "@academy-platform/domain";
import { Pressable, View } from "react-native";

import { Text } from "@/shared/ui/text";

import { ADULT_DOCUMENT_OPTIONS, guardianDetail, playerInitials, type FoundPerson } from "../labels";

/** Someone already saved with that document: their data is used as it is (boards 12b, 12c and 12g). */
export function PersonCard({ person }: { person: FoundPerson }) {
  const players = guardianDetail(person.players);
  const phone = phoneText(person.phone);
  const role = players ? `: ${players.charAt(0).toLowerCase()}${players.slice(1)}` : !person.isGuardian && person.isPlayer ? " como jugador" : "";
  const detail = `Ya está registrado${role}. ${phone ? `Se usan sus datos. Celular ${phone}` : "Se usan sus datos, falta su celular."}`;
  return (
    <View className="flex-row items-center gap-3 rounded-field bg-primary-soft px-4 py-3">
      <View aria-hidden className="h-10 w-10 items-center justify-center rounded-full bg-background">
        <Text variant="name" className="text-primary">
          {playerInitials(person)}
        </Text>
      </View>
      <View className="flex-1 gap-1">
        <Text variant="name" className="text-primary">
          {person.firstName} {person.lastName}
        </Text>
        <Text variant="label" className="text-primary">
          {detail}
        </Text>
      </View>
    </View>
  );
}

/** The number is saved under another document type (board 12f): it warns, and the user may go on. */
export function OtherTypeNotice({ person, onChangeType }: { person: FoundPerson; onChangeType: (type: string) => void }) {
  const option = ADULT_DOCUMENT_OPTIONS.find((candidate) => candidate.value === person.documentType);
  if (!option) return null;
  return (
    <View role="status" className="gap-1 rounded-field bg-primary-soft px-4 py-3">
      <Text variant="name">
        {person.firstName} {person.lastName} tiene este número como {option.detail}
      </Text>
      <Text variant="label">Si es la misma persona, cambia el tipo. Si no, sigue con sus datos.</Text>
      <Pressable accessibilityRole="button" onPress={() => onChangeType(option.value)} className="min-h-11 justify-center self-start active:opacity-60">
        <Text variant="name" className="text-primary">
          Cambiar a {option.detail}
        </Text>
      </Pressable>
    </View>
  );
}
