import { Stack } from "expo-router";

// Screens that need a session; the root layout sends anyone without one to the login.
export default function AppLayout() {
  return <Stack screenOptions={{ headerShown: false }} />;
}
