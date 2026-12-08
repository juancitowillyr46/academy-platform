import { useLocalSearchParams } from "expo-router";

import { EditGuardianScreen } from "@/features/players/screens/edit-guardian-screen";

export default function EditGuardianRoute() {
  const { guardianId } = useLocalSearchParams<{ guardianId: string }>();
  return <EditGuardianScreen guardianId={guardianId} />;
}
