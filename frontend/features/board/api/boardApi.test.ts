import { afterEach, describe, expect, test, vi } from "vitest";
import { buildHistoryPage } from "../testing/buildHistory";
import { BoardApiError, fetchHistoryPage, fetchTasks } from "./boardApi";

function stubAnswer(body: string, status = 200) {
  const fetchMock = vi.fn(async () => new Response(body, { status }));
  vi.stubGlobal("fetch", fetchMock);
  return fetchMock;
}

function requestedUrl(fetchMock: ReturnType<typeof stubAnswer>) {
  return fetchMock.mock.calls[0]?.at(0);
}

function hangUntilAborted(_: RequestInfo | URL, init?: RequestInit) {
  return new Promise<Response>((_resolve, reject) => {
    init?.signal?.addEventListener("abort", () => reject(init.signal?.reason));
  });
}

afterEach(() => {
  vi.unstubAllGlobals();
});

describe("fetchTasks", () => {
  test("asks for the active tasks", async () => {
    const fetchMock = stubAnswer("[]");

    await expect(fetchTasks()).resolves.toEqual([]);
    expect(requestedUrl(fetchMock)).toBe("/api/tasks");
  });

  test("gives up on a request that hangs for 2 seconds", async () => {
    vi.stubGlobal("fetch", vi.fn(hangUntilAborted));

    await expect(fetchTasks()).rejects.toThrow();
  });

  test("stops when the caller aborts", async () => {
    vi.stubGlobal("fetch", vi.fn(hangUntilAborted));
    const controller = new AbortController();

    const result = fetchTasks(controller.signal);
    controller.abort();

    await expect(result).rejects.toThrow();
  });
});

describe("fetchHistoryPage", () => {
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
});

describe.each([
  ["fetchTasks", "/api/tasks", () => fetchTasks()],
  ["fetchHistoryPage", "/api/tasks/history", () => fetchHistoryPage(0)],
])("%s", (_, path, call) => {
  test.each([
    ["a non-2xx answer", "{}", 400, `GET ${path} answered 400`],
    ["invalid JSON", "not json", 200, `GET ${path} answered with invalid JSON`],
    ["an unexpected shape", JSON.stringify({ unexpected: true }), 200, `GET ${path} answered with an unexpected shape`],
  ])("throws a BoardApiError on %s", async (_, body, status, message) => {
    stubAnswer(body, status);

    const result = call();

    await expect(result).rejects.toBeInstanceOf(BoardApiError);
    await expect(result).rejects.toThrow(message);
  });
});
