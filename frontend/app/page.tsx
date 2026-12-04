import { Board, History } from "../features/board";

export default function Home() {
  return (
    <main className="flex flex-col gap-4 p-4 md:h-dvh">
      <header className="flex shrink-0 items-center justify-between gap-4">
        <h1 className="text-2xl font-bold">Agent Task Board</h1>
        <History />
      </header>
      <Board />
    </main>
  );
}
