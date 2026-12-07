import type { components } from "@academy-platform/api-client";

type Schemas = components["schemas"];

// Spanish labels of the API codes shown in the player screens.
export const STATUS_LABELS: Record<string, string> = { ACTIVE: "Activo", INACTIVE: "Inactivo", GRADUATED: "Graduado" };

export const DOCUMENT_LABELS: Record<string, string> = {
  CC: "CC",
  TI: "TI",
  RC: "RC",
  CE: "CE",
  PA: "Pasaporte",
  PPT: "PPT",
  PEP: "PEP",
  FOREIGN_ID: "Doc. de otro país",
};

/** Options of the forms' lists (board 11b): name and code. */
export const DOCUMENT_OPTIONS = [
  { value: "TI", label: "Tarjeta de identidad", detail: "TI" },
  { value: "RC", label: "Registro civil", detail: "RC" },
  { value: "CC", label: "Cédula de ciudadanía", detail: "CC" },
  { value: "CE", label: "Cédula de extranjería", detail: "CE" },
  { value: "PA", label: "Pasaporte", detail: "PA" },
  { value: "PPT", label: "Permiso por Protección Temporal", detail: "PPT" },
  { value: "PEP", label: "Permiso Especial de Permanencia", detail: "PEP" },
  { value: "FOREIGN_ID", label: "Documento de otro país", detail: "Otro país" },
] as const;

/** Positions in the order of the list (HU-02.05). */
export const POSITION_OPTIONS = [
  { value: "GOALKEEPER", label: "Arquero" },
  { value: "DEFENDER", label: "Defensa" },
  { value: "MIDFIELDER", label: "Volante" },
  { value: "FORWARD", label: "Delantero" },
] as const;

export const FOOT_OPTIONS = [
  { value: "RIGHT", label: "Derecho" },
  { value: "LEFT", label: "Izquierdo" },
  { value: "BOTH", label: "Ambos" },
] as const;

/** Gender of the person (HU-02.20); "Prefiere no decir" is a valid answer. */
export const GENDER_OPTIONS = [
  { value: "FEMALE", label: "Femenino" },
  { value: "MALE", label: "Masculino" },
  { value: "UNDISCLOSED", label: "Prefiere no decir" },
] as const;

export const GENDER_LABELS: Record<string, string> = Object.fromEntries(GENDER_OPTIONS.map((option) => [option.value, option.label]));

export const POSITION_LABELS: Record<string, string> = Object.fromEntries(POSITION_OPTIONS.map((option) => [option.value, option.label]));

export const FOOT_LABELS: Record<string, string> = Object.fromEntries(FOOT_OPTIONS.map((option) => [option.value, option.label]));

export const STATUS_OPTIONS = [
  { value: "ACTIVE", label: "Activo", detail: "Entrena en la academia" },
  { value: "INACTIVE", label: "Inactivo", detail: "Dejó la academia; se conserva su historial" },
  { value: "GRADUATED", label: "Graduado", detail: "Terminó su formación en la academia" },
] as const;

export const RELATIONSHIP_LABELS: Record<string, string> = {
  MOTHER: "Mamá",
  FATHER: "Papá",
  GRANDPARENT: "Abuelo o abuela",
  UNCLE_AUNT: "Tío o tía",
  SELF: "El mismo jugador",
  OTHER: "Otro",
};

// The OpenAPI does not list the enum values yet (HU-00.12): codes arrive as `unknown`.
export const label = (labels: Record<string, string>, code: unknown) => (typeof code === "string" ? (labels[code] ?? code) : "");

export const ageText = (age: number | null | undefined) => (age == null ? null : age === 1 ? "1 año" : `${age} años`);

const MONTHS = ["enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"];

/** `2015-03-01` → `1 de marzo de 2015`; the date has no time zone (6.2). */
export function dateText(value: string | null | undefined): string | null {
  if (!value) return null;
  const [year, month, day] = value.split("-").map(Number);
  return `${day} de ${MONTHS[month - 1]} de ${year}`;
}

export type PlayerListItem = Schemas["PlayerListItem"];
export type PlayerProfile = Schemas["GetPlayerResponse"];
export type PlayerGuardian = Schemas["PlayerGuardian"];
export type GuardianListItem = Schemas["GuardianListItem"];
export type GuardianProfile = Schemas["GetGuardianResponse"];

/** Colombian mobiles as written on the boards: `+573001234567` → `300 123 4567`; other numbers as saved. */
export function phoneText(phone: string | null | undefined): string | null {
  if (!phone) return null;
  const local = /^\+57(3\d{2})(\d{3})(\d{4})$/.exec(phone);
  return local ? `${local[1]} ${local[2]} ${local[3]}` : phone;
}

export const playersInCharge = (count: number) => (count === 1 ? "1 jugador a cargo" : `${count} jugadores a cargo`);
