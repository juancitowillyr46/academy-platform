import { roleLabel, shortDate, toUserMessage } from "@academy-platform/domain";
import { useEffect, useState } from "react";
import { Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf, ProblemError } from "@/shared/api/problem-error";
import { useSession } from "@/shared/auth/session";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { ActionsSheet, type SheetAction } from "@/shared/ui/actions-sheet";
import { Button, ButtonText } from "@/shared/ui/button";
import { ConfirmDialog } from "@/shared/ui/confirm-dialog";
import { BackIcon, ChatIcon, ChevronIcon, MailIcon, PlayersIcon } from "@/shared/ui/icons";
import { InfoNote } from "@/shared/ui/info-note";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { SectionTitle } from "@/shared/ui/section-title";
import { Text } from "@/shared/ui/text";

import { useChangeMemberStatus, useInvitations, useMembers, useRevokeInvitation, type Invitation, type Member, type MemberStatus } from "../api";
import { firstName, initials, memberName, plural } from "../labels";
import { useAcademyNotice } from "../notice";

const NO_CONNECTION = "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";

// Board 21 "Miembros" and its action sheet 21b (HU-01.11). Rows have no buttons: the owner taps another member
// to disable or reactivate them; the owner or admin taps a pending invitation to cancel it (HU-01.06). The OWNER
// invitation has no actions: only the platform cancels or renews it.
export function MembersScreen() {
  const isOwner = useActiveTenant((state) => state.tenant?.role === "OWNER");
  const { session } = useSession();
  const myEmail = session?.user.email?.toLowerCase();
  const members = useMembers();
  const invitations = useInvitations();
  const changeStatus = useChangeMemberStatus();
  const revoke = useRevokeInvitation();
  const [selected, setSelected] = useState<Member | null>(null);
  const [confirming, setConfirming] = useState<Member | null>(null);
  const [selectedInvitation, setSelectedInvitation] = useState<Invitation | null>(null);
  const [revoking, setRevoking] = useState<Invitation | null>(null);
  const [failure, setFailure] = useState<string | null>(null);
  const notice = useAcademyNotice((state) => state.notice);
  const clearNotice = useAcademyNotice((state) => state.clear);
  const showNotice = useAcademyNotice((state) => state.show);

  // The notice after an action ("Invitación enviada", "Se deshabilitó a…"): shown once, for a few seconds.
  useEffect(() => {
    if (!notice) return;
    const timer = setTimeout(clearNotice, 4000);
    return () => clearTimeout(timer);
  }, [notice, clearNotice]);

  const isMe = (member: Member) => !!myEmail && member.email?.toLowerCase() === myEmail;
  const hasActions = (member: Member) => isOwner && !isMe(member);

  const change = async (member: Member, status: MemberStatus) => {
    setFailure(null);
    try {
      await changeStatus.mutateAsync({ memberId: member.id, status });
    } catch (error) {
      setFailure(error instanceof ProblemError ? toUserMessage(error.problem) : NO_CONNECTION);
      return;
    }
    showNotice(status === "DISABLED" ? `Se deshabilitó a ${firstName(member)}` : `Se reactivó a ${firstName(member)}`);
  };

  const cancelInvitation = async (invitation: Invitation) => {
    setFailure(null);
    try {
      await revoke.mutateAsync(invitation.id);
    } catch (error) {
      setFailure(error instanceof ProblemError ? toUserMessage(error.problem) : NO_CONNECTION);
      return;
    }
    showNotice("Invitación cancelada");
  };

  const select = (action: { status: MemberStatus; member: Member }) => {
    setSelected(null);
    if (action.status === "DISABLED") setConfirming(action.member);
    else void change(action.member, "ACTIVE");
  };

  const actions = (member: Member): SheetAction<{ status: MemberStatus; member: Member }>[] =>
    member.status === "ACTIVE"
      ? [{ title: `Deshabilitar a ${firstName(member)}`, detail: "No podrá entrar; lo que registró se conserva", danger: true, action: { status: "DISABLED", member } }]
      : [{ title: `Reactivar a ${firstName(member)}`, detail: "Vuelve a entrar con su mismo rol", action: { status: "ACTIVE", member } }];

  const loading = members.isPending || invitations.isPending;
  const error = members.error ?? invitations.error;
  const active = members.data?.filter((member) => member.status === "ACTIVE").length ?? 0;

  return (
    <SafeAreaView testID="members-screen" className="flex-1 bg-background">
      <View className="h-14 flex-row items-center px-3">
        <Pressable accessibilityRole="button" accessibilityLabel="Volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
          <BackIcon size={24} />
        </Pressable>
      </View>
      <ScrollView contentContainerClassName="grow gap-2 px-5 pb-6">
        <Text variant="title" accessibilityRole="header" className="mb-2">
          Miembros
        </Text>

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

        {loading ? <LoadingState /> : null}
        {error && !loading ? (
          <ErrorState
            problem={problemOf(error)}
            onRetry={() => {
              void members.refetch();
              void invitations.refetch();
            }}
          />
        ) : null}

        {members.data && invitations.data ? (
          <>
            <SectionTitle icon={<PlayersIcon tone="primary" size={18} />} title="Equipo" detail={plural(active, "activo", "activos")} />
            {members.data.map((member) => (
              <MemberRow
                key={member.id}
                member={member}
                me={isMe(member)}
                onPress={hasActions(member) ? () => setSelected(member) : undefined}
              />
            ))}

            <SectionTitle icon={<ChatIcon tone="primary" size={18} />} title="Invitaciones pendientes" detail={String(invitations.data.length)} />
            {invitations.data.length === 0 ? <EmptyState icon={<MailIcon tone="primary" />} message="No hay invitaciones pendientes" /> : null}
            {invitations.data.map((invitation) => (
              <InvitationRow
                key={invitation.id}
                invitation={invitation}
                onPress={invitation.role === "OWNER" ? undefined : () => setSelectedInvitation(invitation)}
              />
            ))}

            {isOwner || invitations.data.some((invitation) => invitation.role !== "OWNER") ? (
              <InfoNote className="mt-2">Toca a alguien para ver qué puedes hacer.</InfoNote>
            ) : null}
          </>
        ) : null}

        <View className="min-h-4 grow" />
        <Button onPress={() => router.push("/academy/invite")}>
          <ButtonText>Invitar a alguien</ButtonText>
        </Button>
      </ScrollView>

      {selected ? (
        <ActionsSheet
          open
          title={memberName(selected)}
          subtitle={[roleLabel(selected.role), selected.fullName ? selected.email : null].filter(Boolean).join(" · ")}
          initials={initials(memberName(selected))}
          actions={actions(selected)}
          onSelect={select}
          onClose={() => setSelected(null)}
        />
      ) : null}
      {selectedInvitation ? (
        <ActionsSheet
          open
          title={selectedInvitation.email}
          subtitle={`${roleLabel(selectedInvitation.role)} · vence el ${shortDate(selectedInvitation.expiresAt)}`}
          actions={[{ title: "Cancelar invitación", detail: "El enlace dejará de servir", danger: true, action: selectedInvitation }]}
          onSelect={(invitation) => {
            setSelectedInvitation(null);
            setRevoking(invitation);
          }}
          onClose={() => setSelectedInvitation(null)}
        />
      ) : null}
      <ConfirmDialog
        open={revoking !== null}
        title="¿Cancelar la invitación?"
        message={revoking ? `El enlace que le llegó a ${revoking.email} dejará de servir. Puedes invitarle otra vez cuando quieras.` : ""}
        confirmLabel="Cancelar invitación"
        cancelLabel="Volver"
        danger
        onConfirm={() => {
          const invitation = revoking;
          setRevoking(null);
          if (invitation) void cancelInvitation(invitation);
        }}
        onCancel={() => setRevoking(null)}
      />
      <ConfirmDialog
        open={confirming !== null}
        title={confirming ? `¿Deshabilitar a ${firstName(confirming)}?` : ""}
        message="No podrá entrar a la academia; lo que registró se conserva. Puedes reactivarla después."
        confirmLabel="Deshabilitar"
        danger
        onConfirm={() => {
          const member = confirming;
          setConfirming(null);
          if (member) void change(member, "DISABLED");
        }}
        onCancel={() => setConfirming(null)}
      />
    </SafeAreaView>
  );
}

