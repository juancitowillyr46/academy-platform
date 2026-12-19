import { useLocalSearchParams } from "expo-router";

import { PaymentScreen } from "@/features/billing/screens/payment-screen";

export default function PaymentRoute() {
  const { paymentId } = useLocalSearchParams<{ paymentId: string }>();
  return <PaymentScreen paymentId={paymentId} />;
}
