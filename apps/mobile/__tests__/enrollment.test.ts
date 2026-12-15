import { draftChoice, LATER, LOOSE, type ChargesDraft } from "@/features/billing/charges-draft";
import { enrollmentRequests, type EnrollmentForm } from "@/features/players/enrollment";

const today = new Date(2026, 11, 12);
const ids = { playerId: "player-1", guardianId: "guardian-2" };

const minor: EnrollmentForm = {
  firstName: "Tomás",
  lastName: "Ríos",
  documentType: "TI",
  documentNumber: "1088123456",
  birthDate: "2015-03-02",
  gender: null,
  joinedAt: "2026-12-12",
  phone: "",
  email: "",
  primaryPosition: "NONE",
  otherPositions: [],
  dominantFoot: null,
  leagueCardNumber: "",
  responds: "",
  guardianDocumentType: "CC",
  guardianDocumentNumber: "42123456",
  registeredId: "",
  registeredHasPhone: false,
  registeredName: null,
  guardianFirstName: "Laura",
  guardianLastName: "Ríos",
  guardianPhone: "300 5550101",
  guardianEmail: "",
  relationship: "MOTHER",
  consent: "PAPER",
};

describe("enrollment requests", () => {
  // [Unit] HU-02.17 criterion 3: without a consent now, no consent is sent.
  it("sends no consent for Aún no", () => {
    expect(enrollmentRequests({ ...minor, consent: "NOT_YET" }, today).consent).toBeNull();
    expect(enrollmentRequests(minor, today).consent?.(ids)).toMatchObject({ subjectPersonId: "player-1", grantedByPersonId: "guardian-2", channel: "PAPER" });
  });

  // [Unit] HU-02.17 criterion 7: an adult gives their own consent; SELF only without a guardian.
  it("lets an adult give the consent, alone or with a guardian", () => {
    const adult = { ...minor, birthDate: "2008-12-12", phone: "300 5550102" };
    const alone = enrollmentRequests({ ...adult, responds: "SELF" }, today);
    expect(alone.register).toMatchObject({ relationship: "SELF", guardian: null, player: { phone: "+573005550102" } });
    expect(alone.consent?.(ids).grantedByPersonId).toBe("player-1");

    const withGuardian = enrollmentRequests({ ...adult, responds: "OTHER" }, today);
    expect(withGuardian.register).toMatchObject({ relationship: "MOTHER", guardian: { documentNumber: "42123456", phone: "+573005550101" } });
    expect(withGuardian.consent?.(ids).grantedByPersonId).toBe("player-1");
  });
});

describe("a saved adult who is not a guardian yet", () => {
  // [Unit] HU-04.12 criterion 4: their document and saved names are sent, and the phone only if they lack it.
  it("sends their saved data and only the missing phone", () => {
    const found = { ...minor, registeredId: "person-3", registeredName: { firstName: "Andrés", lastName: "Gómez" }, guardianFirstName: "", guardianLastName: "" };
    const sent = (registeredHasPhone: boolean) => enrollmentRequests({ ...found, registeredHasPhone }, today).register.guardian;
    const saved = { existingGuardianId: null, firstName: "Andrés", lastName: "Gómez", documentType: "CC", documentNumber: "42123456", email: null };

    expect(sent(true)).toEqual({ ...saved, phone: null });
    expect(sent(false)).toEqual({ ...saved, phone: "+573005550101" });
  });
});

describe("registration with its enrollment", () => {
  // [Unit] HU-04.11 criterion 5: one call, with a package, loose concepts or the charges left for later.
  it("sends what step 3 chose", () => {
    const base: ChargesDraft = { option: "", conceptIds: [], startDate: "2026-12-12", billingDay: "5" };
    const sent = (draft: Partial<ChargesDraft>) => enrollmentRequests(minor, today, draftChoice({ ...base, ...draft })).register.enrollment;
    const when = { billingDay: 5, startDate: "2026-12-12" };

    expect(sent({ option: "package-1" })).toEqual({ packageId: "package-1", items: null, ...when });
    expect(sent({ option: LOOSE, conceptIds: ["concept-1"] })).toEqual({ packageId: null, items: [{ conceptId: "concept-1" }], ...when });
    expect(sent({ option: LATER })).toEqual({ packageId: null, items: null, ...when });
    expect(draftChoice(base)).toBeNull();
  });
});
