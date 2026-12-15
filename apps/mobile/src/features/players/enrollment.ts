import type { components } from "@academy-platform/api-client";
import { z } from "zod";

import { consentRequest, type ConsentChannel } from "./consent";
import { DOCUMENT_PATTERN, isMobile, toPhone } from "./form";

type Schemas = components["schemas"];

/** What both steps of "Inscribir" hold (boards 11 to 12e, HU-02.17); empty text means not written or not chosen. */
export interface EnrollmentForm {
  firstName: string;
  lastName: string;
  documentType: string;
  documentNumber: string;
  birthDate: string | null;
  gender: string | null;
  joinedAt: string;
  /** The player's phone; on step 2 it is the one of an adult who answers for themselves. */
  phone: string;
  email: string;
  primaryPosition: string;
  otherPositions: string[];
  dominantFoot: string | null;
  leagueCardNumber: string;
  /** Only asked for an adult: "SELF" or "OTHER". */
  responds: string;
  guardianDocumentType: string;
  guardianDocumentNumber: string;
  /** Id of the person found by the guardian's document (HU-02.14, HU-04.12). */
  registeredId: string;
  registeredHasPhone: boolean;
  /** Saved names of who is not a guardian yet: sent with the document instead of the id (HU-04.12). */
  registeredName: { firstName: string; lastName: string } | null;
  guardianFirstName: string;
  guardianLastName: string;
  guardianPhone: string;
  guardianEmail: string;
  relationship: string;
  /** "PAPER", "WHATSAPP" or "NOT_YET". */
  consent: string;
}

export const PLAYER_FIELDS = [
  "firstName",
  "lastName",
  "documentType",
  "documentNumber",
  "birthDate",
  "gender",
  "joinedAt",
  "phone",
  "email",
  "primaryPosition",
  "otherPositions",
  "dominantFoot",
  "leagueCardNumber",
] as const satisfies readonly (keyof EnrollmentForm)[];

/** `yyyy-MM-dd` of the phone's calendar day. */
export const dayValue = (date: Date) =>
  `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}-${String(date.getDate()).padStart(2, "0")}`;

/** 18 or more, as the API counts it: born on 29 February, adult on 28 February. */
export function isAdult(birthDate: string | null, today: Date): boolean {
  if (!birthDate) return false;
  const [year, month, day] = birthDate.split("-").map(Number) as [number, number, number];
  const adultFrom = new Date(year + 18, month - 1, day);
  if (adultFrom.getMonth() !== month - 1) adultFrom.setDate(0);
  return dayValue(adultFrom) <= dayValue(today);
}

export const isSelf = (form: EnrollmentForm, today: Date) => isAdult(form.birthDate, today) && form.responds === "SELF";

const DOCUMENT_MESSAGE = "Escribe de 3 a 20 letras o números, sin puntos ni espacios.";
const PHONE_MESSAGE = "Escribe los 10 dígitos del celular, como 300 1234567.";
const EMAIL_MESSAGE = "Escribe un correo como nombre@correo.com.";

/** Every rule in one place, so the button knows when the step is complete (board 11c). */
export function enrollmentSchema(today: Date) {
  return z.custom<EnrollmentForm>().superRefine((form, context) => {
    const fail = (field: keyof EnrollmentForm, message: string) => context.addIssue({ code: "custom", path: [field], message });
    const name = (field: keyof EnrollmentForm, value: string, empty: string) => {
      if (!value.trim()) fail(field, empty);
      else if (value.trim().length > 100) fail(field, "Usa máximo 100 letras.");
    };
    const email = (field: keyof EnrollmentForm, value: string) => {
      if (value.trim() && !z.email().safeParse(value.trim()).success) fail(field, EMAIL_MESSAGE);
    };

    name("firstName", form.firstName, "Escribe los nombres.");
    name("lastName", form.lastName, "Escribe los apellidos.");
    if (!form.documentType) fail("documentType", "Elige el tipo de documento.");
    if (!DOCUMENT_PATTERN.test(form.documentNumber.trim())) fail("documentNumber", DOCUMENT_MESSAGE);
    if (!form.birthDate) fail("birthDate", "Elige la fecha de nacimiento.");
    if (!form.joinedAt) fail("joinedAt", "Elige la fecha en que entró.");
    else if (form.birthDate && form.joinedAt < form.birthDate) fail("joinedAt", "No puede ser antes de que naciera.");
    const self = isSelf(form, today);
    if (form.phone.trim() ? !isMobile(form.phone) : self) fail("phone", PHONE_MESSAGE);
    email("email", form.email);
    if (form.leagueCardNumber.trim() && !/^[A-Za-z0-9]{1,20}$/.test(form.leagueCardNumber.trim()))
      fail("leagueCardNumber", "Escribe de 1 a 20 letras o números, sin espacios.");

    if (isAdult(form.birthDate, today) && !form.responds) fail("responds", "Elige quién responde.");
    if (!form.consent) fail("consent", "Elige cómo dio la autorización, o «Aún no».");
    // The adult who answers for themselves has no guardian to fill in.
    if (self || (isAdult(form.birthDate, today) && !form.responds)) return;

    if (!form.guardianDocumentType) fail("guardianDocumentType", "Elige el tipo de documento.");
    if (!DOCUMENT_PATTERN.test(form.guardianDocumentNumber.trim())) fail("guardianDocumentNumber", DOCUMENT_MESSAGE);
    if (!form.relationship) fail("relationship", "Elige qué es del jugador.");
    // A registered guardian keeps their data; only a missing phone is asked (boards 12b and 12c).
    if (!form.registeredId) {
      name("guardianFirstName", form.guardianFirstName, "Escribe los nombres.");
      name("guardianLastName", form.guardianLastName, "Escribe los apellidos.");
      email("guardianEmail", form.guardianEmail);
    }
    if (!form.registeredId || !form.registeredHasPhone) {
      if (!isMobile(form.guardianPhone)) fail("guardianPhone", PHONE_MESSAGE);
    }
  });
}

