import { handlesMoney } from "@academy-platform/domain";
import { Tabs } from "expo-router/js-tabs";

import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { TabBar } from "@/shared/ui/tab-bar";

// Bottom bar: Inicio and Buscar (HU-02.15), Cobros for who handles money (HU-05.09), Academia (HU-01.11).
export default function TabsLayout() {
  const seesMoney = handlesMoney(useActiveTenant((state) => state.tenant?.role));
  return (
    <Tabs screenOptions={{ headerShown: false }} tabBar={(props) => <TabBar {...props} />}>
      <Tabs.Screen name="index" options={{ title: "Inicio" }} />
      <Tabs.Screen name="search" options={{ title: "Buscar" }} />
      <Tabs.Screen name="charges" options={{ title: "Cobros", href: seesMoney ? undefined : null }} />
      <Tabs.Screen name="academy" options={{ title: "Academia" }} />
    </Tabs>
  );
}
