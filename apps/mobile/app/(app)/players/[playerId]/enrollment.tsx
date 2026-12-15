import { useLocalSearchParams } from "expo-router";

import { EnrollmentScreen } from "@/features/billing/screens/enrollment-screen";
import { usePlayer } from "@/features/players/api";

export default function EnrollmentScreenRoute() {
  const { playerId } = useLocalSearchParams<{ playerId: string }>();
  const { data, error, refetch } = usePlayer(playerId);
  const player = data && {
    firstName: data.firstName.split(" ")[0]!,
    fullName: data.fullName,
    guardianName: data.guardians.find((guardian) => guardian.isPrimary)?.fullName ?? null,
  };
  return <EnrollmentScreen playerId={playerId} player={player} playerError={error} onRetryPlayer={() => void refetch()} />;
}
