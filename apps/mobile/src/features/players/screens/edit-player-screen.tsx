import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf } from "@/shared/api/problem-error";
import { DateField } from "@/shared/ui/date-field";
import { DocumentField } from "@/shared/ui/document-field";
import { FormScreen } from "@/shared/ui/form-screen";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { OptionField } from "@/shared/ui/select-field";

import { useCorrectPerson, usePersonByDocument, usePlayer } from "../api";
import { DOCUMENT_PATTERN, documentKeyboard, formFailure, isMobile, localPhone, toPhone } from "../form";
import { DOCUMENT_OPTIONS, GENDER_OPTIONS, type PlayerProfile } from "../labels";
import { usePlayerNotice } from "../notice";
import { usePhoneInUse } from "../phone-lookup";
import { usePlayerDocumentCheck } from "../player-document-lookup";
import { DuplicateNotice, isDuplicatePhone } from "../components/duplicate-notice";
import { PhoneField } from "../components/phone-field";

// The API accepts birth dates from 1900 (HU-02.10).
const OLDEST = new Date(1900, 0, 1);

// A phone saved from another country keeps its code and is shown as it is.
const FOREIGN_PHONE = /^\+[0-9]{8,15}$/;

const FIELDS = ["firstName", "lastName", "documentType", "documentNumber", "birthDate", "gender", "phone", "email"] as const;

const schema = z.object({
  firstName: z.string().trim().min(1, "Escribe los nombres.").max(100, "Usa máximo 100 letras."),
  lastName: z.string().trim().min(1, "Escribe los apellidos.").max(100, "Usa máximo 100 letras."),
  documentType: z.string().min(1, "Elige el tipo de documento."),
  documentNumber: z.string().trim().regex(DOCUMENT_PATTERN, "Escribe de 3 a 20 letras o números, sin puntos ni espacios."),
  birthDate: z.string().nullable().refine((value): boolean => value !== null, "Elige la fecha de nacimiento."),
  gender: z.string().nullable(),
  // Optional; checked only when written (HU-02.13).
  phone: z.string().refine((value): boolean => !value.trim() || isMobile(value) || FOREIGN_PHONE.test(value), "Escribe los 10 dígitos del celular, como 300 1234567."),
  email: z.string().trim().refine((value): boolean => !value || z.email().safeParse(value).success, "Escribe un correo como nombre@correo.com."),
});

type EditForm = z.infer<typeof schema>;

/** What is saved, to send only what changed. */
interface Saved {
  firstName: string;
  lastName: string;
  documentType: string;
  documentNumber: string;
  birthDate: string | null;
  gender: string | null;
  phone: string;
  email: string;
}

const savedOf = (player: PlayerProfile): Saved => ({
  firstName: player.firstName,
  lastName: player.lastName,
  documentType: typeof player.documentType === "string" ? player.documentType : "",
  documentNumber: player.documentNumber ?? "",
  birthDate: player.birthDate,
  gender: typeof player.gender === "string" ? player.gender : null,
  phone: localPhone(player.phone),
  email: player.email ?? "",
});

