import { act, render, screen, within } from "@testing-library/react";
import { afterEach, beforeEach, describe, expect, test, vi } from "vitest";
import { QueryProvider } from "../../../../shared/providers/QueryProvider";
import type { TaskItem } from "../../types/task";
import { buildTask } from "../../testing/buildTask";
import { Board } from "./Board";

type Answer = { status: number; body: string } | "network-error";

function ok(tasks: TaskItem[]): Answer {
  return { status: 200, body: JSON.stringify(tasks) };
}

function stubFetch(...answers: Answer[]) {
  let call = 0;
  const fetchMock = vi.fn(async () => {
    const answer = answers[Math.min(call, answers.length - 1)];
    call += 1;
    if (answer === "network-error") {
      throw new TypeError("fetch failed");
    }
    return new Response(answer.body, {
      status: answer.status,
      headers: { "Content-Type": "application/json" },
    });
  });
  vi.stubGlobal("fetch", fetchMock);
  return fetchMock;
}

function renderBoard() {
  render(
    <QueryProvider>
      <Board />
    </QueryProvider>,
  );
}

async function advance(ms: number) {
  await act(async () => {
    await vi.advanceTimersByTimeAsync(ms);
    await vi.advanceTimersByTimeAsync(1);
  });
}

function column(name: string) {
  return screen.getByRole("region", { name });
}

describe("Board", () => {
  beforeEach(() => {
    vi.useFakeTimers({
      toFake: ["setTimeout", "clearTimeout", "setInterval", "clearInterval", "Date"],
    });
    vi.setSystemTime(new Date(2026, 11, 4, 10, 0, 0));
  });

  afterEach(() => {
    vi.useRealTimers();
    vi.unstubAllGlobals();
  });

  test("shows a loading text until the first answer", () => {
    vi.stubGlobal("fetch", vi.fn(() => new Promise<Response>(() => {})));

    renderBoard();

    expect(screen.getByText("Loading board...")).toBeInTheDocument();
    expect(screen.queryByRole("region")).not.toBeInTheDocument();
  });

  test("puts each task into the column of its status", async () => {
    const fetchMock = stubFetch(
      ok([
        buildTask({ id: 1, key: "ATB-1", status: "Done" }),
        buildTask({ id: 2, key: "ATB-2", status: "ToDo" }),
        buildTask({ id: 3, key: "ATB-3", status: "Done" }),
      ]),
    );

    renderBoard();
    await advance(0);

    expect(fetchMock).toHaveBeenCalledWith("/api/tasks", expect.anything());
    expect(
      within(column("To Do")).getByRole("heading", { name: "To Do (1)" }),
    ).toBeInTheDocument();
    expect(
      within(column("To Do")).getByRole("article", { name: "ATB-2" }),
    ).toBeInTheDocument();
    expect(within(column("In Progress")).getByText("No tasks")).toBeInTheDocument();
    expect(
      within(column("Done"))
        .getAllByRole("article")
        .map((card) => card.getAttribute("aria-label")),
    ).toEqual(["ATB-1", "ATB-3"]);
  });

  test("refreshes the board every 2 seconds", async () => {
    const fetchMock = stubFetch(
      ok([buildTask({ status: "InProgress" })]),
      ok([buildTask({ status: "Done" })]),
    );

    renderBoard();
    await advance(0);
    expect(
      within(column("In Progress")).getByRole("article", { name: "ATB-5" }),
    ).toBeInTheDocument();

    await advance(2000);

    expect(fetchMock).toHaveBeenCalledTimes(2);
    expect(
      within(column("Done")).getByRole("article", { name: "ATB-5" }),
    ).toBeInTheDocument();
    expect(within(column("In Progress")).getByText("No tasks")).toBeInTheDocument();
  });

  test("keeps the last data under a banner while the API fails, then recovers", async () => {
    stubFetch(
      ok([buildTask({ key: "ATB-5" })]),
      "network-error",
      { status: 502, body: "" },
      ok([buildTask({ id: 6, key: "ATB-6" })]),
      "network-error",
    );

    renderBoard();
    await advance(0);
    expect(screen.queryByRole("alert")).not.toBeInTheDocument();

    await advance(2000);
    expect(screen.getByRole("alert")).toHaveTextContent(
      "Board API unreachable since 10:00:02",
    );
    expect(screen.getByRole("article", { name: "ATB-5" })).toBeInTheDocument();

    await advance(2000);
    expect(screen.getByRole("alert")).toHaveTextContent(
      "Board API unreachable since 10:00:02",
    );
    expect(screen.getByRole("article", { name: "ATB-5" })).toBeInTheDocument();

    await advance(2000);
    expect(screen.queryByRole("alert")).not.toBeInTheDocument();
    expect(screen.getByRole("article", { name: "ATB-6" })).toBeInTheDocument();
    expect(screen.queryByRole("article", { name: "ATB-5" })).not.toBeInTheDocument();

    await advance(2000);
    expect(screen.getByRole("alert")).toHaveTextContent(
      "Board API unreachable since 10:00:08",
    );
  });

  test("shows the banner over empty columns when the first poll fails", async () => {
    stubFetch("network-error");

    renderBoard();
    await advance(0);

    expect(screen.getByRole("alert")).toHaveTextContent(
      "Board API unreachable since 10:00:00",
    );
    expect(screen.getAllByText("No tasks")).toHaveLength(3);
  });

  test.each<[string, Answer]>([
    ["a server error", { status: 500, body: "" }],
    ["a body that is not JSON", { status: 200, body: "<html></html>" }],
    ["a body of the wrong shape", { status: 200, body: JSON.stringify([{ id: 1 }]) }],
  ])("treats %s as unreachable", async (_, answer) => {
    stubFetch(answer);

    renderBoard();
    await advance(0);

    expect(screen.getByRole("alert")).toBeInTheDocument();
  });
});
