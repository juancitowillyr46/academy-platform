import { municipalities, searchMunicipalities } from "@academy-platform/domain";

// HU-01.11 criterion 7: the DIVIPOLA list finds municipalities by name or department, ignoring accents and case.
describe("municipality list", () => {
  it("finds a municipality by name ignoring case", () => {
    expect(searchMunicipalities("pereira")).toContainEqual(expect.objectContaining({ code: "66001", name: "Pereira", department: "Risaralda" }));
  });

  it("ignores accents in the text and in the data", () => {
    const codes = searchMunicipalities("BOGOTA").map((m) => m.code);
    expect(codes).toContain("11001");
    expect(searchMunicipalities("medellin").map((m) => m.code)).toContain("05001");
  });

  it("finds every municipality of a department", () => {
    // The 14 municipalities of the department, plus the municipality named Risaralda in Caldas.
    const risaralda = searchMunicipalities("risaralda");
    expect(risaralda.filter((m) => m.department === "Risaralda")).toHaveLength(14);
    expect(risaralda.filter((m) => m.department !== "Risaralda").map((m) => `${m.name}, ${m.department}`)).toEqual(["Risaralda, Caldas"]);
  });

  it("returns nothing for a text that matches no municipality", () => {
    expect(searchMunicipalities("zzzz")).toEqual([]);
  });

  it("gives every municipality a unique 5-digit code", () => {
    const codes = municipalities.map((m) => m.code);
    expect(codes.every((c) => /^\d{5}$/.test(c))).toBe(true);
    expect(new Set(codes).size).toBe(codes.length);
    expect(codes.length).toBeGreaterThan(1000);
  });
});
