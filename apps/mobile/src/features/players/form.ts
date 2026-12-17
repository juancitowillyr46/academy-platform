import { fieldErrors, phoneInput, toUserMessage, type ApiProblem } from "@academy-platform/domain";

import { ProblemError } from "@/shared/api/problem-error";

/** Colombian mobile numbers are written without the country code: `300 5550101` → `+573005550101`. */
export const toPhone = (text: string) => `+57${text.replace(/\D/g, "")}`;

export const isMobile = (text: string) => /^3\d{9}$/.test(text.replace(/\D/g, ""));

export const DOCUMENT_PATTERN = /^[A-Za-z0-9]{3,20}$/;

/** Passports and foreign documents have letters; the other documents are numbers. */
export const documentKeyboard = (type: string | undefined) => (type === "PA" || type === "FOREIGN_ID" ? "default" : "number-pad");

/** Saved phones are `+57` and ten digits; the forms show the ten digits grouped (6.5). */
export const localPhone = (phone: string | null) => (phone?.startsWith("+57") ? phoneInput(phone.slice(3)) : (phone ?? ""));

export interface FormFailure {
  /** Messages by form field; the field names are the API's (`firstName`, `documentNumber`…). */
  fields: Record<string, string>;
  /** Message above the button, for what belongs to no field. */
  form: string | null;
}

const NO_CONNECTION = "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";

/** Puts each API error in its field, so the user sees where and how to fix it (HU-02.16 criterion 4). */
export function formFailure(error: unknown, fields: readonly string[]): FormFailure {
  if (!(error instanceof ProblemError)) return { fields: {}, form: NO_CONNECTION };
  const problem: Partial<ApiProblem> | null = error.problem;
  const message = toUserMessage(problem);
  switch (problem?.code) {
    case "DOCUMENT_ALREADY_EXISTS":
      return { fields: { documentNumber: problem.detail ?? message }, form: null };
    case "GUARDIAN_ALREADY_LINKED":
      return { fields: { documentNumber: message }, form: null };
    case "GUARDIAN_PHONE_ALREADY_EXISTS": {
      const field = ["guardian.phone", "player.phone", "phone"].find((name) => problem.errors?.[name]?.length) ?? "phone";
      return fields.includes(field) ? { fields: { [field]: message }, form: null } : { fields: {}, form: message };
    }
    case "GUARDIAN_PHONE_REQUIRED":
      return { fields: { phone: message }, form: null };
    case "PERSON_MUST_BE_ADULT":
      return { fields: { birthDate: problem.detail ?? message }, form: null };
    case "VALIDATION_ERROR": {
      const known: Record<string, string> = {};
      const other: string[] = [];
      for (const [field, text] of Object.entries(fieldErrors(problem))) {
        if (fields.includes(field)) known[field] = text;
        else other.push(text);
      }
      // A rule about the whole person (a minor guardian, the player himself) comes without fields: its detail says why.
      if (Object.keys(known).length === 0 && other.length === 0) return { fields: {}, form: problem.detail ?? message };
      return { fields: known, form: other[0] ?? null };
    }
    default:
      return { fields: {}, form: message };
  }
}
