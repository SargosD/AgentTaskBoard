import { describe, expect, test } from "vitest";
import { buildHistoryItem, buildHistoryPage } from "../testHistory";
import { isTaskHistoryPage } from "./isTaskHistoryPage";

describe("isTaskHistoryPage", () => {
  test("accepts a page as the API sends it", () => {
    const body = JSON.parse(
      JSON.stringify(buildHistoryPage({ nextOffset: 20, totalCount: 25 })),
    );

    expect(isTaskHistoryPage(body)).toBe(true);
  });

  test("accepts an empty last page", () => {
    expect(isTaskHistoryPage({ items: [], nextOffset: null, totalCount: 0 })).toBe(true);
  });

  test.each([
    ["no deletedAt", { ...buildHistoryItem(1), deletedAt: undefined }],
    ["null deletedAt", { ...buildHistoryItem(1), deletedAt: null }],
    ["unparseable deletedAt", { ...buildHistoryItem(1), deletedAt: "yesterday" }],
    ["a broken task field", { ...buildHistoryItem(1), status: "Archived" }],
  ])("rejects an item with %s", (_, item) => {
    expect(isTaskHistoryPage(buildHistoryPage({ items: [item as never] }))).toBe(false);
  });

  test.each([
    ["a string nextOffset", { nextOffset: "20" }],
    ["a negative nextOffset", { nextOffset: -20 }],
    ["a missing nextOffset", { nextOffset: undefined }],
    ["a negative totalCount", { totalCount: -1 }],
    ["a fractional totalCount", { totalCount: 1.5 }],
    ["a string totalCount", { totalCount: "1" }],
    ["items that are not an array", { items: {} }],
  ])("rejects a page with %s", (_, overrides) => {
    expect(isTaskHistoryPage({ ...buildHistoryPage(), ...overrides })).toBe(false);
  });

  test.each([null, [], "page"])("rejects %j", (value) => {
    expect(isTaskHistoryPage(value)).toBe(false);
  });
});
