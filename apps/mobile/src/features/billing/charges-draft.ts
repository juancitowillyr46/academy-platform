import type { Concept } from "./api";
import type { ChargeLine } from "./charges-summary";
import type { ChargeChoice } from "./enrollment-api";
import type { Package } from "./packages-api";

/** "Sin paquete": the concepts are chosen one by one. */
export const LOOSE = "LOOSE";

/** "Definir los cobros después": enrolled without charges, only on step 3 of "Inscribir" (HU-04.11). */
export const LATER = "LATER";

/** What is being chosen on screen; `""` while nothing is. */
export interface ChargesDraft {
  option: string;
  conceptIds: string[];
  startDate: string;
  billingDay: string;
}

/** `yyyy-MM-dd` of the phone's calendar day. */
export const dayValue = (date: Date) =>
  `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}-${String(date.getDate()).padStart(2, "0")}`;

/** From the first day of this month until 60 days ahead (HU-04.03); the API checks it with the academy's time zone. */
export function startDateRange(today: Date = new Date()) {
  return {
    min: new Date(today.getFullYear(), today.getMonth(), 1),
    max: new Date(today.getFullYear(), today.getMonth(), today.getDate() + 60),
  };
}

/** The date already agreed, while it can still be chosen; otherwise today. */
export function initialDraft(agreed: { startDate: string; billingDay: number } | null, today: Date = new Date()): ChargesDraft {
  const { min, max } = startDateRange(today);
  const keep = agreed && agreed.startDate >= dayValue(min) && agreed.startDate <= dayValue(max);
  return { option: "", conceptIds: [], startDate: keep ? agreed.startDate : dayValue(today), billingDay: agreed ? String(agreed.billingDay) : "" };
}

/** Active, inside its dates and with every concept active (HU-04.02); the API decides. */
export function availablePackages(packages: readonly Package[], concepts: readonly Concept[], today: string = dayValue(new Date())) {
  const inactive = new Set(concepts.filter((concept) => !concept.isActive).map((concept) => concept.id));
  return packages.filter(
    (item) =>
      item.isActive &&
      (!item.validFrom || item.validFrom <= today) &&
      (!item.validTo || item.validTo >= today) &&
      !item.items.some((line) => inactive.has(line.conceptId)),
  );
}

export function draftLines(draft: ChargesDraft, packages: readonly Package[], concepts: readonly Concept[]): ChargeLine[] {
  if (draft.option === LOOSE) {
    return concepts
      .filter((concept) => draft.conceptIds.includes(concept.id))
      .map((concept) => ({ name: concept.name, billingPeriod: concept.billingPeriod, listPrice: concept.defaultPrice, price: null, promoMonths: null, quantity: 1 }));
  }
  return (packages.find((item) => item.id === draft.option)?.items ?? []).map((line) => ({ ...line, name: line.conceptName }));
}

/** The request body, or `null` while something required is missing. */
export function draftChoice(draft: ChargesDraft): ChargeChoice | null {
  const loose = draft.option === LOOSE;
  if (!draft.option || !draft.startDate || !draft.billingDay || (loose && draft.conceptIds.length === 0)) return null;
  return {
    packageId: loose || draft.option === LATER ? null : draft.option,
    items: loose ? draft.conceptIds.map((conceptId) => ({ conceptId })) : null,
    billingDay: Number(draft.billingDay),
    startDate: draft.startDate,
  };
}
