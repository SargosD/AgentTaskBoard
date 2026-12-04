import type { HistoryItem, TaskHistoryPage } from "./history";
import { isRecord, isTaskItem } from "./isTaskList";

function isHistoryItem(value: unknown): value is HistoryItem {
  return (
    isRecord(value) &&
    typeof value.deletedAt === "string" &&
    !Number.isNaN(Date.parse(value.deletedAt)) &&
    isTaskItem(value)
  );
}

function isCount(value: unknown): value is number {
  return typeof value === "number" && Number.isInteger(value) && value >= 0;
}

export function isTaskHistoryPage(value: unknown): value is TaskHistoryPage {
  return (
    isRecord(value) &&
    Array.isArray(value.items) &&
    value.items.every(isHistoryItem) &&
    (value.nextOffset === null || isCount(value.nextOffset)) &&
    isCount(value.totalCount)
  );
}
