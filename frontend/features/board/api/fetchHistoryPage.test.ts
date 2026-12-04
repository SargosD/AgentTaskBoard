import { afterEach, describe, expect, test, vi } from "vitest";
import { buildHistoryPage } from "../testHistory";
import { fetchHistoryPage } from "./fetchHistoryPage";
import { BoardApiError } from "./fetchTasks";

function stubAnswer(body: string, status = 200) {
  const fetchMock = vi.fn(async () => new Response(body, { status }));
  vi.stubGlobal("fetch", fetchMock);
  return fetchMock;
}

function requestedUrl(fetchMock: ReturnType<typeof stubAnswer>) {
  return fetchMock.mock.calls[0]?.at(0);
}

describe("fetchHistoryPage", () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  test("asks for the first page at offset 0", async () => {
    const page = buildHistoryPage({ nextOffset: 20, totalCount: 30 });
    const fetchMock = stubAnswer(JSON.stringify(page));

    await expect(fetchHistoryPage(0)).resolves.toEqual(page);
    expect(requestedUrl(fetchMock)).toBe("/api/tasks/history?limit=20&offset=0");
  });

  test("asks for a later page at its offset", async () => {
    const fetchMock = stubAnswer(JSON.stringify(buildHistoryPage()));

    await fetchHistoryPage(20);

    expect(requestedUrl(fetchMock)).toBe("/api/tasks/history?limit=20&offset=20");
  });

  test.each([
    ["a non-2xx answer", "{}", 400],
    ["invalid JSON", "not json", 200],
    ["an unexpected shape", JSON.stringify([]), 200],
  ])("throws a BoardApiError on %s", async (_, body, status) => {
    stubAnswer(body, status);

    await expect(fetchHistoryPage(0)).rejects.toBeInstanceOf(BoardApiError);
  });
});
