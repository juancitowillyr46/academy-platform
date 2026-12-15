import { dayText } from "@academy-platform/domain";
import { Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { Button, ButtonText } from "@/shared/ui/button";
import { BackIcon } from "@/shared/ui/icons";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { SectionTitle } from "@/shared/ui/section-title";
import { Text } from "@/shared/ui/text";

import { AmountRow } from "../components/charges-picker";
import { useEnrollment } from "../enrollment-api";
import type { ChargedPlayer } from "./assign-charges-screen";

interface EnrollmentScreenProps {
  playerId: string;
  player: ChargedPlayer | undefined;
  playerError: Error | null;
  onRetryPlayer: () => void;
}

// Board 5g "Inscripción" (HU-04.12): what is charged every month and what was charged at enrollment.
export function EnrollmentScreen({ playerId, player, playerError, onRetryPlayer }: EnrollmentScreenProps) {
  const role = useActiveTenant((state) => state.tenant?.role);
  const canRemove = role === "OWNER" || role === "ADMIN";
  const enrollment = useEnrollment(playerId);
  const error = playerError ?? enrollment.error;
  const current = enrollment.data;

  if (!player || !current) {
    return (
      <SafeAreaView className="flex-1 bg-background">
        {!error && (enrollment.isPending || !player) ? (
          <LoadingState />
        ) : (
          <ErrorState
            problem={error ? problemOf(error) : { code: "RESOURCE_NOT_FOUND" }}
            onRetry={() => {
              if (playerError) onRetryPlayer();
              void enrollment.refetch();
            }}
          />
        )}
      </SafeAreaView>
    );
  }

  return (
    <SafeAreaView className="flex-1 bg-background">
      <View className="h-14 flex-row items-center px-3">
        <Pressable accessibilityRole="button" accessibilityLabel="Volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
          <BackIcon />
        </Pressable>
      </View>
      <ScrollView contentContainerClassName="gap-4 px-5 pb-6">
        <View className="gap-1">
          <Text variant="title">Inscripción</Text>
          <Text tone="muted">{current.packageName ? `${player.fullName} · ${current.packageName}` : player.fullName}</Text>
          <Text tone="muted">Inscrito desde {dayText(current.startDate)}</Text>
        </View>
        {current.recurringItems.length > 0 ? (
          <View className="gap-2">
            <SectionTitle title={`Cada mes, el día ${current.billingDay}`} />
            {current.recurringItems.map((item) => (
              <AmountRow key={item.id} name={item.name} amount={item.price} />
            ))}
          </View>
        ) : null}
        {current.charges.length > 0 ? (
          <View className="gap-2">
            <SectionTitle title="Al inscribirse" />
            {current.charges.map((charge) => (
              <AmountRow key={charge.id} name={charge.description} amount={charge.amount} />
            ))}
          </View>
        ) : null}
      </ScrollView>
      {canRemove && current.hasCharges ? (
        <View className="px-5 pb-6">
          <Button variant="danger" onPress={() => router.push(`/players/${playerId}/charges/remove`)}>
            <ButtonText>Quitar cobros</ButtonText>
          </Button>
        </View>
      ) : null}
    </SafeAreaView>
  );
}
