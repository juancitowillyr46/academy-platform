import { create } from "zustand";

interface AcademyNotice {
  notice: string | null;
  show: (text: string) => void;
  clear: () => void;
}

/** One-time message the previous screen shows after a form saves and goes back ("Invitación enviada"). */
export const useAcademyNotice = create<AcademyNotice>((set) => ({
  notice: null,
  show: (text) => set({ notice: text }),
  clear: () => set({ notice: null }),
}));
