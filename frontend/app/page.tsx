import { Board } from "../features/board";

export default function Home() {
  return (
    <main className="mx-auto flex max-w-7xl flex-col gap-4 p-4">
      <h1 className="text-2xl font-bold">Agent Task Board</h1>
      <Board />
    </main>
  );
}
