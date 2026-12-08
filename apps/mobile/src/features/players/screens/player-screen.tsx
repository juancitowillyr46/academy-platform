import { useEffect, useState } from "react";
import { Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { birthDateText, dayText, documentText, phoneText, toUserMessage } from "@academy-platform/domain";

import { problemOf, ProblemError } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { ActionsSheet } from "@/shared/ui/actions-sheet";
import { ConfirmDialog } from "@/shared/ui/confirm-dialog";
import { BackIcon, EditIcon, PersonIcon, PlayersIcon, ShirtIcon } from "@/shared/ui/icons";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { SectionTitle } from "@/shared/ui/section-title";
import { Text } from "@/shared/ui/text";

import { useDeletePlayer, useMakePrimary, usePlayer, useUnlinkGuardian } from "../api";
import { ConsentSheet } from "../components/consent-sheet";
import { DataCell } from "../components/data-cell";
import { GuardianRow } from "../components/guardian-row";
import { guardianActions, playerActions, type PlayerAction, type SheetAction } from "../components/player-actions";
import { StatusTag } from "../components/player-row";
import { ageText, DOCUMENT_LABELS, FOOT_LABELS, GENDER_LABELS, label, POSITION_LABELS, RELATIONSHIP_LABELS, type PlayerGuardian } from "../labels";
import { usePlayerNotice } from "../notice";

const NOTICE_MS = 4000;

interface OpenSheet {
  title: string;
  subtitle: string;
  actions: SheetAction[];
}

// Player file (board 5): initials, name, status and age; personal data and player data in two columns, each with "Editar"
// for OWNER and ADMIN (HU-02.19), then guardians. What is owed arrives with EP-05.
export function PlayerScreen({ playerId }: { playerId: string }) {
  const role = useActiveTenant((state) => state.tenant?.role);
  const { data: player, isPending, error, refetch } = usePlayer(playerId);
  const makePrimary = useMakePrimary();
  const unlink = useUnlinkGuardian();
  const deletePlayer = useDeletePlayer();
  const [sheet, setSheet] = useState<OpenSheet | null>(null);
  const [confirming, setConfirming] = useState<PlayerAction | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);

  const canManage = role === "OWNER" || role === "ADMIN";
  const canAddGuardian = canManage || role === "STAFF";

  // "Datos guardados" after a form saves: shown once, for a few seconds.
  const notice = usePlayerNotice((state) => (state.notice?.playerId === playerId ? state.notice.text : null));
  const clearNotice = usePlayerNotice((state) => state.clear);
  const showNotice = usePlayerNotice((state) => state.show);
  const [consentOpen, setConsentOpen] = useState(false);
  useEffect(() => {
    if (!notice) return;
    const timer = setTimeout(clearNotice, NOTICE_MS);
    return () => clearTimeout(timer);
  }, [notice, clearNotice]);

  const run = (action: PlayerAction) => {
    setActionError(null);
    const onError = (failure: Error) =>
      setActionError(failure instanceof ProblemError ? toUserMessage(failure.problem) : "No pudimos conectarnos. Revisa tu conexión.");
    if (action.kind === "makePrimary") makePrimary.mutate({ playerId, guardianId: action.guardian.id }, { onError });
    if (action.kind === "unlink") unlink.mutate({ playerId, guardianId: action.guardian.id }, { onError });
    if (action.kind === "delete") deletePlayer.mutate({ playerId }, { onError, onSuccess: () => router.back() });
  };

  const select = (action: PlayerAction) => {
    setSheet(null);
    // Making another guardian primary changes nothing irreversible: no confirmation.
    if (action.kind === "viewGuardian") router.push(`/guardians/${action.guardian.id}`);
    else if (action.kind === "makePrimary") run(action);
    else setConfirming(action);
  };

  const openGuardian = (guardian: PlayerGuardian, guardians: PlayerGuardian[]) => {
    // Every role sees "Ver ficha"; OWNER and ADMIN also manage a guardian who is not the primary (board 7b, HU-02.14).
    const actions = guardianActions(guardian, guardians, canManage);
    return () => setSheet({ title: guardian.fullName, subtitle: label(RELATIONSHIP_LABELS, guardian.relationship), actions });
  };

  return (
    <SafeAreaView testID="player-screen" edges={["top"]} className="flex-1 bg-background">
      <View className="h-14 flex-row items-center justify-between px-3">
        <Pressable accessibilityRole="button" accessibilityLabel="Volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
          <BackIcon />
        </Pressable>
        {canManage && player ? (
          <Pressable
            accessibilityRole="button"
            accessibilityLabel={`Más acciones para ${player.fullName}`}
            onPress={() => setSheet({ title: player.fullName, subtitle: ageText(player.age) ?? "", actions: playerActions(player.fullName) })}
            className="min-h-11 justify-center rounded-full bg-surface px-4 active:opacity-60"
          >
            <Text variant="label" className="font-bold">
              Más
            </Text>
          </Pressable>
        ) : null}
      </View>

      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}

      {player ? (
        <ScrollView contentContainerClassName="gap-6 px-5 pb-10">
          <View className="flex-row items-center gap-4">
            <View aria-hidden className="h-14 w-14 items-center justify-center rounded-full bg-primary-soft">
              <Text variant="section" className="text-primary">
                {initials(player.fullName)}
              </Text>
            </View>
            <View className="flex-1 gap-1">
              <Text variant="title">{player.fullName}</Text>
              <View className="flex-row items-center gap-2">
                <StatusTag status={player.status} />
                {ageText(player.age) ? <Text tone="muted">{ageText(player.age)}</Text> : null}
              </View>
            </View>
          </View>

          {notice ? (
            <View role="status" className="rounded-field bg-primary-soft px-4 py-3">
              <Text variant="name" className="text-primary">
                {notice}
              </Text>
            </View>
          ) : null}

          {actionError ? (
            <View className="rounded-field bg-danger-soft px-4 py-3">
              <Text className="text-danger">{actionError}</Text>
            </View>
          ) : null}

          <Section
            title="Datos personales"
            icon={<PersonIcon tone="primary" size={18} />}
            action={canManage ? <EditLink label="Editar datos personales" onPress={() => router.push(`/players/${playerId}/edit`)} /> : undefined}
          >
            <View className="flex-row flex-wrap gap-y-4">
              {/* VIEWER does not receive the document, the gender or the contact: those cells are not shown (HU-02.08, HU-02.13, HU-02.20). */}
              {role !== "VIEWER" ? (
                <DataCell name="Documento" value={player.documentNumber ? `${label(DOCUMENT_LABELS, player.documentType)} ${documentText(player.documentType, player.documentNumber)}` : null} />
              ) : null}
              <DataCell name="Fecha de nacimiento" value={player.birthDate ? birthDateText(player.birthDate) : null} />
              {role !== "VIEWER" ? (
                <>
                  <DataCell name="Género" value={player.gender ? label(GENDER_LABELS, player.gender) : null} />
                  <DataCell name="Celular" value={phoneText(player.phone)} />
                  <DataCell name="Correo" value={player.email} />
                </>
              ) : null}
            </View>
          </Section>

          <Section
            title="Datos del jugador"
            icon={<ShirtIcon tone="primary" size={18} />}
            action={canManage ? <EditLink label="Editar datos del jugador" onPress={() => router.push(`/players/${playerId}/player-data`)} /> : undefined}
          >
            <View className="flex-row flex-wrap gap-y-4">
              <DataCell name="Posición" value={player.primaryPosition ? label(POSITION_LABELS, player.primaryPosition) : null} />
              <DataCell name="Pie dominante" value={player.dominantFoot ? label(FOOT_LABELS, player.dominantFoot) : null} />
              {/* The league card is personal data: not shown to VIEWER (HU-02.20). */}
              {role !== "VIEWER" ? <DataCell name="Carné de la liga" value={player.leagueCardNumber} /> : null}
              <DataCell name="En la academia desde" value={player.joinedAt ? dayText(player.joinedAt) : null} />
              {/* Data consent (HU-02.21): plain "Sí" or "No"; VIEWER cannot read consents (null) and does not see the row. */}
              {player.hasActiveConsent !== null && player.hasActiveConsent !== undefined ? (
                <View className="w-full flex-row items-center">
                  <View className="flex-1">
                    <DataCell wide name="Autorización de datos" value={player.hasActiveConsent ? "Sí" : "No"} />
                  </View>
                  {!player.hasActiveConsent && canAddGuardian && player.guardians.length > 0 ? (
                    <Pressable
                      accessibilityRole="button"
                      accessibilityLabel={`Registrar la autorización de datos de ${player.firstName.split(" ")[0]}`}
                      onPress={() => setConsentOpen(true)}
                      className="h-11 w-11 items-center justify-center rounded-full bg-primary-soft active:opacity-70"
                    >
                      <EditIcon tone="primary" size={20} />
                    </Pressable>
                  ) : null}
                </View>
              ) : null}
            </View>
          </Section>

          <Section
            title="Acudientes"
            icon={<PlayersIcon tone="primary" size={18} />}
            action={
              canAddGuardian ? (
                <Pressable
                  accessibilityRole="button"
                  accessibilityLabel="Agregar acudiente"
                  onPress={() => router.push(`/players/${playerId}/guardians/new`)}
                  className="min-h-11 justify-center px-2 active:opacity-60"
                >
                  <Text variant="name" className="text-primary">
                    Agregar
                  </Text>
                </Pressable>
              ) : undefined
            }
          >
            {player.guardians.length === 0 ? <EmptyState icon={<PlayersIcon tone="primary" />} message="Este jugador no tiene acudientes" /> : null}
            {player.guardians.map((guardian) => (
              <GuardianRow key={guardian.id} guardian={guardian} onPress={openGuardian(guardian, player.guardians)} />
            ))}
          </Section>
        </ScrollView>
      ) : null}

      <ActionsSheet
        open={sheet !== null}
        title={sheet?.title ?? ""}
        subtitle={sheet?.subtitle ?? ""}
        actions={sheet?.actions ?? []}
        onSelect={select}
        onClose={() => setSheet(null)}
      />

      {player && consentOpen ? (
        <ConsentSheet
          open
          playerId={playerId}
          firstName={player.firstName.split(" ")[0]}
          guardians={player.guardians}
          onClose={() => setConsentOpen(false)}
          onDone={() => {
            setConsentOpen(false);
            showNotice(playerId, "Autorización registrada");
          }}
        />
      ) : null}

      <ConfirmDialog
        open={confirming?.kind === "unlink"}
        title={confirming?.kind === "unlink" ? `¿Quitar a ${confirming.guardian.fullName} como acudiente?` : ""}
        message={`Deja de ser acudiente de ${player?.fullName ?? "este jugador"}. Sus datos siguen registrados en la academia.`}
        confirmLabel="Quitar"
        danger
        onConfirm={() => {
          if (confirming) run(confirming);
          setConfirming(null);
        }}
        onCancel={() => setConfirming(null)}
      />
      <ConfirmDialog
        open={confirming?.kind === "delete"}
        title={`¿Borrar a ${player?.fullName ?? "este jugador"}?`}
        message="Se borra el jugador y los acudientes que queden sin jugadores. Úsalo solo si se registró por error."
        confirmLabel="Borrar"
        danger
        onConfirm={() => {
          if (confirming) run(confirming);
          setConfirming(null);
        }}
        onCancel={() => setConfirming(null)}
      />
    </SafeAreaView>
  );
}

function Section({ title, icon, action, children }: { title: string; icon: React.ReactNode; action?: React.ReactNode; children: React.ReactNode }) {
  return (
    <View className="gap-3">
      <SectionTitle icon={icon} title={title} action={action} />
      {children}
    </View>
  );
}

/** "Editar" of a section of the file (OWNER and ADMIN). */
function EditLink({ label: accessibilityLabel, onPress }: { label: string; onPress: () => void }) {
  return (
    <Pressable accessibilityRole="button" accessibilityLabel={accessibilityLabel} onPress={onPress} className="min-h-11 justify-center px-2 active:opacity-60">
      <Text variant="name" className="text-primary">
        Editar
      </Text>
    </Pressable>
  );
}

function initials(name: string): string {
  return name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((word) => word[0]!.toUpperCase())
    .join("");
}
