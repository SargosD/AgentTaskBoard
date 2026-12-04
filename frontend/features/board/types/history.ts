import { z } from "zod";
import { dateStringSchema, taskItemSchema } from "./task";

const countSchema = z.number().int().nonnegative();

export const historyItemSchema = taskItemSchema.extend({
  deletedAt: dateStringSchema,
});

export const taskHistoryPageSchema = z.object({
  items: z.array(historyItemSchema),
  nextOffset: countSchema.nullable(),
  totalCount: countSchema,
});

export type HistoryItem = z.infer<typeof historyItemSchema>;

export type TaskHistoryPage = z.infer<typeof taskHistoryPageSchema>;
