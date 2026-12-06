import { Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { SignOutButton } from "@/shared/auth/sign-out-button";
import { clearActiveTenant, useActiveTenant } from "@/shared/tenant/active-tenant";
import { useMyTenants } from "@/shared/tenant/use-my-tenants";
import { Button, ButtonText } from "@/shared/ui/button";
import { AlertIcon, ChevronIcon, PlayersIcon, SearchIcon } from "@/shared/ui/icons";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { useHomeCounts } from "../api";

// Home (board 3), HU-02.15: active players, the missing consent warning and Buscar.
// Not shown until their stories: Inscribir (HU-02.17), collection and overdue payments (EP-05).
// "Cambiar de academia" and "Salir" move to Academia › Tu cuenta with HU-01.11.
export function HomeScreen() {
  const tenant = useActiveTenant((state) => state.tenant);
  const { data: myTenants } = useMyTenants();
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

        {counts ? (
          <>
            <View className="gap-1 rounded-block bg-surface p-5">
              <View className="flex-row items-center gap-2">
                <PlayersIcon tone="primary" size={20} />
                <Text tone="muted">Jugadores activos</Text>
              </View>
              <Text variant="amount">{counts.activePlayers}</Text>
            </View>

            {counts.withoutConsent ? (
              <Pressable
                accessibilityRole="button"
                accessibilityLabel={`${consentText(counts.withoutConsent)}. Ver`}
                onPress={() => router.navigate({ pathname: "/search", params: { filter: "withoutConsent", at: String(Date.now()) } })}
                className="min-h-13 flex-row items-center gap-3 rounded-field bg-warning-soft px-4 py-3 active:opacity-80"
              >
                <AlertIcon tone="warning" size={20} />
                <Text className="flex-1 text-warning">{consentText(counts.withoutConsent)}</Text>
                <Text className="font-bold text-warning">Ver</Text>
                <ChevronIcon tone="warning" size={16} />
              </Pressable>
            ) : null}
          </>
        ) : null}

        <Button variant="primary" onPress={() => router.navigate("/search")}>
          <SearchIcon tone="onPrimary" size={20} />
          <ButtonText>Buscar jugador</ButtonText>
        </Button>

        <View className="grow" />
        <View className="gap-3">
          {myTenants && myTenants.length > 1 ? (
            <Button variant="secondary" onPress={() => void clearActiveTenant()}>
              <ButtonText>Cambiar de academia</ButtonText>
            </Button>
          ) : null}
          <SignOutButton />
        </View>
      </ScrollView>
    </SafeAreaView>
  );
}

const consentText = (count: number) =>
  count === 1 ? "1 jugador sin autorización de datos" : `${count} jugadores sin autorización de datos`;

function initials(name: string): string {
  return name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((word) => word[0]!.toUpperCase())
    .join("");
}
