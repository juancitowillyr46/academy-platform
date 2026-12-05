import { Stack } from "expo-router";

// Screens for people without a session.
export default function AuthLayout() {
  return <Stack screenOptions={{ headerShown: false }} />;
}
