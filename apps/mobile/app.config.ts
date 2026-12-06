import type { ExpoConfig } from "expo/config";

const config: ExpoConfig = {
  name: "PlayerTech",
  slug: "academy-platform",
  version: "0.1.0",
  scheme: "academyplatform",
  orientation: "portrait",
  icon: "./assets/icon.png",
  // Dark mode follows the phone (6.5).
  userInterfaceStyle: "automatic",
  ios: { supportsTablet: false },
  android: {
    adaptiveIcon: {
      backgroundColor: "#FFFFFF",
      foregroundImage: "./assets/android-icon-foreground.png",
      backgroundImage: "./assets/android-icon-background.png",
      monochromeImage: "./assets/android-icon-monochrome.png",
    },
  },
  web: { favicon: "./assets/favicon.png" },
  plugins: ["expo-router", "expo-font", "expo-splash-screen", "@react-native-community/datetimepicker"],
};

export default config;
