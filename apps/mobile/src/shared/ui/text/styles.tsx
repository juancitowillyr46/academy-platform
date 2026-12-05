import { tva } from "@gluestack-ui/utils/nativewind-utils";

// Type styles from docs/conventions.md 6.5. The phone's font size setting still applies.
export const textStyle = tva({
  base: "text-text",
  variants: {
    variant: {
      title: "text-title font-extrabold",
      amount: "text-amount font-extrabold",
      section: "text-section font-bold",
      body: "text-body font-regular",
      name: "text-body font-semibold",
      label: "text-label font-regular",
      tab: "text-tab font-medium",
    },
    tone: {
      default: "",
      muted: "text-text-muted",
    },
  },
});
