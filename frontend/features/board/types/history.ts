import type { TaskItem } from "./task";

export type HistoryItem = TaskItem & {
  deletedAt: string;
};

export type TaskHistoryPage = {
  items: HistoryItem[];
  nextOffset: number | null;
  totalCount: number;
};
