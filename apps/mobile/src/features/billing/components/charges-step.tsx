import { useState } from "react";

import { problemOf } from "@/shared/api/problem-error";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";

import { useConcepts } from "../api";
import { availablePackages, dayValue, draftChoice, initialDraft } from "../charges-draft";
import { usePackages } from "../packages-api";
import { ChargesPicker } from "./charges-picker";

/** Step 3 of "Inscribir" (boards 13 to 13c, HU-04.11). The route gives it to the players screen; what is chosen is kept there. */
export function useChargesStep() {
  const [draft, setDraft] = useState(() => initialDraft({ startDate: dayValue(new Date()), billingDay: 5 }));
  const concepts = useConcepts();
  const packages = usePackages();

  const refresh = () => {
    void concepts.refetch();
    void packages.refetch();
  };

  const render = (firstName: string) => {
    if (!concepts.data || !packages.data) {
      const error = concepts.error ?? packages.error;
      return error ? <ErrorState problem={problemOf(error)} onRetry={refresh} /> : <LoadingState />;
    }
    return (
      <ChargesPicker
        draft={draft}
        onChange={setDraft}
        packages={availablePackages(packages.data, concepts.data)}
        concepts={concepts.data}
        laterNote={`Hoy no se cobra nada. Asigna los cobros desde la ficha de ${firstName}.`}
      />
    );
  };

  // Nothing is sent until what it shows is loaded.
  return { choice: concepts.data && packages.data ? draftChoice(draft) : null, render, refresh };
}
