import { toUserMessage } from "@academy-platform/domain";
import { useState } from "react";
import { Pressable, View } from "react-native";
import { router } from "expo-router";

import { problemOf, ProblemError } from "@/shared/api/problem-error";
import { ActionsSheet, type SheetAction } from "@/shared/ui/actions-sheet";
import { Button, ButtonText } from "@/shared/ui/button";
import { ConfirmDialog } from "@/shared/ui/confirm-dialog";
import { ChevronIcon, ShirtIcon } from "@/shared/ui/icons";
import { InfoNote } from "@/shared/ui/info-note";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { namesText, validityText } from "../labels";
import { useBillingNotice } from "../notice";
import { useActivatePackage, useDeletePackage, usePackages, type Package } from "../packages-api";

const NO_CONNECTION = "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";

type Action = "edit" | "deactivate" | "activate" | "delete";

const includes = (item: Package) => namesText(item.items.map((line) => line.conceptName));

// Board 23d "Paquetes" and its actions, as on board 23b (HU-04.02).
export function PackagesTab({ onFailure }: { onFailure: (message: string | null) => void }) {
  const packages = usePackages();
  const activate = useActivatePackage();
  const remove = useDeletePackage();
  const [selected, setSelected] = useState<Package | null>(null);
  const [deleting, setDeleting] = useState<Package | null>(null);
  const showNotice = useBillingNotice((state) => state.show);

  const run = async (task: () => Promise<unknown>, done: string) => {
    onFailure(null);
    try {
      await task();
    } catch (error) {
      onFailure(error instanceof ProblemError ? toUserMessage(error.problem) : NO_CONNECTION);
      return;
    }
    showNotice(done);
  };

  const select = ({ action, item }: { action: Action; item: Package }) => {
    setSelected(null);
    if (action === "edit") router.push({ pathname: "/academy/packages/[packageId]", params: { packageId: item.id } });
    else if (action === "delete") setDeleting(item);
    else
      void run(
        () => activate.mutateAsync({ packageId: item.id, isActive: action === "activate" }),
        action === "activate" ? "Paquete activado" : "Paquete desactivado",
      );
  };

  const actions = (item: Package): SheetAction<{ action: Action; item: Package }>[] => [
    { title: "Editar", detail: "Vale para lo que se inscriba desde ahora", action: { action: "edit", item } },
    item.isActive
      ? { title: "Desactivar", detail: "No se podrá elegir; las inscripciones hechas no cambian", action: { action: "deactivate", item } }
      : { title: "Activar", detail: "Se podrá elegir otra vez", action: { action: "activate", item } },
    { title: "Borrar", detail: "Las inscripciones hechas conservan sus precios", danger: true, action: { action: "delete", item } },
  ];

  return (
    <>
      {packages.isPending ? <LoadingState /> : null}
      {packages.error ? <ErrorState problem={problemOf(packages.error)} onRetry={() => void packages.refetch()} /> : null}

      {packages.data?.length === 0 ? <EmptyState full icon={<ShirtIcon tone="primary" />} message="Aún no hay paquetes" /> : null}
      {packages.data?.map((item) => (
        <PackageRow key={item.id} item={item} onPress={() => setSelected(item)} />
      ))}
      {packages.data?.length ? <InfoNote className="mt-2">Cambiar un paquete no toca las inscripciones ya hechas.</InfoNote> : null}

      <View className="min-h-4 grow" />
      <Button onPress={() => router.push("/academy/packages/new")}>
        <ButtonText>Nuevo paquete</ButtonText>
      </Button>

      {selected ? (
        <ActionsSheet open title={selected.name} subtitle={includes(selected)} actions={actions(selected)} onSelect={select} onClose={() => setSelected(null)} />
      ) : null}
      <ConfirmDialog
        open={deleting !== null}
        title={deleting ? `¿Borrar «${deleting.name}»?` : ""}
        message="Dejará de aparecer en la lista y no se podrá elegir."
        confirmLabel="Borrar"
        danger
        onConfirm={() => {
          const item = deleting;
          setDeleting(null);
          if (item) void run(() => remove.mutateAsync(item.id), "Paquete borrado");
        }}
        onCancel={() => setDeleting(null)}
      />
    </>
  );
}

function PackageRow({ item, onPress }: { item: Package; onPress: () => void }) {
  const validity = validityText(item.validFrom, item.validTo);
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={`${item.name}, ${includes(item)}, ${validity}${item.isActive ? "" : ", inactivo"}. Ver acciones`}
      onPress={onPress}
      className="min-h-15 flex-row items-center gap-2.5 border-b border-surface py-2 active:opacity-60"
    >
      <View className="min-w-0 flex-1 gap-0.5">
        <Text variant="name">{item.name}</Text>
        <Text variant="label" tone="muted">
          {includes(item)}
        </Text>
        <Text variant="label" tone="muted">
          {validity}
        </Text>
      </View>
      {item.isActive ? null : (
        <View className="rounded-full bg-surface px-3 py-0.5">
          <Text variant="label" className="font-bold text-text-muted">
            Inactivo
          </Text>
        </View>
      )}
      <ChevronIcon tone="textMuted" size={18} />
    </Pressable>
  );
}
