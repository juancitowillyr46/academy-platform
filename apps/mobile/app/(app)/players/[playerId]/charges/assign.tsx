import { useLocalSearchParams } from "expo-router";

import { AssignChargesScreen } from "@/features/billing/screens/assign-charges-screen";
import { usePlayer } from "@/features/players/api";

export default function AssignChargesScreenRoute() {
  const { playerId } = useLocalSearchParams<{ playerId: string }>();
  const { data, error } = usePlayer(playerId);
  const player = data && {
    firstName: data.firstName.split(" ")[0]!,
    fullName: data.fullName,
    guardianName: data.guardians.find((guardian) => guardian.isPrimary)?.fullName ?? null,
  };
  return <AssignChargesScreen playerId={playerId} player={player} playerError={error} />;
}
