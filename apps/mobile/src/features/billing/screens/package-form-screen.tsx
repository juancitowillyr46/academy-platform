import { moneyText, toUserMessage } from "@academy-platform/domain";
import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { Pressable, View } from "react-native";
import { router, useLocalSearchParams } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { problemOf, ProblemError } from "@/shared/api/problem-error";
import { DateField } from "@/shared/ui/date-field";
import { FormScreen } from "@/shared/ui/form-screen";
import { ChevronIcon } from "@/shared/ui/icons";
import { InfoNote } from "@/shared/ui/info-note";
import { Input } from "@/shared/ui/input";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useConcepts } from "../api";
import { itemDetail } from "../labels";
import { useBillingNotice } from "../notice";
import { useCreatePackage, usePackages, useReplacePackage, type Package, type PackageItem } from "../packages-api";
import { PackageItemSheet } from "./package-item-sheet";

const NO_CONNECTION = "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";

const schema = z
  .object({
    name: z.string().trim().min(1, "Escribe el nombre.").max(100, "Usa máximo 100 caracteres."),
    description: z.string().trim().max(500, "Usa máximo 500 caracteres."),
    validFrom: z.string().nullable(),
    validTo: z.string().nullable(),
  })
  .refine((form) => !form.validFrom || !form.validTo || form.validTo >= form.validFrom, { path: ["validTo"], message: "No puede ser antes de «Desde»." });

type PackageForm = z.infer<typeof schema>;

export function NewPackageScreen() {
  return <PackageFormView />;
}

export function EditPackageScreen() {
  const { packageId } = useLocalSearchParams<{ packageId: string }>();
  const { data, isPending, error, refetch } = usePackages();
  const found = data?.find((item) => item.id === packageId);
  if (found) return <PackageFormView existing={found} />;
  return (
    <SafeAreaView className="flex-1 bg-background">
      {isPending ? <LoadingState /> : null}
      {isPending ? null : <ErrorState problem={error ? problemOf(error) : { code: "RESOURCE_NOT_FOUND" }} onRetry={() => void refetch()} />}
    </SafeAreaView>
  );
}

