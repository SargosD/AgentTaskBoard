import { STATUS_LABELS, type TaskItem, type TaskItemStatus } from "../types/task";
import { TaskCard } from "./TaskCard";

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
      className="flex flex-col gap-3 rounded-lg bg-gray-100 p-3"
    >
      <h2 className="text-sm font-semibold uppercase tracking-wide text-gray-700">
        {label} ({tasks.length})
      </h2>
      {tasks.length === 0 ? (
        <p className="text-sm text-gray-500">No tasks</p>
      ) : (
        tasks.map((task) => (
          <TaskCard key={task.id} task={task} today={today} />
        ))
      )}
    </section>
  );
}
