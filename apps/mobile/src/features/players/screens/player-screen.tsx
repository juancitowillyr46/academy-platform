import { useEffect, useState } from "react";
import { Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { toUserMessage } from "@academy-platform/domain";

import { problemOf, ProblemError } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { ConfirmDialog } from "@/shared/ui/confirm-dialog";
import { BackIcon, MoreIcon } from "@/shared/ui/icons";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useDeletePlayer, useMakePrimary, usePlayer, useUnlinkGuardian } from "../api";
import { GuardianRow } from "../components/guardian-row";
import { PlayerActionsSheet, type PlayerAction } from "../components/player-actions-sheet";
import { StatusTag } from "../components/player-row";
import { ageText, dateText, DOCUMENT_LABELS, label, STATUS_LABELS } from "../labels";
import { usePlayerNotice } from "../notice";

const NOTICE_MS = 4000;

// Player file (board 5): player data, then guardians. What is owed arrives with EP-05.
export function PlayerScreen({ playerId }: { playerId: string }) {
  const role = useActiveTenant((state) => state.tenant?.role);
  const { data: player, isPending, error, refetch } = usePlayer(playerId);
  const makePrimary = useMakePrimary();
  const unlink = useUnlinkGuardian();
  const deletePlayer = useDeletePlayer();
  const [menuOpen, setMenuOpen] = useState(false);
  const [confirming, setConfirming] = useState<PlayerAction | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);

  const canManage = role === "OWNER" || role === "ADMIN";
  const canAddGuardian = canManage || role === "STAFF";

  // "Datos corregidos" after a form saves: shown once, for a few seconds.
  const notice = usePlayerNotice((state) => (state.notice?.playerId === playerId ? state.notice.text : null));
  const clearNotice = usePlayerNotice((state) => state.clear);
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
    setMenuOpen(false);
    if (action.kind === "correct") {
      router.push(`/players/${playerId}/edit`);
      return;
    }
    // Making another guardian primary changes nothing irreversible: no confirmation.
    if (action.kind === "makePrimary") run(action);
    else setConfirming(action);
  };

  return (
    <SafeAreaView testID="player-screen" edges={["top"]} className="flex-1 bg-background">
      <View className="h-14 flex-row items-center justify-between px-3">
        <Pressable accessibilityRole="button" accessibilityLabel="Volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
          <BackIcon />
        </Pressable>
        {canManage && player ? (
          <Pressable accessibilityRole="button" accessibilityLabel="Más" onPress={() => setMenuOpen(true)} className="h-11 min-w-11 flex-row items-center justify-center gap-1 px-2 active:opacity-60">
            <MoreIcon tone="primary" />
          </Pressable>
        ) : null}
      </View>

      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}

      {player ? (
        <ScrollView contentContainerClassName="gap-6 px-5 pb-10">
          <View className="gap-2">
            <Text variant="title">{player.fullName}</Text>
            <View className="flex-row items-center gap-2">
              <StatusTag status={player.status} />
              {ageText(player.age) ? <Text tone="muted">{ageText(player.age)}</Text> : null}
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

          <Section title="Datos del jugador">
            {player.documentNumber ? (
              <DataRow name="Documento" value={`${label(DOCUMENT_LABELS, player.documentType)} ${player.documentNumber}`} />
            ) : null}
            {dateText(player.birthDate) ? <DataRow name="Nacimiento" value={dateText(player.birthDate)!} /> : null}
            <DataRow name="Estado" value={label(STATUS_LABELS, player.status)} />
          </Section>

          <Section
            title="Acudientes"
            plain
            action={canAddGuardian ? { label: "Agregar", onPress: () => router.push(`/players/${playerId}/guardians/new`) } : undefined}
          >
            {player.guardians.length === 0 ? <Text tone="muted">Sin acudientes.</Text> : null}
            {player.guardians.map((guardian) => (
              <GuardianRow key={guardian.id} guardian={guardian} />
            ))}
          </Section>
        </ScrollView>
      ) : null}

      {player ? (
        <PlayerActionsSheet
          open={menuOpen}
          playerName={player.fullName}
          subtitle={[label(STATUS_LABELS, player.status), ageText(player.age)].filter(Boolean).join(", ")}
          guardians={player.guardians}
          onSelect={select}
          onClose={() => setMenuOpen(false)}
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

interface SectionProps {
  title: string;
  plain?: boolean;
  action?: { label: string; onPress: () => void };
  children: React.ReactNode;
}

function Section({ title, plain = false, action, children }: SectionProps) {
  return (
    <View className="gap-2">
      <View className="flex-row items-center justify-between">
        <Text variant="section" accessibilityRole="header">
          {title}
        </Text>
        {action ? (
          <Pressable accessibilityRole="button" accessibilityLabel={`${action.label} acudiente`} onPress={action.onPress} className="min-h-11 justify-center px-2 active:opacity-60">
            <Text variant="name" className="text-primary">
              {action.label}
            </Text>
          </Pressable>
        ) : null}
      </View>
      {/* Guardians sit on the background: their call and WhatsApp circles are `surface` (6.5). */}
      {plain ? <View>{children}</View> : <View className="rounded-block bg-surface px-4 py-2">{children}</View>}
    </View>
  );
}

function DataRow({ name, value }: { name: string; value: string }) {
  return (
    <View className="min-h-11 flex-row items-center justify-between gap-3 py-2">
      <Text tone="muted">{name}</Text>
      <Text variant="name" className="shrink text-right">
        {value}
      </Text>
    </View>
  );
}
