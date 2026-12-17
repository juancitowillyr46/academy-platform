import { errorMessages } from "@academy-platform/domain";
import { useEffect, useState } from "react";

import { useGuardianPhoneInUse } from "./api";
import { isMobile, toPhone } from "./form";

const LOOKUP_DELAY_MS = 400;

/** Only the current written phone is checked, after the same delay as the document lookup. */
export function usePhoneInUse(text: string, exceptPersonId?: string, enabled = true) {
  const phone = text.trim().startsWith("+") ? text.trim() : toPhone(text);
  const [lookup, setLookup] = useState({ phone, exceptPersonId });
  useEffect(() => {
    const timer = setTimeout(() => setLookup({ phone, exceptPersonId }), LOOKUP_DELAY_MS);
    return () => clearTimeout(timer);
  }, [phone, exceptPersonId]);
  const written = enabled && (isMobile(text) || /^\+[0-9]{8,15}$/.test(text.trim()));
  const current = lookup.phone === phone && lookup.exceptPersonId === exceptPersonId;
  const { data, isFetching } = useGuardianPhoneInUse(lookup.phone, lookup.exceptPersonId, written && current);
  const inUse = written && current && data?.inUse === true;
  return {
    inUse,
    checking: written && (!current || isFetching),
    error: inUse ? errorMessages.GUARDIAN_PHONE_ALREADY_EXISTS : undefined,
  };
}
