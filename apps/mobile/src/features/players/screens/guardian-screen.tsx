import { Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { documentText, phoneText } from "@academy-platform/domain";

import { problemOf } from "@/shared/api/problem-error";
import { BackIcon, PlayersIcon } from "@/shared/ui/icons";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { SectionTitle } from "@/shared/ui/section-title";
import { Text } from "@/shared/ui/text";

import { useGuardian } from "../api";
import { EmailButton, PhoneButtons } from "../components/contact-button";
import { DataCell } from "../components/data-cell";
import { ListRow } from "../components/guardian-list-row";
import { documentName, label, RELATIONSHIP_LABELS, type GuardianProfile } from "../labels";

// Guardian file (board 10, HU-02.14): contact with call, WhatsApp and email, and the players in charge.
// What is owed arrives with HU-05.03 and is not shown before. VIEWER gets no document, phone or email: those rows are not shown.
export function GuardianScreen({ guardianId }: { guardianId: string }) {
  const { data: guardian, isPending, error, refetch } = useGuardian(guardianId);

  return (
    <SafeAreaView testID="guardian-screen" edges={["top"]} className="flex-1 bg-background">
      <View className="h-14 flex-row items-center px-3">
        <Pressable accessibilityRole="button" accessibilityLabel="Volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
          <BackIcon />
        </Pressable>
      </View>

      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}
      {guardian ? <GuardianFile guardian={guardian} /> : null}
    </SafeAreaView>
  );
}

function GuardianFile({ guardian }: { guardian: GuardianProfile }) {
  // The API sends the document only to the roles that see private data.
  const seesPrivateData = guardian.documentNumber !== null;
  const phone = guardian.phone;
  return (
    <ScrollView contentContainerClassName="gap-6 px-5 pb-10">
      <View className="flex-row items-center gap-4">
        <View aria-hidden className="h-14 w-14 items-center justify-center rounded-full bg-primary-soft">
          <Text variant="section" className="text-primary">
            {initials(guardian.fullName)}
          </Text>
        </View>
        <View className="flex-1 gap-1">
          <Text variant="title">{guardian.fullName}</Text>
          <Text tone="muted">Acudiente</Text>
        </View>
      </View>

      {seesPrivateData ? (
        <View className="gap-3">
          <SectionTitle title="Contacto" />
          <View className="gap-1">
            <DataCell name={documentName(guardian.documentType)} value={documentText(guardian.documentType, guardian.documentNumber!)} />
            <DataCell name="Celular" value={phoneText(phone)} action={phone ? <PhoneButtons name={guardian.fullName} phone={phone} /> : null} />
            <DataCell
              name="Correo"
              value={guardian.email}
              action={guardian.email ? <EmailButton name={guardian.fullName} email={guardian.email} /> : null}
            />
          </View>
        </View>
      ) : null}

      <View className="gap-3">
        <SectionTitle title="Jugadores a cargo" />
        <View>
          {guardian.players.length === 0 ? <EmptyState icon={<PlayersIcon tone="primary" />} message="No tiene jugadores a cargo" /> : null}
          {guardian.players.map((player) => (
            <ListRow
              key={player.playerId}
              title={player.fullName}
              detail={[
                [label(RELATIONSHIP_LABELS, player.relationship), player.isPrimary ? "principal" : null].filter(Boolean).join(", "),
                player.receivesNotifications ? "recibe avisos" : "sin avisos",
              ].join(" · ")}
              onPress={() => router.push(`/players/${player.playerId}`)}
            />
          ))}
        </View>
      </View>
    </ScrollView>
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
