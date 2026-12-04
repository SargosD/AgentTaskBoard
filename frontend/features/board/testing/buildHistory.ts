import type { HistoryItem, TaskHistoryPage } from "../types/history";
import { buildTask } from "./buildTask";

export function buildHistoryItem(id: number, overrides: Partial<HistoryItem> = {}): HistoryItem {
  return {
    ...buildTask({ id, key: `ATB-${id}`, title: `Task ${id}` }),
    deletedAt: new Date(2026, 11, 4, 9, 45, 0).toISOString(),
    ...overrides,
  };
}

export function buildHistoryPage(overrides: Partial<TaskHistoryPage> = {}): TaskHistoryPage {
  return {
    items: [buildHistoryItem(1)],
    nextOffset: null,
    totalCount: 1,
    ...overrides,
  };
}
