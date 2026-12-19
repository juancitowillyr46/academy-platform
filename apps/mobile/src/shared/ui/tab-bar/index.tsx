import { Pressable, View } from "react-native";
import type { BottomTabBarProps } from "expo-router/js-tabs";

import { HomeIcon, SearchIcon, ShieldIcon, WalletIcon } from "@/shared/ui/icons";
import { Text } from "@/shared/ui/text";

const ICONS: Record<string, typeof HomeIcon> = { index: HomeIcon, search: SearchIcon, charges: WalletIcon, academy: ShieldIcon };

// Bottom bar of the design system (6.5): height 64 plus the safe area, `surface` background;
// active tab: 56 × 30 `primary-soft` pill, `primary` icon, 12 / 700 text.
export function TabBar({ state, descriptors, navigateToTab, insets }: BottomTabBarProps) {
  return (
    <View className="flex-row bg-surface" style={{ paddingBottom: insets.bottom }}>
      {state.routes.map((route, index) => {
        const focused = state.index === index;
        const title = descriptors[route.key]?.options.title ?? route.name;
        const Icon = ICONS[route.name] ?? HomeIcon;
        return (
          <Pressable
            key={route.key}
            accessibilityRole="tab"
            accessibilityState={{ selected: focused }}
            accessibilityLabel={title}
            onPress={() => {
              if (!focused) navigateToTab(route.key);
            }}
            className="h-16 flex-1 items-center justify-center gap-1"
          >
            <View className={`h-7.5 w-14 items-center justify-center rounded-full ${focused ? "bg-primary-soft" : ""}`}>
              <Icon tone={focused ? "primary" : "textMuted"} size={22} />
            </View>
            <Text variant="tab" className={focused ? "font-bold text-primary" : "text-text-muted"}>
              {title}
            </Text>
          </Pressable>
        );
      })}
    </View>
  );
}
