import { z } from "zod";

export const TASK_STATUSES = ["ToDo", "InProgress", "Done"] as const;

export type TaskItemStatus = (typeof TASK_STATUSES)[number];

export const STATUS_LABELS: Record<TaskItemStatus, string> = {
  ToDo: "To Do",
  InProgress: "In Progress",
  Done: "Done",
};

export const dateStringSchema = z.string().refine((value) => !Number.isNaN(Date.parse(value)));

export const taskItemSchema = z.object({
  id: z.number(),
  key: z.string(),
  title: z.string(),
  description: z.string(),
  status: z.enum(TASK_STATUSES),
  phase: z.string().nullable(),
  route: z.string().nullable(),
  specGate: z.string().nullable(),
  planGate: z.string().nullable(),
  blocked: z.boolean(),
  blockedReason: z.string().nullable(),
  nextStep: z.string().nullable(),
  branch: z.string().nullable(),
  updatedAt: dateStringSchema,
});

export const taskListSchema = z.array(taskItemSchema);

export type TaskItem = z.infer<typeof taskItemSchema>;
