import { useLocalSearchParams } from "expo-router";

import { EditPlayerScreen } from "@/features/players/screens/edit-player-screen";

export default function EditPlayerRoute() {
  const { playerId } = useLocalSearchParams<{ playerId: string }>();
  return <EditPlayerScreen playerId={playerId} />;
}
