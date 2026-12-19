import { dayText, moneyText } from "@academy-platform/domain";
import { useState } from "react";
import { Pressable, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { BackIcon } from "@/shared/ui/icons";
import { ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { usePayments, usePlayerCharges, type Charge } from "../charges-api";
import { Chips } from "../components/chips";
import { MoneyList } from "../components/money-list";
import { MoneyRow, PaymentRow } from "../components/money-row";
import { dueText, METHOD_LABELS } from "../labels";
import { personName } from "../overdue-text";

const TABS = [
  { value: "charges", label: "Cobros" },
  { value: "payments", label: "Pagos" },
] as const;

interface PlayerMovementsScreenProps {
  playerId: string;
  player: { firstName: string; pending: number; pendingCount: number } | undefined;
  playerError: Error | null;
  onRetryPlayer: () => void;
}

// "Movimientos" of a player (boards 6 and 6b, HU-05.09): what was charged and what was paid.
export function PlayerMovementsScreen({ playerId, player, playerError, onRetryPlayer }: PlayerMovementsScreenProps) {
  const [tab, setTab] = useState<(typeof TABS)[number]["value"]>("charges");
  const [filter, setFilter] = useState<"pending" | "all">("pending");

  return (
    <SafeAreaView testID="player-movements-screen" className="flex-1 bg-background">
      <View className="h-14 flex-row items-center px-3">
        <Pressable accessibilityRole="button" accessibilityLabel="Volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
          <BackIcon />
        </Pressable>
      </View>
      {playerError ? (
        <ErrorState problem={problemOf(playerError)} onRetry={onRetryPlayer} />
      ) : !player ? (
        <LoadingState />
      ) : (
        <>
          <View className="gap-2 px-5 pb-2">
            <Text variant="title" accessibilityRole="header">
              Movimientos de {player.firstName}
            </Text>
            <View className="flex-row items-baseline justify-between gap-3">
              <Text variant="label" tone="muted">
                Pendiente por pagar
              </Text>
              <Text variant="title" className={player.pending > 0 ? "text-danger" : undefined}>
                {moneyText(player.pending)}
              </Text>
            </View>
            <Chips options={TABS} value={tab} onChange={setTab} />
            {tab === "charges" ? (
              <Chips
                options={[
                  { value: "pending", label: `Pendientes (${player.pendingCount})` },
                  { value: "all", label: "Todos" },
                ]}
                value={filter}
                onChange={setFilter}
              />
            ) : null}
          </View>
          {tab === "charges" ? <PlayerCharges playerId={playerId} all={filter === "all"} /> : <PlayerPayments playerId={playerId} />}
        </>
      )}
    </SafeAreaView>
  );
}

function PlayerCharges({ playerId, all }: { playerId: string; all: boolean }) {
  return (
    <MoneyList
      query={usePlayerCharges(playerId, all)}
      keyOf={(charge) => charge.id}
      emptyMessage={all ? "Aún no tiene cobros" : "No tiene cobros pendientes"}
      renderItem={(charge) => <MoneyRow title={charge.description} detail={chargeDetail(charge)} amount={charge.amount} note={<ChargeTag charge={charge} />} />}
    />
  );
}

function PlayerPayments({ playerId }: { playerId: string }) {
  return (
    <MoneyList
      query={usePayments({ playerId })}
      keyOf={(payment) => payment.id}
      emptyMessage="Aún no tiene pagos"
      renderItem={(payment) => (
        <PaymentRow
          id={payment.id}
          title={dayText(payment.paidOn)}
          detail={`${METHOD_LABELS[payment.method]} · ${personName(payment.payerName)}`}
          amount={payment.amount}
          status={payment.status}
        />
      )}
    />
  );
}

/** Board 6: a partly paid charge says what is missing and when it is due; a paid one, when it was paid off. */
function chargeDetail(charge: Charge): string {
  if (charge.status === "PARTIAL") return `Faltan ${moneyText(charge.balance)} · ${dueText(charge)}`;
  return charge.paidOn ? `Pagada el ${dayText(charge.paidOn)}` : dueText(charge);
}

function ChargeTag({ charge }: { charge: Charge }) {
  const [label, box, text] =
    charge.status === "PAID"
      ? ["Pagada", "bg-surface px-3", "text-text-muted"]
      : charge.isOverdue
        ? ["Vencida", "bg-danger-soft px-3", "text-danger"]
        : ["Por vencer", "", "text-text-muted"];
  return (
    <View className={`min-h-5.5 justify-center rounded-full ${box}`}>
      <Text variant="label" className={`font-bold ${text}`}>
        {label}
      </Text>
    </View>
  );
}
