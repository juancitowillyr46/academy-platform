import { KeyboardAvoidingView, Platform, Pressable, ScrollView, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { Button, ButtonSpinner, ButtonText } from "@/shared/ui/button";
import { BackIcon, CloseIcon } from "@/shared/ui/icons";
import { InfoNote } from "@/shared/ui/info-note";
import { Text } from "@/shared/ui/text";

interface FormScreenProps {
  testID: string;
  title: string;
  /** Without it the form is read-only: no button (an admin on board 20). */
  submitLabel?: string;
  submitting?: boolean;
  /** Keeps the button off while the form is incomplete (board 11c). */
  submitDisabled?: boolean;
  /** A button that voids or deletes is not the primary one (6.5). */
  submitVariant?: "primary" | "danger";
  /** Line under the title: who the form is about (board 5d). */
  subtitle?: string;
  /** An arrow instead of ×, for a screen opened from a file (boards 5d and 5e). */
  backArrow?: boolean;
  /** "Paso 1 de 2" with its bars over the title, for forms in steps. */
  step?: { current: number; total: number };
  /** Replaces × with an arrow to the previous step. */
  onBack?: () => void;
  formError?: string | null;
  /** A contextual notice above the submit button, separate from a form failure. */
  formNotice?: React.ReactNode;
  /** Shows "Completa los datos marcados con *." under the title (6.5); for forms with a required field. */
  requiredNote?: boolean;
  onSubmit?: () => void;
  children: React.ReactNode;
}

// Frame of the forms (boards 8, 9, 19, 20 and 22): × to cancel and go back, title, one field per line and the main button at the bottom, without the tab bar.
export function FormScreen({ testID, title, submitLabel, submitting = false, submitDisabled = false, submitVariant = "primary", subtitle, backArrow = false, step, onBack, formError = null, formNotice, requiredNote = false, onSubmit, children }: FormScreenProps) {
  return (
    <SafeAreaView testID={testID} className="flex-1 bg-background">
      <KeyboardAvoidingView className="flex-1" behavior={Platform.OS === "ios" ? "padding" : undefined}>
        <View className="h-14 flex-row items-center px-3">
          <Pressable
            accessibilityRole="button"
            accessibilityLabel={onBack ? "Volver al paso anterior" : backArrow ? "Volver" : "Cancelar y volver"}
            onPress={onBack ?? (() => router.back())}
            className="h-11 w-11 items-center justify-center active:opacity-60"
          >
            {onBack || backArrow ? <BackIcon /> : <CloseIcon size={22} />}
          </Pressable>
        </View>
        <ScrollView contentContainerClassName="grow gap-5 px-5 pb-8" keyboardShouldPersistTaps="handled">
          {step ? (
            <View className="-mb-2 gap-2">
              <Text variant="label" tone="muted" className="font-semibold">
                Paso {step.current} de {step.total}
              </Text>
              <View aria-hidden className="flex-row gap-1.5">
                {Array.from({ length: step.total }, (_, index) => (
                  <View key={index} className={`h-1 flex-1 rounded-full ${index < step.current ? "bg-primary" : "bg-surface"}`} />
                ))}
              </View>
            </View>
          ) : null}
          <Text variant="title" accessibilityRole="header">
            {title}
          </Text>
          {subtitle ? (
            <Text tone="muted" className="-mt-3">
              {subtitle}
            </Text>
          ) : null}
          {requiredNote ? (
            <InfoNote className="-mt-3">Completa los datos marcados con *.</InfoNote>
          ) : null}
          {children}
          {formNotice}
          {formError ? (
            <View role="alert" className="rounded-field bg-danger-soft px-4 py-3">
              <Text className="text-danger">{formError}</Text>
            </View>
          ) : null}
          <View className="min-h-4 grow" />
          {submitLabel ? (
            <Button variant={submitVariant} onPress={onSubmit} isDisabled={submitting || submitDisabled}>
              {submitting ? <ButtonSpinner /> : null}
              <ButtonText>{submitLabel}</ButtonText>
            </Button>
          ) : null}
        </ScrollView>
      </KeyboardAvoidingView>
    </SafeAreaView>
  );
}
