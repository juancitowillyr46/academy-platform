import { useCallback } from "react";
import { ScrollView, View } from "react-native";
import { router, useFocusEffect } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { Button, ButtonText } from "@/shared/ui/button";
import { PersonIcon } from "@/shared/ui/icons";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useHomeSummary } from "../api";
import { CollectionsSection } from "../components/collections-section";
import { MonthsChart } from "../components/months-chart";
import { PlayersSection } from "../components/players-section";

// Home (HU-05.07): the month's collection for OWNER and ADMIN (board 3), the players for STAFF (3b) and only how many for VIEWER (3c).
// "Inscribir" (HU-02.17) is not for VIEWER; no consent warning (HU-02.19).
// "Cambiar de academia" and "Salir" are in Academia › Tu cuenta (HU-01.11).
export function HomeScreen() {
  const tenant = useActiveTenant((state) => state.tenant);
  const canEnroll = tenant?.role !== "VIEWER";
  const { data, error, refetch } = useHomeSummary();

  // The tab stays mounted: coming back to it shows what changed, without repeating a request already on its way.
  useFocusEffect(
    useCallback(() => {
      void refetch({ cancelRefetch: false });
    }, [refetch]),
  );

  return (
    <SafeAreaView testID="home-screen" edges={["top"]} className="flex-1 bg-background">
      <ScrollView contentContainerClassName="grow gap-4 px-5 pt-6 pb-6">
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

        {error ? (
          <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} />
        ) : !data ? (
          <LoadingState />
        ) : data.players.active === 0 ? (
          <EmptyState icon={<PersonIcon tone="primary" />} message="Aún no hay jugadores" />
        ) : (
          <>
            {data.collections ? <CollectionsSection summary={data.collections} /> : null}
            <PlayersSection summary={data.players} />
            {data.collections ? <MonthsChart months={data.collections.months} /> : null}
          </>
        )}

        <View className="mt-auto flex-row gap-2">
          {canEnroll ? (
            <Button variant="primary" className="flex-1 px-2" onPress={() => router.push("/players/new")}>
              <ButtonText>Inscribir</ButtonText>
            </Button>
          ) : null}
          <Button variant={canEnroll ? "secondary" : "primary"} className="h-13 flex-1 px-2" onPress={() => router.navigate("/search")}>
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
