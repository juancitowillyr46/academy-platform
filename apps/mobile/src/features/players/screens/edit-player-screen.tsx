import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf } from "@/shared/api/problem-error";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";

import { useChangeStatus, useCorrectPerson, usePlayer } from "../api";
import { ChoiceField } from "../components/choice-field";
import { FormScreen } from "../components/form-screen";
import { DOCUMENT_PATTERN, formFailure, maskDate, toDisplayDate, toIsoDate } from "../form";
import type { PlayerProfile } from "../labels";
import { usePlayerNotice } from "../notice";

const DOCUMENT_OPTIONS = [
  { value: "TI", label: "Tarjeta de identidad" },
  { value: "RC", label: "Registro civil" },
  { value: "CC", label: "Cédula de ciudadanía" },
  { value: "CE", label: "Cédula de extranjería" },
  { value: "PA", label: "Pasaporte" },
] as const;

const STATUS_OPTIONS = [
  { value: "ACTIVE", label: "Activo" },
  { value: "INACTIVE", label: "Inactivo" },
  { value: "GRADUATED", label: "Graduado" },
] as const;

const FIELDS = ["firstName", "lastName", "documentType", "documentNumber", "birthDate"] as const;

const schema = z.object({
  firstName: z.string().trim().min(1, "Escribe los nombres.").max(100, "Usa máximo 100 letras."),
  lastName: z.string().trim().min(1, "Escribe los apellidos.").max(100, "Usa máximo 100 letras."),
  documentType: z.string().min(1, "Elige el tipo de documento."),
  documentNumber: z.string().trim().regex(DOCUMENT_PATTERN, "Escribe de 3 a 20 letras o números, sin puntos ni espacios."),
  birthDate: z.string().refine((text) => text === "" || toIsoDate(text) !== null, "Escribe una fecha real como DD/MM/AAAA, que no sea futura."),
  status: z.string(),
});

type EditForm = z.infer<typeof schema>;

/** What is saved, to send only what changed and, after a partial failure, retry only the status. */
interface Saved {
  firstName: string;
  lastName: string;
  documentType: string;
  documentNumber: string;
  birthDate: string | null;
  status: string;
}

const savedOf = (player: PlayerProfile): Saved => ({
  firstName: player.firstName,
  lastName: player.lastName,
  documentType: typeof player.documentType === "string" ? player.documentType : "",
  documentNumber: player.documentNumber ?? "",
  birthDate: player.birthDate,
  status: typeof player.status === "string" ? player.status : "ACTIVE",
});

// Board 8 "Corregir datos" (HU-02.16): OWNER and ADMIN, from "Más" in the player file.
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
  const changeStatus = useChangeStatus();
  const showNotice = usePlayerNotice((state) => state.show);
  const [saved, setSaved] = useState<Saved>(() => savedOf(player));
  const [formError, setFormError] = useState<string | null>(null);
  const initial = savedOf(player);
  const {
    control,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<EditForm>({
    resolver: zodResolver(schema),
    defaultValues: { ...initial, birthDate: toDisplayDate(initial.birthDate) },
  });

  // Passports have letters; the other documents are numbers.
  const documentKeyboard = useWatch({ control, name: "documentType" }) === "PA" ? "default" : "number-pad";

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    const birthDate = form.birthDate === "" ? null : toIsoDate(form.birthDate);
    if (birthDate === null && saved.birthDate !== null) {
      setError("birthDate", { message: "Escribe la fecha de nacimiento como DD/MM/AAAA." });
      return;
    }
    const next: Saved = { ...form, firstName: form.firstName.trim(), lastName: form.lastName.trim(), documentNumber: form.documentNumber.trim(), birthDate };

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
    const personChanged = Object.values(body).some((value) => value !== null);

    if (personChanged) {
      try {
        await correct.mutateAsync({ personId: player.id, body });
        setSaved((current) => ({ ...next, status: current.status }));
      } catch (failure) {
        const { fields, form: message } = formFailure(failure, FIELDS);
        for (const [field, text] of Object.entries(fields)) setError(field as keyof EditForm, { message: text });
        setFormError(message);
        return;
      }
    }

    if (next.status !== saved.status) {
      try {
        await changeStatus.mutateAsync({ playerId: player.id, status: next.status });
        setSaved((current) => ({ ...current, status: next.status }));
      } catch (failure) {
        const reason = formFailure(failure, []).form;
        // The data is saved and the status is not: say what is missing; the retry only sends the status (criterion 2).
        setFormError(
          personChanged
            ? `Los datos se guardaron, pero el estado no. ${reason ?? ""} Toca «Guardar corrección» para intentarlo de nuevo.`
            : reason,
        );
        return;
      }
    }

    if (personChanged || next.status !== saved.status) showNotice(player.id, "Datos corregidos");
    router.back();
  });

  return (
    <FormScreen
      testID="edit-player-screen"
      title={`Corregir datos de ${player.firstName.split(" ")[0]}`}
      submitLabel="Guardar corrección"
      submitting={isSubmitting}
      formError={formError}
      onSubmit={() => void onSubmit()}
    >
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
        name="documentType"
        render={({ field: { onChange, value } }) => (
          <ChoiceField label="Documento" options={DOCUMENT_OPTIONS} value={value} onChange={onChange} error={errors.documentType?.message} />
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
        name="birthDate"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Fecha de nacimiento"
            placeholder="DD/MM/AAAA"
            value={value}
            onChangeText={(text) => onChange(maskDate(text))}
            onBlur={onBlur}
            error={errors.birthDate?.message}
            keyboardType="number-pad"
            maxLength={10}
          />
        )}
      />
      <Controller
        control={control}
        name="status"
        render={({ field: { onChange, value } }) => (
          <ChoiceField
            label="Estado en la academia"
            options={STATUS_OPTIONS}
            value={value}
            onChange={onChange}
            hint="Si deja la academia, se marca inactivo y se conserva su historial."
          />
        )}
      />
    </FormScreen>
  );
}
