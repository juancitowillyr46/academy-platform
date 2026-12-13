import { useLocalSearchParams } from "expo-router";

import { RemoveChargesScreen } from "@/features/billing/screens/remove-charges-screen";
import { usePlayer } from "@/features/players/api";

export default function RemoveChargesScreenRoute() {
  const { playerId } = useLocalSearchParams<{ playerId: string }>();
  const { data, error } = usePlayer(playerId);
  const player = data && {
    firstName: data.firstName.split(" ")[0]!,
    fullName: data.fullName,
    guardianName: data.guardians.find((guardian) => guardian.isPrimary)?.fullName ?? null,
  };
  return <RemoveChargesScreen playerId={playerId} player={player} playerError={error} />;
}
