import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf } from "@/shared/api/problem-error";
import { DocumentField } from "@/shared/ui/document-field";
import { FormScreen } from "@/shared/ui/form-screen";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";

import { useCorrectPerson, useGuardian } from "../api";
import { DOCUMENT_PATTERN, documentKeyboard, formFailure, isMobile, localPhone, toPhone } from "../form";
import { DOCUMENT_OPTIONS, type GuardianProfile } from "../labels";
import { usePlayerNotice } from "../notice";
import { usePhoneInUse } from "../phone-lookup";
import { DuplicateNotice, isDuplicatePhone } from "../components/duplicate-notice";
import { PhoneField } from "../components/phone-field";

// A phone saved from another country keeps its code and is shown as it is.
const FOREIGN_PHONE = /^\+[0-9]{8,15}$/;

const FIELDS = ["firstName", "lastName", "documentType", "documentNumber", "phone", "email"] as const;

const schema = z.object({
  firstName: z.string().trim().min(1, "Escribe los nombres.").max(100, "Usa máximo 100 letras."),
  lastName: z.string().trim().min(1, "Escribe los apellidos.").max(100, "Usa máximo 100 letras."),
  documentType: z.string().min(1, "Elige el tipo de documento."),
  documentNumber: z.string().trim().regex(DOCUMENT_PATTERN, "Escribe de 3 a 20 letras o números, sin puntos ni espacios."),
  // Optional; checked only when written (HU-02.13).
  phone: z.string().refine((value): boolean => !value.trim() || isMobile(value) || FOREIGN_PHONE.test(value), "Escribe los 10 dígitos del celular, como 300 1234567."),
  email: z.string().trim().refine((value): boolean => !value || z.email().safeParse(value).success, "Escribe un correo como nombre@correo.com."),
});

type GuardianForm = z.infer<typeof schema>;

/** What is saved, to send only what changed. */
interface Saved {
  firstName: string;
  lastName: string;
  documentType: string;
  documentNumber: string;
  phone: string;
  email: string;
}

const savedOf = (guardian: GuardianProfile): Saved => ({
  firstName: guardian.firstName,
  lastName: guardian.lastName,
  documentType: typeof guardian.documentType === "string" ? guardian.documentType : "",
  documentNumber: guardian.documentNumber ?? "",
  phone: localPhone(guardian.phone),
  email: guardian.email ?? "",
});

// "Editar acudiente" (HU-02.22): OWNER and ADMIN, from "Editar" in the guardian file. The birth date is not shown there, so it is not edited here.
export function EditGuardianScreen({ guardianId }: { guardianId: string }) {
  const { data: guardian, isPending, error, refetch } = useGuardian(guardianId);
  if (guardian) return <EditGuardianForm guardian={guardian} />;
  return (
    <SafeAreaView className="flex-1 bg-background">
      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}
    </SafeAreaView>
  );
}

function EditGuardianForm({ guardian }: { guardian: GuardianProfile }) {
  const correct = useCorrectPerson();
  const showNotice = usePlayerNotice((state) => state.show);
  const [formError, setFormError] = useState<string | null>(null);
  const saved = savedOf(guardian);
  const {
    control,
    handleSubmit,
    setValue,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<GuardianForm>({
    resolver: zodResolver(schema),
    defaultValues: saved,
  });

  const documentType = useWatch({ control, name: "documentType" });
  const keyboard = documentKeyboard(documentType);

  const writtenPhone = useWatch({ control, name: "phone" });
  const phoneChanged = (writtenPhone.trim().startsWith("+") ? writtenPhone.trim() : toPhone(writtenPhone)) !== guardian.phone;
  const phoneCheck = usePhoneInUse(writtenPhone, guardian.id, phoneChanged);
  const checkingPhone = phoneCheck.checking;

  const onSubmit = handleSubmit(async (form) => {
    if (checkingPhone || phoneCheck.inUse) return;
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
      birthDate: null,
      gender: null,
      phone: next.phone === saved.phone ? null : FOREIGN_PHONE.test(next.phone) ? next.phone : toPhone(next.phone),
      email: changed("email"),
    };
    // One call per screen (HU-02.19); nothing changed, nothing is sent.
    if (Object.values(body).some((value) => value !== null)) {
      try {
        await correct.mutateAsync({ personId: guardian.id, body });
      } catch (failure) {
        const { fields, form: message } = formFailure(failure, FIELDS);
        for (const [field, text] of Object.entries(fields)) setError(field as keyof GuardianForm, { message: text });
        setFormError(message);
        return;
      }
      showNotice(guardian.id, "Datos guardados");
    }
    router.back();
  });

  return (
    <FormScreen
      testID="edit-guardian-screen"
      title={`Editar a ${guardian.firstName.split(" ")[0]}`}
      submitLabel="Guardar cambios"
      submitting={isSubmitting}
      submitDisabled={checkingPhone || phoneCheck.inUse}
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
