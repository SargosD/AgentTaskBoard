import type { z } from "zod";
import { taskHistoryPageSchema, type TaskHistoryPage } from "../types/history";
import { taskListSchema, type TaskItem } from "../types/task";

const TASKS_URL = "/api/tasks";
const HISTORY_URL = "/api/tasks/history";
const PAGE_SIZE = 20;
const REQUEST_TIMEOUT_MS = 2000;

export class BoardApiError extends Error {
  constructor(message: string) {
    super(message);
    this.name = "BoardApiError";
  }
}

export function fetchTasks(signal?: AbortSignal): Promise<TaskItem[]> {
  return getJson(TASKS_URL, taskListSchema, signal);
}

export function fetchHistoryPage(offset: number, signal?: AbortSignal): Promise<TaskHistoryPage> {
  const params = new URLSearchParams({ limit: String(PAGE_SIZE), offset: String(offset) });
  return getJson(HISTORY_URL, taskHistoryPageSchema, signal, params);
}

async function getJson<T>(
  url: string,
  schema: z.ZodType<T>,
  signal?: AbortSignal,
  params?: URLSearchParams,
): Promise<T> {
  const timeout = AbortSignal.timeout(REQUEST_TIMEOUT_MS);
  const response = await fetch(params ? `${url}?${params}` : url, {
    cache: "no-store",
    signal: signal ? AbortSignal.any([signal, timeout]) : timeout,
  });

  if (!response.ok) {
    throw new BoardApiError(`GET ${url} answered ${response.status}`);
  }

  let body: unknown;
  try {
    body = await response.json();
  } catch {
    throw new BoardApiError(`GET ${url} answered with invalid JSON`);
  }

  const parsed = schema.safeParse(body);
  if (!parsed.success) {
    throw new BoardApiError(`GET ${url} answered with an unexpected shape`);
  }

  return parsed.data;
}
