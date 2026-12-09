import { moneyInput, toUserMessage } from "@academy-platform/domain";
import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { router, useLocalSearchParams } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf, ProblemError } from "@/shared/api/problem-error";
import { applyFieldErrors } from "@/shared/errors/apply-field-errors";
import { FormScreen } from "@/shared/ui/form-screen";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { OptionField } from "@/shared/ui/select-field";
import { Text } from "@/shared/ui/text";

import { useChangeConcept, useConcepts, useCreateConcept, type BillingPeriod, type Concept, type ConceptCategory } from "../api";
import { CATEGORIES, PERIODS } from "../labels";
import { useBillingNotice } from "../notice";

const NO_CONNECTION = "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";

const schema = z.object({
  name: z.string().trim().min(1, "Escribe el nombre.").max(100, "Usa máximo 100 caracteres."),
  category: z.string().min(1, "Elige la categoría."),
  billingPeriod: z.string().min(1, "Elige cada cuánto se cobra."),
  defaultPrice: z.string().min(1, "Escribe el precio."),
});

type ConceptForm = z.infer<typeof schema>;

export function NewConceptScreen() {
  return <ConceptFormView />;
}

export function EditConceptScreen() {
  const { conceptId } = useLocalSearchParams<{ conceptId: string }>();
  const { data, isPending, error, refetch } = useConcepts();
  const concept = data?.find((item) => item.id === conceptId);
  if (concept) return <ConceptFormView concept={concept} />;
  return (
    <SafeAreaView className="flex-1 bg-background">
      {isPending ? <LoadingState /> : null}
      {isPending ? null : <ErrorState problem={error ? problemOf(error) : { code: "RESOURCE_NOT_FOUND" }} onRetry={() => void refetch()} />}
    </SafeAreaView>
  );
}

// Board 23c "Nuevo concepto", also used to edit one (HU-04.01). Prices are typed in pesos, without cents.
function ConceptFormView({ concept }: { concept?: Concept }) {
  const create = useCreateConcept();
  const change = useChangeConcept();
  const showNotice = useBillingNotice((state) => state.show);
  const [formError, setFormError] = useState<string | null>(null);
  const {
    control,
    handleSubmit,
    setError,
    formState: { errors, dirtyFields, isSubmitting },
  } = useForm<ConceptForm>({
    resolver: zodResolver(schema),
    defaultValues: {
      name: concept?.name ?? "",
      category: concept?.category ?? "",
      billingPeriod: concept?.billingPeriod ?? "",
      defaultPrice: concept ? moneyInput(String(Math.trunc(concept.defaultPrice))) : "",
    },
  });

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    const values = {
      name: form.name.trim(),
      category: form.category as ConceptCategory,
      billingPeriod: form.billingPeriod as BillingPeriod,
      defaultPrice: Number(form.defaultPrice.replace(/\./g, "")),
    };
    try {
      if (!concept) await create.mutateAsync(values);
      else {
        // Only what was touched, so a price saved with cents is not rounded by editing the name.
        const changes = Object.fromEntries(Object.entries(values).filter(([field]) => dirtyFields[field as keyof ConceptForm]));
        if (Object.keys(changes).length > 0) await change.mutateAsync({ conceptId: concept.id, ...changes });
      }
    } catch (failure) {
      if (!(failure instanceof ProblemError)) setFormError(NO_CONNECTION);
      else if (failure.problem?.errors) applyFieldErrors(failure.problem, setError);
      else setFormError(toUserMessage(failure.problem));
      return;
    }
    showNotice("Concepto guardado");
    router.back();
  });

  return (
    <FormScreen
      testID="concept-form-screen"
      title={concept ? "Editar concepto" : "Nuevo concepto"}
      submitLabel="Guardar concepto"
      submitting={isSubmitting}
      formError={formError}
      requiredNote
      onSubmit={() => void onSubmit()}
    >
      <Controller
        control={control}
        name="name"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Nombre" required value={value} onChangeText={onChange} onBlur={onBlur} error={errors.name?.message} autoCapitalize="sentences" maxLength={100} />
        )}
      />
      <Controller
        control={control}
        name="category"
        render={({ field: { onChange, value } }) => <OptionField label="Categoría" required options={CATEGORIES} value={value} onChange={onChange} error={errors.category?.message} />}
      />
      <Controller
        control={control}
        name="billingPeriod"
        render={({ field: { onChange, value } }) => <OptionField label="Se cobra" required options={PERIODS} value={value} onChange={onChange} error={errors.billingPeriod?.message} />}
      />
      <Text variant="label" tone="muted" className="-mt-3">
        Un cobro cada mes mientras el jugador esté activo. Con «Una vez» es un solo cobro.
      </Text>
      <Controller
        control={control}
        name="defaultPrice"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Precio" required prefix="$" value={value} onChangeText={(text) => onChange(moneyInput(text))} onBlur={onBlur} error={errors.defaultPrice?.message} keyboardType="number-pad" />
        )}
      />
    </FormScreen>
  );
}
