import { useEffect, useState } from "react";
import { FlatList, Keyboard, Pressable, TextInput, View } from "react-native";
import { router } from "expo-router";
import { SafeAreaView } from "react-native-safe-area-context";

import { problemOf } from "@/shared/api/problem-error";
import { useActiveTenant } from "@/shared/tenant/active-tenant";
import { useThemeColor } from "@/shared/theme/colors";
import { CheckIcon, CloseIcon, PersonIcon, SearchIcon } from "@/shared/ui/icons";
import { SectionTitle } from "@/shared/ui/section-title";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

import { usePlayerSearch } from "../api";
import { LetterHeader } from "../components/letter-header";
import { PlayerRow } from "../components/player-row";
import { hasSeveralInitials, initialOf } from "../labels";

const SEARCH_DELAY_MS = 300;

// Buscar (board 4): players by name or document; active by default, "Todos" for the rest.
// Guardians in the search arrive with HU-02.14.
export function SearchScreen() {
  const role = useActiveTenant((state) => state.tenant?.role);
  const muted = useThemeColor("textMuted");
  const [text, setText] = useState("");
  const [search, setSearch] = useState("");
  const [onlyActive, setOnlyActive] = useState(true);
  // Not offered to VIEWER, who cannot read consents.
  const [withoutConsent, setWithoutConsent] = useState(false);

  useEffect(() => {
    const timer = setTimeout(() => setSearch(text), SEARCH_DELAY_MS);
    return () => clearTimeout(timer);
  }, [text]);

  const { data, isPending, error, refetch, fetchNextPage, hasNextPage, isFetchingNextPage } = usePlayerSearch({
    search,
    onlyActive: onlyActive || withoutConsent,
    withoutConsent,
  });

  const empty = search.trim() ? (
    <EmptyState full icon={<SearchIcon tone="primary" />} message={`No encontramos a nadie con “${search.trim()}”`} action={{ label: "Borrar búsqueda", onPress: () => setText("") }} />
  ) : withoutConsent ? (
    <EmptyState full icon={<CheckIcon tone="primary" />} message="Todos los jugadores activos tienen autorización de datos" />
  ) : (
    <EmptyState full icon={<PersonIcon tone="primary" />} message="Aún no hay jugadores" />
  );

  return (
    <SafeAreaView testID="search-screen" edges={["top"]} className="flex-1 bg-background">
      {/* Tapping outside the field closes the keyboard, so the tab bar is reachable again. */}
      <Pressable accessible={false} onPress={Keyboard.dismiss} className="gap-4 px-5 pt-4">
        <Text variant="title" accessibilityRole="header">
          Buscar
        </Text>
        <View className="h-13 flex-row items-center gap-2 rounded-field bg-surface px-4">
          <SearchIcon tone="textMuted" size={20} />
          <TextInput
            accessibilityLabel="Buscar por nombre o documento"
            placeholder="Buscar por nombre o documento"
            placeholderTextColor={muted}
            value={text}
            onChangeText={setText}
            autoCorrect={false}
            returnKeyType="search"
            onSubmitEditing={Keyboard.dismiss}
            className="flex-1 text-body font-regular text-text"
          />
          {text ? (
            <Pressable accessibilityRole="button" accessibilityLabel="Borrar búsqueda" onPress={() => setText("")} className="-mr-2 h-11 w-11 items-center justify-center active:opacity-60">
              <CloseIcon tone="textMuted" size={18} />
            </Pressable>
          ) : null}
        </View>
        <View className="flex-row gap-2">
          <Chip label="Activos" selected={onlyActive && !withoutConsent} onPress={() => { setOnlyActive(true); setWithoutConsent(false); }} />
          <Chip label="Todos" selected={!onlyActive && !withoutConsent} onPress={() => { setOnlyActive(false); setWithoutConsent(false); }} />
          {/* HU-02.19: the consent filter replaces the warning in each row; VIEWER cannot read consents. */}
          {role !== "VIEWER" ? <Chip label="Sin autorización" selected={withoutConsent} onPress={() => setWithoutConsent(true)} /> : null}
        </View>
      </Pressable>

      {isPending ? <LoadingState /> : null}
      {error ? <ErrorState problem={problemOf(error)} onRetry={() => void refetch()} /> : null}
      {data ? (
        <FlatList
          data={data.items}
          keyExtractor={(player) => player.id}
          renderItem={({ item, index }) => (
            <>
              {hasSeveralInitials(data.items) && (index === 0 || initialOf(data.items[index - 1]!) !== initialOf(item)) ? <LetterHeader letter={initialOf(item)} /> : null}
              <PlayerRow player={item} onPress={() => router.push(`/players/${item.id}`)} />
            </>
          )}
          ItemSeparatorComponent={() => <View className="h-px bg-neutral" />}
          ListHeaderComponent={
            data.items.length > 0 ? (
              <View className="pt-4 pb-1">
                <SectionTitle
                  icon={<PersonIcon tone="primary" size={18} />}
                  title="Jugadores"
                  detail={data.totalCount === 1 ? "1 jugador" : `${data.totalCount} jugadores`}
                />
              </View>
            ) : undefined
          }
          ListEmptyComponent={empty}
          ListFooterComponent={isFetchingNextPage ? <LoadingState /> : undefined}
          onEndReached={() => {
            if (hasNextPage && !isFetchingNextPage) void fetchNextPage();
          }}
          onEndReachedThreshold={0.5}
          keyboardShouldPersistTaps="handled"
          keyboardDismissMode="on-drag"
          contentContainerClassName="px-5 pb-6"
        />
      ) : null}
    </SafeAreaView>
  );
}

function Chip({ label, selected, onPress }: { label: string; selected: boolean; onPress: () => void }) {
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityState={{ selected }}
      onPress={onPress}
      className={`h-9 justify-center rounded-full px-4 active:opacity-70 ${selected ? "bg-primary-soft" : "bg-surface"}`}
    >
      <Text variant="label" className={`font-bold ${selected ? "text-primary" : "text-text-muted"}`}>
        {label}
      </Text>
    </Pressable>
  );
}
