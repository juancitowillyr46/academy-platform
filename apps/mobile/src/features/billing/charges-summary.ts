import { moneyText } from "@academy-platform/domain";

import type { BillingPeriod } from "./api";

/** A concept about to be charged: a package item has its own price and promotion; a loose concept has neither. */
export interface ChargeLine {
  name: string;
  billingPeriod: BillingPeriod;
  listPrice: number;
  price: number | null;
  promoMonths: number | null;
  quantity: number;
}

const MONTHS = ["enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"];

const months = (count: number) => (count === 1 ? "1 mes" : `${count} meses`);

/** What the months after the first one cost: a new step each time a promotion ends. */
function laterText(lines: readonly ChargeLine[], billingDay: number | null): string | null {
  if (lines.length === 0) return null;
  const totalOf = (month: number) =>
    lines.reduce((sum, line) => sum + (line.promoMonths && month > line.promoMonths ? line.listPrice : (line.price ?? line.listPrice)) * line.quantity, 0);
  const ends = [...new Set(lines.flatMap((line) => (line.promoMonths && line.promoMonths > 1 ? [line.promoMonths] : [])))].sort((a, b) => a - b);

  const steps: { from: number; amount: number }[] = [];
  for (const from of [2, ...ends.map((end) => end + 1)]) {
    const amount = totalOf(from);
    if (steps.at(-1)?.amount !== amount) steps.push({ from, amount });
  }

  const every = billingDay ? `el día ${billingDay} de cada mes` : "cada mes";
  const parts = steps.map((step, index) => {
    const next = steps[index + 1];
    const length = next ? next.from - step.from : 0;
    if (index === 0) return `${moneyText(step.amount)} ${every}${next ? ` por ${months(length)} más` : ""}`;
    return next ? `luego ${moneyText(step.amount)} por ${months(length)}` : `y luego ${moneyText(step.amount)}`;
  });
  return `Después: ${parts.join(", ")}.`;
}

/**
 * "Se cobra hoy" of board 5d, with the rules of HU-04.03: every one-time concept and the first month in full.
 * Only a preview: the API is the one that charges.
 */
export function chargesSummary(lines: readonly ChargeLine[], startDate: string, billingDay: number | null) {
  const [year, month] = startDate.split("-").map(Number);
  const charged = lines
    .map((line) => ({
      description:
        line.billingPeriod === "MONTHLY"
          ? `${line.name} ${MONTHS[month! - 1]} ${year}`
          : line.quantity > 1
            ? `${line.name} (x${line.quantity})`
            : line.name,
      amount: (line.price ?? line.listPrice) * line.quantity,
    }))
    .sort((a, b) => a.description.localeCompare(b.description, "es"));
  return {
    lines: charged,
    total: charged.reduce((sum, line) => sum + line.amount, 0),
    later: laterText(lines.filter((line) => line.billingPeriod === "MONTHLY"), billingDay),
  };
}
