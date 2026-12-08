const MONTHS = ["ENE", "FEB", "MAR", "ABR", "MAY", "JUN", "JUL", "AGO", "SEP", "OCT", "NOV", "DIC"];

const twoDigits = (value: number) => String(value).padStart(2, "0");

/** Date of the design system (6.5): `11/12/2026`, on the phone's calendar day. */
export function shortDate(value: string | Date): string {
  const date = typeof value === "string" ? new Date(value) : value;
  return `${twoDigits(date.getDate())}/${twoDigits(date.getMonth() + 1)}/${date.getFullYear()}`;
}

/** `2026-12-11` -> `11/12/2026`; a plain day has no time zone (6.2). */
export function dayText(value: string): string {
  const [year, month, day] = value.split("-");
  return `${day}/${month}/${year}`;
}

/** `2016-04-12` -> `12-ABR-2016`, as on the identity card (6.5); only for birth dates. */
export function birthDateText(value: string): string {
  const [year, month, day] = value.split("-");
  return `${day}-${MONTHS[Number(month) - 1]}-${year}`;
}
