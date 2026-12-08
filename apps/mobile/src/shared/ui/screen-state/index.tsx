import type { ReactNode } from "react";
import { ActivityIndicator, View } from "react-native";

import { toUserMessage, type ApiProblem } from "@academy-platform/domain";

import { Button, ButtonText } from "@/shared/ui/button";
import { AlertIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";
import { useThemeColor } from "@/shared/theme/colors";

// Screen states of the design system (6.5): loading, empty and error with "Reintentar".

export function LoadingState() {
  const color = useThemeColor("primary");
  return (
    <View testID="loading-state" className="flex-1 items-center justify-center py-10">
      <ActivityIndicator color={color} />
    </View>
  );
}

interface EmptyStateProps {
  message: string;
  /** Icon of what is missing, in `primary`. */
  icon: ReactNode;
  /** Only when it solves something and is not already on screen. */
  action?: { label: string; onPress: () => void };
  /** A list that fills the screen gets more room than a section. */
  full?: boolean;
}

/** A list or section without items (6.5, board 24b). */
export function EmptyState({ message, icon, action, full = false }: EmptyStateProps) {
  return (
    <View className={`items-center gap-3 rounded-block bg-surface px-5 ${full ? "mt-4 py-9" : "py-5"}`}>
      <View className="h-12 w-12 items-center justify-center rounded-full bg-primary-soft">{icon}</View>
      <Text tone="muted" className="text-center">
        {message}
      </Text>
      {action ? (
        <Button variant="secondary" onPress={action.onPress}>
          <ButtonText>{action.label}</ButtonText>
        </Button>
      ) : null}
    </View>
  );
}

/** What happened (Spanish message of `packages/domain`, or no connection) and "Reintentar". */
export function ErrorState({ problem, onRetry }: { problem: Partial<ApiProblem> | null | undefined; onRetry: () => void }) {
  const message = problem?.code ? toUserMessage(problem) : "No pudimos conectarnos. Revisa tu conexión.";
  return (
    <View className="items-center gap-4 px-6 py-10">
      <AlertIcon tone="danger" size={32} />
      <Text className="text-center">{message}</Text>
      <Button variant="secondary" onPress={onRetry}>
        <ButtonText>Reintentar</ButtonText>
      </Button>
    </View>
  );
}
