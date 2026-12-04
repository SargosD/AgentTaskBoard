import { render, screen } from "@testing-library/react";
import { afterEach, expect, test, vi } from "vitest";
import { QueryProvider } from "../shared/providers/QueryProvider";
import Home from "./page";

afterEach(() => {
  vi.unstubAllGlobals();
});

test("renders the board heading and the board", () => {
  vi.stubGlobal("fetch", vi.fn(() => new Promise<Response>(() => {})));

  render(
    <QueryProvider>
      <Home />
    </QueryProvider>,
  );

  expect(
    screen.getByRole("heading", { level: 1, name: "Agent Task Board" }),
  ).toBeInTheDocument();
  expect(screen.getByText("Loading board...")).toBeInTheDocument();
  expect(screen.getByRole("button", { name: "History" })).toBeInTheDocument();
});
