import { describe, expect, test } from "vitest";
import { isTaskList } from "./isTaskList";

const contractExample = {
  id: 1,
  key: "ATB-3",
  title: "Storage + read API",
  description: "...",
  status: "InProgress",
  phase: "implement",
  route: "full",
  specGate: "APPROVED",
  planGate: "APPROVED",
  blocked: false,
  blockedReason: null,
  nextStep: "run gates",
  branch: "feature/ATB-3-x",
  updatedAt: "2026-12-03T15:04:05.1234567Z",
};

function without(field: keyof typeof contractExample) {
  const copy: Record<string, unknown> = { ...contractExample };
  delete copy[field];
  return copy;
}

describe("isTaskList", () => {
  test("accepts the contract example", () => {
    expect(isTaskList([contractExample])).toBe(true);
  });

  test("accepts an empty board", () => {
    expect(isTaskList([])).toBe(true);
  });

  test("accepts fields the contract does not name", () => {
    const item = {
      ...contractExample,
      createdAt: "2026-12-03T15:00:00Z",
      deletedAt: null,
    };

    expect(isTaskList([item])).toBe(true);
  });

  test("accepts null in every optional text field", () => {
    const item = {
      ...contractExample,
      phase: null,
      route: null,
      specGate: null,
      planGate: null,
      nextStep: null,
      branch: null,
    };

    expect(isTaskList([item])).toBe(true);
  });

  test.each([
    ["an object instead of a list", contractExample],
    ["null", null],
    ["a list with a string item", ["ATB-3"]],
    ["a list with a null item", [null]],
    ["an unknown status", [{ ...contractExample, status: "Blocked" }]],
    ["a status in the wrong case", [{ ...contractExample, status: "inprogress" }]],
    ["a missing title", [without("title")]],
    ["a string id", [{ ...contractExample, id: "1" }]],
    ["blocked as a string", [{ ...contractExample, blocked: "false" }]],
    ["a missing optional field", [without("phase")]],
    ["a number in an optional text field", [{ ...contractExample, nextStep: 3 }]],
    ["an unparseable updatedAt", [{ ...contractExample, updatedAt: "yesterday" }]],
    ["one bad item among good ones", [contractExample, without("key")]],
  ])("rejects %s", (_, value) => {
    expect(isTaskList(value)).toBe(false);
  });
});
