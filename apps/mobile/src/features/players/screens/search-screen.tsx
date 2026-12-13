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

import { useGuardianSearch, usePlayerSearch } from "../api";
import { ListRow } from "../components/guardian-list-row";
import { LetterHeader } from "../components/letter-header";
import { PlayerRow } from "../components/player-row";
import { guardianDetail, hasSeveralInitials, initialOf, listName, type GuardianListItem } from "../labels";

const SEARCH_DELAY_MS = 300;

// Buscar (board 4): players by name or document; active by default, "Todos" for the rest.
// With text, the guardians that match go below the players, without the player filters (HU-02.14).
export function SearchScreen() {
  const role = useActiveTenant((state) => state.tenant?.role);
  const muted = useThemeColor("textMuted");
  const [text, setText] = useState("");
  const [search, setSearch] = useState("");
  // One chip at a time. The last two are not offered to VIEWER, who cannot read consents nor charges.
  const [filter, setFilter] = useState<"ACTIVE" | "ALL" | "WITHOUT_CONSENT" | "WITHOUT_CHARGES">("ACTIVE");
  const withoutConsent = filter === "WITHOUT_CONSENT";
  const withoutCharges = filter === "WITHOUT_CHARGES";

  useEffect(() => {
    const timer = setTimeout(() => setSearch(text), SEARCH_DELAY_MS);
    return () => clearTimeout(timer);
  }, [text]);

  const { data, isPending, error, refetch, fetchNextPage, hasNextPage, isFetchingNextPage } = usePlayerSearch({
    search,
    onlyActive: filter !== "ALL",
    withoutConsent,
    withoutCharges,
  });

  const guardians = useGuardianSearch(search);

  // "Nobody" only when neither players nor guardians match.
  const empty = search.trim() ? (
    guardians.isPending || guardians.data?.items.length ? undefined : (
      <EmptyState full icon={<SearchIcon tone="primary" />} message={`No encontramos a nadie con “${search.trim()}”`} action={{ label: "Borrar búsqueda", onPress: () => setText("") }} />
    )
  ) : withoutCharges ? (
    <EmptyState full icon={<CheckIcon tone="primary" />} message="Todos los jugadores activos tienen cobros" />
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
        <View className="flex-row flex-wrap gap-2">
          <Chip label="Activos" selected={filter === "ACTIVE"} onPress={() => setFilter("ACTIVE")} />
          <Chip label="Todos" selected={filter === "ALL"} onPress={() => setFilter("ALL")} />
          {/* HU-02.19: the consent filter replaces the warning in each row; VIEWER cannot read consents. */}
          {role !== "VIEWER" ? (
            <>
              <Chip label="Sin autorización" selected={withoutConsent} onPress={() => setFilter("WITHOUT_CONSENT")} />
              <Chip label="Sin cobros" selected={withoutCharges} onPress={() => setFilter("WITHOUT_CHARGES")} />
            </>
          ) : null}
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
                  title="Jugadores"
                  detail={data.totalCount === 1 ? "1 jugador" : `${data.totalCount} jugadores`}
                />
              </View>
            ) : undefined
          }
          ListEmptyComponent={empty}
          ListFooterComponent={
            <>
              {isFetchingNextPage ? <LoadingState /> : null}
              {search.trim() && guardians.data && guardians.data.items.length > 0 ? (
                <GuardianSection items={guardians.data.items} totalCount={guardians.data.totalCount} />
              ) : null}
            </>
          }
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

function GuardianSection({ items, totalCount }: { items: GuardianListItem[]; totalCount: number }) {
  return (
    <View className="pt-4">
      <View className="pb-1">
        <SectionTitle title="Acudientes" detail={totalCount === 1 ? "1 acudiente" : `${totalCount} acudientes`} />
      </View>
      {items.map((guardian, index) => (
        <View key={guardian.id}>
          {hasSeveralInitials(items) && (index === 0 || initialOf(items[index - 1]!) !== initialOf(guardian)) ? <LetterHeader letter={initialOf(guardian)} /> : null}
          <ListRow title={listName(guardian)} detail={guardianDetail(guardian.players) ?? ""} onPress={() => router.push(`/guardians/${guardian.id}`)} />
        </View>
      ))}
    </View>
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
