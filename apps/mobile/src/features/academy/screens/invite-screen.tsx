import { toUserMessage } from "@academy-platform/domain";
import { zodResolver } from "@hookform/resolvers/zod";
import { useState } from "react";
import { Controller, useForm } from "react-hook-form";
import { Pressable, View } from "react-native";
import { router } from "expo-router";
import { z } from "zod";

import { ProblemError } from "@/shared/api/problem-error";
import { FormScreen } from "@/shared/ui/form-screen";
import { CheckIcon } from "@/shared/ui/icons";
import { InfoNote } from "@/shared/ui/info-note";
import { Input } from "@/shared/ui/input";
import { Text } from "@/shared/ui/text";

import { useInvite, type InvitedRole } from "../api";
import { INVITED_ROLES } from "../labels";
import { useAcademyNotice } from "../notice";

const NO_CONNECTION = "No pudimos conectarnos. Revisa tu conexión e intenta de nuevo.";

const schema = z.object({
  email: z.string().trim().email("Escribe un correo como nombre@correo.com."),
  role: z.enum(["ADMIN", "STAFF", "VIEWER"], { message: "Elige qué puede hacer." }),
});

type InviteForm = z.infer<typeof schema>;

// Board 22 "Invitar a la academia" (HU-01.11, API of HU-01.03): OWNER and ADMIN; the role is chosen in cards explained in words.
export function InviteScreen() {
  const invite = useInvite();
  const showNotice = useAcademyNotice((state) => state.show);
  const [formError, setFormError] = useState<string | null>(null);
  const {
    control,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<InviteForm>({ resolver: zodResolver(schema), defaultValues: { email: "", role: undefined } });

  const onSubmit = handleSubmit(async (form) => {
    setFormError(null);
    try {
      await invite.mutateAsync({ email: form.email.trim(), role: form.role });
    } catch (failure) {
      if (!(failure instanceof ProblemError)) {
        setFormError(NO_CONNECTION);
        return;
      }
      const message = toUserMessage(failure.problem);
      // Who cannot be invited is a matter of the email: the message goes under it.
      if (failure.problem?.code === "ALREADY_MEMBER" || failure.problem?.errors?.email) setError("email", { message: failure.problem?.errors?.email?.[0] ?? message });
      else setFormError(message);
      return;
    }
    showNotice("Invitación enviada");
    router.back();
  });

  return (
    <FormScreen
      testID="invite-screen"
      title="Invitar a la academia"
      submitLabel="Enviar invitación"
      submitting={isSubmitting}
      formError={formError}
      requiredNote
      onSubmit={() => void onSubmit()}
    >
      <Controller
        control={control}
        name="email"
        render={({ field: { onChange, onBlur, value } }) => (
          <Input
            label="Correo"
            required
            value={value}
            onChangeText={onChange}
            onBlur={onBlur}
            error={errors.email?.message}
            keyboardType="email-address"
            autoCapitalize="none"
            autoCorrect={false}
            autoComplete="off"
          />
        )}
      />
      <InfoNote className="-mt-3">Le llega un enlace para entrar. Vence en 7 días.</InfoNote>
      <Controller
        control={control}
        name="role"
        render={({ field: { onChange, value } }) => (
          <View className="gap-2" accessibilityRole="radiogroup" accessibilityLabel="Qué puede hacer">
            <Text variant="label" className="font-semibold">
              Qué puede hacer *
            </Text>
            {INVITED_ROLES.map((option) => (
              <RoleCard key={option.value} title={option.title} detail={option.detail} chosen={value === option.value} invalid={!!errors.role} onPress={() => onChange(option.value as InvitedRole)} />
            ))}
            {errors.role ? (
              <Text variant="label" className="text-danger">
                {errors.role.message}
              </Text>
            ) : null}
          </View>
        )}
      />
    </FormScreen>
  );
}

// Selector card (6.5): for options that need an explanation; the chosen one is `primary-soft` with a 2 px `primary` border and a check.
function RoleCard({ title, detail, chosen, invalid, onPress }: { title: string; detail: string; chosen: boolean; invalid: boolean; onPress: () => void }) {
  return (
    <Pressable
      accessibilityRole="radio"
      accessibilityState={{ selected: chosen }}
      accessibilityLabel={`${title}. ${detail}`}
      onPress={onPress}
      className={`min-h-18 flex-row items-center gap-3 rounded-field border-2 px-3.5 py-3 active:opacity-70 ${chosen ? "border-primary bg-primary-soft" : invalid ? "border-danger bg-surface" : "border-transparent bg-surface"}`}
    >
      <View className="flex-1 gap-0.5">
        <Text variant="name" className="font-bold">
          {title}
        </Text>
        <Text variant="label" tone="muted">
          {detail}
        </Text>
      </View>
      {chosen ? (
        <View className="h-6 w-6 items-center justify-center rounded-full bg-primary">
          <CheckIcon tone="onPrimary" size={14} />
        </View>
      ) : (
        <View className="h-6 w-6 rounded-full border-2 border-neutral" />
      )}
    </Pressable>
  );
}
