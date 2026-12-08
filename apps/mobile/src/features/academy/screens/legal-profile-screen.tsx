import { findMunicipality, searchMunicipalities, toUserMessage, phoneInput } from "@academy-platform/domain";
import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm, useWatch } from "react-hook-form";
import { View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf, ProblemError } from "@/shared/api/problem-error";
import { applyFieldErrors } from "@/shared/errors/apply-field-errors";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { FormScreen } from "@/shared/ui/form-screen";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { SelectField } from "@/shared/ui/select-field";
import { Text } from "@/shared/ui/text";

import { useLegalProfile, useSaveLegalProfile, type LegalProfile, type TaxIdType, type TaxRegime } from "../api";
import { PickerSheet } from "@/shared/ui/picker-sheet";
import { TAX_ID_TYPES, TAX_REGIMES } from "../labels";
import { useAcademyNotice } from "../notice";

const NO_CONNECTION = "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";

// The API checks the NIT's DV and the rest again (HU-01.07); here only what helps to fill the form.
const schema = z
  .object({
    legalName: z.string().trim().min(1, "Escribe la razón social.").max(200, "Usa máximo 200 letras."),
    taxIdType: z.enum(["NIT", "CC"]),
    taxId: z.string().trim().regex(/^\d{5,10}$/, "Escribe de 5 a 10 dígitos, sin puntos ni guion."),
    taxIdDv: z.string().trim(),
    taxRegime: z.string().min(1, "Elige el régimen."),
    address: z.string().trim().min(1, "Escribe la dirección.").max(200, "Usa máximo 200 letras."),
    cityCode: z.string().min(1, "Elige el municipio."),
    phone: z.string().refine((text) => text.replace(/\D/g, "").length === 0 || /^\d{10}$/.test(text.replace(/\D/g, "")), "Escribe los 10 dígitos, como 310 1234567."),
    email: z.string().trim().email("Escribe un correo como contacto@academia.co."),
  })
  .refine((form) => form.taxIdType === "CC" || /^\d$/.test(form.taxIdDv), { path: ["taxIdDv"], message: "Escribe el DV." });

type LegalForm = z.infer<typeof schema>;

const FIELDS: readonly (keyof LegalForm)[] = ["legalName", "taxIdType", "taxId", "taxIdDv", "taxRegime", "address", "cityCode", "phone", "email"];

// Board 20 "Datos legales" (HU-01.11, API of HU-01.07): the owner edits them; an admin only sees them.
export function LegalProfileScreen() {
  const { data, isPending, error, refetch } = useLegalProfile();
  if (data !== undefined) return <LegalProfileForm profile={data} />;
  return (
    <SafeAreaView className="flex-1 bg-background">
      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}
    </SafeAreaView>
  );
}

