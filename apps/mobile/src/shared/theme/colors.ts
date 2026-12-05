import { useColorScheme } from "react-native";

import { useActiveTenant } from "@/shared/tenant/active-tenant";

import { useBrandColor } from "./brand";

// Theme colors for what cannot take a class name (SVG icons). Same values as global.css (6.5): keep them in step.
const TOKENS = {
  light: { text: "#17201b", textMuted: "#5b625e", danger: "#b42318", warning: "#6b4500", onPrimary: "#ffffff" },
  dark: { text: "#e9edeb", textMuted: "#a2aca7", danger: "#ff8a7a", warning: "#f5c26b", onPrimary: "#0e1411" },
} as const;

export type IconTone = keyof (typeof TOKENS)["light"] | "primary";

/** The hex value of a theme color in the current scheme; `primary` is the active academy's color. */
export function useThemeColor(tone: IconTone): string {
  const scheme = useColorScheme() === "dark" ? "dark" : "light";
  const primary = useBrandColor(useActiveTenant((state) => state.tenant?.primaryColor ?? null));
  return tone === "primary" ? primary : TOKENS[scheme][tone];
}
