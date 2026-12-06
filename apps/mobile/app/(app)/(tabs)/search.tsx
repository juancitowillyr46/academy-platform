import { useLocalSearchParams } from "expo-router";

import { SearchScreen } from "@/features/players/screens/search-screen";

export default function SearchRoute() {
  const { filter, at } = useLocalSearchParams<{ filter?: string; at?: string }>();
  return <SearchScreen initialWithoutConsent={filter === "withoutConsent"} requestedAt={at} />;
}
