import { errorMessages } from "@academy-platform/domain";
import { View } from "react-native";

import { AlertIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

export const isDuplicatePhone = (message: string | null | undefined) => message === errorMessages.GUARDIAN_PHONE_ALREADY_EXISTS;

/** The three duplicate-data notices share their layout, icon and amber tokens. */
export function DuplicateNotice({ kind, otherType }: { kind: "document" | "phone"; otherType?: string | null }) {
  const title = kind === "phone" ? "Ese celular ya es de otro acudiente" : "Existe un jugador con ese documento";
  const detail = kind === "phone" ? "Escribe otro número." : otherType ? `Está registrado como ${otherType}.` : "Búscalo en lugar de inscribirlo de nuevo.";
  return (
    <View role="alert" className="flex-row items-start gap-3 rounded-field bg-warning-soft p-4">
      <AlertIcon tone="warning" size={20} />
      <View className="flex-1 gap-1">
        <Text className="font-semibold text-warning">{title}</Text>
        <Text className="text-warning">{detail}</Text>
      </View>
    </View>
  );
}
