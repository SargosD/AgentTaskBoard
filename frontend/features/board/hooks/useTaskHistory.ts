import { useInfiniteQuery } from "@tanstack/react-query";
import { fetchHistoryPage } from "../api/fetchHistoryPage";
import { boardKeys } from "../queryKeys";
import type { HistoryItem } from "../types/history";

function uniqueById(items: HistoryItem[]): HistoryItem[] {
  const seen = new Set<number>();
  return items.filter((item) => {
    if (seen.has(item.id)) {
      return false;
    }
    seen.add(item.id);
    return true;
  });
}

export function useTaskHistory() {
  const query = useInfiniteQuery({
    queryKey: boardKeys.history(),
    queryFn: ({ pageParam, signal }) => fetchHistoryPage(pageParam, signal),
    initialPageParam: 0,
    getNextPageParam: (lastPage) => lastPage.nextOffset,
    gcTime: 0,
    refetchOnWindowFocus: false,
  });
  const pages = query.data?.pages ?? [];

  return {
    items: uniqueById(pages.flatMap((page) => page.items)),
    totalCount: pages.at(-1)?.totalCount ?? null,
    isPending: query.isPending,
    isLoadError: query.isError && !query.isFetchNextPageError,
    isFetchNextPageError: query.isFetchNextPageError,
    hasNextPage: query.hasNextPage,
    isFetchingNextPage: query.isFetchingNextPage,
    fetchNextPage: query.fetchNextPage,
    refetch: query.refetch,
    dataUpdatedAt: query.dataUpdatedAt,
  };
}

export type TaskHistory = ReturnType<typeof useTaskHistory>;