function LegalProfileForm({ profile }: { profile: LegalProfile | null }) {
  const isOwner = useActiveTenant((state) => state.tenant?.role === "OWNER");
  const save = useSaveLegalProfile();
  const showNotice = useAcademyNotice((state) => state.show);
  const [formError, setFormError] = useState<string | null>(null);
  const [picking, setPicking] = useState<"taxIdType" | "taxRegime" | "cityCode" | null>(null);
  const {
    control,
    handleSubmit,
    setError,
    setValue,
    formState: { errors, isSubmitting },
  } = useForm<LegalForm>({
    resolver: zodResolver(schema),
    defaultValues: {
      legalName: profile?.legalName ?? "",
      taxIdType: profile?.taxIdType ?? "NIT",
      taxId: profile?.taxId ?? "",
      taxIdDv: profile?.taxIdDv ?? "",
      taxRegime: profile?.taxRegime ?? "",
      address: profile?.address ?? "",
      cityCode: profile?.cityCode ?? "",
      phone: phoneInput(profile?.phone?.replace(/^\+57/, "") ?? ""),
      email: profile?.email ?? "",
    },
  });
  const taxIdType = useWatch({ control, name: "taxIdType" });
  const taxRegime = useWatch({ control, name: "taxRegime" });
  const cityCode = useWatch({ control, name: "cityCode" });
  const city = findMunicipality(cityCode);

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    const digits = form.phone.replace(/\D/g, "");
    try {
      await save.mutateAsync({
        legalName: form.legalName.trim(),
        taxIdType: form.taxIdType,
        taxId: form.taxId.trim(),
        taxIdDv: form.taxIdType === "NIT" ? form.taxIdDv.trim() : null,
        taxRegime: form.taxRegime as TaxRegime,
        address: form.address.trim(),
        cityCode: form.cityCode,
        phone: digits ? `+57${digits}` : null,
        email: form.email.trim(),
      });
    } catch (failure) {
      if (!(failure instanceof ProblemError)) {
        setFormError(NO_CONNECTION);
        return;
      }
      applyFieldErrors(failure.problem, setError);
      const known = Object.keys(failure.problem?.errors ?? {}).some((field) => FIELDS.includes(field as keyof LegalForm));
      if (!known) setFormError(toUserMessage(failure.problem));
      return;
    }
    showNotice("Datos legales guardados");
    router.back();
  });

  return (
    <FormScreen
      testID="legal-profile-screen"
      title="Datos legales"
      submitLabel={isOwner ? "Guardar cambios" : undefined}
      submitting={isSubmitting}
      formError={formError}
      requiredNote={isOwner}
      onSubmit={() => void onSubmit()}
    >
      <Text tone="muted">Salen en los recibos de pago y dicen quién responde por los datos de los jugadores.</Text>
      {isOwner ? null : (
        <View className="rounded-field bg-surface px-4 py-3">
          <Text>Solo el administrador(a) principal puede cambiarlos.</Text>
        </View>
      )}
      <Controller
        control={control}
        name="legalName"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Razón social" required value={value} onChangeText={onChange} onBlur={onBlur} error={errors.legalName?.message} editable={isOwner} autoCapitalize="words" />
        )}
      />
      <View className="flex-row gap-2">
        <View className="w-23">
          <SelectField label="Tipo" required value={taxIdType} editable={isOwner} error={errors.taxIdType?.message} onPress={() => setPicking("taxIdType")} />
        </View>
        <View className="min-w-0 flex-1">
          <Controller
            control={control}
            name="taxId"
            render={({ field: { onChange, onBlur, value } }) => (
              <Input label="Número" required value={value} onChangeText={onChange} onBlur={onBlur} error={errors.taxId?.message} editable={isOwner} keyboardType="number-pad" maxLength={10} />
            )}
          />
        </View>
        {taxIdType === "NIT" ? (
          <View className="w-16">
            <Controller
              control={control}
              name="taxIdDv"
              render={({ field: { onChange, onBlur, value } }) => (
                <Input label="DV" required value={value} onChangeText={onChange} onBlur={onBlur} error={errors.taxIdDv?.message} editable={isOwner} keyboardType="number-pad" maxLength={1} />
              )}
            />
          </View>
        ) : null}
      </View>
      {taxIdType === "NIT" ? (
        <Text variant="label" tone="muted" className="-mt-2">
          El DV es el dígito de verificación; solo para NIT.
        </Text>
      ) : null}
      <SelectField
        label="Régimen"
        required
        value={TAX_REGIMES.find((option) => option.value === taxRegime)?.label ?? null}
        editable={isOwner}
        error={errors.taxRegime?.message}
        onPress={() => setPicking("taxRegime")}
      />
      <Controller
        control={control}
        name="address"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Dirección" required value={value} onChangeText={onChange} onBlur={onBlur} error={errors.address?.message} editable={isOwner} />
        )}
      />
      <SelectField
        label="Municipio"
        required
        value={city ? `${city.name}, ${city.department}` : null}
        editable={isOwner}
        error={errors.cityCode?.message}
        onPress={() => setPicking("cityCode")}
      />
      <Controller
        control={control}
        name="phone"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Teléfono"
            colombianPhone
            placeholder="310 1234567"
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={errors.phone?.message}
            editable={isOwner}
            keyboardType="phone-pad"
            maxLength={14}
          />
        )}
      />
      <Controller
        control={control}
        name="email"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Correo"
            required
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={errors.email?.message}
            editable={isOwner}
            keyboardType="email-address"
            autoCapitalize="none"
            autoCorrect={false}
          />
        )}
      />

      <PickerSheet
        open={picking === "taxIdType"}
        title="Tipo de documento"
        selected={taxIdType}
        options={TAX_ID_TYPES.map((option) => ({ value: option.value, label: option.value === "NIT" ? "NIT" : "Cédula de ciudadanía (CC)" }))}
        onSelect={(value) => setValue("taxIdType", value as TaxIdType, { shouldValidate: true })}
        onClose={() => setPicking(null)}
      />
      <PickerSheet
        open={picking === "taxRegime"}
        title="Régimen"
        selected={taxRegime}
        options={TAX_REGIMES}
        onSelect={(value) => setValue("taxRegime", value, { shouldValidate: true })}
        onClose={() => setPicking(null)}
      />
      <PickerSheet
        open={picking === "cityCode"}
        title="Municipio"
        selected={cityCode}
        search={(text) => searchMunicipalities(text, 50).map((m) => ({ value: m.code, label: m.name, detail: m.department }))}
        searchHint="Escribe el nombre del municipio o del departamento."
        onSelect={(value) => setValue("cityCode", value, { shouldValidate: true })}
        onClose={() => setPicking(null)}
      />
    </FormScreen>
  );
}
