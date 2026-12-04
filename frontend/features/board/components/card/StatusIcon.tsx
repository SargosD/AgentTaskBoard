import {
  CheckCircleIcon,
  ClockIcon,
  ExclamationTriangleIcon,
} from "@heroicons/react/16/solid";
import type { ComponentType, SVGProps } from "react";

type StatusIconKind = "approved" | "pending" | "blocked";

export type StatusIconProps = Readonly<{
  kind: StatusIconKind;
  label: string;
}>;

const ICONS: Record<
  StatusIconKind,
  { Icon: ComponentType<SVGProps<SVGSVGElement>>; color: string }
> = {
  approved: { Icon: CheckCircleIcon, color: "text-green-600" },
  pending: { Icon: ClockIcon, color: "text-amber-500" },
  blocked: { Icon: ExclamationTriangleIcon, color: "text-red-600" },
};

export function StatusIcon({ kind, label }: StatusIconProps) {
  const { Icon, color } = ICONS[kind];

  return (
    <span className="group relative inline-flex">
      <span
        role="img"
        aria-label={label}
        tabIndex={0}
        className={`${color} rounded focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500`}
      >
        <Icon aria-hidden="true" className="h-4 w-4" />
      </span>
      <span
        role="tooltip"
        className="invisible absolute right-0 top-full z-10 mt-1 w-max max-w-56 rounded bg-gray-900 px-2 py-1 text-xs text-white group-focus-within:visible group-hover:visible"
      >
        {label}
      </span>
    </span>
  );
}