function MemberRow({ member, me, onPress }: { member: Member; me: boolean; onPress?: () => void }) {
  const disabled = member.status === "DISABLED";
  const name = memberName(member);
  const role = me ? `${roleLabel(member.role)} · tú` : roleLabel(member.role);
  const content = (
    <>
      <View className={`h-10 w-10 items-center justify-center rounded-full ${disabled ? "bg-surface" : "bg-primary-soft"}`}>
        <Text variant="label" className={`font-extrabold ${disabled ? "text-text-muted" : "text-primary"}`}>
          {initials(name)}
        </Text>
      </View>
      <View className="min-w-0 flex-1 gap-0.5">
        <Text variant="name" className={disabled ? "text-text-muted" : undefined} numberOfLines={1}>
          {name}
        </Text>
        <Text variant="label" tone="muted">
          {role}
        </Text>
      </View>
      {disabled ? (
        <View className="rounded-full bg-surface px-2 py-0.5">
          <Text variant="tab" className="font-bold text-text-muted">
            Deshabilitada
          </Text>
        </View>
      ) : null}
      {onPress ? <ChevronIcon tone="textMuted" size={18} /> : null}
    </>
  );
  const className = "min-h-16 flex-row items-center gap-3 border-b border-surface";
  if (!onPress) {
    return (
      <View className={className} accessible accessibilityLabel={`${name}, ${role}${disabled ? ", deshabilitada" : ""}`}>
        {content}
      </View>
    );
  }
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={`${name}, ${role}${disabled ? ", deshabilitada" : ""}. Ver acciones`}
      onPress={onPress}
      className={`${className} active:opacity-60`}
    >
      {content}
    </Pressable>
  );
}

function InvitationRow({ invitation, onPress }: { invitation: Invitation; onPress?: () => void }) {
  const detail = `${roleLabel(invitation.role)} · vence el ${shortDate(invitation.expiresAt)}`;
  const content = (
    <>
      <View className="min-w-0 flex-1 gap-0.5">
        <Text variant="name" numberOfLines={1}>
          {invitation.email}
        </Text>
        <Text variant="label" tone="muted">
          {detail}
        </Text>
      </View>
      {onPress ? <ChevronIcon tone="textMuted" size={18} /> : null}
    </>
  );
  const className = "min-h-16 flex-row items-center gap-3 border-b border-surface";
  if (!onPress) {
    return (
      <View className={className} accessible accessibilityLabel={`${invitation.email}, ${detail}`}>
        {content}
      </View>
    );
  }
  return (
    <Pressable accessibilityRole="button" accessibilityLabel={`${invitation.email}, ${detail}. Ver acciones`} onPress={onPress} className={`${className} active:opacity-60`}>
      {content}
    </Pressable>
  );
}
