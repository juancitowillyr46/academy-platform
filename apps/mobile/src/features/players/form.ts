import { fieldErrors, toUserMessage, type ApiProblem } from "@academy-platform/domain";

import { ProblemError } from "@/shared/api/problem-error";

/** Typing `14052016` gives `14/05/2016`: the slashes are added while the digits are written. */
export function maskDate(text: string): string {
  const digits = text.replace(/\D/g, "").slice(0, 8);
  return [digits.slice(0, 2), digits.slice(2, 4), digits.slice(4)].filter(Boolean).join("/");
}

/** `2016-05-14` → `14/05/2016`. */
export const toDisplayDate = (value: string | null | undefined) => {
  if (!value) return "";
  const [year, month, day] = value.split("-");
  return `${day}/${month}/${year}`;
};

/** `14/05/2016` → `2016-05-14`, or `null` when it is not a real date between 1900 and today. */
export function toIsoDate(text: string, today = new Date()): string | null {
  const match = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(text);
  if (!match) return null;
  const [day, month, year] = [Number(match[1]), Number(match[2]), Number(match[3])];
  const date = new Date(year, month - 1, day);
  if (date.getFullYear() !== year || date.getMonth() !== month - 1 || date.getDate() !== day) return null;
  if (year < 1900 || date > today) return null;
  return `${match[3]}-${match[2]}-${match[1]}`;
}

/** Colombian mobile numbers are written without the country code: `300 123 4567` → `+573001234567`. */
export const toPhone = (text: string) => `+57${text.replace(/\D/g, "")}`;

export const isMobile = (text: string) => /^3\d{9}$/.test(text.replace(/\D/g, ""));

export const DOCUMENT_PATTERN = /^[A-Za-z0-9]{3,20}$/;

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
    case "GUARDIAN_ALREADY_LINKED":
      return { fields: { documentNumber: message }, form: null };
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
