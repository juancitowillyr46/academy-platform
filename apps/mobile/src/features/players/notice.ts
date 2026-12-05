import { create } from "zustand";

interface PlayerNotice {
  notice: { playerId: string; text: string } | null;
  show: (playerId: string, text: string) => void;
  clear: () => void;
}

/** One-time message the player file shows after a form saves and goes back ("Datos corregidos"). */
export const usePlayerNotice = create<PlayerNotice>((set) => ({
  notice: null,
  show: (playerId, text) => set({ notice: { playerId, text } }),
  clear: () => set({ notice: null }),
}));
