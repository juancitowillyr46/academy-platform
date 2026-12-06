import { departments, rows } from "./divipola";

export interface Municipality {
  /** DANE code (5 digits): what tenant_legal_profiles.city_code stores. */
  code: string;
  name: string;
  department: string;
}

export const municipalities: readonly Municipality[] = rows.map(([code, name, department]) => ({
  code,
  name,
  department: departments[department] ?? department,
}));

// Lower case without accents, so "BOGOTA" matches "Bogotá".
const fold = (text: string) => text.normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase().trim();

const index = municipalities.map((m) => ({ m, key: `${fold(m.name)} ${fold(m.department)}` }));

/** Municipalities whose name or department contains every word of the text (HU-01.11). */
export function searchMunicipalities(text: string, limit = Number.POSITIVE_INFINITY): Municipality[] {
  const words = fold(text).split(/\s+/).filter(Boolean);
  if (words.length === 0) {
    return [];
  }
  const found: Municipality[] = [];
  for (const { m, key } of index) {
    if (words.every((w) => key.includes(w))) {
      found.push(m);
      if (found.length >= limit) {
        break;
      }
    }
  }
  return found;
}

export const findMunicipality = (code: string | null | undefined) => municipalities.find((m) => m.code === code);
