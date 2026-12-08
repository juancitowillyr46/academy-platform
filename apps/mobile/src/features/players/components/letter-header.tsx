import { Text } from "@/shared/ui/text";

/** First letter of the last name, above the rows that share it (board 4). */
export const LetterHeader = ({ letter }: { letter: string }) => (
  <Text variant="label" tone="muted" accessibilityRole="header" className="pt-3 font-bold">
    {letter}
  </Text>
);
