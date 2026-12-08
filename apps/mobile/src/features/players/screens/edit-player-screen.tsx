import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf } from "@/shared/api/problem-error";
import { DateField } from "@/shared/ui/date-field";
import { FormScreen } from "@/shared/ui/form-screen";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { OptionField } from "@/shared/ui/select-field";

import { useCorrectPerson, usePlayer } from "../api";
import { DOCUMENT_PATTERN, formFailure } from "../form";
import { DOCUMENT_OPTIONS, type PlayerProfile } from "../labels";
import { usePlayerNotice } from "../notice";

// The API accepts birth dates from 1900 (HU-02.10).
const OLDEST = new Date(1900, 0, 1);

const FIELDS = ["firstName", "lastName", "documentType", "documentNumber", "birthDate"] as const;

const schema = z.object({
  firstName: z.string().trim().min(1, "Escribe los nombres.").max(100, "Usa máximo 100 letras."),
  lastName: z.string().trim().min(1, "Escribe los apellidos.").max(100, "Usa máximo 100 letras."),
  documentType: z.string().min(1, "Elige el tipo de documento."),
  documentNumber: z.string().trim().regex(DOCUMENT_PATTERN, "Escribe de 3 a 20 letras o números, sin puntos ni espacios."),
  birthDate: z.string().nullable().refine((value): boolean => value !== null, "Elige la fecha de nacimiento."),
});

type EditForm = z.infer<typeof schema>;

/** What is saved, to send only what changed. */
interface Saved {
  firstName: string;
  lastName: string;
  documentType: string;
  documentNumber: string;
  birthDate: string | null;
}

const savedOf = (player: PlayerProfile): Saved => ({
  firstName: player.firstName,
  lastName: player.lastName,
  documentType: typeof player.documentType === "string" ? player.documentType : "",
  documentNumber: player.documentNumber ?? "",
  birthDate: player.birthDate,
});

// Board 8 "Datos personales" (HU-02.16, HU-02.19): OWNER and ADMIN, from "Editar" in that section of the player file.
export function EditPlayerScreen({ playerId }: { playerId: string }) {
  const { data: player, isPending, error, refetch } = usePlayer(playerId);
  if (player) return <EditPlayerForm player={player} />;
  return (
    <SafeAreaView className="flex-1 bg-background">
      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}
    </SafeAreaView>
  );
}

function EditPlayerForm({ player }: { player: PlayerProfile }) {
  const correct = useCorrectPerson();
  const showNotice = usePlayerNotice((state) => state.show);
  const [formError, setFormError] = useState<string | null>(null);
  const saved = savedOf(player);
  const {
    control,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<EditForm>({
    resolver: zodResolver(schema),
    defaultValues: saved,
  });

  // Passports have letters; the other documents are numbers.
  const documentKeyboard = useWatch({ control, name: "documentType" }) === "PA" ? "default" : "number-pad";

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    const next: Saved = { ...form, firstName: form.firstName.trim(), lastName: form.lastName.trim(), documentNumber: form.documentNumber.trim() };

    // Only what changed; a null field stays as it is (HU-02.10).
    const changed = <K extends keyof Saved>(key: K) => (next[key] !== saved[key] ? next[key] : null);
    const body = {
      firstName: changed("firstName"),
      lastName: changed("lastName"),
      documentType: changed("documentType"),
      documentNumber: changed("documentNumber"),
      birthDate: changed("birthDate"),
      phone: null,
      email: null,
    };
    // One call per screen (HU-02.19); nothing changed, nothing is sent.
    if (Object.values(body).some((value) => value !== null)) {
      try {
        await correct.mutateAsync({ personId: player.id, body });
      } catch (failure) {
        const { fields, form: message } = formFailure(failure, FIELDS);
        for (const [field, text] of Object.entries(fields)) setError(field as keyof EditForm, { message: text });
        setFormError(message);
        return;
      }
      showNotice(player.id, "Datos guardados");
    }
    router.back();
  });

  return (
    <FormScreen
      testID="edit-player-screen"
      title={`Datos personales de ${player.firstName.split(" ")[0]}`}
      submitLabel="Guardar cambios"
      submitting={isSubmitting}
      formError={formError}
      requiredNote
      onSubmit={() => void onSubmit()}
    >
      <Controller
        control={control}
        name="firstName"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Nombres" required value={value} onChangeText={onChange} onBlur={onBlur} error={errors.firstName?.message} autoCapitalize="words" autoComplete="off" />
        )}
      />
      <Controller
        control={control}
        name="lastName"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Apellidos" required value={value} onChangeText={onChange} onBlur={onBlur} error={errors.lastName?.message} autoCapitalize="words" autoComplete="off" />
        )}
      />
      <Controller
        control={control}
        name="documentType"
        render={({ field: { onChange, value } }) => (
          <OptionField label="Documento" sheetTitle="Tipo de documento" required options={DOCUMENT_OPTIONS} value={value} onChange={onChange} error={errors.documentType?.message} />
        )}
      />
      <Controller
        control={control}
        name="documentNumber"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Número de documento"
            required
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
        name="birthDate"
        render={({ field: { onChange, value } }) => (
          <DateField label="Fecha de nacimiento" required value={value} onChange={onChange} error={errors.birthDate?.message} maximumDate={new Date()} minimumDate={OLDEST} />
        )}
      />
    </FormScreen>
  );
}
