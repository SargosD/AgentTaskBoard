import type { TaskItem } from "../types/task";

export function buildTask(overrides: Partial<TaskItem> = {}): TaskItem {
  return {
    id: 5,
    key: "ATB-5",
    title: "Board UI",
    description: "Three columns of read-only cards",
    status: "InProgress",
    phase: "implement",
    route: "full",
    specGate: "APPROVED",
    planGate: "PENDING",
    blocked: false,
    blockedReason: null,
    nextStep: "run the gates",
    branch: "feature/ATB-5-board-ui",
    updatedAt: new Date(2026, 11, 4, 9, 30, 15).toISOString(),
    ...overrides,
  };
}
