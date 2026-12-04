import { Board } from "../features/board";

export default function Home() {
  return (
    <main className="flex flex-col gap-4 p-4 md:h-dvh">
      <h1 className="shrink-0 text-2xl font-bold">Agent Task Board</h1>
      <Board />
    </main>
  );
}
