import { useColorScheme } from "react-native";

// Theme colors for what cannot take a class name (SVG icons). Same values as global.css (6.5): keep them in step.
// `primary` is PlayerTech blue for every academy until white label (HU-08.01), even with a saved color (HU-01.11).
const TOKENS = {
  light: { primary: "#1d4ed8", text: "#17201b", textMuted: "#5b625e", danger: "#b42318", warning: "#6b4500", onPrimary: "#ffffff" },
  dark: { primary: "#8ab0ff", text: "#e9edeb", textMuted: "#a2aca7", danger: "#ff8a7a", warning: "#f5c26b", onPrimary: "#0e1411" },
} as const;

export type IconTone = keyof (typeof TOKENS)["light"];

/** The hex value of a theme color in the current scheme. */
export function useThemeColor(tone: IconTone): string {
  const scheme = useColorScheme() === "dark" ? "dark" : "light";
  return TOKENS[scheme][tone];
}
