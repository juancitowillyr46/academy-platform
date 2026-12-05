import { SafeAreaView } from "react-native-safe-area-context";

import { Text } from "@/shared/ui/text";

// Placeholder start screen until HU-02.15 builds the real home (no sample data, 6.5).
export function HomeScreen() {
  return (
    <SafeAreaView testID="home-screen" className="flex-1 bg-background px-5 pt-6">
      <Text variant="title">PlayerTech</Text>
    </SafeAreaView>
  );
}
