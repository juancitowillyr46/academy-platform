import { allocatePayment, allocationState, isValidAllocation } from "@academy-platform/domain";

// [Unit] HU-05.10 criteria 2 and 3: how a payment is split among what is owed, oldest first.
describe("payment allocation", () => {
  // October, November and December of a sibling.
  const balances = [40000, 80000, 80000];

  it("pays the oldest debt first", () => {
    const amounts = allocatePayment(100000, balances);
    expect(amounts).toEqual([40000, 60000, 0]);
    expect(amounts.map((amount, index) => allocationState(amount, balances[index]!))).toEqual(["PAID", "PARTIAL", "PENDING"]);
  });

  it("accepts a custom split only when it adds up and no charge gets more than it owes", () => {
    expect(isValidAllocation(100000, balances, [0, 80000, 10000])).toBe(false);
    expect(isValidAllocation(100000, balances, [60000, 40000, 0])).toBe(false);
    expect(isValidAllocation(100000, balances, [0, 80000, 20000])).toBe(true);
  });
});
