import { dayText, moneyText, timeText } from "@academy-platform/domain";

import type { BillingPeriod, Concept, ConceptCategory } from "./api";
import type { PaymentMethod } from "./charges-api";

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

export const METHOD_LABELS: Record<PaymentMethod, string> = {
  CASH: "Efectivo",
  TRANSFER: "Transferencia",
  NEQUI: "Nequi",
  DAVIPLATA: "Daviplata",
  CARD: "Tarjeta",
};

/** "05/12/2026, 7:10 p. m.": the day it was paid and the time it was registered, as the PDF receipt says it. */
export const paymentDateText = (payment: { paidOn: string; registeredAt: string }) => `${dayText(payment.paidOn)}, ${timeText(payment.registeredAt)}`;

/** What a price field says, as a number: "100.000" -> 100000; empty, 0. */
export const amountOf = (text: string) => Number(text.replace(/\D/g, ""));

/** "1 cobro", "3 cobros". */
export const countText = (count: number, one: string, many: string) => `${count} ${count === 1 ? one : many}`;

/** "Venció el 10/11/2026", "Vence el 10/12/2026". */
export const dueText = (charge: { dueDate: string; isOverdue: boolean }) => `${charge.isOverdue ? "Venció" : "Vence"} el ${dayText(charge.dueDate)}`;

export const categoryLabel = (category: ConceptCategory) => CATEGORIES.find((item) => item.value === category)?.label ?? category;

export const periodText = (period: BillingPeriod) => (period === "MONTHLY" ? "cada mes" : "una vez");

/** "$ 80.000 cada mes". */
export const priceText = (concept: Concept) => `${moneyText(concept.defaultPrice)} ${periodText(concept.billingPeriod)}`;

/** "Matrícula, Uniforme y Mensualidad". */
export const namesText = (names: readonly string[]) =>
  names.length < 2 ? (names[0] ?? "") : `${names.slice(0, -1).join(", ")} y ${names[names.length - 1]}`;

/** The phone's calendar day, `yyyy-MM-dd`. */
export const today = () => {
  const now = new Date();
  return `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, "0")}-${String(now.getDate()).padStart(2, "0")}`;
};

/** When a package can be chosen to enroll (board 23d); the API decides, this only describes the dates. */
export function validityText(validFrom: string | null, validTo: string | null, day: string = today()): string {
  if (validTo && validTo < day) return `Se pudo elegir hasta el ${dayText(validTo)}`;
  if (validFrom && validTo) {
    // "del 01/01 al 31/01/2027": the year is written once when both ends share it.
    const from = validFrom.slice(0, 4) === validTo.slice(0, 4) ? dayText(validFrom).slice(0, 5) : dayText(validFrom);
    return `Se puede elegir del ${from} al ${dayText(validTo)}`;
  }
  if (validFrom) return `Se puede elegir desde el ${dayText(validFrom)}`;
  return validTo ? `Se puede elegir hasta el ${dayText(validTo)}` : "Se puede elegir siempre";
}

/** Line under a concept of a package: "3 meses; luego $ 80.000", "2 unidades, una vez", "Cada mes". */
export function itemDetail(item: { billingPeriod: BillingPeriod; listPrice: number; promoMonths: number | null; quantity: number }): string {
  const text = item.promoMonths
    ? `${item.promoMonths} ${item.promoMonths === 1 ? "mes" : "meses"}; luego ${moneyText(item.listPrice)}`
    : item.billingPeriod === "MONTHLY" ? "Cada mes" : "Una vez";
  return item.quantity > 1 ? `${item.quantity} unidades · ${text}` : text;
}
