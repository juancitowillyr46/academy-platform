import { useEffect, useState } from "react";

import { usePersonByDocument } from "./api";
import { DOCUMENT_PATTERN } from "./form";
import { ADULT_DOCUMENT_OPTIONS, type FoundPerson } from "./labels";

const LOOKUP_DELAY_MS = 400;

/** Who already has the guardian's document, looked up once the user stops typing (HU-02.14, HU-04.12). */
export function useDocumentLookup(documentType: string, documentNumber: string, enabled = true) {
  const number = documentNumber.trim();
  const [lookup, setLookup] = useState({ type: documentType, number });
  useEffect(() => {
    const timer = setTimeout(() => setLookup({ type: documentType, number }), LOOKUP_DELAY_MS);
    return () => clearTimeout(timer);
  }, [documentType, number]);
  const written = enabled && DOCUMENT_PATTERN.test(number);
  const current = lookup.type === documentType && lookup.number === number;
  const { data, isLoading } = usePersonByDocument(lookup.type, lookup.number, written && current);
  const found = written && current ? (data ?? null) : null;
  const person: FoundPerson | null = found?.exact ?? null;
  // Only the types offered for a guardian, and only when nobody has the exact document.
  const otherType = person
    ? null
    : (found?.otherTypes.find((other) => ADULT_DOCUMENT_OPTIONS.some((option) => option.value === other.documentType)) ?? null);
  return { person, otherType, searching: written && (!current || isLoading) };
}
