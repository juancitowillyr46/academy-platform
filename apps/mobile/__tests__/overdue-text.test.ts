import { shortMoneyText } from "@academy-platform/domain";

import { daysText, overdueText } from "@/features/billing/overdue-text";

// [Unit] HU-05.09 criterion 8: what each player owes, the days and the short amounts of the Cobros tab.
describe("overdue texts", () => {
  it("says what each player owes", () => {
    expect(overdueText([{ firstName: "Martín", categories: ["MONTHLY_FEE", "MONTHLY_FEE"] }])).toBe("Martín, 2 mensualidades");
    expect(overdueText([{ firstName: "Tomás", categories: ["MONTHLY_FEE", "UNIFORM"] }])).toBe("Tomás, mensualidad y uniforme");
    expect(
      overdueText([
        { firstName: "Martín", categories: ["MONTHLY_FEE", "UNIFORM", "MONTHLY_FEE"] },
        { firstName: "Emilia", categories: ["OTHER", "OTHER"] },
      ]),
    ).toBe("Martín, 2 mensualidades y uniforme · Emilia, 2 otros cobros");
  });

  it("names a player without a name", () => {
    expect(overdueText([{ firstName: null, categories: ["OTHER"] }])).toBe("Sin nombre, otro cobro");
  });

  it("counts the days since the oldest due date", () => {
    expect(daysText("2026-11-13", "2026-12-18")).toBe("35 días");
    expect(daysText("2026-12-31", "2027-01-01")).toBe("1 día");
  });

  it("shortens amounts from a million", () => {
    const amounts = [2800000, 3000000, 1000000, 999999, 420000, 2849999].map((amount) => shortMoneyText(amount).replace(/\u00a0/g, " "));
    expect(amounts).toEqual(["$ 2,8 M", "$ 3 M", "$ 1 M", "$ 999.999", "$ 420.000", "$ 2,8 M"]);
  });
});
