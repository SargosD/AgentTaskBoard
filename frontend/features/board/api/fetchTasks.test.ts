import { afterEach, describe, expect, test, vi } from "vitest";
import { fetchTasks } from "./fetchTasks";

function hangUntilAborted(_: RequestInfo | URL, init?: RequestInit) {
  return new Promise<Response>((_resolve, reject) => {
    init?.signal?.addEventListener("abort", () => reject(init.signal?.reason));
  });
}

describe("fetchTasks", () => {
  afterEach(() => {
    vi.unstubAllGlobals();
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
