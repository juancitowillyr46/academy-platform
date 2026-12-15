import { phoneText } from "@academy-platform/domain";
import { zodResolver } from "@hookform/resolvers/zod";
import { useEffect, useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";
import { Switch, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf } from "@/shared/api/problem-error";
import { useThemeColor } from "@/shared/theme/colors";
import { DocumentField } from "@/shared/ui/document-field";
import { FormScreen } from "@/shared/ui/form-screen";
import { InfoNote } from "@/shared/ui/info-note";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { OptionField } from "@/shared/ui/select-field";
import { Text } from "@/shared/ui/text";

import { useLinkGuardian, usePlayer } from "../api";
import { OtherTypeNotice, PersonCard } from "../components/person-card";
import { useDocumentLookup } from "../document-lookup";
import { DOCUMENT_PATTERN, documentKeyboard, formFailure, isMobile, toPhone } from "../form";
import { ADULT_DOCUMENT_OPTIONS, GUARDIAN_RELATIONSHIP_OPTIONS, type PlayerProfile } from "../labels";
import { usePlayerNotice } from "../notice";

const FIELDS = ["documentType", "documentNumber", "firstName", "lastName", "phone", "email", "relationship"] as const;

const NAME = z.string().trim().max(100, "Usa máximo 100 letras.");

const schema = z
  .object({
    documentType: z.string().min(1, "Elige el tipo de documento."),
    documentNumber: z.string().trim().regex(DOCUMENT_PATTERN, "Escribe de 3 a 20 letras o números, sin puntos ni espacios."),
    /** The document belongs to a registered guardian: its data is not asked again (HU-02.14). */
    registered: z.boolean(),
    /** An adult who is not a guardian yet: their names are used, the phone is asked only if missing (HU-04.12). */
    adult: z.object({ firstName: z.string(), lastName: z.string(), phone: z.string().nullable() }).nullable(),
    firstName: NAME,
    lastName: NAME,
    phone: z.string(),
    email: z.string().trim(),
    relationship: z.string().min(1, "Elige qué es del jugador."),
    receivesNotifications: z.boolean(),
  })
  .superRefine((form, context) => {
    if (form.registered) return;
    if (!form.adult && !form.firstName) context.addIssue({ code: "custom", path: ["firstName"], message: "Escribe los nombres." });
    if (!form.adult && !form.lastName) context.addIssue({ code: "custom", path: ["lastName"], message: "Escribe los apellidos." });
    // The phone is required only to receive the payment notices (HU-02.13); when written, it is checked.
    if (!form.adult?.phone && (form.phone.trim() ? !isMobile(form.phone) : form.receivesNotifications))
      context.addIssue({ code: "custom", path: ["phone"], message: "Escribe los 10 dígitos del celular, como 300 1234567." });
    if (!form.adult && form.email && !z.email().safeParse(form.email).success)
      context.addIssue({ code: "custom", path: ["email"], message: "Escribe un correo como nombre@correo.com." });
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
    setValue,
    formState: { errors, isSubmitting },
  } = useForm<GuardianForm>({
    resolver: zodResolver(schema),
    defaultValues: { documentType: "CC", documentNumber: "", registered: false, adult: null, firstName: "", lastName: "", phone: "", email: "", relationship: "", receivesNotifications: true },
  });

  const documentType = useWatch({ control, name: "documentType" });
  const documentNumber = useWatch({ control, name: "documentNumber" }).trim();
  const keyboard = documentKeyboard(documentType);
  const phoneRequired = useWatch({ control, name: "receivesNotifications" });

  // "Ya está registrado": any adult of the academy with that document (HU-02.14, HU-04.12).
  const { person: found, otherType } = useDocumentLookup(documentType, documentNumber);
  // The player's own document is not a guardian: it is said on the field instead of offering their data.
  const isOwnDocument = found?.id === player.id;
  const person = isOwnDocument ? null : found;
  const registered = person?.isGuardian ? person : null;
  const adult = person && !person.isGuardian ? person : null;
  useEffect(() => {
    setValue("registered", person?.isGuardian === true);
    setValue("adult", person && !person.isGuardian ? { firstName: person.firstName, lastName: person.lastName, phone: person.phone ?? null } : null);
  }, [person, setValue]);

  const typedName = useWatch({ control, name: "firstName" }).trim().split(" ")[0];
  const firstName = person ? person.firstName.split(" ")[0] : typedName;

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    try {
      await link.mutateAsync({
        playerId: player.id,
        body: registered
          ? {
              existingGuardianId: registered.id,
              documentType: null,
              documentNumber: null,
              firstName: null,
              lastName: null,
              phone: null,
              email: null,
              relationship: form.relationship,
              receivesNotifications: form.receivesNotifications,
            }
          : {
              existingGuardianId: null,
              documentType: form.documentType,
              documentNumber: form.documentNumber.trim(),
              firstName: form.adult?.firstName ?? form.firstName.trim(),
              lastName: form.adult?.lastName ?? form.lastName.trim(),
              // The API asks for the phone to send the notices: the saved one goes as it is.
              phone: form.adult?.phone ?? (form.phone.trim() ? toPhone(form.phone) : null),
              email: form.adult ? null : form.email.trim() || null,
              relationship: form.relationship,
              receivesNotifications: form.receivesNotifications,
            },
      });
    } catch (failure) {
      const { fields, form: message } = formFailure(failure, FIELDS);
      // A saved phone is not on the form: its error goes above the button.
      const hidden = registered || form.adult?.phone ? fields.phone : undefined;
      if (hidden) delete fields.phone;
      for (const [field, text] of Object.entries(fields)) setError(field as keyof GuardianForm, { message: text });
      setFormError(hidden ?? message);
      return;
    }
    showNotice(player.id, `${person ? `${person.firstName} ${person.lastName}` : form.firstName.trim()} quedó como acudiente`);
    router.back();
  });

  return (
    <FormScreen
      testID="add-guardian-screen"
      title={`Acudiente para ${player.firstName.split(" ")[0]}`}
      submitLabel={firstName ? `Agregar a ${firstName}` : "Agregar acudiente"}
      submitting={isSubmitting}
      submitDisabled={isOwnDocument}
      formError={formError}
      requiredNote
      onSubmit={() => void onSubmit()}
    >
      <Controller
        control={control}
        name="documentNumber"
        render={({ field: { onChange, onBlur, value } }) => (
          <DocumentField
            label="Documento del acudiente"
            required
            options={ADULT_DOCUMENT_OPTIONS}
            type={documentType}
            onTypeChange={(next) => setValue("documentType", next, { shouldDirty: true, shouldValidate: true })}
            typeError={errors.documentType?.message}
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={isOwnDocument ? "El jugador y el acudiente no pueden ser la misma persona." : errors.documentNumber?.message}
            keyboardType={keyboard}
          />
        )}
      />
      {registered ? (
        <View className="gap-1 rounded-field bg-primary-soft px-4 py-3">
          <Text variant="name" className="text-primary">
            {registered.firstName} {registered.lastName}
          </Text>
          <Text variant="label" className="text-primary">
            {[`Ya está registrado, se usan sus datos.`, phoneText(registered.phone) ? `Celular ${phoneText(registered.phone)}` : null].filter(Boolean).join(" ")}
          </Text>
        </View>
      ) : adult ? (
        <PersonCard person={adult} />
      ) : otherType ? (
        <OtherTypeNotice person={otherType} onChangeType={(next) => setValue("documentType", next, { shouldDirty: true, shouldValidate: true })} />
      ) : (
        <InfoNote>Si ya está registrado, aparece con sus datos y no los vuelves a escribir.</InfoNote>
      )}
      {adult && !adult.phone ? (
        <>
          <Controller
            control={control}
            name="phone"
            render={({ field: { onChange, onBlur, value } }) => (
              <Input
                label={`Celular de ${firstName}`}
                colombianPhone
                required={phoneRequired}
                placeholder="300 1234567"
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
          <InfoNote>Se guarda en sus datos.</InfoNote>
        </>
      ) : null}
      {person ? null : (
        <>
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
        name="phone"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Celular"
            colombianPhone
            required={phoneRequired}
            placeholder="300 1234567"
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
        </>
      )}
      <Controller
        control={control}
        name="relationship"
        render={({ field: { onChange, value } }) => (
          <OptionField label="Es su" sheetTitle="Parentesco" required options={GUARDIAN_RELATIONSHIP_OPTIONS} value={value} onChange={onChange} error={errors.relationship?.message} />
        )}
      />
      <Controller
        control={control}
        name="receivesNotifications"
        render={({ field: { onChange, value } }) => (
          <View className="min-h-11 flex-row items-center justify-between gap-3">
            <View className="shrink gap-0.5">
              <Text variant="name">Recibe los avisos de pago</Text>
              <Text variant="label" tone="muted">
                Necesita el celular
              </Text>
            </View>
            <Switch accessibilityLabel="Recibe los avisos de pago" value={value} onValueChange={onChange} trackColor={{ true: primary }} />
          </View>
        )}
      />
    </FormScreen>
  );
}
