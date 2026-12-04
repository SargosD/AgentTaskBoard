"use client";

import { ClockIcon } from "@heroicons/react/20/solid";
import { useRef, useState } from "react";
import { HistoryPanel } from "./HistoryPanel";

export function History() {
  const [open, setOpen] = useState(false);
  const buttonRef = useRef<HTMLButtonElement>(null);

  function close() {
    setOpen(false);
    buttonRef.current?.focus();
  }

  return (
    <>
      <button
        ref={buttonRef}
        type="button"
        aria-haspopup="dialog"
        onClick={() => setOpen(true)}
        className="inline-flex items-center gap-1.5 rounded-md border border-gray-300 bg-white px-3 py-1.5 text-sm font-medium text-gray-700 shadow-sm hover:bg-gray-50 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-500"
      >
        <ClockIcon aria-hidden="true" className="h-4 w-4" />
        History
      </button>
      {open && <HistoryPanel onClose={close} />}
    </>
  );
}
