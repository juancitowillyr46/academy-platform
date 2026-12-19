import { tva } from "@gluestack-ui/utils/nativewind-utils";

/** The sizes of global.css: without them, the class merge takes a size for a color and drops it next to a real color. */
export const typeScale = {
  twMergeConfig: { classGroups: { "font-size": [{ text: ["amount", "title", "button", "section", "body", "body-sm", "label", "tab"] }] } },
};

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
}, typeScale);
