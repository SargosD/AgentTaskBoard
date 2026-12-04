import { useEffect, useRef } from "react";
import type { TaskHistory } from "../../hooks/useTaskHistory";
import { TaskCard } from "../card/TaskCard";
import { RetryNotice } from "./RetryNotice";

export function HistoryList({ history }: Readonly<{ history: TaskHistory }>) {
  const loadMoreRef = useRef<HTMLButtonElement>(null);
  const { hasNextPage, isFetchingNextPage, isFetchNextPageError, fetchNextPage } = history;

  useEffect(() => {
    const button = loadMoreRef.current;
    if (!button || typeof IntersectionObserver === "undefined" || isFetchingNextPage) {
      return;
    }

    const observer = new IntersectionObserver((entries) => {
      if (entries.some((entry) => entry.isIntersecting)) {
        void fetchNextPage();
      }
    });
    observer.observe(button);
    return () => observer.disconnect();
  }, [hasNextPage, isFetchingNextPage, isFetchNextPageError, fetchNextPage]);

  if (history.isPending) {
    return <p className="text-sm text-gray-600">Loading...</p>;
  }

  if (history.isLoadError) {
    return <RetryNotice onRetry={() => void history.refetch()} />;
  }

  if (history.items.length === 0) {
    return <p className="text-sm text-gray-500">No deleted tasks</p>;
  }

  const today = new Date(history.dataUpdatedAt);

  return (
    <div className="flex flex-col gap-3">
      {history.items.map((item) => (
        <TaskCard key={item.id} task={item} deletedAt={item.deletedAt} today={today} />
      ))}
      {isFetchNextPageError ? (
        <RetryNotice onRetry={() => void fetchNextPage()} />
      ) : (
        hasNextPage && (
          <button
            ref={loadMoreRef}
            type="button"
            className="rounded-md border border-gray-300 bg-white px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500"
            disabled={isFetchingNextPage}
            onClick={() => void fetchNextPage()}
          >
            {isFetchingNextPage ? "Loading..." : "Load more"}
          </button>
        )
      )}
    </div>
  );
}
