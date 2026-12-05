import { useLocalSearchParams } from "expo-router";

import { PlayerScreen } from "@/features/players/screens/player-screen";

export default function PlayerRoute() {
  const { playerId } = useLocalSearchParams<{ playerId: string }>();
  return <PlayerScreen playerId={playerId} />;
}
