import type { components } from "@academy-platform/api-client";
import { zodResolver } from "@hookform/resolvers/zod";
import { useEffect, useState, type ReactNode } from "react";
import { Controller, useForm, useWatch, type Control } from "react-hook-form";
import { BackHandler, Pressable } from "react-native";
import { router, Stack } from "expo-router";

import { problemOf } from "@/shared/api/problem-error";
import { ChoiceField } from "@/shared/ui/choice-field";
import { DateField } from "@/shared/ui/date-field";
import { DocumentField } from "@/shared/ui/document-field";
import { FormScreen } from "@/shared/ui/form-screen";
import { PlusIcon } from "@/shared/ui/icons";
import { InfoNote } from "@/shared/ui/info-note";
import { Input } from "@/shared/ui/input";
import { SectionTitle } from "@/shared/ui/section-title";
import { MultiOptionField, OptionField } from "@/shared/ui/select-field";
import { Text } from "@/shared/ui/text";

import { useEnrollPlayer } from "../api";
import { OtherTypeNotice, PersonCard } from "../components/person-card";
import { CONSENT_CHANNEL_OPTIONS } from "../consent";
import { useDocumentLookup } from "../document-lookup";
import { dayValue, enrollmentErrors, enrollmentRequests, enrollmentSchema, isAdult, isSelf, PLAYER_FIELDS, type EnrollmentForm } from "../enrollment";
import { documentKeyboard, formFailure } from "../form";
import {
  ADULT_DOCUMENT_OPTIONS,
  DOCUMENT_OPTIONS,
  FOOT_OPTIONS,
  GENDER_OPTIONS,
  GUARDIAN_RELATIONSHIP_OPTIONS,
  NO_POSITION,
  POSITION_OPTIONS,
  PRIMARY_POSITION_OPTIONS,
} from "../labels";
import { usePlayerNotice } from "../notice";
import { usePhoneInUse } from "../phone-lookup";
import { usePlayerDocumentCheck } from "../player-document-lookup";
import { DuplicateNotice, isDuplicatePhone } from "../components/duplicate-notice";
import { PhoneField } from "../components/phone-field";

const RESPONDS_OPTIONS = [
  { value: "SELF", label: "El mismo jugador" },
  { value: "OTHER", label: "Otra persona" },
];

const CONSENT_OPTIONS = [...CONSENT_CHANNEL_OPTIONS, { value: "NOT_YET", label: "Aún no" }];

/** The API's name of each field → the form's (`guardian.phone` → `guardianPhone`). */
const API_FIELDS: Record<string, keyof EnrollmentForm> = {
  ...Object.fromEntries(PLAYER_FIELDS.map((field) => [`player.${field}`, field])),
  "guardian.documentType": "guardianDocumentType",
  "guardian.documentNumber": "guardianDocumentNumber",
  "guardian.firstName": "guardianFirstName",
  "guardian.lastName": "guardianLastName",
  "guardian.phone": "guardianPhone",
  "guardian.email": "guardianEmail",
  relationship: "relationship",
};

/** A text field of the form. */
type TextName = "firstName" | "lastName" | "phone" | "email" | "leagueCardNumber" | "guardianFirstName" | "guardianLastName" | "guardianPhone" | "guardianEmail";

function TextField({ control, name, liveError, ...props }: { control: Control<EnrollmentForm>; name: TextName; liveError?: string } & Omit<React.ComponentProps<typeof Input>, "value" | "onChangeText" | "onBlur" | "error">) {
  return (
    <Controller
      control={control}
      name={name}
      render={({ field: { onChange, onBlur, value }, fieldState }) => (
        name === "phone" || name === "guardianPhone" ? (
          <PhoneField {...props} value={value} onChangeText={onChange} onBlur={onBlur} error={liveError ?? fieldState.error?.message} />
        ) : (
          <Input {...props} value={value} onChangeText={onChange} onBlur={onBlur} error={fieldState.error?.message} />
        )
      )}
    />
  );
}

/** A list of the form; choosing also counts as leaving the field. */
function ListField({ control, name, ...props }: { control: Control<EnrollmentForm>; name: "gender" | "dominantFoot" | "relationship" } & Omit<React.ComponentProps<typeof OptionField>, "value" | "onChange" | "error">) {
  return (
    <Controller
      control={control}
      name={name}
      render={({ field: { onChange, onBlur, value }, fieldState }) => (
        <OptionField
          {...props}
          value={value}
          onChange={(next) => {
            onChange(next);
            onBlur();
          }}
          error={fieldState.error?.message}
        />
      )}
    />
  );
}

