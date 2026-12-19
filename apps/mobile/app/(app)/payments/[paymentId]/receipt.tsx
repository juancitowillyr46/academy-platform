import { useLocalSearchParams } from "expo-router";

import { ReceiptScreen } from "@/features/billing/screens/receipt-screen";

export default function ReceiptRoute() {
  const { paymentId, registered } = useLocalSearchParams<{ paymentId: string; registered?: string }>();
  return <ReceiptScreen paymentId={paymentId} registered={registered === "1"} />;
}
