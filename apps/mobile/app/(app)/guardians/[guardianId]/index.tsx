import { useLocalSearchParams } from "expo-router";

import { GuardianAccountSection } from "@/features/billing/components/guardian-account-section";
import { GuardianScreen } from "@/features/players/screens/guardian-screen";

export default function GuardianRoute() {
  const { guardianId } = useLocalSearchParams<{ guardianId: string }>();
  return <GuardianScreen guardianId={guardianId} account={<GuardianAccountSection guardianId={guardianId} />} />;
}
