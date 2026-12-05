import { Tabs } from "expo-router/js-tabs";

import { TabBar } from "@/shared/ui/tab-bar";

// Bottom bar (HU-02.15): Inicio and Buscar. Cobros (EP-05) and Academia (HU-01.11) are added by their stories.
export default function TabsLayout() {
  return (
    <Tabs screenOptions={{ headerShown: false }} tabBar={(props) => <TabBar {...props} />}>
      <Tabs.Screen name="index" options={{ title: "Inicio" }} />
      <Tabs.Screen name="search" options={{ title: "Buscar" }} />
    </Tabs>
  );
}
