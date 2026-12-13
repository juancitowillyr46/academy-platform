import { useState } from "react";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { FormScreen } from "@/shared/ui/form-screen";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";

import { useConcepts, type Concept } from "../api";
import { availablePackages, draftChoice, initialDraft } from "../charges-draft";
import { ChargesPicker } from "../components/charges-picker";
import { useAssignCharges, useEnrollment, type Enrollment } from "../enrollment-api";
import { saveErrorText } from "../errors";
import { useBillingNotice } from "../notice";
import { usePackages, type Package } from "../packages-api";

/** What the charge screens need to know about the player; the route reads it, a feature never imports another. */
export interface ChargedPlayer {
  firstName: string;
  fullName: string;
  /** Who the charges are for. */
  guardianName: string | null;
}

interface AssignChargesScreenProps {
  playerId: string;
  player: ChargedPlayer | undefined;
  playerError: Error | null;
}

// Board 5d "Asignar cobros" (HU-04.10).
export function AssignChargesScreen({ playerId, player, playerError }: AssignChargesScreenProps) {
  const enrollment = useEnrollment(playerId);
  const concepts = useConcepts();
  const packages = usePackages();
  const error = playerError ?? enrollment.error ?? concepts.error ?? packages.error;

  if (!player || enrollment.data === undefined || !concepts.data || !packages.data) {
    const retry = () => {
      void enrollment.refetch();
      void concepts.refetch();
      void packages.refetch();
    };
    return (
      <SafeAreaView className="flex-1 bg-background">
        {error ? <ErrorState problem={problemOf(error)} onRetry={retry} /> : <LoadingState />}
      </SafeAreaView>
    );
  }
  return <AssignChargesForm playerId={playerId} player={player} enrollment={enrollment.data} concepts={concepts.data} packages={packages.data} />;
}

interface AssignChargesFormProps {
  playerId: string;
  player: ChargedPlayer;
  enrollment: Enrollment | null;
  concepts: Concept[];
  packages: Package[];
}

function AssignChargesForm({ playerId, player, enrollment, concepts, packages }: AssignChargesFormProps) {
  const assign = useAssignCharges();
  const showNotice = useBillingNotice((state) => state.show);
  const [draft, setDraft] = useState(() => initialDraft(enrollment));
  const [formError, setFormError] = useState<string | null>(null);
  const choice = draftChoice(draft);

  const submit = () => {
    if (!choice) return;
    setFormError(null);
    assign.mutate(
      { playerId, enrollmentId: enrollment?.id ?? null, choice },
      {
        onError: (failure) => setFormError(saveErrorText(failure)),
        onSuccess: () => {
          showNotice("Cobros asignados");
          router.back();
        },
      },
    );
  };

  return (
    <FormScreen
      testID="assign-charges-screen"
      title="Asignar cobros"
      subtitle={player.guardianName ? `${player.fullName} · a nombre de ${player.guardianName}` : player.fullName}
      backArrow
      requiredNote
      submitLabel="Guardar cobros"
      submitting={assign.isPending}
      submitDisabled={!choice}
      formError={formError}
      onSubmit={submit}
    >
      <ChargesPicker draft={draft} onChange={setDraft} packages={availablePackages(packages, concepts)} concepts={concepts} />
    </FormScreen>
  );
}
