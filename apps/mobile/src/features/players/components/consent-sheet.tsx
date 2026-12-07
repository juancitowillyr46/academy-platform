import { toUserMessage } from "@academy-platform/domain";
import { useState } from "react";
import { Modal, Pressable, View } from "react-native";
import { useSafeAreaInsets } from "react-native-safe-area-context";

import { ProblemError } from "@/shared/api/problem-error";
import { Button, ButtonText } from "@/shared/ui/button";
import { ChoiceField } from "@/shared/ui/choice-field";
import { OptionField } from "@/shared/ui/select-field";
import { Text } from "@/shared/ui/text";

import { useRegisterConsent } from "../api";
import { CONSENT_CHANNEL_OPTIONS, consentRequest, type ConsentChannel } from "../consent";
import { label, RELATIONSHIP_LABELS, type PlayerGuardian } from "../labels";

interface ConsentSheetProps {
  open: boolean;
  playerId: string;
  firstName: string;
  guardians: PlayerGuardian[];
  onDone: () => void;
  onClose: () => void;
}

// Board 5b "Autorización de datos de <nombre>" (HU-02.21): who gives it (the primary guardian by default) and how; GENERAL purpose.
export function ConsentSheet({ open, playerId, firstName, guardians, onDone, onClose }: ConsentSheetProps) {
  const insets = useSafeAreaInsets();
  const register = useRegisterConsent();
  const primary = guardians.find((guardian) => guardian.isPrimary) ?? guardians[0];
  const [guardianId, setGuardianId] = useState<string | null>(primary?.id ?? null);
  const [channel, setChannel] = useState<ConsentChannel | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [channelError, setChannelError] = useState<string | undefined>(undefined);

  const options = guardians.map((guardian) => ({
    value: guardian.id,
    label: guardian.fullName,
    detail: `${label(RELATIONSHIP_LABELS, guardian.relationship)}${guardian.isPrimary ? ", principal" : ""}`,
  }));

  const submit = () => {
    setError(null);
    if (!channel) {
      setChannelError("Elige cómo dio la autorización.");
      return;
    }
    if (!guardianId) return;
    register.mutate(consentRequest(playerId, guardianId, channel), {
      onSuccess: onDone,
      // The message stays in the sheet to retry; the file does not change.
      onError: (failure) => setError(failure instanceof ProblemError ? toUserMessage(failure.problem) : "No pudimos conectarnos. Revisa tu conexión."),
    });
  };

  return (
    <Modal visible={open} transparent animationType="slide" onRequestClose={onClose}>
      <View className="flex-1 justify-end">
        <Pressable accessibilityLabel="Cerrar" className="absolute inset-0 bg-text opacity-40" onPress={onClose} />
        <View accessibilityViewIsModal className="gap-5 rounded-t-block bg-background px-6 pt-7" style={{ paddingBottom: insets.bottom + 24 }}>
          <View>
            <Text variant="section" accessibilityRole="header">
              {`Autorización de datos de ${firstName}`}
            </Text>
            <Text variant="label" tone="muted">
              Para guardar y usar sus datos en la academia
            </Text>
          </View>
          <OptionField label="Quién la da" required options={options} value={guardianId} onChange={setGuardianId} />
          <ChoiceField
            label="Cómo la dio"
            options={CONSENT_CHANNEL_OPTIONS}
            value={channel}
            onChange={(next) => {
              setChannel(next as ConsentChannel);
              setChannelError(undefined);
            }}
            error={channelError}
          />
          {error ? (
            <Text className="text-danger" accessibilityRole="alert">
              {error}
            </Text>
          ) : null}
          <View className="gap-3">
            <Button onPress={submit} disabled={register.isPending}>
              <ButtonText>Registrar autorización</ButtonText>
            </Button>
            <Button variant="secondary" onPress={onClose}>
              <ButtonText>Cancelar</ButtonText>
            </Button>
          </View>
        </View>
      </View>
    </Modal>
  );
}
