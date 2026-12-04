import { render, screen } from "@testing-library/react";
import { describe, expect, test } from "vitest";
import { buildTask } from "../testTask";
import { TaskCard } from "./TaskCard";

const sameDay = new Date(2026, 11, 4, 12, 0, 0);

describe("TaskCard", () => {
  test("shows the task facts", () => {
    render(<TaskCard task={buildTask()} today={sameDay} />);

    expect(screen.getByRole("article", { name: "ATB-5" })).toHaveTextContent("ATB-5");
    expect(screen.getByRole("heading", { name: "Board UI" })).toBeInTheDocument();
    expect(screen.getByText("Three columns of read-only cards")).toBeInTheDocument();
    expect(screen.getByText("In Progress · implement")).toBeInTheDocument();
    expect(screen.getByText("Spec: APPROVED · Plan: PENDING")).toBeInTheDocument();
    expect(screen.getByText("Next: run the gates")).toBeInTheDocument();
    expect(screen.getByText("Updated 09:30:15")).toBeInTheDocument();
    expect(screen.queryByText("Blocked")).not.toBeInTheDocument();
  });

  test("does not show route or branch", () => {
    render(<TaskCard task={buildTask()} today={sameDay} />);

    const card = screen.getByRole("article");
    expect(card).not.toHaveTextContent("feature/ATB-5-board-ui");
    expect(card).not.toHaveTextContent("full");
  });

  test("shows the blocked badge with its reason", () => {
    const task = buildTask({ blocked: true, blockedReason: "waiting for gate 2" });

    render(<TaskCard task={task} today={sameDay} />);

    expect(screen.getByText("Blocked")).toBeInTheDocument();
    expect(screen.getByText("waiting for gate 2")).toBeInTheDocument();
  });

  test("leaves out the facts the task does not have", () => {
    const task = buildTask({
      status: "ToDo",
      phase: null,
      specGate: null,
      planGate: null,
      nextStep: null,
    });

    render(<TaskCard task={task} today={sameDay} />);

    expect(screen.getByText("To Do")).toBeInTheDocument();
    expect(screen.queryByText(/Spec:|Plan:/)).not.toBeInTheDocument();
    expect(screen.queryByText(/^Next:/)).not.toBeInTheDocument();
  });

  test("shows only the gate that is set", () => {
    const task = buildTask({ specGate: null, planGate: "n/a" });

    render(<TaskCard task={task} today={sameDay} />);

    expect(screen.getByText("Plan: n/a")).toBeInTheDocument();
  });

  test("adds the date when the task was updated on another day", () => {
    const task = buildTask({
      updatedAt: new Date(2026, 11, 2, 17, 45, 0).toISOString(),
    });

    render(<TaskCard task={task} today={sameDay} />);

    expect(screen.getByText("Updated 2026-12-02 17:45:00")).toBeInTheDocument();
  });
});
