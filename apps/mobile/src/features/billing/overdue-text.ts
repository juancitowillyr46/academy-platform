import type { ConceptCategory } from "./api";
import { namesText } from "./labels";

/** What is owed of each category: one, and several with their count. */
const OWED: Record<ConceptCategory, [one: string, many: string]> = {
  MONTHLY_FEE: ["mensualidad", "mensualidades"],
  ENROLLMENT_FEE: ["matrícula", "matrículas"],
  UNIFORM: ["uniforme", "uniformes"],
  TOURNAMENT: ["torneo", "torneos"],
  OTHER: ["otro cobro", "otros cobros"],
};

const DAY_MS = 86_400_000;

/** A deleted person comes without a name. */
export const personName = (name: string | null) => name ?? "Sin nombre";

/** "Martín, 2 mensualidades · Tomás, mensualidad y uniforme"; one category per overdue charge. */
export const overdueText = (players: readonly { firstName: string | null; categories: readonly ConceptCategory[] }[]) =>
  players
    .map(({ firstName, categories }) => {
      const owed = [...new Set(categories)].map((category) => {
        const count = categories.filter((other) => other === category).length;
        return count === 1 ? OWED[category][0] : `${count} ${OWED[category][1]}`;
      });
      return `${personName(firstName)}, ${namesText(owed)}`;
    })
    .join(" · ");

/** Days between two plain dates: "35 días". */
export function daysText(from: string, to: string): string {
  const days = (Date.parse(to) - Date.parse(from)) / DAY_MS;
  return days === 1 ? "1 día" : `${days} días`;
}
