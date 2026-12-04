import type { TaskHistoryPage } from "../types/history";
import { isTaskHistoryPage } from "../types/isTaskHistoryPage";
import { BoardApiError } from "./fetchTasks";

const HISTORY_URL = "/api/tasks/history";
const PAGE_SIZE = 20;
const REQUEST_TIMEOUT_MS = 2000;

export async function fetchHistoryPage(
  offset: number,
  signal?: AbortSignal,
): Promise<TaskHistoryPage> {
  const params = new URLSearchParams({ limit: String(PAGE_SIZE), offset: String(offset) });

  const timeout = AbortSignal.timeout(REQUEST_TIMEOUT_MS);
  const response = await fetch(`${HISTORY_URL}?${params}`, {
    cache: "no-store",
    signal: signal ? AbortSignal.any([signal, timeout]) : timeout,
  });

  if (!response.ok) {
    throw new BoardApiError(`GET ${HISTORY_URL} answered ${response.status}`);
  }

  let body: unknown;
  try {
    body = await response.json();
  } catch {
    throw new BoardApiError(`GET ${HISTORY_URL} answered with invalid JSON`);
  }

  if (!isTaskHistoryPage(body)) {
    throw new BoardApiError(`GET ${HISTORY_URL} answered with an unexpected shape`);
  }

  return body;
}
