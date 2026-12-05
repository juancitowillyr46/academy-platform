// Based on the gluestack-ui v5 NativeWind v5 template (see apps/mobile/CLAUDE.md).
// No color scheme override: light and dark follow the phone (docs/conventions.md 6.5).
import { OverlayProvider } from "@gluestack-ui/core/overlay/creator";
import { ToastProvider } from "@gluestack-ui/core/toast/creator";
import React from "react";
import { View } from "react-native";

export function GluestackUIProvider({ children }: { children?: React.ReactNode }) {
  return (
    <View className="flex-1 bg-background">
      <OverlayProvider>
        <ToastProvider>{children}</ToastProvider>
      </OverlayProvider>
    </View>
  );
}
