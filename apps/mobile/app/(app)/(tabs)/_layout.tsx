import { Tabs } from "expo-router/js-tabs";

import { TabBar } from "@/shared/ui/tab-bar";

// Bottom bar: Inicio and Buscar (HU-02.15), Academia (HU-01.11). Cobros (EP-05) is added by its story.
export default function TabsLayout() {
  return (
    <Tabs screenOptions={{ headerShown: false }} tabBar={(props) => <TabBar {...props} />}>
      <Tabs.Screen name="index" options={{ title: "Inicio" }} />
      <Tabs.Screen name="search" options={{ title: "Buscar" }} />
      <Tabs.Screen name="academy" options={{ title: "Academia" }} />
    </Tabs>
  );
}
