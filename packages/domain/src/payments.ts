// How a payment is split among what is owed (HU-05.10). The API validates it again.

/** The amount each balance gets, paying them in the order given: oldest first. */
export function allocatePayment(amount: number, balances: readonly number[]): number[] {
  let left = amount;
  return balances.map((balance) => {
    const paid = Math.min(left, balance);
    left -= paid;
    return paid;
  });
}

/** How a charge is left after receiving `amount`. */
export function allocationState(amount: number, balance: number): "PAID" | "PARTIAL" | "PENDING" {
  if (amount <= 0) return "PENDING";
  return amount < balance ? "PARTIAL" : "PAID";
}

/** A split adds up to the payment and no charge gets more than it owes. */
export const isValidAllocation = (amount: number, balances: readonly number[], amounts: readonly number[]) =>
  amounts.reduce((sum, value) => sum + value, 0) === amount && amounts.every((value, index) => value <= balances[index]!);
