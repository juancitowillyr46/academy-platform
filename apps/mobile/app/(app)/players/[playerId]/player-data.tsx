import { useLocalSearchParams } from "expo-router";

import { PlayerDataScreen } from "@/features/players/screens/player-data-screen";

export default function PlayerDataRoute() {
  const { playerId } = useLocalSearchParams<{ playerId: string }>();
  return <PlayerDataScreen playerId={playerId} />;
}
