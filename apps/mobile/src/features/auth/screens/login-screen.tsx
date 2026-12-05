import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { Image, KeyboardAvoidingView, Platform, ScrollView, View } from "react-native";
import { SafeAreaView } from "react-native-safe-area-context";
import { z } from "zod";

import { signIn, useSession } from "@/shared/auth/session";
import { Button, ButtonSpinner, ButtonText } from "@/shared/ui/button";
import { Input } from "@/shared/ui/input";
import { Text } from "@/shared/ui/text";

import { authErrorMessage, offlineMessage } from "../auth-messages";

const loginSchema = z.object({
  email: z.string().trim().min(1, "Escribe tu correo.").pipe(z.email("Escribe un correo válido, como nombre@correo.com.")),
  password: z.string().min(1, "Escribe tu contraseña."),
});

type LoginForm = z.infer<typeof loginSchema>;

// Wireframe "1 · Entrar", without "Crear cuenta" (HU-10.07).
export function LoginScreen() {
  const { sessionEnded } = useSession();
  const [formError, setFormError] = useState<string | null>(null);
  const {
    control,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginForm>({ resolver: zodResolver(loginSchema), defaultValues: { email: "", password: "" } });

  const onSubmit = handleSubmit(async ({ email, password }) => {
    setFormError(null);
    try {
      const { error } = await signIn(email, password);
      if (error) setFormError(authErrorMessage(error));
    } catch {
      setFormError(offlineMessage);
    }
  });

  return (
    <SafeAreaView testID="login-screen" className="flex-1 bg-background">
      <KeyboardAvoidingView className="flex-1" behavior={Platform.OS === "ios" ? "padding" : undefined}>
        <ScrollView contentContainerClassName="grow px-6 pb-8 pt-12" keyboardShouldPersistTaps="handled">
          <View className="items-center gap-3">
            <Image
              source={require("../../../../assets/icon.png")}
              className="h-19 w-19 rounded-block"
              accessibilityIgnoresInvertColors
            />
            <Text variant="section">PlayerTech</Text>
          </View>
          <Text variant="title" accessibilityRole="header" className="mt-9 text-center">
            Entra a tu academia
          </Text>
          <Text tone="muted" className="mb-9 mt-2 text-center">
            Usa el correo con el que te invitaron.
          </Text>

          {sessionEnded ? (
            <View role="alert" className="mb-5 rounded-field bg-surface px-4 py-3">
              <Text>Tu sesión terminó. Entra de nuevo</Text>
            </View>
          ) : null}

          <View className="gap-5">
            <Controller
              control={control}
              name="email"
              render={({ field: { onChange, onBlur, value } }) => (
                <Input
                  label="Correo"
                  value={value}
                  onChangeText={onChange}
                  onBlur={onBlur}
                  error={errors.email?.message}
                  keyboardType="email-address"
                  autoCapitalize="none"
                  autoComplete="email"
                  textContentType="username"
                  autoCorrect={false}
                />
              )}
            />
            <Controller
              control={control}
              name="password"
              render={({ field: { onChange, onBlur, value } }) => (
                <Input
                  label="Contraseña"
                  value={value}
                  onChangeText={onChange}
                  onBlur={onBlur}
                  error={errors.password?.message}
                  secureTextEntry
                  autoComplete="current-password"
                  textContentType="password"
                  onSubmitEditing={() => void onSubmit()}
                />
              )}
            />
          </View>

          {formError ? (
            <View role="alert" className="mt-5 rounded-field bg-danger-soft px-4 py-3">
              <Text className="text-danger">{formError}</Text>
            </View>
          ) : null}

          <View className="min-h-8 grow" />
          <Button onPress={() => void onSubmit()} isDisabled={isSubmitting}>
            {isSubmitting ? <ButtonSpinner /> : null}
            <ButtonText>Entrar</ButtonText>
          </Button>
        </ScrollView>
      </KeyboardAvoidingView>
    </SafeAreaView>
  );
}
