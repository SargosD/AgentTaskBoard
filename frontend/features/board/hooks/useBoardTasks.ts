import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { fetchTasks } from "../api/fetchTasks";
import { boardKeys } from "../queryKeys";

const POLL_INTERVAL_MS = 2000;

export function useBoardTasks() {
  const query = useQuery({
    queryKey: boardKeys.tasks(),
    queryFn: ({ signal }) => fetchTasks(signal),
    refetchInterval: POLL_INTERVAL_MS,
  });
  const [unreachableSince, setUnreachableSince] = useState<Date | null>(null);

  if (query.isError && unreachableSince === null) {
    setUnreachableSince(new Date(query.errorUpdatedAt));
  }
  if (!query.isError && unreachableSince !== null) {
    setUnreachableSince(null);
  }

  return {
    tasks: query.data ?? [],
    isLoading: query.isPending,
    unreachableSince,
    dataUpdatedAt: query.dataUpdatedAt,
  };
}
