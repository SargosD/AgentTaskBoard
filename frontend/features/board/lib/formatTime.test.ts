import { describe, expect, test } from "vitest";
import { formatClock, formatTimestamp } from "./formatTime";

describe("formatClock", () => {
  test("shows local 24 h time with two-digit parts", () => {
    expect(formatClock(new Date(2026, 11, 4, 9, 5, 7))).toBe("09:05:07");
    expect(formatClock(new Date(2026, 11, 4, 23, 59, 0))).toBe("23:59:00");
  });
});

describe("formatTimestamp", () => {
  test("shows only the time for the reference day", () => {
    const updatedAt = new Date(2026, 11, 4, 0, 0, 1).toISOString();

    expect(formatTimestamp(updatedAt, new Date(2026, 11, 4, 18, 0, 0))).toBe(
      "00:00:01",
    );
  });

  test("adds the date for an earlier day", () => {
    const updatedAt = new Date(2026, 11, 3, 23, 59, 59).toISOString();

    expect(formatTimestamp(updatedAt, new Date(2026, 11, 4, 0, 0, 5))).toBe(
      "2026-12-03 23:59:59",
    );
  });
});
