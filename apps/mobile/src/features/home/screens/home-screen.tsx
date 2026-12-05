import { View } from "react-native";
import { SafeAreaView } from "react-native-safe-area-context";

import { SignOutButton } from "@/shared/auth/sign-out-button";
import { clearActiveTenant, useActiveTenant } from "@/shared/tenant/active-tenant";
import { useMyTenants } from "@/shared/tenant/use-my-tenants";
import { Button, ButtonText } from "@/shared/ui/button";
import { Text } from "@/shared/ui/text";

// Placeholder start screen until HU-02.15 builds the real home (no sample data, 6.5).
// "Cambiar de academia" and "Salir" move to Academia › Tu cuenta with HU-01.11.
export function HomeScreen() {
  const tenant = useActiveTenant((state) => state.tenant);
  const { data: myTenants } = useMyTenants();

  return (
    <SafeAreaView testID="home-screen" className="flex-1 bg-background px-5 pt-6">
      <Text variant="title">{tenant?.displayName}</Text>
      <View className="grow" />
      <View className="mb-6 gap-3">
        {myTenants && myTenants.length > 1 ? (
          <Button variant="secondary" onPress={() => void clearActiveTenant()}>
            <ButtonText>Cambiar de academia</ButtonText>
          </Button>
        ) : null}
        <SignOutButton />
      </View>
    </SafeAreaView>
  );
}