// Board 23e "Nuevo paquete", also used to edit one (HU-04.02).
function PackageFormView({ existing }: { existing?: Package }) {
  const concepts = useConcepts();
  const create = useCreatePackage();
  const replace = useReplacePackage();
  const showNotice = useBillingNotice((state) => state.show);
  const [items, setItems] = useState<PackageItem[]>(existing?.items ?? []);
  // The item whose sheet is open: its concept id, "" to add one, or null when closed.
  const [editing, setEditing] = useState<string | null>(null);
  const [itemsError, setItemsError] = useState<string | null>(null);
  const [formError, setFormError] = useState<string | null>(null);
  const {
    control,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<PackageForm>({
    resolver: zodResolver(schema),
    defaultValues: {
      name: existing?.name ?? "",
      description: existing?.description ?? "",
      validFrom: existing?.validFrom ?? null,
      validTo: existing?.validTo ?? null,
    },
  });

  const current = items.find((item) => item.conceptId === editing) ?? null;
  // The concept of an item stays in its list even if it was deactivated meanwhile.
  const choices = (concepts.data ?? []).filter(
    (concept) => concept.id === current?.conceptId || (concept.isActive && !items.some((item) => item.conceptId === concept.id)),
  );

  const add = () => {
    if (choices.length === 0) {
      setItemsError(concepts.data?.some((concept) => concept.isActive) ? "Ya agregaste todos los conceptos activos." : "Primero crea un concepto.");
      return;
    }
    setItemsError(null);
    setEditing("");
  };

  const saveItem = (saved: PackageItem) => {
    setItems((list) => (current ? list.map((item) => (item.conceptId === current.conceptId ? saved : item)) : [...list, saved]));
    setItemsError(null);
    setEditing(null);
  };

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    if (items.length === 0) {
      setItemsError("Agrega al menos un concepto.");
      return;
    }
    const input = {
      name: form.name.trim(),
      description: form.description.trim() || null,
      validFrom: form.validFrom,
      validTo: form.validTo,
      items: items.map(({ conceptId, price, promoMonths, quantity }) => ({ conceptId, price, promoMonths, quantity })),
    };
    try {
      if (existing) await replace.mutateAsync({ packageId: existing.id, ...input });
      else await create.mutateAsync(input);
    } catch (failure) {
      // The form already checks each field, so what is left is about the whole package: show the first message.
      if (!(failure instanceof ProblemError)) setFormError(NO_CONNECTION);
      else setFormError(Object.values(failure.problem?.errors ?? {})[0]?.[0] ?? toUserMessage(failure.problem));
      return;
    }
    showNotice("Paquete guardado");
    router.back();
  });

  return (
    <FormScreen
      testID="package-form-screen"
      title={existing ? "Editar paquete" : "Nuevo paquete"}
      submitLabel="Guardar paquete"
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
        name="description"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input label="Descripción" value={value} onChangeText={onChange} onBlur={onBlur} error={errors.description?.message} autoCapitalize="sentences" maxLength={500} />
        )}
      />

      <Text variant="section" accessibilityRole="header" className="-mb-2">
        Disponible para inscribir
      </Text>
      <View className="flex-row gap-2.5">
        <View className="flex-1">
          <Controller
            control={control}
            name="validFrom"
            render={({ field: { onChange, value } }) => <DateField label="Desde" value={value} onChange={onChange} onClear={() => onChange(null)} />}
          />
        </View>
        <View className="flex-1">
          <Controller
            control={control}
            name="validTo"
            render={({ field: { onChange, value } }) => <DateField label="Hasta" value={value} onChange={onChange} onClear={() => onChange(null)} error={errors.validTo?.message} />}
          />
        </View>
      </View>
      <InfoNote className="-mt-2">Vacío: disponible siempre. No cambia cuándo se cobra.</InfoNote>

      <View>
        <View className="min-h-11 flex-row items-center gap-2.5">
          <Text variant="section" accessibilityRole="header" className="flex-1">
            Incluye
          </Text>
          <Pressable accessibilityRole="button" accessibilityLabel="Agregar concepto" onPress={add} className="min-h-11 justify-center px-1 active:opacity-60">
            <Text className="font-bold text-primary">Agregar</Text>
          </Pressable>
        </View>
        {items.map((item) => (
          <ItemRow key={item.conceptId} item={item} onPress={() => setEditing(item.conceptId)} />
        ))}
        {itemsError ? (
          <Text variant="label" role="alert" className="text-danger">
            {itemsError}
          </Text>
        ) : null}
      </View>

      {editing !== null ? (
        <PackageItemSheet
          item={current}
          concepts={choices}
          onSave={saveItem}
          onRemove={() => {
            setItems((list) => list.filter((item) => item.conceptId !== editing));
            setEditing(null);
          }}
          onClose={() => setEditing(null)}
        />
      ) : null}
    </FormScreen>
  );
}

function ItemRow({ item, onPress }: { item: PackageItem; onPress: () => void }) {
  const price = moneyText(item.price ?? item.listPrice);
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={`${item.conceptName}, ${price}, ${itemDetail(item)}. Cambiar`}
      onPress={onPress}
      className="min-h-15 flex-row items-center gap-2.5 border-b border-surface py-2 active:opacity-60"
    >
      <View className="min-w-0 flex-1 gap-0.5">
        <Text variant="name">{item.conceptName}</Text>
        <Text variant="label" tone="muted">
          {itemDetail(item)}
        </Text>
      </View>
      <View className="items-end">
        <Text>{price}</Text>
        {item.billingPeriod === "MONTHLY" ? (
          <Text variant="label" tone="muted">
            cada mes
          </Text>
        ) : null}
      </View>
      <ChevronIcon tone="textMuted" size={18} />
    </Pressable>
  );
}
