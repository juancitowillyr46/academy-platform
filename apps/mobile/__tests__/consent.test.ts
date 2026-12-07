import { consentRequest } from "@/features/players/consent";

describe("consent from the player file", () => {
  // [Unit] HU-02.21 criterion 5: the fixed policy version, the channel of the option and the chosen guardian.
  it("sends the fixed policy version, the chosen channel and the chosen guardian", () => {
    expect(consentRequest("player-1", "guardian-2", "PAPER")).toEqual({
      subjectPersonId: "player-1",
      grantedByPersonId: "guardian-2",
      purpose: "GENERAL",
      policyVersion: "1.0",
      channel: "PAPER",
    });
    expect(consentRequest("player-1", "guardian-1", "WHATSAPP").channel).toBe("WHATSAPP");
  });
});
