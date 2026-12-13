import { useState } from "react";
import { View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { FormScreen } from "@/shared/ui/form-screen";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { AmountRow } from "../components/charges-picker";
import { useEnrollment, useRemoveCharges } from "../enrollment-api";
import { saveErrorText } from "../errors";
import { useBillingNotice } from "../notice";
import type { ChargedPlayer } from "./assign-charges-screen";

interface RemoveChargesScreenProps {
  playerId: string;
  player: ChargedPlayer | undefined;
  playerError: Error | null;
}

// Board 5e "Quitar cobros" (HU-04.10): what gets voided and the reason, which is required.
export function RemoveChargesScreen({ playerId, player, playerError }: RemoveChargesScreenProps) {
  const enrollment = useEnrollment(playerId);
  const remove = useRemoveCharges();
  const showNotice = useBillingNotice((state) => state.show);
  const [reason, setReason] = useState("");
  const [formError, setFormError] = useState<string | null>(null);
  const error = playerError ?? enrollment.error;
  const current = enrollment.data;

  if (!player || !current) {
    return (
      <SafeAreaView className="flex-1 bg-background">
        {enrollment.isPending && !error ? (
          <LoadingState />
        ) : (
          <ErrorState problem={error ? problemOf(error) : { code: "RESOURCE_NOT_FOUND" }} onRetry={() => void enrollment.refetch()} />
        )}
      </SafeAreaView>
    );
  }

  const submit = () => {
    setFormError(null);
    remove.mutate(
      { enrollmentId: current.id, reason: reason.trim() },
      {
        onError: (failure) => setFormError(saveErrorText(failure)),
        onSuccess: () => {
          showNotice("Cobros quitados");
          router.dismissTo(`/players/${playerId}`);
        },
      },
    );
  };

  return (
    <FormScreen
      testID="remove-charges-screen"
      title="Quitar cobros"
      subtitle={current.packageName ? `${player.fullName} · ${current.packageName}` : player.fullName}
      backArrow
      submitLabel={`Quitar cobros de ${player.firstName}`}
      submitVariant="danger"
      submitting={remove.isPending}
      submitDisabled={!reason.trim() || !current.hasCharges}
      formError={formError}
      onSubmit={submit}
    >
      <Text>Se anulan estos cobros. No se borran: quedan en el historial con el motivo.</Text>
      <View className="gap-2">
        {current.charges.map((charge) => (
          <AmountRow key={charge.id} name={charge.description} amount={charge.amount} />
        ))}
      </View>
      <Text tone="muted">La inscripción de {player.firstName} sigue, sin cobros. Después puedes asignar los correctos.</Text>
      <Input label="Motivo" required value={reason} onChangeText={setReason} maxLength={200} autoCapitalize="sentences" />
    </FormScreen>
  );
}
