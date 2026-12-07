import { roleLabel } from "@academy-platform/domain";

import type { InvitedRole, Member, TaxIdType, TaxRegime } from "./api";

export const initials = (name: string) =>
  name
    .split(/[\s@.]+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((word) => word[0]!.toUpperCase())
    .join("");

/** A member's name; the email while the user has no profile yet. */
export const memberName = (member: Member) => member.fullName ?? member.email ?? "Sin nombre";

export const firstName = (member: Member) => (member.fullName ? member.fullName.split(" ")[0]! : memberName(member));

export const TAX_ID_TYPES: readonly { value: TaxIdType; label: string }[] = [
  { value: "NIT", label: "NIT" },
  { value: "CC", label: "CC" },
];

export const TAX_REGIMES: readonly { value: TaxRegime; label: string }[] = [
  { value: "NOT_VAT_RESPONSIBLE", label: "No responsable de IVA" },
  { value: "VAT_RESPONSIBLE", label: "Responsable de IVA" },
  { value: "SIMPLE_REGIME", label: "Régimen simple de tributación" },
];

/** Roles a member can be invited with (board 22), explained in words. */
export const INVITED_ROLES: readonly { value: InvitedRole; title: string; detail: string }[] = [
  { value: "ADMIN", title: roleLabel("ADMIN"), detail: "Todo, menos cambiar los datos legales y deshabilitar miembros" },
  { value: "STAFF", title: roleLabel("STAFF"), detail: "Registrar jugadores, agregar acudientes y autorizaciones" },
  { value: "VIEWER", title: roleLabel("VIEWER"), detail: "Ver fichas y pagos, sin cambiar nada" },
];

export const plural = (count: number, one: string, many: string) => `${count} ${count === 1 ? one : many}`;

// What support changes (board 19): the codes the API stores, in words.
const TIMEZONES: Record<string, string> = { "America/Bogota": "Bogotá" };
const CURRENCIES: Record<string, string> = { COP: "Peso colombiano" };

export const timezoneLabel = (code: string) => TIMEZONES[code] ?? code;
export const currencyLabel = (code: string) => CURRENCIES[code] ?? code;
