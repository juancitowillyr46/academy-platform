import { useEffect, useState } from "react";

import { usePlayerDocumentInUse } from "./api";
import { DOCUMENT_PATTERN } from "./form";

/** A current-key response only, after the same 400 ms delay as the phone check. */
export function usePlayerDocumentCheck(documentType: string, documentNumber: string, exceptPlayerId?: string) {
  const number = documentNumber.trim().toUpperCase();
  const [lookup, setLookup] = useState({ type: documentType, number, exceptPlayerId });
  useEffect(() => {
    const timer = setTimeout(() => setLookup({ type: documentType, number, exceptPlayerId }), 400);
    return () => clearTimeout(timer);
  }, [documentType, number, exceptPlayerId]);
  const written = Boolean(documentType) && DOCUMENT_PATTERN.test(number);
  const current = lookup.type === documentType && lookup.number === number && lookup.exceptPlayerId === exceptPlayerId;
  const { data, isFetching } = usePlayerDocumentInUse(lookup.type, lookup.number, lookup.exceptPlayerId, written && current);
  return {
    inUse: written && current && data?.inUse === true,
    otherType: written && current && typeof data?.otherType === "string" ? data.otherType : null,
    checking: written && (!current || isFetching),
  };
}
