import { formatUpdated } from "../lib/formatTime";
import { STATUS_LABELS, type TaskItem } from "../types/task";

type TaskCardProps = Readonly<{
  task: TaskItem;
  today: Date;
}>;

export function TaskCard({ task, today }: TaskCardProps) {
  const status = STATUS_LABELS[task.status];
  const gates = [
    task.specGate ? `Spec: ${task.specGate}` : null,
    task.planGate ? `Plan: ${task.planGate}` : null,
  ]
    .filter((part) => part !== null)
    .join(" · ");

  return (
    <article
      aria-label={task.key}
      className="flex flex-col gap-2 rounded-md border border-gray-200 bg-white p-3 shadow-sm"
    >
      <div className="flex items-center justify-between gap-2">
        <span className="font-mono text-xs font-semibold text-gray-600">
          {task.key}
        </span>
        {task.blocked && (
          <span className="rounded bg-red-600 px-2 py-0.5 text-xs font-semibold text-white">
            Blocked
          </span>
        )}
      </div>
      <h3 className="font-semibold text-gray-900">{task.title}</h3>
      <p className="line-clamp-4 whitespace-pre-wrap text-sm text-gray-700">
        {task.description}
      </p>
      {task.blocked && task.blockedReason && (
        <p className="text-sm text-red-700">{task.blockedReason}</p>
      )}
      <p className="text-xs text-gray-600">
        {task.phase ? `${status} · ${task.phase}` : status}
      </p>
      {gates && <p className="text-xs text-gray-600">{gates}</p>}
      {task.nextStep && (
        <p className="text-xs text-gray-800">Next: {task.nextStep}</p>
      )}
      <p className="text-xs text-gray-500">
        Updated {formatUpdated(task.updatedAt, today)}
      </p>
    </article>
  );
}
