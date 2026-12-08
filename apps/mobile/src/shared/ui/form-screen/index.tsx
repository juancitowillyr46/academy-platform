import { KeyboardAvoidingView, Platform, Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { Button, ButtonSpinner, ButtonText } from "@/shared/ui/button";
import { CloseIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

interface FormScreenProps {
  testID: string;
  title: string;
  /** Without it the form is read-only: no button (an admin on board 20). */
  submitLabel?: string;
  submitting?: boolean;
  formError?: string | null;
  /** Shows "Los campos con * son obligatorios." under the title (6.5); for forms with a required field. */
  requiredNote?: boolean;
  onSubmit?: () => void;
  children: React.ReactNode;
}

// Frame of the forms (boards 8, 9, 19, 20 and 22): × to cancel and go back, title, one field per line and the main button at the bottom, without the tab bar.
export function FormScreen({ testID, title, submitLabel, submitting = false, formError = null, requiredNote = false, onSubmit, children }: FormScreenProps) {
  return (
    <SafeAreaView testID={testID} className="flex-1 bg-background">
      <KeyboardAvoidingView className="flex-1" behavior={Platform.OS === "ios" ? "padding" : undefined}>
        <View className="h-14 flex-row items-center px-3">
          <Pressable accessibilityRole="button" accessibilityLabel="Cancelar y volver" onPress={() => router.back()} className="h-11 w-11 items-center justify-center active:opacity-60">
            <CloseIcon size={22} />
          </Pressable>
        </View>
        <ScrollView contentContainerClassName="grow gap-5 px-5 pb-8" keyboardShouldPersistTaps="handled">
          <Text variant="title" accessibilityRole="header">
            {title}
          </Text>
          {requiredNote ? (
            <Text variant="label" tone="muted" className="-mt-3">
              Los campos con * son obligatorios.
            </Text>
          ) : null}
          {children}
          {formError ? (
            <View role="alert" className="rounded-field bg-danger-soft px-4 py-3">
              <Text className="text-danger">{formError}</Text>
            </View>
          ) : null}
          <View className="min-h-4 grow" />
          {submitLabel ? (
            <Button onPress={onSubmit} isDisabled={submitting}>
              {submitting ? <ButtonSpinner /> : null}
              <ButtonText>{submitLabel}</ButtonText>
            </Button>
          ) : null}
        </ScrollView>
      </KeyboardAvoidingView>
    </SafeAreaView>
  );
}
