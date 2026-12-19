import { useLocalSearchParams } from "expo-router";

import { RegisterPaymentScreen } from "@/features/billing/screens/register-payment-screen";

export default function RegisterPaymentRoute() {
  const { playerId, guardianId } = useLocalSearchParams<{ playerId?: string; guardianId?: string }>();
  return <RegisterPaymentScreen source={guardianId ? { guardianId } : { playerId: playerId! }} />;
}
