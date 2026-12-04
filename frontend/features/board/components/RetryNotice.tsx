export const ACTION_CLASS =
  "rounded-md border border-gray-300 bg-white px-3 py-1.5 text-sm font-medium text-gray-700 hover:bg-gray-50 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500";

export function RetryNotice({ onRetry }: Readonly<{ onRetry: () => void }>) {
  return (
    <div className="flex flex-col items-start gap-2">
      <p className="text-sm text-red-700">Could not load history</p>
      <button type="button" className={ACTION_CLASS} onClick={onRetry}>
        Retry
      </button>
    </div>
  );
}
