import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf } from "@/shared/api/problem-error";
import { DateField } from "@/shared/ui/date-field";
import { FormScreen } from "@/shared/ui/form-screen";
import { InfoNote } from "@/shared/ui/info-note";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { OptionField } from "@/shared/ui/select-field";

import { useUpdatePlayer, usePlayer } from "../api";
import { formFailure } from "../form";
import { STATUS_OPTIONS, type PlayerProfile } from "../labels";
import { usePlayerNotice } from "../notice";

const FIELDS = ["joinedAt", "status"] as const;

const schema = z.object({
  joinedAt: z.string().nullable().refine((value): boolean => value !== null, "Elige la fecha en que entró."),
  status: z.string().min(1, "Elige el estado."),
});

type PlayerDataForm = z.infer<typeof schema>;

const dateOf = (value: string) => {
  const [year, month, day] = value.split("-").map(Number);
  return new Date(year, month - 1, day);
};

// Board 8b "Datos de jugador" (HU-02.19): OWNER and ADMIN, from "Editar" in "Datos del jugador" of the player file.
export function PlayerDataScreen({ playerId }: { playerId: string }) {
  const { data: player, isPending, error, refetch } = usePlayer(playerId);
  if (player) return <PlayerDataFormScreen player={player} />;
  return (
    <SafeAreaView className="flex-1 bg-background">
      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}
    </SafeAreaView>
  );
}

function PlayerDataFormScreen({ player }: { player: PlayerProfile }) {
  const update = useUpdatePlayer();
  const showNotice = usePlayerNotice((state) => state.show);
  const [formError, setFormError] = useState<string | null>(null);
  const saved: PlayerDataForm = { joinedAt: player.joinedAt, status: typeof player.status === "string" ? player.status : "ACTIVE" };
  const {
    control,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<PlayerDataForm>({ resolver: zodResolver(schema), defaultValues: saved });

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    // One call with only what changed; a null field does not change (HU-02.19).
    const body = {
      joinedAt: form.joinedAt !== saved.joinedAt ? form.joinedAt : null,
      status: form.status !== saved.status ? form.status : null,
    };
    if (body.joinedAt !== null || body.status !== null) {
      try {
        await update.mutateAsync({ playerId: player.id, body });
      } catch (failure) {
        const { fields, form: message } = formFailure(failure, FIELDS);
        for (const [field, text] of Object.entries(fields)) setError(field as keyof PlayerDataForm, { message: text });
        setFormError(message);
        return;
      }
      showNotice(player.id, "Datos guardados");
    }
    router.back();
  });

  return (
    <FormScreen
      testID="player-data-screen"
      title={`Datos de jugador de ${player.firstName.split(" ")[0]}`}
      submitLabel="Guardar cambios"
      submitting={isSubmitting}
      formError={formError}
      requiredNote
      onSubmit={() => void onSubmit()}
    >
      <Controller
        control={control}
        name="joinedAt"
        render={({ field: { onChange, value } }) => (
          <DateField
            label="En la academia desde"
            required
            value={value}
            onChange={onChange}
            error={errors.joinedAt?.message}
            maximumDate={new Date()}
            minimumDate={player.birthDate ? dateOf(player.birthDate) : undefined}
          />
        )}
      />
      <Controller
        control={control}
        name="status"
        render={({ field: { onChange, value } }) => (
          <OptionField label="Estado en la academia" required options={STATUS_OPTIONS} value={value} onChange={onChange} error={errors.status?.message} />
        )}
      />
      <InfoNote>{["Si deja la academia, se marca inactivo y se conserva su historial.", "El número de camiseta se asigna con su grupo."]}</InfoNote>
    </FormScreen>
  );
}
