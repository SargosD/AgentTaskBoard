import { STATUS_LABELS, type TaskItem, type TaskItemStatus } from "../../types/task";
import { TaskCard } from "../card/TaskCard";

type BoardColumnProps = Readonly<{
  status: TaskItemStatus;
  tasks: TaskItem[];
  today: Date;
}>;

export function BoardColumn({ status, tasks, today }: BoardColumnProps) {
  const label = STATUS_LABELS[status];

  return (
    <section
      aria-label={label}
      className="flex flex-col rounded-lg bg-gray-100 md:min-h-0"
    >
      <h2 className="shrink-0 px-3 pt-3 text-sm font-semibold uppercase tracking-wide text-gray-700">
        {label} ({tasks.length})
      </h2>
      <div className="flex flex-col gap-3 p-3 md:min-h-0 md:flex-1 md:overflow-y-auto">
        {tasks.length === 0 ? (
          <p className="text-sm text-gray-500">No tasks</p>
        ) : (
          tasks.map((task) => (
            <TaskCard key={task.id} task={task} today={today} />
          ))
        )}
      </div>
    </section>
  );
}
