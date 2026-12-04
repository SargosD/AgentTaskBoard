export const TASK_STATUSES = ["ToDo", "InProgress", "Done"] as const;

export type TaskItemStatus = (typeof TASK_STATUSES)[number];

export const STATUS_LABELS: Record<TaskItemStatus, string> = {
  ToDo: "To Do",
  InProgress: "In Progress",
  Done: "Done",
};

export type TaskItem = {
  id: number;
  key: string;
  title: string;
  description: string;
  status: TaskItemStatus;
  phase: string | null;
  route: string | null;
  specGate: string | null;
  planGate: string | null;
  blocked: boolean;
  blockedReason: string | null;
  nextStep: string | null;
  branch: string | null;
  updatedAt: string;
};
