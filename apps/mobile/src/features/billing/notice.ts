import { create } from "zustand";

interface BillingNotice {
  notice: string | null;
  show: (text: string) => void;
  clear: () => void;
}

/** One-time message the list shows after an action or after a form saves and goes back ("Concepto guardado"). */
export const useBillingNotice = create<BillingNotice>((set) => ({
  notice: null,
  show: (text) => set({ notice: text }),
  clear: () => set({ notice: null }),
}));
