import { create } from "zustand";

interface Notice {
  playerId: string;
  text: string;
  /** The enrollment saved the player but not the consent: it stays until tapped, to register it (HU-02.17). */
  consentPending: boolean;
}

interface PlayerNotice {
  notice: Notice | null;
  show: (playerId: string, text: string, consentPending?: boolean) => void;
  clear: () => void;
}

/** One-time message the player file shows after a form saves and goes back ("Datos corregidos"). */
export const usePlayerNotice = create<PlayerNotice>((set) => ({
  notice: null,
  show: (playerId, text, consentPending = false) => set({ notice: { playerId, text, consentPending } }),
  clear: () => set({ notice: null }),
}));
