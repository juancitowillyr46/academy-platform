import { ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { Button, ButtonText } from "@/shared/ui/button";
import { PersonIcon, PlayersIcon, PlusIcon, SearchIcon } from "@/shared/ui/icons";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useHomeCounts } from "../api";

// Home (board 3), HU-02.15: active players and Buscar; no consent warning (HU-02.19).
// "Inscribir" (HU-02.17) is not for VIEWER. Not shown until their stories: collection and overdue payments (EP-05).
// "Cambiar de academia" and "Salir" are in Academia › Tu cuenta (HU-01.11).
export function HomeScreen() {
  const tenant = useActiveTenant((state) => state.tenant);
  const canEnroll = tenant?.role !== "VIEWER";
  const { data: counts, isPending, error, refetch } = useHomeCounts();

  return (
    <SafeAreaView testID="home-screen" edges={["top"]} className="flex-1 bg-background">
      <ScrollView contentContainerClassName="grow gap-5 px-5 pt-6 pb-6">
        <View className="flex-row items-center gap-3">
          <View className="h-10 w-10 items-center justify-center rounded-icon bg-primary">
            <Text variant="label" className="font-bold text-on-primary">
              {initials(tenant?.displayName ?? "")}
            </Text>
          </View>
          <Text variant="section" className="flex-1" numberOfLines={1}>
            {tenant?.displayName}
          </Text>
        </View>

        {isPending ? <LoadingState /> : null}
        {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}

        {counts && counts.activePlayers === 0 ? <EmptyState icon={<PersonIcon tone="primary" />} message="Aún no hay jugadores" /> : null}
        {counts && counts.activePlayers > 0 ? (
          <View className="gap-1 rounded-block bg-surface p-5">
            <View className="flex-row items-center gap-2">
              <PlayersIcon tone="primary" size={20} />
              <Text tone="muted">Jugadores activos</Text>
            </View>
            <Text variant="amount">{counts.activePlayers}</Text>
          </View>
        ) : null}

        <View className="gap-2">
          {canEnroll ? (
            <Button variant="primary" onPress={() => router.push("/players/new")}>
              <PlusIcon tone="onPrimary" size={20} />
              <ButtonText>Inscribir</ButtonText>
            </Button>
          ) : null}
          <Button variant={canEnroll ? "secondary" : "primary"} onPress={() => router.navigate("/search")}>
            <SearchIcon tone={canEnroll ? "primary" : "onPrimary"} size={20} />
            <ButtonText>Buscar jugador</ButtonText>
          </Button>
        </View>
      </ScrollView>
    </SafeAreaView>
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