// Board 8 "Datos personales" (HU-02.16, HU-02.19, HU-02.20: gender): OWNER and ADMIN, from "Editar" in that section of the player file.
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
    setValue,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<EditForm>({
    resolver: zodResolver(schema),
    defaultValues: saved,
  });

  const documentType = useWatch({ control, name: "documentType" });
  const keyboard = documentKeyboard(documentType);
  const documentNumber = useWatch({ control, name: "documentNumber" });
  const documentCheck = usePlayerDocumentCheck(documentType, documentNumber, player.id);

  const writtenPhone = useWatch({ control, name: "phone" });
  const phoneChanged = (writtenPhone.trim().startsWith("+") ? writtenPhone.trim() : toPhone(writtenPhone)) !== player.phone;
  const selfGuardian = player.guardians.some((guardian) => guardian.id === player.id);
  const lookupRole = phoneChanged && !selfGuardian && Boolean(saved.documentType) && DOCUMENT_PATTERN.test(saved.documentNumber);
  const role = usePersonByDocument(saved.documentType, saved.documentNumber, lookupRole);
  const registeredPerson = role.data?.exact;
  const isGuardian = selfGuardian || Boolean(registeredPerson?.id === player.id && registeredPerson.isGuardian);
  const phoneCheck = usePhoneInUse(writtenPhone, player.id, phoneChanged && isGuardian);
  const checkingPhone = phoneCheck.checking || (lookupRole && role.isFetching);

  const onSubmit = handleSubmit(async (form) => {
    if (documentCheck.checking || documentCheck.inUse || checkingPhone || phoneCheck.inUse) return;
    setFormError(null);
    const next: Saved = {
      ...form,
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      documentNumber: form.documentNumber.trim(),
      phone: form.phone.trim(),
      email: form.email.trim(),
    };

    // The phone and the email are changed, never erased (HU-02.13).
    const erased = (["phone", "email"] as const).filter((key) => saved[key] && !next[key]);
    for (const key of erased) setError(key, { message: key === "phone" ? "El celular no se puede borrar; puedes cambiarlo." : "El correo no se puede borrar; puedes cambiarlo." });
    if (erased.length > 0) return;

    // Only what changed; a null field stays as it is (HU-02.10).
    const changed = <K extends keyof Saved>(key: K) => (next[key] !== saved[key] ? next[key] : null);
    const body = {
      firstName: changed("firstName"),
      lastName: changed("lastName"),
      documentType: changed("documentType"),
      documentNumber: changed("documentNumber"),
      birthDate: changed("birthDate"),
      gender: changed("gender"),
      phone: next.phone === saved.phone ? null : FOREIGN_PHONE.test(next.phone) ? next.phone : toPhone(next.phone),
      email: changed("email"),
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
      submitDisabled={documentCheck.checking || documentCheck.inUse || checkingPhone || phoneCheck.inUse}
      formError={isDuplicatePhone(formError) ? null : formError}
      formNotice={isDuplicatePhone(formError) ? <DuplicateNotice kind="phone" /> : undefined}
      requiredNote
      onSubmit={() => void onSubmit()}
    >
      <Controller
        control={control}
        name="firstName"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Nombres" required placeholder="Como en su documento" value={value} onChangeText={onChange} onBlur={onBlur} error={errors.firstName?.message} autoCapitalize="words" autoComplete="off" />
        )}
      />
      <Controller
        control={control}
        name="lastName"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Apellidos" required placeholder="Como en su documento" value={value} onChangeText={onChange} onBlur={onBlur} error={errors.lastName?.message} autoCapitalize="words" autoComplete="off" />
        )}
      />
      <Controller
        control={control}
        name="documentNumber"
        render={({ field: { onChange, onBlur, value } }) => (
          <DocumentField
            label="Documento"
            required
            options={DOCUMENT_OPTIONS}
            type={documentType}
            onTypeChange={(next) => setValue("documentType", next, { shouldDirty: true, shouldValidate: true })}
            typeError={errors.documentType?.message}
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={errors.documentNumber?.message}
            keyboardType={keyboard}
          />
        )}
      />
      {documentCheck.inUse || documentCheck.otherType ? <DuplicateNotice kind="document" otherType={documentCheck.inUse ? null : documentCheck.otherType} /> : null}
      <Controller
        control={control}
        name="birthDate"
        render={({ field: { onChange, value } }) => (
          <DateField label="Fecha de nacimiento" required value={value} onChange={onChange} error={errors.birthDate?.message} maximumDate={new Date()} minimumDate={OLDEST} />
        )}
      />
      <Controller
        control={control}
        name="gender"
        render={({ field: { onChange, value } }) => (
          <OptionField label="Género" options={GENDER_OPTIONS} value={value} onChange={onChange} error={errors.gender?.message} />
        )}
      />
      <Controller
        control={control}
        name="phone"
        render={({ field: { onChange, onBlur, value } }) => (
          <PhoneField
            label="Celular"
            // A phone saved from another country keeps its code: no Colombian prefix.
            colombianPhone={!value.startsWith("+")}
            placeholder="10 dígitos, empieza por 3"
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={phoneCheck.error ?? errors.phone?.message}
            keyboardType="phone-pad"
            autoComplete="off"
            maxLength={14}
          />
        )}
      />
      <Controller
        control={control}
        name="email"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Correo"
            placeholder="nombre@correo.com"
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={errors.email?.message}
            keyboardType="email-address"
            autoCapitalize="none"
            autoComplete="off"
            autoCorrect={false}
          />
        )}
      />
    </FormScreen>
  );
}
