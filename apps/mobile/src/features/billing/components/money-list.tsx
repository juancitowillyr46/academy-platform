import type { ReactElement } from "react";
import { FlatList } from "react-native";

import { problemOf } from "@/shared/api/problem-error";
import { CheckIcon } from "@/shared/ui/icons";
import { EmptyState, ErrorState, LoadingState } from "@/shared/ui/screen-state";
import { Text } from "@/shared/ui/text";

interface MoneyListProps<T> {
  query: {
    data: T[] | undefined;
    error: Error | null;
    refetch: () => unknown;
    fetchNextPage: () => unknown;
    hasNextPage: boolean;
    isFetchingNextPage: boolean;
  };
  keyOf: (item: T) => string;
  renderItem: (item: T) => ReactElement;
  /** Order of the list, above the first row. */
  caption?: string;
  emptyMessage: string;
}

/** A list that fills the screen and loads its next page at the end, with its loading, empty and error states (6.5). */
export function MoneyList<T>({ query, keyOf, renderItem, caption, emptyMessage }: MoneyListProps<T>) {
  if (query.error) return <ErrorState problem={problemOf(query.error)} onRetry={() => void query.refetch()} />;
  if (!query.data) return <LoadingState />;
  return (
    <FlatList
      data={query.data}
      keyExtractor={keyOf}
      renderItem={({ item }) => renderItem(item)}
      ListHeaderComponent={
        caption && query.data.length > 0 ? (
          <Text variant="label" tone="muted">
            {caption}
          </Text>
        ) : undefined
      }
      ListEmptyComponent={<EmptyState full icon={<CheckIcon tone="primary" />} message={emptyMessage} />}
      ListFooterComponent={query.isFetchingNextPage ? <LoadingState /> : undefined}
      onEndReached={() => {
        if (query.hasNextPage && !query.isFetchingNextPage) void query.fetchNextPage();
      }}
      onEndReachedThreshold={0.5}
      contentContainerClassName="px-5 pb-6"
    />
  );
}
