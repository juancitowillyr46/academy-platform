import { useLocalSearchParams } from "expo-router";

import { AddGuardianScreen } from "@/features/players/screens/add-guardian-screen";

export default function AddGuardianRoute() {
  const { playerId } = useLocalSearchParams<{ playerId: string }>();
  return <AddGuardianScreen playerId={playerId} />;
}
