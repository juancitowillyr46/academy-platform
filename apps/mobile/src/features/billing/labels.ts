import { moneyText } from "@academy-platform/domain";

import type { BillingPeriod, Concept, ConceptCategory } from "./api";

export const CATEGORIES: readonly { value: ConceptCategory; label: string }[] = [
  { value: "MONTHLY_FEE", label: "Mensualidad" },
  { value: "ENROLLMENT_FEE", label: "Matrícula" },
  { value: "UNIFORM", label: "Uniforme" },
  { value: "TOURNAMENT", label: "Torneo" },
  { value: "OTHER", label: "Otro" },
];

export const PERIODS: readonly { value: BillingPeriod; label: string }[] = [
  { value: "MONTHLY", label: "Cada mes" },
  { value: "ONCE", label: "Una vez" },
];

export const categoryLabel = (category: ConceptCategory) => CATEGORIES.find((item) => item.value === category)?.label ?? category;

export const periodText = (period: BillingPeriod) => (period === "MONTHLY" ? "cada mes" : "una vez");

/** "$ 80.000 cada mes". */
export const priceText = (concept: Concept) => `${moneyText(concept.defaultPrice)} ${periodText(concept.billingPeriod)}`;
