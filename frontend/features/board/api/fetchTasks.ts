import { isTaskList } from "../types/isTaskList";
import type { TaskItem } from "../types/task";

const TASKS_URL = "/api/tasks";
const REQUEST_TIMEOUT_MS = 2000;

export class BoardApiError extends Error {
  constructor(message: string) {
    super(message);
    this.name = "BoardApiError";
  }
}

export async function fetchTasks(signal?: AbortSignal): Promise<TaskItem[]> {
  const timeout = AbortSignal.timeout(REQUEST_TIMEOUT_MS);
  const response = await fetch(TASKS_URL, {
    cache: "no-store",
    signal: signal ? AbortSignal.any([signal, timeout]) : timeout,
  });

  if (!response.ok) {
    throw new BoardApiError(`GET ${TASKS_URL} answered ${response.status}`);
  }

  let body: unknown;
  try {
    body = await response.json();
  } catch {
    throw new BoardApiError(`GET ${TASKS_URL} answered with invalid JSON`);
  }

  if (!isTaskList(body)) {
    throw new BoardApiError(`GET ${TASKS_URL} answered with an unexpected shape`);
  }

  return body;
}
