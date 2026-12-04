"use client";

import { useBoardTasks } from "../../hooks/useBoardTasks";
import { TASK_STATUSES } from "../../types/task";
import { BoardColumn } from "./BoardColumn";
import { UnreachableBanner } from "./UnreachableBanner";

export function Board() {
  const { tasks, isLoading, unreachableSince, dataUpdatedAt } = useBoardTasks();
  const today = new Date(dataUpdatedAt);

  return (
    <div className="flex flex-col gap-4 md:min-h-0 md:flex-1">
      {unreachableSince && <UnreachableBanner since={unreachableSince} />}
      {isLoading ? (
        <p className="text-gray-600">Loading board...</p>
      ) : (
        <div className="grid grid-cols-1 items-start gap-4 md:min-h-0 md:flex-1 md:grid-cols-3 md:grid-rows-1 md:items-stretch">
          {TASK_STATUSES.map((status) => (
            <BoardColumn
              key={status}
              status={status}
              tasks={tasks.filter((task) => task.status === status)}
              today={today}
            />
          ))}
        </div>
      )}
    </div>
  );
}
