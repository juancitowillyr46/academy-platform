import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf } from "@/shared/api/problem-error";
import { DateField } from "@/shared/ui/date-field";
import { FormScreen } from "@/shared/ui/form-screen";
import { InfoNote } from "@/shared/ui/info-note";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { MultiOptionField, OptionField } from "@/shared/ui/select-field";

import { useUpdatePlayer, usePlayer } from "../api";
import { formFailure } from "../form";
import { FOOT_OPTIONS, POSITION_OPTIONS, STATUS_OPTIONS, type PlayerProfile } from "../labels";
import { usePlayerNotice } from "../notice";

const FIELDS = ["joinedAt", "status", "primaryPosition", "otherPositions", "dominantFoot", "leagueCardNumber"] as const;

/** The same rule as the API: 1 to 20 letters or digits, no spaces (HU-02.20). */
const CARD_PATTERN = /^[A-Za-z0-9]{1,20}$/;

/** "Ninguna" in the list of the primary position: choosing it removes every position (HU-02.05). */
const NONE = "NONE";
const PRIMARY_OPTIONS = [{ value: NONE, label: "Ninguna" }, ...POSITION_OPTIONS];

const schema = z.object({
  joinedAt: z.string().nullable().refine((value): boolean => value !== null, "Elige la fecha en que entró."),
  status: z.string().min(1, "Elige el estado."),
  primaryPosition: z.string(),
  otherPositions: z.array(z.string()),
  dominantFoot: z.string().nullable(),
  leagueCardNumber: z.string().trim().refine((value): boolean => !value || CARD_PATTERN.test(value), "Escribe de 1 a 20 letras o números, sin espacios."),
});

type PlayerDataForm = z.infer<typeof schema>;

const dateOf = (value: string) => {
  const [year, month, day] = value.split("-").map(Number);
  return new Date(year, month - 1, day);
};

// Board 8b "Datos de jugador" (HU-02.19, HU-02.05: positions and foot, HU-02.20: league card): OWNER and ADMIN, from "Editar" in "Datos del jugador" of the player file.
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
  const saved: PlayerDataForm = {
    joinedAt: player.joinedAt,
    status: typeof player.status === "string" ? player.status : "ACTIVE",
    primaryPosition: typeof player.primaryPosition === "string" ? player.primaryPosition : NONE,
    otherPositions: player.otherPositions.filter((position): position is string => typeof position === "string"),
    dominantFoot: typeof player.dominantFoot === "string" ? player.dominantFoot : null,
    leagueCardNumber: player.leagueCardNumber ?? "",
  };
  const {
    control,
    handleSubmit,
    setError,
    setValue,
    getValues,
    formState: { errors, isSubmitting },
  } = useForm<PlayerDataForm>({ resolver: zodResolver(schema), defaultValues: saved });

  const primary = useWatch({ control, name: "primaryPosition" });

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    // The league card is changed, never erased, like the phone (HU-02.20).
    const card = form.leagueCardNumber.trim().toUpperCase();
    if (saved.leagueCardNumber && !card) {
      setError("leagueCardNumber", { message: "El carné no se puede borrar; puedes cambiarlo." });
      return;
    }
    // One call with only what changed; a null field does not change (HU-02.19).
    // The two lists of positions go together and replace the saved ones (HU-02.05).
    const positionsChanged = form.primaryPosition !== saved.primaryPosition || form.otherPositions.join() !== saved.otherPositions.join();
    const body = {
      joinedAt: form.joinedAt !== saved.joinedAt ? form.joinedAt : null,
      status: form.status !== saved.status ? form.status : null,
      primaryPosition: positionsChanged && form.primaryPosition !== NONE ? form.primaryPosition : null,
      otherPositions: positionsChanged ? (form.primaryPosition === NONE ? [] : form.otherPositions) : null,
      dominantFoot: form.dominantFoot !== saved.dominantFoot ? form.dominantFoot : null,
      leagueCardNumber: card && card !== saved.leagueCardNumber ? card : null,
    };
    if (Object.values(body).some((value) => value !== null)) {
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
        name="primaryPosition"
        render={({ field: { onChange, value } }) => (
          <OptionField
            label="Posición principal"
            options={PRIMARY_OPTIONS}
            value={value}
            onChange={(next) => {
              onChange(next);
              // The primary is not also among the others; without a primary there are no others.
              setValue("otherPositions", next === NONE ? [] : getValues("otherPositions").filter((position) => position !== next));
            }}
            error={errors.primaryPosition?.message}
          />
        )}
      />
      <Controller
        control={control}
        name="otherPositions"
        render={({ field: { onChange, value } }) => (
          <MultiOptionField
            label="También juega de"
            options={POSITION_OPTIONS.filter((option) => option.value !== primary)}
            values={value}
            onChange={onChange}
            emptyText="Ninguna"
            editable={primary !== NONE}
            error={errors.otherPositions?.message}
          />
        )}
      />
      <Controller
        control={control}
        name="dominantFoot"
        render={({ field: { onChange, value } }) => (
          <OptionField label="Pie dominante" options={FOOT_OPTIONS} value={value} onChange={onChange} error={errors.dominantFoot?.message} />
        )}
      />
      <Controller
        control={control}
        name="leagueCardNumber"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Carné de la liga"
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={errors.leagueCardNumber?.message}
            autoCapitalize="characters"
            autoComplete="off"
            autoCorrect={false}
            maxLength={20}
          />
        )}
      />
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
