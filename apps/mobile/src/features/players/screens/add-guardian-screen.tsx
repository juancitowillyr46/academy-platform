import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";
import { Switch, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf } from "@/shared/api/problem-error";
import { useThemeColor } from "@/shared/theme/colors";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useLinkGuardian, usePlayer } from "../api";
import { ChoiceField } from "../components/choice-field";
import { FormScreen } from "../components/form-screen";
import { DOCUMENT_PATTERN, formFailure, isMobile, toPhone } from "../form";
import type { PlayerProfile } from "../labels";
import { usePlayerNotice } from "../notice";

// Adult documents only; PPT, PEP and foreign documents arrive with HU-02.13.
const DOCUMENT_OPTIONS = [
  { value: "CC", label: "Cédula de ciudadanía" },
  { value: "CE", label: "Cédula de extranjería" },
  { value: "PA", label: "Pasaporte" },
] as const;

// "El mismo jugador" is not offered: an additional guardian is another person.
const RELATIONSHIP_OPTIONS = [
  { value: "MOTHER", label: "Mamá" },
  { value: "FATHER", label: "Papá" },
  { value: "GRANDPARENT", label: "Abuelo o abuela" },
  { value: "UNCLE_AUNT", label: "Tío o tía" },
  { value: "OTHER", label: "Otro" },
] as const;

const FIELDS = ["documentType", "documentNumber", "firstName", "lastName", "phone", "relationship"] as const;

const schema = z.object({
  documentType: z.string().min(1, "Elige el tipo de documento."),
  documentNumber: z.string().trim().regex(DOCUMENT_PATTERN, "Escribe de 3 a 20 letras o números, sin puntos ni espacios."),
  firstName: z.string().trim().min(1, "Escribe los nombres.").max(100, "Usa máximo 100 letras."),
  lastName: z.string().trim().min(1, "Escribe los apellidos.").max(100, "Usa máximo 100 letras."),
  phone: z.string().refine(isMobile, "Escribe los 10 dígitos del celular, como 300 123 4567."),
  relationship: z.string().min(1, "Elige qué es del jugador."),
  receivesNotifications: z.boolean(),
});

type GuardianForm = z.infer<typeof schema>;

// Board 9 "Agregar acudiente" (HU-02.16): OWNER, ADMIN and STAFF, from "Agregar" in the guardians of the player file.
export function AddGuardianScreen({ playerId }: { playerId: string }) {
  const { data: player, isPending, error, refetch } = usePlayer(playerId);
  if (player) return <AddGuardianForm player={player} />;
  return (
    <SafeAreaView className="flex-1 bg-background">
      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}
    </SafeAreaView>
  );
}

function AddGuardianForm({ player }: { player: PlayerProfile }) {
  const link = useLinkGuardian();
  const showNotice = usePlayerNotice((state) => state.show);
  const primary = useThemeColor("primary");
  const [formError, setFormError] = useState<string | null>(null);
  const {
    control,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<GuardianForm>({
    resolver: zodResolver(schema),
    defaultValues: { documentType: "CC", documentNumber: "", firstName: "", lastName: "", phone: "", relationship: "", receivesNotifications: true },
  });

  const firstName = useWatch({ control, name: "firstName" }).trim().split(" ")[0];
  const documentKeyboard = useWatch({ control, name: "documentType" }) === "PA" ? "default" : "number-pad";

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    try {
      await link.mutateAsync({
        playerId: player.id,
        body: {
          existingGuardianId: null,
          documentType: form.documentType,
          documentNumber: form.documentNumber.trim(),
          firstName: form.firstName.trim(),
          lastName: form.lastName.trim(),
          phone: toPhone(form.phone),
          email: null,
          relationship: form.relationship,
          receivesNotifications: form.receivesNotifications,
        },
      });
    } catch (failure) {
      const { fields, form: message } = formFailure(failure, FIELDS);
      for (const [field, text] of Object.entries(fields)) setError(field as keyof GuardianForm, { message: text });
      setFormError(message);
      return;
    }
    showNotice(player.id, `${form.firstName.trim()} quedó como acudiente`);
    router.back();
  });

  return (
    <FormScreen
      testID="add-guardian-screen"
      title={`Acudiente para ${player.firstName.split(" ")[0]}`}
      submitLabel={firstName ? `Agregar a ${firstName}` : "Agregar acudiente"}
      submitting={isSubmitting}
      formError={formError}
      onSubmit={() => void onSubmit()}
    >
      <Controller
        control={control}
        name="documentType"
        render={({ field: { onChange, value } }) => (
          <ChoiceField label="Documento del acudiente" options={DOCUMENT_OPTIONS} value={value} onChange={onChange} error={errors.documentType?.message} />
        )}
      />
      <Controller
        control={control}
        name="documentNumber"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Número de documento"
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={errors.documentNumber?.message}
            keyboardType={documentKeyboard}
            autoCapitalize="characters"
            autoCorrect={false}
          />
        )}
      />
      <Controller
        control={control}
        name="firstName"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Nombres" value={value} onChangeText={onChange} onBlur={onBlur} error={errors.firstName?.message} autoCapitalize="words" autoComplete="off" />
        )}
      />
      <Controller
        control={control}
        name="lastName"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Apellidos" value={value} onChangeText={onChange} onBlur={onBlur} error={errors.lastName?.message} autoCapitalize="words" autoComplete="off" />
        )}
      />
      <Controller
        control={control}
        name="phone"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Celular"
            placeholder="300 123 4567"
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={errors.phone?.message}
            keyboardType="phone-pad"
            autoComplete="off"
            maxLength={14}
          />
        )}
      />
      <Controller
        control={control}
        name="relationship"
        render={({ field: { onChange, value } }) => (
          <ChoiceField label="Es su" options={RELATIONSHIP_OPTIONS} value={value} onChange={onChange} error={errors.relationship?.message} />
        )}
      />
      <Controller
        control={control}
        name="receivesNotifications"
        render={({ field: { onChange, value } }) => (
          <View className="min-h-11 flex-row items-center justify-between gap-3">
            <Text variant="name" className="shrink">
              Recibe los avisos de pago
            </Text>
            <Switch accessibilityLabel="Recibe los avisos de pago" value={value} onValueChange={onChange} trackColor={{ true: primary }} />
          </View>
        )}
      />
    </FormScreen>
  );
}
