import { TASK_STATUSES, type TaskItem } from "./task";

const NULLABLE_TEXT_FIELDS = [
  "phase",
  "route",
  "specGate",
  "planGate",
  "blockedReason",
  "nextStep",
  "branch",
] as const satisfies readonly (keyof TaskItem)[];

export function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null && !Array.isArray(value);
}

export function isTaskItem(value: unknown): value is TaskItem {
  if (!isRecord(value)) {
    return false;
  }

  return (
    typeof value.id === "number" &&
    typeof value.key === "string" &&
    typeof value.title === "string" &&
    typeof value.description === "string" &&
    TASK_STATUSES.some((status) => status === value.status) &&
    typeof value.blocked === "boolean" &&
    typeof value.updatedAt === "string" &&
    !Number.isNaN(Date.parse(value.updatedAt)) &&
    NULLABLE_TEXT_FIELDS.every(
      (field) => value[field] === null || typeof value[field] === "string",
    )
  );
}

export function isTaskList(value: unknown): value is TaskItem[] {
  return Array.isArray(value) && value.every(isTaskItem);
}
