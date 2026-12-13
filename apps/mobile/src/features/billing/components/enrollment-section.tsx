import { dayText, toUserMessage } from "@academy-platform/domain";
import { useEffect } from "react";
import { Pressable, View } from "react-native";
import { router } from "expo-router";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { Button, ButtonText } from "@/shared/ui/button";
import { LoadingState } from "@/shared/ui/screen-state";
import { SectionTitle } from "@/shared/ui/section-title";
import { Text } from "@/shared/ui/text";

import { useEnrollment } from "../enrollment-api";
import { useBillingNotice } from "../notice";

const NOTICE_MS = 4000;

interface EnrollmentSectionProps {
  playerId: string;
  /** Only an active player is enrolled or charged (HU-04.03). */
  active: boolean;
}

// "Inscripción" of the player file (boards 5 and 5c, HU-04.10). What is owed arrives with EP-05. VIEWER does not see it.
export function EnrollmentSection({ playerId, active }: EnrollmentSectionProps) {
  const role = useActiveTenant((state) => state.tenant?.role);
  const canCharge = role === "OWNER" || role === "ADMIN" || role === "STAFF";
  const canRemove = role === "OWNER" || role === "ADMIN";
  const { data: enrollment, error, refetch } = useEnrollment(playerId, canCharge);

  const notice = useBillingNotice((state) => state.notice);
  const clearNotice = useBillingNotice((state) => state.clear);
  useEffect(() => {
    if (!notice) return;
    const timer = setTimeout(clearNotice, NOTICE_MS);
    return () => clearTimeout(timer);
  }, [notice, clearNotice]);

  // Without enrollment, a player who is not active has nothing to show.
  if (!canCharge || (enrollment === null && !active)) return null;

  return (
    <View className="gap-3">
      <SectionTitle
        title="Inscripción"
        action={
          canRemove && enrollment?.hasCharges ? (
            <Pressable accessibilityRole="button" onPress={() => router.push(`/players/${playerId}/charges/remove`)} className="min-h-11 justify-center px-2 active:opacity-60">
              <Text variant="name" className="text-primary">
                Quitar cobros
              </Text>
            </Pressable>
          ) : undefined
        }
      />
      {notice ? (
        <View role="status" className="rounded-field bg-primary-soft px-4 py-3">
          <Text variant="name" className="text-primary">
            {notice}
          </Text>
        </View>
      ) : null}
      {enrollment === undefined ? (
        error ? (
          <Pressable accessibilityRole="button" onPress={() => void refetch()} className="min-h-11 justify-center active:opacity-60">
            <Text className="text-danger">{toUserMessage(problemOf(error))} Toca para reintentar.</Text>
          </Pressable>
        ) : (
          <LoadingState />
        )
      ) : (
        <View className="gap-1">
          {enrollment?.hasCharges ? <Row name="Paquete" value={enrollment.packageName ?? "Sin paquete"} /> : <Row name="Cobros" value="Sin asignar" />}
          {enrollment ? (
            <>
              <Row name="Inicio" value={dayText(enrollment.startDate)} />
              <Row name="Día de cobro" value={String(enrollment.billingDay)} />
            </>
          ) : null}
          {!enrollment?.hasCharges && active ? (
            <Button className="mt-2" onPress={() => router.push(`/players/${playerId}/charges/assign`)}>
              <ButtonText>Asignar cobros</ButtonText>
            </Button>
          ) : null}
        </View>
      )}
    </View>
  );
}

function Row({ name, value }: { name: string; value: string }) {
  return (
    <View className="min-h-12 justify-center gap-0.5">
      <Text variant="label" tone="muted">
        {name}
      </Text>
      <Text variant="name">{value}</Text>
    </View>
  );
}
