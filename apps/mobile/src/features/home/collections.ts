const MONTHS = ["enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"];

/** Rounded down, so 100 means everything is paid; `null` when nothing is due. */
export const collectedPercent = (paid: number, due: number) => (due > 0 ? Math.floor((paid * 100) / due) : null);

/** `2026-12` -> `diciembre`. */
export const monthName = (month: string) => MONTHS[Number(month.slice(5)) - 1]!;
