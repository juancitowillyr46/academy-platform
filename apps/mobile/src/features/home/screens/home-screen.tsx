import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { View } from "react-native";
import { SafeAreaView } from "react-native-safe-area-context";

import { api } from "@/shared/api/api";
import { signOut } from "@/shared/auth/session";
import { Button, ButtonText } from "@/shared/ui/button";
import { ConfirmDialog } from "@/shared/ui/confirm-dialog";
import { Text } from "@/shared/ui/text";

// Placeholder start screen until HU-02.15 builds the real home (no sample data, 6.5).
// "Salir" moves to Academia › Tu cuenta with HU-01.11.
export function HomeScreen() {
  const [confirmingSignOut, setConfirmingSignOut] = useState(false);

  return (
    <SafeAreaView testID="home-screen" className="flex-1 bg-background px-5 pt-6">
      <Text variant="title">PlayerTech</Text>
      {__DEV__ ? <ApiCheck /> : null}
      <View className="grow" />
      <Button variant="secondary" className="mb-6" onPress={() => setConfirmingSignOut(true)}>
        <ButtonText>Salir</ButtonText>
      </Button>
      <ConfirmDialog
        open={confirmingSignOut}
        title="¿Salir de PlayerTech?"
        message="Para volver a entrar tendrás que escribir tu correo y tu contraseña."
        confirmLabel="Salir"
        onConfirm={() => {
          setConfirmingSignOut(false);
          void signOut();
        }}
        onCancel={() => setConfirmingSignOut(false)}
      />
    </SafeAreaView>
  );
}

// Development only: proves the phone reaches the API with the session (HU-10.03); HU-10.05 replaces it.
function ApiCheck() {
  const { data } = useQuery({
    queryKey: ["dev-api-check"],
    queryFn: async () => {
      const { data: tenants, response } = await api.GET("/api/v1/me/tenants");
      return `API ${response.status} · ${tenants?.length ?? 0} academias`;
    },
    retry: false,
  });
  return (
    <Text variant="label" tone="muted" className="mt-2">
      {data ?? "API …"}
    </Text>
  );
}
