import { useLocalSearchParams } from "expo-router";

import { GuardianScreen } from "@/features/players/screens/guardian-screen";

export default function GuardianRoute() {
  const { guardianId } = useLocalSearchParams<{ guardianId: string }>();
  return <GuardianScreen guardianId={guardianId} />;
}
