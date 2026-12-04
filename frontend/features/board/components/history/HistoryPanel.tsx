import { XMarkIcon } from "@heroicons/react/20/solid";
import { useEffect, useId, useRef, type MouseEvent, type SyntheticEvent } from "react";
import { useTaskHistory } from "../../hooks/useTaskHistory";
import { HistoryList } from "./HistoryList";

export function HistoryPanel({ onClose }: Readonly<{ onClose: () => void }>) {
  const dialogRef = useRef<HTMLDialogElement>(null);
  const titleId = useId();
  const history = useTaskHistory();

  useEffect(() => {
    const dialog = dialogRef.current;
    if (dialog && !dialog.open) {
      dialog.showModal();
    }
  }, []);

  function close() {
    dialogRef.current?.close();
    onClose();
  }

  function closeOnEscape(event: SyntheticEvent<HTMLDialogElement>) {
    event.preventDefault();
    close();
  }

  function closeOnBackdrop(event: MouseEvent<HTMLDialogElement>) {
    if (event.target === event.currentTarget) {
      close();
    }
  }

  return (
    <dialog
      ref={dialogRef}
      aria-labelledby={titleId}
      onCancel={closeOnEscape}
      onClick={closeOnBackdrop}
      className="fixed inset-y-0 right-0 left-auto m-0 h-dvh max-h-none w-full max-w-none border-0 bg-gray-100 p-0 shadow-xl backdrop:bg-black/30 md:w-96"
    >
      <div className="flex h-full flex-col">
        <div className="flex shrink-0 items-center justify-between gap-2 border-b border-gray-200 bg-white px-4 py-3">
          <h2 id={titleId} className="text-lg font-semibold text-gray-900">
            {history.totalCount === null ? "History" : `History (${history.totalCount})`}
          </h2>
          <button
            type="button"
            aria-label="Close history"
            onClick={close}
            className="rounded p-1 text-gray-500 hover:bg-gray-100 hover:text-gray-700 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500"
          >
            <XMarkIcon aria-hidden="true" className="h-5 w-5" />
          </button>
        </div>
        <div className="min-h-0 flex-1 overflow-y-auto p-3">
          <HistoryList history={history} />
        </div>
      </div>
    </dialog>
  );
}
