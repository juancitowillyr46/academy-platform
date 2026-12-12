import { moneyText, toUserMessage } from "@academy-platform/domain";
import { useEffect, useState } from "react";
import { Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf, ProblemError } from "@/shared/api/problem-error";
import { ActionsSheet, type SheetAction } from "@/shared/ui/actions-sheet";
import { Button, ButtonText } from "@/shared/ui/button";
import { ConfirmDialog } from "@/shared/ui/confirm-dialog";
import { BackIcon, ChevronIcon, ShirtIcon } from "@/shared/ui/icons";
import { InfoNote } from "@/shared/ui/info-note";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useChangeConcept, useConcepts, useDeleteConcept, type Concept } from "../api";
import { categoryLabel, periodText, priceText } from "../labels";
import { useBillingNotice } from "../notice";
import { PackagesTab } from "./packages-tab";

const NO_CONNECTION = "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";

type Action = "edit" | "deactivate" | "activate" | "delete";

const TABS = [
  { value: "concepts", label: "Conceptos" },
  { value: "packages", label: "Paquetes" },
] as const;

// Board 23 "Conceptos y paquetes" and its action sheet 23b (HU-04.01); the "Paquetes" tab is board 23d (HU-04.02).
export function ConceptsScreen() {
  const [tab, setTab] = useState<(typeof TABS)[number]["value"]>("concepts");
  const concepts = useConcepts();
  const change = useChangeConcept();
  const remove = useDeleteConcept();
  const [selected, setSelected] = useState<Concept | null>(null);
  const [deleting, setDeleting] = useState<Concept | null>(null);
  const [failure, setFailure] = useState<string | null>(null);
  const notice = useBillingNotice((state) => state.notice);
  const clearNotice = useBillingNotice((state) => state.clear);
  const showNotice = useBillingNotice((state) => state.show);

  useEffect(() => {
    if (!notice) return;
    const timer = setTimeout(clearNotice, 4000);
    return () => clearTimeout(timer);
  }, [notice, clearNotice]);

  const run = async (task: () => Promise<unknown>, done: string) => {
    setFailure(null);
    try {
      await task();
    } catch (error) {
      setFailure(error instanceof ProblemError ? toUserMessage(error.problem) : NO_CONNECTION);
      return;
    }
    showNotice(done);
  };

  const select = ({ action, concept }: { action: Action; concept: Concept }) => {
    setSelected(null);
    if (action === "edit") router.push({ pathname: "/academy/concepts/[conceptId]", params: { conceptId: concept.id } });
    else if (action === "delete") setDeleting(concept);
    else
      void run(
        () => change.mutateAsync({ conceptId: concept.id, isActive: action === "activate" }),
        action === "activate" ? "Concepto activado" : "Concepto desactivado",
      );
  };

  const actions = (concept: Concept): SheetAction<{ action: Action; concept: Concept }>[] => [
    { title: "Editar", detail: "El nuevo precio vale para lo que se inscriba desde ahora", action: { action: "edit", concept } },
    concept.isActive
      ? { title: "Desactivar", detail: "No se podrá elegir; lo ya cobrado no cambia", action: { action: "deactivate", concept } }
      : { title: "Activar", detail: "Se podrá elegir otra vez", action: { action: "activate", concept } },
    { title: "Borrar", detail: "Solo si no está en ningún paquete", danger: true, action: { action: "delete", concept } },
  ];

  return (
    <SafeAreaView testID="concepts-screen" className="flex-1 bg-background">
      <View className="h-14 flex-row items-center px-3">
        <Pressable accessibilityRole="button" accessibilityLabel="Volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
          <BackIcon size={24} />
        </Pressable>
      </View>
      <ScrollView contentContainerClassName="grow gap-2 px-5 pb-6">
        <Text variant="title" accessibilityRole="header" className="mb-2">
          Conceptos y paquetes
        </Text>

        <View role="tablist" className="mb-1 flex-row gap-2">
          {TABS.map((item) => (
            <Pressable
              key={item.value}
              accessibilityRole="tab"
              accessibilityState={{ selected: tab === item.value }}
              onPress={() => {
                setFailure(null);
                setTab(item.value);
              }}
              className={`h-10 flex-1 items-center justify-center rounded-full active:opacity-60 ${tab === item.value ? "bg-primary-soft" : "bg-surface"}`}
            >
              <Text className={`font-bold ${tab === item.value ? "text-primary" : "text-text-muted"}`}>{item.label}</Text>
            </Pressable>
          ))}
        </View>

        {notice ? (
          <View role="status" className="rounded-field bg-primary-soft px-4 py-3">
            <Text className="text-primary">{notice}</Text>
          </View>
        ) : null}
        {failure ? (
          <View role="alert" className="rounded-field bg-danger-soft px-4 py-3">
            <Text className="text-danger">{failure}</Text>
          </View>
        ) : null}

        {tab === "packages" ? <PackagesTab onFailure={setFailure} /> : null}
        {tab === "concepts" ? (
          <>
            {concepts.isPending ? <LoadingState /> : null}
            {concepts.error ? <ErrorState problem={problemOf(concepts.error)} onRetry={() => void concepts.refetch()} /> : null}

            {concepts.data?.length === 0 ? <EmptyState full icon={<ShirtIcon tone="primary" />} message="Aún no hay conceptos" /> : null}
            {concepts.data?.map((concept) => (
              <ConceptRow key={concept.id} concept={concept} onPress={() => setSelected(concept)} />
            ))}
            {concepts.data?.length ? <InfoNote className="mt-2">Cambiar un precio no toca los cobros ya hechos.</InfoNote> : null}

            <View className="min-h-4 grow" />
            <Button onPress={() => router.push("/academy/concepts/new")}>
              <ButtonText>Nuevo concepto</ButtonText>
            </Button>
          </>
        ) : null}
      </ScrollView>

      {selected ? (
        <ActionsSheet open title={selected.name} subtitle={priceText(selected)} actions={actions(selected)} onSelect={select} onClose={() => setSelected(null)} />
      ) : null}
      <ConfirmDialog
        open={deleting !== null}
        title={deleting ? `¿Borrar «${deleting.name}»?` : ""}
        message="Dejará de aparecer en la lista y no se podrá elegir."
        confirmLabel="Borrar"
        danger
        onConfirm={() => {
          const concept = deleting;
          setDeleting(null);
          if (concept) void run(() => remove.mutateAsync(concept.id), "Concepto borrado");
        }}
        onCancel={() => setDeleting(null)}
      />
    </SafeAreaView>
  );
}

function ConceptRow({ concept, onPress }: { concept: Concept; onPress: () => void }) {
  const category = categoryLabel(concept.category);
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={`${concept.name}, ${category}, ${priceText(concept)}${concept.isActive ? "" : ", inactivo"}. Ver acciones`}
      onPress={onPress}
      className="min-h-15 flex-row items-center gap-2.5 border-b border-surface py-2 active:opacity-60"
    >
      <View className="min-w-0 flex-1 gap-0.5">
        <Text variant="name">{concept.name}</Text>
        <Text variant="label" tone="muted">
          {category}
        </Text>
      </View>
      {concept.isActive ? null : (
        <View className="rounded-full bg-surface px-3 py-0.5">
          <Text variant="label" className="font-bold text-text-muted">
            Inactivo
          </Text>
        </View>
      )}
      <View className="items-end">
        <Text>{moneyText(concept.defaultPrice)}</Text>
        <Text variant="label" tone="muted">
          {periodText(concept.billingPeriod)}
        </Text>
      </View>
      <ChevronIcon tone="textMuted" size={18} />
    </Pressable>
  );
}
