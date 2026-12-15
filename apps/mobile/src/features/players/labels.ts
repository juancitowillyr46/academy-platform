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

/** Label of the document in a file: the type's name, "Tarjeta de identidad (TI)" (HU-02.19). */
export function documentName(type: unknown): string {
  const option = DOCUMENT_OPTIONS.find((candidate) => candidate.value === type);
  if (!option) return "Documento";
  return option.value === "FOREIGN_ID" ? option.label : `${option.label} (${option.detail})`;
}

/** Positions in the order of the list (HU-02.05). */
export const POSITION_OPTIONS = [
  { value: "GOALKEEPER", label: "Arquero" },
  { value: "DEFENDER", label: "Defensa" },
  { value: "MIDFIELDER", label: "Volante" },
  { value: "FORWARD", label: "Delantero" },
] as const;

/** "Ninguna" in the list of the primary position: choosing it removes every position (HU-02.05). */
export const NO_POSITION = "NONE";
export const PRIMARY_POSITION_OPTIONS = [{ value: NO_POSITION, label: "Ninguna" }, ...POSITION_OPTIONS];

// Adult documents only: no TI or RC (HU-02.13 adds PPT, PEP and foreign documents).
export const ADULT_DOCUMENT_OPTIONS = DOCUMENT_OPTIONS.filter((option) => option.value !== "TI" && option.value !== "RC");

/** What a guardian who is another person can be; "El mismo jugador" is not one of them. */
export const GUARDIAN_RELATIONSHIP_OPTIONS = [
  { value: "MOTHER", label: "Mamá" },
  { value: "FATHER", label: "Papá" },
  { value: "GRANDPARENT", label: "Abuelo o abuela" },
  { value: "UNCLE_AUNT", label: "Tío o tía" },
  { value: "OTHER", label: "Otro" },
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

export type PlayerListItem = Schemas["PlayerListItem"];
export type PlayerProfile = Schemas["GetPlayerResponse"];
export type PlayerGuardian = Schemas["PlayerGuardian"];
export type GuardianListItem = Schemas["GuardianListItem"];
export type FoundPerson = Schemas["FoundPerson"];
export type GuardianProfile = Schemas["GetGuardianResponse"];

/** Name as listed in Buscar: last names first, as on league rosters. */
export const listName = (person: { firstName: string; lastName: string }) => `${person.lastName}, ${person.firstName}`;

/** Letter that groups Buscar; without marks, as the API sorts (`normalize_search`). */
export const initialOf = (person: { lastName: string }) => person.lastName.trim().charAt(0).normalize("NFD").charAt(0).toUpperCase();

/** Headers help only when the list has two or more different initials (6.5). */
export const hasSeveralInitials = (people: { lastName: string }[]) => new Set(people.map(initialOf)).size > 1;

/** Detail of a player row: `11 años (2015)`; nothing without a birth date. */
export const ageAndYear = (player: { age?: number | null; birthDate?: string | null }) =>
  player.age == null || !player.birthDate ? null : `${ageText(player.age)} (${player.birthDate.slice(0, 4)})`;

const RELATIONSHIP_OF: Record<string, string> = { MOTHER: "Mamá", FATHER: "Papá", GRANDPARENT: "Abuelo o abuela", UNCLE_AUNT: "Tío o tía", OTHER: "Acudiente" };

// "y" turns into "e" before the sound i: "Tomás e Isabel".
const joinNames = (names: string[]) => {
  if (names.length < 2) return names.join("");
  const last = names[names.length - 1]!;
  return `${names.slice(0, -1).join(", ")} ${/^h?[ií](?![aeoáéó])/i.test(last) ? "e" : "y"} ${last}`;
};

/** Detail of a guardian row (HU-02.14): "Mamá de Tomás y Sofía"; one group per relationship, players as the API orders them. */
export function guardianDetail(players: { firstName: string; relationship: unknown }[]): string | null {
  const groups = new Map<string, string[]>();
  for (const player of players) {
    const code = String(player.relationship);
    groups.set(code, [...(groups.get(code) ?? []), player.firstName]);
  }
  const text = [...groups]
    .map(([code, names]) => (code === "SELF" ? "el mismo jugador" : `${(RELATIONSHIP_OF[code] ?? "Acudiente").toLowerCase()} de ${joinNames(names)}`))
    .join("; ");
  return text ? text.charAt(0).toUpperCase() + text.slice(1) : null;
}

/** Initials of the first name and the first last name, the same in the list and in the player file (HU-02.19). */
export const playerInitials = (player: { firstName: string; lastName: string }) => `${player.firstName.trim().charAt(0)}${player.lastName.trim().charAt(0)}`.toUpperCase();
