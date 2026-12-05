import "../global.css";

import { QueryClientProvider } from "@tanstack/react-query";
import { useFonts } from "expo-font";
import { Stack } from "expo-router";
import * as SplashScreen from "expo-splash-screen";
import { useEffect } from "react";
import { SafeAreaProvider } from "react-native-safe-area-context";

import { queryClient } from "@/shared/api/query-client";
import { SessionProvider, useSession } from "@/shared/auth/session";
import { clearActiveTenant, hydrateActiveTenant, selectActiveTenant, useActiveTenant } from "@/shared/tenant/active-tenant";
import { useMyTenants } from "@/shared/tenant/use-my-tenants";
import { BrandProvider } from "@/shared/theme/brand";
import { appFonts } from "@/shared/theme/fonts";
import { GluestackUIProvider } from "@/shared/ui/gluestack-ui-provider";

SplashScreen.preventAutoHideAsync();

/** Reads the stored academy for the signed-in user and checks it against `/me/tenants`. */
function useActiveTenantSync(userId: string | null) {
  const { tenant, hydrated, userId: tenantUserId } = useActiveTenant();
  const { data: myTenants } = useMyTenants();

  useEffect(() => {
    if (userId && tenantUserId !== userId) void hydrateActiveTenant(userId);
  }, [userId, tenantUserId]);

  useEffect(() => {
    if (!tenant || !myTenants) return;
    const fresh = myTenants.find((item) => item.tenantId === tenant.tenantId);
    // Access lost (disabled member or suspended academy): back to the selector.
    if (!fresh) void clearActiveTenant();
    else if (JSON.stringify(fresh) !== JSON.stringify(tenant)) void selectActiveTenant(fresh);
  }, [tenant, myTenants]);

  return { tenant, ready: userId === null || (hydrated && tenantUserId === userId) };
}

function RootNavigator() {
  const [fontsLoaded, fontError] = useFonts(appFonts);
  const { session, isLoading } = useSession();
  const { tenant, ready: tenantReady } = useActiveTenantSync(session?.user.id ?? null);
  const ready = (fontsLoaded || fontError !== null) && !isLoading && tenantReady;

  useEffect(() => {
    if (ready) SplashScreen.hideAsync();
  }, [ready]);

  // Keep the splash screen until Public Sans, the stored session and the stored academy are read,
  // so text never flashes in another font and no screen flashes before the right one.
  if (!ready) return null;

  const signedIn = session !== null;
  return (
    <BrandProvider primaryColor={signedIn ? (tenant?.primaryColor ?? null) : null}>
      <Stack screenOptions={{ headerShown: false }}>
        <Stack.Protected guard={signedIn && tenant !== null}>
          <Stack.Screen name="(app)" />
        </Stack.Protected>
        <Stack.Protected guard={signedIn && tenant === null}>
          <Stack.Screen name="select-tenant" />
        </Stack.Protected>
        <Stack.Protected guard={!signedIn}>
          <Stack.Screen name="(auth)" />
        </Stack.Protected>
      </Stack>
    </BrandProvider>
  );
}

export default function RootLayout() {
  return (
    <QueryClientProvider client={queryClient}>
      <SafeAreaProvider>
        <GluestackUIProvider>
          <SessionProvider>
            <RootNavigator />
          </SessionProvider>
        </GluestackUIProvider>
      </SafeAreaProvider>
    </QueryClientProvider>
  );
}
