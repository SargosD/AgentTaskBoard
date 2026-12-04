import { formatTimestamp } from "../../lib/formatTime";
import { STATUS_LABELS, type TaskItem } from "../../types/task";
import { DescriptionText } from "./DescriptionText";
import { StatusIcon, type StatusIconProps } from "./StatusIcon";

type TaskCardProps = Readonly<{
  task: TaskItem;
  today: Date;
  deletedAt?: string;
}>;

function gateIcon(gate: string, value: string | null): StatusIconProps | null {
  switch (value) {
    case "APPROVED":
      return { kind: "approved", label: `${gate} approved` };
    case "PENDING":
      return { kind: "pending", label: `${gate} pending` };
    default:
      return null;
  }
}

export function TaskCard({ task, today, deletedAt }: TaskCardProps) {
  const specIcon = gateIcon("Spec", task.specGate);
  const planIcon = gateIcon("Plan", task.planGate);
  const blockedLabel = task.blockedReason
    ? `Blocked: ${task.blockedReason}`
    : "Blocked";

  return (
    <article
      aria-label={task.key}
      className="flex flex-col divide-y divide-gray-100 rounded-md border border-gray-200 bg-white px-3 shadow-sm"
    >
      <div className="flex flex-col gap-2 py-3">
        <div className="flex items-center justify-between gap-2">
          <span className="font-mono text-xs font-semibold text-gray-600">
            {task.key}
          </span>
          <div className="flex items-center gap-1.5">
            {specIcon && <StatusIcon {...specIcon} />}
            {planIcon && <StatusIcon {...planIcon} />}
            {task.blocked && <StatusIcon kind="blocked" label={blockedLabel} />}
          </div>
        </div>
        <h3 className="font-semibold text-gray-900">{task.title}</h3>
        {task.description && <DescriptionText text={task.description} />}
      </div>
      {task.nextStep && (
        <div className="py-2">
          <div className="rounded-r border-l-2 border-blue-300 bg-blue-50 px-2 py-1.5">
            <p className="text-[10px] font-semibold uppercase tracking-wide text-blue-700">
              Next
            </p>
            <p className="line-clamp-2 text-xs text-gray-800" title={task.nextStep}>
              {task.nextStep}
            </p>
          </div>
        </div>
      )}
      <div className="flex items-center justify-between gap-2 py-2 text-xs">
        <span className="text-gray-500">
          {deletedAt
            ? `Deleted ${formatTimestamp(deletedAt, today)}`
            : `Updated ${formatTimestamp(task.updatedAt, today)}`}
        </span>
        <div className="flex items-center gap-1.5">
          {deletedAt && (
            <span className="rounded bg-gray-200 px-1.5 py-0.5 font-medium text-gray-700">
              {STATUS_LABELS[task.status]}
            </span>
          )}
          {task.phase && (
            <span className="rounded bg-gray-100 px-1.5 py-0.5 text-gray-600">
              {task.phase}
            </span>
          )}
        </div>
      </div>
    </article>
  );
}
