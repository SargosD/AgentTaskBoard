import { act, fireEvent, render, screen, within } from "@testing-library/react";
import { afterEach, describe, expect, test, vi } from "vitest";
import { QueryProvider } from "../../../../shared/providers/QueryProvider";
import { buildHistoryItem, buildHistoryPage } from "../../testing/buildHistory";
import type { TaskHistoryPage } from "../../types/history";
import { History } from "./History";

type Answer = TaskHistoryPage | "server-error";

function stubFetch(...answers: Answer[]) {
  let call = 0;
  const fetchMock = vi.fn<(url: string) => Promise<Response>>(async () => {
    const answer = answers[Math.min(call, answers.length - 1)];
    call += 1;
    return answer === "server-error"
      ? new Response("{}", { status: 500 })
      : new Response(JSON.stringify(answer), { status: 200 });
  });
  vi.stubGlobal("fetch", fetchMock);
  return fetchMock;
}

function renderHistory() {
  render(
    <QueryProvider>
      <History />
    </QueryProvider>,
  );
}

async function openPanel() {
  fireEvent.click(screen.getByRole("button", { name: "History" }));
  return screen.findByRole("dialog");
}

const firstPage = buildHistoryPage({
  items: [buildHistoryItem(3, { status: "Done" }), buildHistoryItem(2)],
  nextOffset: 2,
  totalCount: 3,
});
const lastPage = buildHistoryPage({ items: [buildHistoryItem(1)], totalCount: 3 });

describe("History", () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  test("opens the panel with the deleted tasks and the total", async () => {
    stubFetch(firstPage);
    renderHistory();

    const dialog = await openPanel();

    expect(dialog).toHaveAccessibleName("History");
    const card = await within(dialog).findByRole("article", { name: "ATB-3" });
    expect(dialog).toHaveAccessibleName("History (3)");
    expect(card).toHaveTextContent("Deleted");
    expect(card).toHaveTextContent("Done");
    expect(within(dialog).getByRole("article", { name: "ATB-2" })).toBeInTheDocument();
  });

  test("appends the next page on Load more and stops at the last page", async () => {
    const fetchMock = stubFetch(firstPage, lastPage);
    renderHistory();
    const dialog = await openPanel();

    fireEvent.click(await within(dialog).findByRole("button", { name: "Load more" }));

    expect(await within(dialog).findByRole("article", { name: "ATB-1" })).toBeInTheDocument();
    expect(within(dialog).getAllByRole("article")).toHaveLength(3);
    expect(within(dialog).queryByRole("button", { name: "Load more" })).not.toBeInTheDocument();
    expect(fetchMock.mock.calls[1]?.[0]).toBe("/api/tasks/history?limit=20&offset=2");
  });

  test("shows a card once when a deletion between pages repeats it", async () => {
    stubFetch(
      firstPage,
      buildHistoryPage({ items: [buildHistoryItem(2), buildHistoryItem(1)], totalCount: 4 }),
    );
    renderHistory();
    const dialog = await openPanel();

    fireEvent.click(await within(dialog).findByRole("button", { name: "Load more" }));

    expect(await within(dialog).findByRole("article", { name: "ATB-1" })).toBeInTheDocument();
    expect(within(dialog).getAllByRole("article", { name: "ATB-2" })).toHaveLength(1);
    expect(within(dialog).getAllByRole("article")).toHaveLength(3);
  });

  test("loads the next page when the end of the list scrolls into view", async () => {
    const callbacks: IntersectionObserverCallback[] = [];
    vi.stubGlobal(
      "IntersectionObserver",
      class {
        constructor(callback: IntersectionObserverCallback) {
          callbacks.push(callback);
        }
        observe() {}
        disconnect() {}
      },
    );
    stubFetch(firstPage, lastPage);
    renderHistory();
    const dialog = await openPanel();
    await within(dialog).findByRole("button", { name: "Load more" });

    act(() => {
      callbacks.at(-1)?.(
        [{ isIntersecting: true } as IntersectionObserverEntry],
        {} as IntersectionObserver,
      );
    });

    expect(await within(dialog).findByRole("article", { name: "ATB-1" })).toBeInTheDocument();
  });

  test("says so when nothing was deleted", async () => {
    stubFetch(buildHistoryPage({ items: [], totalCount: 0 }));
    renderHistory();

    const dialog = await openPanel();

    expect(await within(dialog).findByText("No deleted tasks")).toBeInTheDocument();
    expect(dialog).toHaveAccessibleName("History (0)");
  });

  test("shows an error with Retry that recovers", async () => {
    stubFetch("server-error", firstPage);
    renderHistory();
    const dialog = await openPanel();

    expect(await within(dialog).findByText("Could not load history")).toBeInTheDocument();
    fireEvent.click(within(dialog).getByRole("button", { name: "Retry" }));

    expect(await within(dialog).findByRole("article", { name: "ATB-3" })).toBeInTheDocument();
  });

  test("keeps loaded cards when the next page fails and retries it", async () => {
    stubFetch(firstPage, "server-error", lastPage);
    renderHistory();
    const dialog = await openPanel();

    fireEvent.click(await within(dialog).findByRole("button", { name: "Load more" }));

    expect(await within(dialog).findByText("Could not load history")).toBeInTheDocument();
    expect(within(dialog).getAllByRole("article")).toHaveLength(2);
    fireEvent.click(within(dialog).getByRole("button", { name: "Retry" }));

    expect(await within(dialog).findByRole("article", { name: "ATB-1" })).toBeInTheDocument();
    expect(within(dialog).queryByText("Could not load history")).not.toBeInTheDocument();
  });

  test.each([
    ["the close button", (dialog: HTMLElement) =>
      fireEvent.click(within(dialog).getByRole("button", { name: "Close history" }))],
    ["Escape", (dialog: HTMLElement) =>
      fireEvent(dialog, new Event("cancel", { cancelable: true }))],
    ["a click on the backdrop", (dialog: HTMLElement) => fireEvent.click(dialog)],
  ])("closes on %s and returns focus to the button", async (_, closeWith) => {
    stubFetch(firstPage);
    renderHistory();
    const dialog = await openPanel();

    closeWith(dialog);

    expect(screen.queryByRole("dialog")).not.toBeInTheDocument();
    expect(screen.getByRole("button", { name: "History" })).toHaveFocus();
  });

  test("keeps the panel open on a click inside it", async () => {
    stubFetch(firstPage);
    renderHistory();
    const dialog = await openPanel();

    fireEvent.click(await within(dialog).findByRole("article", { name: "ATB-3" }));

    expect(screen.getByRole("dialog")).toBeInTheDocument();
  });

  test("loads the history again on every open", async () => {
    const fetchMock = stubFetch(firstPage);
    renderHistory();
    const dialog = await openPanel();
    await within(dialog).findByRole("article", { name: "ATB-3" });
    fireEvent.click(within(dialog).getByRole("button", { name: "Close history" }));

    await openPanel();

    await vi.waitFor(() => expect(fetchMock).toHaveBeenCalledTimes(2));
  });
});
