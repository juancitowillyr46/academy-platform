import { useLocalSearchParams } from "expo-router";

import { EnrollmentSection } from "@/features/billing/components/enrollment-section";
import { PlayerScreen } from "@/features/players/screens/player-screen";

export default function PlayerRoute() {
  const { playerId } = useLocalSearchParams<{ playerId: string }>();
  return <PlayerScreen playerId={playerId} renderEnrollment={({ active }) => <EnrollmentSection playerId={playerId} active={active} />} />;
}
