import { chargesSummary, type ChargeLine } from "@/features/billing/charges-summary";

const monthly: ChargeLine = { name: "Mensualidad", billingPeriod: "MONTHLY", listPrice: 80000, price: null, promoMonths: null, quantity: 1 };
const fee: ChargeLine = { name: "Matrícula", billingPeriod: "ONCE", listPrice: 50000, price: null, promoMonths: null, quantity: 1 };
const uniform: ChargeLine = { name: "Uniforme", billingPeriod: "ONCE", listPrice: 60000, price: null, promoMonths: null, quantity: 2 };

const amounts = (lines: { description: string; amount: number }[]) => lines.map((line) => [line.description, line.amount]);

describe("charges summary", () => {
  // [Unit] HU-04.10 criterion 3: the same lines and months that HU-04.03 charges.
  it("shows a package with a promotion", () => {
    const summary = chargesSummary([uniform, fee, { ...monthly, price: 60000, promoMonths: 3 }], "2027-01-15", 5);

    expect(amounts(summary.lines)).toEqual([["Matrícula", 50000], ["Mensualidad enero 2027", 60000], ["Uniforme (x2)", 120000]]);
    expect(summary.total).toBe(230000);
    expect(summary.later).toBe("Después: $ 60.000 el día 5 de cada mes por 2 meses más, y luego $ 80.000.");
  });

  it("shows loose concepts at their list price", () => {
    const summary = chargesSummary([monthly, fee], "2027-01-15", 5);

    expect(summary.total).toBe(130000);
    expect(summary.later).toBe("Después: $ 80.000 el día 5 de cada mes.");
    expect(chargesSummary([fee], "2027-01-15", 5).later).toBeNull();
  });

  it("adds each end of promotion as a new amount", () => {
    const lines = [{ ...monthly, price: 60000, promoMonths: 2 }, { ...monthly, name: "Transporte", price: 30000, promoMonths: 4, listPrice: 40000 }];

    expect(chargesSummary(lines, "2027-01-15", null).later).toBe(
      "Después: $ 90.000 cada mes por 1 mes más, luego $ 110.000 por 2 meses, y luego $ 120.000.",
    );
  });
});
