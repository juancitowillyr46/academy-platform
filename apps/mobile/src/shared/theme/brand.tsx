import { vars } from "nativewind";
import type { ReactNode } from "react";
import { useColorScheme, View } from "react-native";

// The tested academy colors of 6.5 (HU-08.01), with `primary-soft` precomputed:
// 13 % over the light background (#FFFFFF) and 22 % of the dark primary over the dark background (#121614).
// `on-primary` is the same for all four, so it stays as in global.css.
const DEFAULT_COLOR = "#1D4ED8";

const BRAND_COLORS: Record<string, { light: [string, string]; dark: [string, string] }> = {
  "#1D4ED8": { light: ["#1D4ED8", "#E2E8FA"], dark: ["#8AB0FF", "#2C3848"] },
  "#1E6B45": { light: ["#1E6B45", "#E2ECE7"], dark: ["#5CC98F", "#223D2F"] },
  "#0E7490": { light: ["#0E7490", "#E0EDF1"], dark: ["#5CC6DB", "#223D40"] },
  "#6D28D9": { light: ["#6D28D9", "#ECE3FA"], dark: ["#B69CFF", "#363348"] },
};

/** The academy color to paint something of that academy (e.g. its badge in the selector). */
export function useBrandColor(primaryColor: string | null): string {
  const scheme = useColorScheme() === "dark" ? "dark" : "light";
  const brand = BRAND_COLORS[(primaryColor ?? DEFAULT_COLOR).toUpperCase()] ?? BRAND_COLORS[DEFAULT_COLOR];
  return brand[scheme][0];
}

/** Applies the academy color to the theme; `null` or an untested color keeps PlayerTech blue (global.css). */
export function BrandProvider({ primaryColor, children }: { primaryColor: string | null; children: ReactNode }) {
  const scheme = useColorScheme() === "dark" ? "dark" : "light";
  const brand = primaryColor ? BRAND_COLORS[primaryColor.toUpperCase()] : undefined;
  if (!brand) return <View className="flex-1">{children}</View>;

  const [primary, primarySoft] = brand[scheme];
  return (
    <View className="flex-1" style={vars({ "--primary": primary, "--primary-soft": primarySoft })}>
      {children}
    </View>
  );
}
