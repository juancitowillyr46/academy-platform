import { useLocalSearchParams } from "expo-router";

import { PlayerMovementsScreen } from "@/features/billing/screens/player-movements-screen";
import { usePlayer } from "@/features/players/api";

export default function PlayerMovementsRoute() {
  const { playerId } = useLocalSearchParams<{ playerId: string }>();
  const { data, error, refetch } = usePlayer(playerId);
  const player = data && {
    firstName: data.firstName.split(" ")[0]!,
    pending: data.balance?.pending ?? 0,
    pendingCount: data.balance?.pendingCount ?? 0,
  };
  return <PlayerMovementsScreen playerId={playerId} player={player} playerError={error} onRetryPlayer={() => void refetch()} />;
}
