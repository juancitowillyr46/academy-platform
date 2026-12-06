import { toUserMessage } from "@academy-platform/domain";
import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf, ProblemError } from "@/shared/api/problem-error";
import { selectActiveTenant, useActiveTenant } from "@/shared/tenant/active-tenant";
import { useMyTenants } from "@/shared/tenant/use-my-tenants";
import { FormScreen } from "@/shared/ui/form-screen";
import { ShieldIcon } from "@/shared/ui/icons";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { SectionTitle } from "@/shared/ui/section-title";
import { Text } from "@/shared/ui/text";

import { useAcademyDetails, useRenameAcademy } from "../api";
import { currencyLabel, timezoneLabel } from "../labels";
import { useAcademyNotice } from "../notice";

const NO_CONNECTION = "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";

const schema = z.object({
  name: z.string().trim().min(1, "Escribe el nombre de la academia.").max(100, "Usa máximo 100 caracteres."),
});

type DetailsForm = z.infer<typeof schema>;

// Board 19 "Datos de la academia" (HU-01.10): the owner renames the academy; an admin only sees it.
// Time zone, currency and web address are changed by support (ADR 0031).
export function AcademyDetailsScreen() {
  const { data, isPending, error, refetch } = useAcademyDetails();
  if (data) return <AcademyDetailsForm details={data} />;
  return (
    <SafeAreaView className="flex-1 bg-background">
      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}
    </SafeAreaView>
  );
}

function AcademyDetailsForm({ details }: { details: { name: string; slug: string; timezone: string; currency: string } }) {
  const isOwner = useActiveTenant((state) => state.tenant?.role === "OWNER");
  const rename = useRenameAcademy();
  const myTenants = useMyTenants();
  const showNotice = useAcademyNotice((state) => state.show);
  const [formError, setFormError] = useState<string | null>(null);
  const {
    control,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<DetailsForm>({ resolver: zodResolver(schema), defaultValues: { name: details.name } });

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    try {
      await rename.mutateAsync(form.name.trim());
    } catch (failure) {
      if (!(failure instanceof ProblemError)) {
        setFormError(NO_CONNECTION);
        return;
      }
      const field = failure.problem?.errors?.name?.[0];
      if (field) setError("name", { message: field });
      else setFormError(toUserMessage(failure.problem));
      return;
    }
    // The academy's header shows the name from "my academies": refresh the active academy with it.
    const { data: tenants } = await myTenants.refetch();
    const { tenant } = useActiveTenant.getState();
    const updated = tenants?.find((item) => item.tenantId === tenant?.tenantId);
    if (updated) await selectActiveTenant(updated);
    showNotice("Nombre guardado");
    router.back();
  });

  return (
    <FormScreen
      testID="academy-details-screen"
      title="Datos de la academia"
      submitLabel={isOwner ? "Guardar cambios" : undefined}
      submitting={isSubmitting}
      formError={formError}
      onSubmit={() => void onSubmit()}
    >
      {isOwner ? null : (
        <View className="rounded-field bg-surface px-4 py-3">
          <Text>Solo el dueño(a) de la academia puede cambiar el nombre.</Text>
        </View>
      )}
      <Controller
        control={control}
        name="name"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Nombre de la academia" value={value} onChangeText={onChange} onBlur={onBlur} error={errors.name?.message} editable={isOwner} autoCapitalize="words" maxLength={100} />
        )}
      />
      <Text variant="label" tone="muted" className="-mt-3">
        Lo ven tu equipo y los acudientes, y sale en los recibos.
      </Text>
      <SectionTitle icon={<ShieldIcon tone="primary" size={18} />} title="Lo cambia soporte" />
      <View className="flex-row flex-wrap gap-y-3.5 pl-10">
        <Detail name="Zona horaria" value={timezoneLabel(details.timezone)} />
        <Detail name="Moneda" value={currencyLabel(details.currency)} />
        <Detail name="Dirección web" value={details.slug} />
      </View>
    </FormScreen>
  );
}

function Detail({ name, value }: { name: string; value: string }) {
  return (
    <View className="w-1/2 gap-0.5 pr-4" accessible accessibilityLabel={`${name}: ${value}`}>
      <Text variant="label" tone="muted">
        {name}
      </Text>
      <Text variant="name">{value}</Text>
    </View>
  );
}
