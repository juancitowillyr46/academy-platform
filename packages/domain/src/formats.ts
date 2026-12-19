// How documents and phones are read and typed (6.5).

/** What the user types in a Colombian phone field: `3005550101` -> `300 5550101`; a pasted `+57` is dropped. */
export function phoneInput(text: string): string {
  const typed = text.replace(/\D/g, "");
  const digits = (typed.length > 10 && typed.startsWith("57") ? typed.slice(2) : typed).slice(0, 10);
  return digits.length > 3 ? `${digits.slice(0, 3)} ${digits.slice(3)}` : digits;
}

/** A saved phone as read: `+573005550101` -> `300 5550101`; other countries as saved. */
export function phoneText(phone: string | null | undefined): string | null {
  if (!phone) return null;
  const local = /^\+57(\d{3})(\d{7})$/.exec(phone);
  return local ? `${local[1]} ${local[2]}` : phone;
}

/** A document number as read, never in a field: dots only in numeric Colombian-style documents. */
export function documentText(type: unknown, number: string): string {
  if (type === "PA" || type === "FOREIGN_ID" || !/^\d+$/.test(number)) return number;
  return number.replace(/\B(?=(\d{3})+$)/g, ".");
}

/** What the user types in a price field, in pesos without cents: `100000` -> `100.000` (up to 10 digits, the most the API stores). */
export function moneyInput(text: string): string {
  return text.replace(/\D/g, "").replace(/^0+(?=\d)/, "").slice(0, 10).replace(/\B(?=(\d{3})+$)/g, ".");
}

/** A price as read: `80000` -> `$ 80.000`. Prices are whole pesos (HU-04.01). */
export function moneyText(amount: number): string {
  return `$\u00a0${amount.toFixed(0).replace(/\B(?=(\d{3})+$)/g, ".")}`;
}

/** An amount where space is short: from a million, `2800000` -> `$ 2,8 M`; below it, in full. */
export function shortMoneyText(amount: number): string {
  if (amount < 1_000_000) return moneyText(amount);
  return `$\u00a0${String(Math.round(amount / 100_000) / 10).replace(".", ",")}\u00a0M`;
}
