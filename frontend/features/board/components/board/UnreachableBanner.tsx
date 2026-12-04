import { formatClock } from "../../lib/formatTime";

export function UnreachableBanner({ since }: Readonly<{ since: Date }>) {
  return (
    <p
      role="alert"
      className="rounded-md bg-red-600 px-4 py-2 font-semibold text-white"
    >
      Board API unreachable since {formatClock(since)}
    </p>
  );
}
