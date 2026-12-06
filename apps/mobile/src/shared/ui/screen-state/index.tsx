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

export function EmptyState({ message }: { message: string }) {
  return (
    <View className="items-center px-6 py-10">
      <Text tone="muted" className="text-center">
        {message}
      </Text>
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
