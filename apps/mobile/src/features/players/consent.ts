import { DATA_POLICY_VERSION } from "@academy-platform/domain";

/** "Cómo la dio" in board 5b (HU-02.21): the two ways a family gives the consent outside the app. */
export const CONSENT_CHANNEL_OPTIONS = [
  { value: "PAPER", label: "Firmó en papel" },
  { value: "WHATSAPP", label: "Por WhatsApp" },
] as const;

export type ConsentChannel = (typeof CONSENT_CHANNEL_OPTIONS)[number]["value"];

/** Body of POST /consents from the player file: GENERAL, the fixed policy version, the chosen guardian and channel (HU-02.21). */
export const consentRequest = (playerId: string, guardianId: string, channel: ConsentChannel) => ({
  subjectPersonId: playerId,
  grantedByPersonId: guardianId,
  purpose: "GENERAL",
  policyVersion: DATA_POLICY_VERSION,
  channel,
});
