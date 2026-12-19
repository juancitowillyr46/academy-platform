import { collectedPercent } from "@/features/home/collections";

// [Unit] HU-05.07 criterion 8: rounded down, 100 only with everything paid, and none if nothing is due in the month.
test("the percentage never says more than what was paid", () => {
  expect(collectedPercent(2_900_000, 4_100_000)).toBe(70);
  expect(collectedPercent(999_000, 1_000_000)).toBe(99);
  expect(collectedPercent(1_000_000, 1_000_000)).toBe(100);
  expect(collectedPercent(0, 0)).toBeNull();
});