/** Opens the optional fields of step 1 (board 11). */
function AddLink({ label, onPress }: { label: string; onPress: () => void }) {
  return (
    <Pressable accessibilityRole="button" accessibilityLabel={label} onPress={onPress} className="-my-1 min-h-11 flex-row items-center gap-2 active:opacity-60">
      <PlusIcon tone="primary" size={18} />
      <Text variant="name" className="shrink text-primary">
        {label}
      </Text>
    </Pressable>
  );
}

/** Step 3, what to charge. The route builds it with billing; a feature never imports another. */
export interface ChargesStep {
  /** What the registration sends; `null` while something required is missing. */
  choice: components["schemas"]["EnrollmentData"] | null;
  render: (firstName: string) => ReactNode;
  /** Reads packages and concepts again: one may have stopped being available. */
  refresh: () => void;
}

// Boards 11 to 13c "Inscribir" (HU-02.17, HU-04.11): the player, then who answers for them and the data consent, then
// what to charge. One form in one route, so going back keeps what was written.
export function EnrollScreen({ charges }: { charges: ChargesStep }) {
  const enroll = useEnrollPlayer();
  const showNotice = usePlayerNotice((state) => state.show);
  const [today] = useState(() => new Date());
  const [step, setStep] = useState(1);
  const [formError, setFormError] = useState<string | null>(null);
  const [rejectedDocument, setRejectedDocument] = useState<string | null>(null);
  const [showContact, setShowContact] = useState(false);
  const [showSports, setShowSports] = useState(false);

  const {
    control,
    handleSubmit,
    setError,
    setValue,
    getValues,
    formState: { errors, isSubmitting },
  } = useForm<EnrollmentForm>({
    resolver: zodResolver(enrollmentSchema(today)),
    mode: "onTouched",
    defaultValues: {
      firstName: "",
      lastName: "",
      documentType: "TI",
      documentNumber: "",
      birthDate: null,
      gender: null,
      joinedAt: dayValue(today),
      phone: "",
      email: "",
      primaryPosition: NO_POSITION,
      otherPositions: [],
      dominantFoot: null,
      leagueCardNumber: "",
      responds: "",
      guardianDocumentType: "CC",
      guardianDocumentNumber: "",
      registeredId: "",
      registeredHasPhone: false,
      registeredName: null,
      guardianFirstName: "",
      guardianLastName: "",
      guardianPhone: "",
      guardianEmail: "",
      relationship: "",
      consent: "",
    },
  });
  const form = useWatch({ control }) as EnrollmentForm;

  const documentCheck = usePlayerDocumentCheck(form.documentType, form.documentNumber);
  const documentKey = `${form.documentType}:${form.documentNumber.trim().toUpperCase()}`;
  const duplicateDocument = documentCheck.inUse || rejectedDocument === documentKey;
  const adult = isAdult(form.birthDate, today);
  const self = isSelf(form, today);
  const asksGuardian = !adult || form.responds === "OTHER";
  const firstName = form.firstName.trim().split(" ")[0];

  // "Ya está registrado": any adult of the academy with that document (HU-02.14, HU-04.12).
  const guardianType = form.guardianDocumentType;
  const { person: registered, otherType, searching } = useDocumentLookup(guardianType, form.guardianDocumentNumber, asksGuardian);
  useEffect(() => {
    setValue("registeredId", registered?.id ?? "");
    setValue("registeredHasPhone", Boolean(registered?.phoneEnding));
    setValue("registeredName", registered && !registered.isGuardian ? { firstName: registered.firstName, lastName: registered.lastName } : null);
  }, [registered, setValue]);

  const guardianPhoneVisible = asksGuardian && !registered?.phoneEnding;
  const phoneCheck = usePhoneInUse(
    self ? form.phone : form.guardianPhone,
    self ? undefined : registered?.id,
    step >= 2 && !searching && (self || guardianPhoneVisible),
  );

  // Step 1 never asks for the phone, even if "El mismo jugador" was chosen before going back.
  const stepErrors = enrollmentErrors(step === 1 ? { ...form, responds: "" } : form, today);
  const incomplete =
    step === 1
      ? documentCheck.checking || duplicateDocument || PLAYER_FIELDS.some((field) => stepErrors[field])
      : searching || phoneCheck.checking || phoneCheck.inUse || Object.keys(stepErrors).length > 0 || (step === 3 && !charges.choice);
  const guardianName = registered ? `${registered.firstName} ${registered.lastName}` : `${form.guardianFirstName.trim()} ${form.guardianLastName.trim()}`;
  const whoIs = `${form.firstName.trim()} ${form.lastName.trim()}`;

  // The system's "back" goes to the step before instead of closing the form.
  useEffect(() => {
    if (step === 1) return;
    const subscription = BackHandler.addEventListener("hardwareBackPress", () => {
      setStep(step - 1);
      return true;
    });
    return () => subscription.remove();
  }, [step]);

  const onSubmit = handleSubmit(async (values) => {
    if (documentCheck.checking || duplicateDocument || phoneCheck.checking || phoneCheck.inUse) return;
    setFormError(null);
    let result;
    try {
      result = await enroll.mutateAsync(enrollmentRequests(values, today, charges.choice));
    } catch (failure) {
      showFailure(failure, values);
      return;
    }
    if (result.consentSaved) showNotice(result.playerId, "Jugador inscrito");
    else showNotice(result.playerId, "Jugador inscrito, pero no se guardó la autorización. Regístrala aquí", true);
    router.replace(`/players/${result.playerId}`);
  });

  // Each message goes to its field, and the user to the step that has it. What is of no field stays on step 3 (HU-04.11).
  const showFailure = (failure: unknown, values: EnrollmentForm) => {
    const problem = problemOf(failure);
    const fields: Partial<Record<keyof EnrollmentForm, string>> = {};
    let message: string | null = null;
    if (problem?.code === "DOCUMENT_ALREADY_EXISTS") {
      setRejectedDocument(`${values.documentType}:${values.documentNumber.trim().toUpperCase()}`);
      setFormError(null);
      setStep(1);
      return;
    } else if (problem?.code === "GUARDIAN_PHONE_REQUIRED" && !values.registeredHasPhone) {
      fields.guardianPhone = problem.detail ?? "El acudiente necesita un celular.";
    } else {
      const known = formFailure(failure, Object.keys(API_FIELDS));
      message = known.form;
      for (const [field, text] of Object.entries(known.fields)) {
        const name = API_FIELDS[field];
        if (name) fields[name] = text;
        else message = text;
      }
    }
    // A registered person's saved phone is not an input on step 2 (HU-02.24).
    if (fields.guardianPhone && values.registeredId && values.registeredHasPhone) {
      message = fields.guardianPhone;
      delete fields.guardianPhone;
    }
    for (const [field, text] of Object.entries(fields)) setError(field as keyof EnrollmentForm, { message: text });
    setFormError(message);
    const playerStep = PLAYER_FIELDS.some((field) => fields[field] && !(field === "phone" && isSelf(values, today)));
    if (playerStep) setStep(1);
    else if (Object.keys(fields).length > 0 || problem?.code === "GUARDIAN_PHONE_ALREADY_EXISTS") setStep(2);
    else charges.refresh();
  };

  const openContact = showContact || Boolean(form.phone || form.email || errors.phone || errors.email);
  const openSports =
    showSports ||
    Boolean(form.primaryPosition !== NO_POSITION || form.dominantFoot || form.leagueCardNumber || errors.primaryPosition || errors.otherPositions || errors.dominantFoot || errors.leagueCardNumber);

  return (
    <>
      <Stack.Screen options={{ gestureEnabled: step === 1 }} />
      <FormScreen
        key={step}
        testID="enroll-screen"
        title={step === 1 ? "Datos del jugador" : step === 2 ? `Acudiente de ${firstName}` : "Paquete y cobros"}
        subtitle={step === 3 ? (self ? whoIs : `${whoIs}, con ${guardianName} como acudiente`) : undefined}
        step={{ current: step, total: 3 }}
        onBack={step > 1 ? () => setStep(step - 1) : undefined}
        submitLabel={step < 3 ? "Continuar" : `Inscribir a ${firstName}`}
        submitting={isSubmitting}
        submitDisabled={incomplete}
        formError={isDuplicatePhone(formError) ? null : formError}
        formNotice={isDuplicatePhone(formError) ? <DuplicateNotice kind="phone" /> : undefined}
        requiredNote
        onSubmit={() => {
          if (incomplete) return;
          if (step === 3) return void onSubmit();
          setFormError(null);
          setStep(step + 1);
        }}
      >
        {step === 1 ? (
          <>
            <TextField control={control} name="firstName" label="Nombres" required placeholder="Como en su documento" autoCapitalize="words" autoComplete="off" />
            <TextField control={control} name="lastName" label="Apellidos" required placeholder="Como en su documento" autoCapitalize="words" autoComplete="off" />
            <Controller
              control={control}
              name="documentNumber"
              render={({ field: { onChange, onBlur, value }, fieldState }) => (
                <DocumentField
                  label="Documento"
                  required
                  options={DOCUMENT_OPTIONS}
                  type={form.documentType}
                  onTypeChange={(next) => setValue("documentType", next, { shouldValidate: true })}
                  typeError={errors.documentType?.message}
                  value={value}
                  onChangeText={onChange}
                  onBlur={onBlur}
                  error={fieldState.error?.message}
                  keyboardType={documentKeyboard(form.documentType)}
                />
              )}
            />
            {duplicateDocument || documentCheck.otherType ? <DuplicateNotice kind="document" otherType={duplicateDocument ? null : documentCheck.otherType} /> : null}
            <Controller
              control={control}
              name="birthDate"
              render={({ field: { onChange, onBlur, value }, fieldState }) => (
                <DateField
                  label="Fecha de nacimiento"
                  required
                  value={value}
                  onChange={(next) => {
                    onChange(next);
                    onBlur();
                  }}
                  error={fieldState.error?.message}
                  maximumDate={today}
                  minimumDate={new Date(1900, 0, 1)}
                />
              )}
            />
            <ListField control={control} name="gender" label="Género" options={GENDER_OPTIONS} />
            <Controller
              control={control}
              name="joinedAt"
              render={({ field: { onChange, onBlur, value }, fieldState }) => (
                <DateField
                  label="En la academia desde"
                  required
                  value={value}
                  onChange={(next) => {
                    onChange(next);
                    onBlur();
                  }}
                  error={fieldState.error?.message ?? (form.birthDate ? stepErrors.joinedAt : undefined)}
                  maximumDate={today}
                />
              )}
            />

            {openContact ? (
              <>
                <SectionTitle title="Contacto" />
                <TextField control={control} name="phone" label="Celular" colombianPhone placeholder="10 dígitos, empieza por 3" keyboardType="phone-pad" autoComplete="off" maxLength={14} />
                <TextField control={control} name="email" label="Correo" placeholder="nombre@correo.com" keyboardType="email-address" autoCapitalize="none" autoComplete="off" autoCorrect={false} />
              </>
            ) : (
              <AddLink label="Agregar contacto" onPress={() => setShowContact(true)} />
            )}

            {openSports ? (
              <>
                <SectionTitle title="Datos deportivos" />
                <Controller
                  control={control}
                  name="primaryPosition"
                  render={({ field: { onChange, value }, fieldState }) => (
                    <OptionField
                      label="Posición principal"
                      options={PRIMARY_POSITION_OPTIONS}
                      value={value}
                      onChange={(next) => {
                        onChange(next);
                        // The primary is not also among the others; without a primary there are no others.
                        setValue("otherPositions", next === NO_POSITION ? [] : getValues("otherPositions").filter((position) => position !== next));
                      }}
                      error={fieldState.error?.message}
                    />
                  )}
                />
                <Controller
                  control={control}
                  name="otherPositions"
                  render={({ field: { onChange, value }, fieldState }) => (
                    <MultiOptionField
                      label="También juega de"
                      options={POSITION_OPTIONS.filter((option) => option.value !== form.primaryPosition)}
                      values={value}
                      onChange={onChange}
                      emptyText="Ninguna"
                      editable={form.primaryPosition !== NO_POSITION}
                      error={fieldState.error?.message}
                    />
                  )}
                />
                <ListField control={control} name="dominantFoot" label="Pie dominante" options={FOOT_OPTIONS} />
                <TextField control={control} name="leagueCardNumber" label="Carné de la liga" placeholder="Número del carné" autoCapitalize="characters" autoComplete="off" autoCorrect={false} maxLength={20} />
              </>
            ) : (
              <AddLink label="Agregar datos deportivos" onPress={() => setShowSports(true)} />
            )}
          </>
        ) : step === 2 ? (
          <>
            {adult ? (
              <Controller
                control={control}
                name="responds"
                render={({ field: { onChange, value } }) => (
                  <ChoiceField label="¿Quién responde por los pagos?" required options={RESPONDS_OPTIONS} value={value} onChange={onChange} />
                )}
              />
            ) : null}

            {self ? (
              <>
                <TextField control={control} name="phone" liveError={phoneCheck.error} label="Celular" required colombianPhone placeholder="10 dígitos, empieza por 3" keyboardType="phone-pad" autoComplete="off" maxLength={14} />
                <InfoNote>Recibe los avisos de pago por WhatsApp en este número.</InfoNote>
              </>
            ) : null}

            {asksGuardian ? (
              <>
                <Controller
                  control={control}
                  name="guardianDocumentNumber"
                  render={({ field: { onChange, onBlur, value }, fieldState }) => (
                    <DocumentField
                      label="Documento del acudiente"
                      required
                      options={ADULT_DOCUMENT_OPTIONS}
                      type={guardianType}
                      onTypeChange={(next) => setValue("guardianDocumentType", next, { shouldValidate: true })}
                      typeError={errors.guardianDocumentType?.message}
                      value={value}
                      onChangeText={onChange}
                      onBlur={onBlur}
                      error={fieldState.error?.message}
                      keyboardType={documentKeyboard(guardianType)}
                    />
                  )}
                />

                {registered ? (
                  <>
                    <PersonCard person={registered} />
                    {registered.phoneEnding ? null : (
                      <>
                        <TextField control={control} name="guardianPhone" liveError={phoneCheck.error} label={`Celular de ${registered.firstName.split(" ")[0]}`} required colombianPhone placeholder="10 dígitos, empieza por 3" keyboardType="phone-pad" autoComplete="off" maxLength={14} />
                        <InfoNote>Como acudiente principal, recibe los avisos de pago por WhatsApp en este número. Se guarda en sus datos.</InfoNote>
                      </>
                    )}
                  </>
                ) : (
                  <>
                    {otherType ? <OtherTypeNotice person={otherType} onChangeType={(next) => setValue("guardianDocumentType", next, { shouldValidate: true })} /> : null}
                    <TextField control={control} name="guardianFirstName" label="Nombres" required placeholder="Como en su documento" autoCapitalize="words" autoComplete="off" />
                    <TextField control={control} name="guardianLastName" label="Apellidos" required placeholder="Como en su documento" autoCapitalize="words" autoComplete="off" />
                    <TextField control={control} name="guardianPhone" liveError={phoneCheck.error} label="Celular" required colombianPhone placeholder="10 dígitos, empieza por 3" keyboardType="phone-pad" autoComplete="off" maxLength={14} />
                    <InfoNote>Recibe los avisos de pago por WhatsApp en este número.</InfoNote>
                    <TextField control={control} name="guardianEmail" label="Correo" placeholder="nombre@correo.com" keyboardType="email-address" autoCapitalize="none" autoComplete="off" autoCorrect={false} />
                  </>
                )}
                <ListField control={control} name="relationship" label="Es su" sheetTitle="Parentesco" required options={GUARDIAN_RELATIONSHIP_OPTIONS} />
              </>
            ) : null}

            <Controller
              control={control}
              name="consent"
              render={({ field: { onChange, value } }) => (
                <ChoiceField label={`Autorización de datos de ${firstName}`} required options={CONSENT_OPTIONS} value={value} onChange={onChange} />
              )}
            />
            <InfoNote>
              {adult
                ? `La da ${firstName}, no otra persona, porque es mayor de edad. Si eliges «Aún no», queda inscrito y su ficha muestra que falta.`
                : `Si eliges «Aún no», ${firstName} queda inscrito y su ficha muestra que falta la autorización.`}
            </InfoNote>
          </>
        ) : (
          charges.render(firstName)
        )}
      </FormScreen>
    </>
  );
}
