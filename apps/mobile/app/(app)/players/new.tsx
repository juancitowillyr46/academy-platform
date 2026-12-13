import { useChargesStep } from "@/features/billing/components/charges-step";
import { EnrollScreen } from "@/features/players/screens/enroll-screen";

export default function NewPlayer() {
  return <EnrollScreen charges={useChargesStep()} />;
}