/** Messages of the fields that are wrong or missing, by field. */
export function enrollmentErrors(form: EnrollmentForm, today: Date): Partial<Record<keyof EnrollmentForm, string>> {
  const result = enrollmentSchema(today).safeParse(form);
  const errors: Partial<Record<keyof EnrollmentForm, string>> = {};
  for (const issue of result.error?.issues ?? []) errors[issue.path[0] as keyof EnrollmentForm] ??= issue.message;
  return errors;
}

const optional = (text: string) => text.trim() || null;
const phone = (text: string) => (text.trim() ? toPhone(text) : null);

/** The calls "Inscribir" makes: the registration with its enrollment and, when the family gave it, the GENERAL consent (HU-02.17). */
export function enrollmentRequests(form: EnrollmentForm, today: Date, enrollment: Schemas["EnrollmentData"] | null = null) {
  const self = isSelf(form, today);
  const positions = form.primaryPosition !== "NONE";
  const register: Schemas["RegisterPlayerRequest"] = {
    player: {
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      documentType: form.documentType as Schemas["PlayerData"]["documentType"],
      documentNumber: form.documentNumber.trim(),
      birthDate: form.birthDate,
      gender: form.gender,
      // Untouched, the API uses today in the academy's time zone.
      joinedAt: form.joinedAt !== dayValue(today) ? form.joinedAt : null,
      phone: phone(form.phone),
      email: optional(form.email),
      primaryPosition: positions ? form.primaryPosition : null,
      otherPositions: positions && form.otherPositions.length > 0 ? form.otherPositions : null,
      dominantFoot: form.dominantFoot,
      leagueCardNumber: optional(form.leagueCardNumber)?.toUpperCase() ?? null,
    },
    guardian: self ? null : guardianData(form),
    relationship: (self ? "SELF" : form.relationship) as Schemas["RegisterPlayerRequest"]["relationship"],
    enrollment,
  };

  // An adult gives their own consent, whoever answers for the payments (HU-02.02).
  const consent =
    form.consent === "NOT_YET"
      ? null
      : ({ playerId, guardianId }: { playerId: string; guardianId: string }) =>
          consentRequest(playerId, isAdult(form.birthDate, today) ? playerId : guardianId, form.consent as ConsentChannel);

  return { register, consent };
}

function guardianData(form: EnrollmentForm): Schemas["GuardianData"] {
  if (form.registeredId && form.registeredName) {
    return {
      existingGuardianId: null,
      ...form.registeredName,
      documentType: form.guardianDocumentType as Schemas["GuardianData"]["documentType"],
      documentNumber: form.guardianDocumentNumber.trim(),
      phone: form.registeredHasPhone ? null : phone(form.guardianPhone),
      email: null,
    };
  }
  if (form.registeredId) {
    return {
      existingGuardianId: form.registeredId,
      firstName: null,
      lastName: null,
      documentType: null,
      documentNumber: null,
      phone: form.registeredHasPhone ? null : phone(form.guardianPhone),
      email: null,
    };
  }
  return {
    existingGuardianId: null,
    firstName: form.guardianFirstName.trim(),
    lastName: form.guardianLastName.trim(),
    documentType: form.guardianDocumentType as Schemas["GuardianData"]["documentType"],
    documentNumber: form.guardianDocumentNumber.trim(),
    phone: phone(form.guardianPhone),
    email: optional(form.guardianEmail),
  };
}
