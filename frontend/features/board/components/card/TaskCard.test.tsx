import { fireEvent, render, screen } from "@testing-library/react";
import { afterEach, describe, expect, test, vi } from "vitest";
import { buildTask } from "../../testing/buildTask";
import { TaskCard } from "./TaskCard";

const sameDay = new Date(2026, 11, 4, 12, 0, 0);

function overflowDescription() {
  vi.spyOn(HTMLElement.prototype, "scrollHeight", "get").mockReturnValue(120);
  vi.spyOn(HTMLElement.prototype, "clientHeight", "get").mockReturnValue(60);
}

describe("TaskCard", () => {
  afterEach(() => {
    vi.restoreAllMocks();
  });

  test("shows the task facts", () => {
    render(<TaskCard task={buildTask()} today={sameDay} />);

    const card = screen.getByRole("article", { name: "ATB-5" });
    expect(card).toHaveTextContent("ATB-5");
    expect(screen.getByRole("heading", { name: "Board UI" })).toBeInTheDocument();
    expect(screen.getByText("Next")).toBeInTheDocument();
    expect(screen.getByText("run the gates")).toHaveAttribute(
      "title",
      "run the gates",
    );
    expect(screen.getByText("implement")).toBeInTheDocument();
    expect(screen.getByText("Updated 09:30:15")).toBeInTheDocument();
    expect(card).not.toHaveTextContent("In Progress");
  });

  test("shows when a deleted task was deleted and its last status", () => {
    const deletedAt = new Date(2026, 11, 4, 11, 5, 0).toISOString();

    render(<TaskCard task={buildTask()} deletedAt={deletedAt} today={sameDay} />);

    const card = screen.getByRole("article", { name: "ATB-5" });
    expect(screen.getByText("Deleted 11:05:00")).toBeInTheDocument();
    expect(card).toHaveTextContent("In Progress");
    expect(card).not.toHaveTextContent("Updated");
  });

  test("shows the gates as icons with their state", () => {
    render(<TaskCard task={buildTask()} today={sameDay} />);

    expect(screen.getByRole("img", { name: "Spec approved" })).toBeInTheDocument();
    expect(screen.getByRole("img", { name: "Plan pending" })).toBeInTheDocument();
    expect(screen.getByRole("tooltip", { name: "Spec approved" })).toBeInTheDocument();
    expect(screen.queryByRole("img", { name: /^Blocked/ })).not.toBeInTheDocument();
    expect(screen.queryByText(/Spec:|Plan:/)).not.toBeInTheDocument();
  });

  test("shows a description that fits without a toggle", () => {
    render(<TaskCard task={buildTask()} today={sameDay} />);

    expect(screen.getByText("Three columns of read-only cards")).toBeVisible();
    expect(screen.queryByRole("button")).not.toBeInTheDocument();
  });

  test("offers Show more when the description overflows", () => {
    overflowDescription();

    render(<TaskCard task={buildTask()} today={sameDay} />);

    const toggle = screen.getByRole("button", { name: "Show more" });
    expect(toggle).toHaveAttribute("aria-expanded", "false");

    fireEvent.click(toggle);

    expect(screen.getByRole("button", { name: "Show less" })).toHaveAttribute(
      "aria-expanded",
      "true",
    );
  });

  test("leaves out the description when the task has none", () => {
    overflowDescription();

    render(<TaskCard task={buildTask({ description: "" })} today={sameDay} />);

    expect(screen.queryByRole("button")).not.toBeInTheDocument();
  });

  test("keeps the next step apart from the description", () => {
    render(<TaskCard task={buildTask()} today={sameDay} />);

    expect(screen.getByText("Three columns of read-only cards")).not.toContainElement(
      screen.getByText("run the gates"),
    );
  });

  test("does not show route or branch", () => {
    render(<TaskCard task={buildTask()} today={sameDay} />);

    const card = screen.getByRole("article");
    expect(card).not.toHaveTextContent("feature/ATB-5-board-ui");
    expect(card).not.toHaveTextContent("full");
  });

  test("shows the blocked icon with its reason", () => {
    const task = buildTask({ blocked: true, blockedReason: "waiting for gate 2" });

    render(<TaskCard task={task} today={sameDay} />);

    expect(
      screen.getByRole("img", { name: "Blocked: waiting for gate 2" }),
    ).toBeInTheDocument();
  });

  test("shows the blocked icon without a reason", () => {
    render(<TaskCard task={buildTask({ blocked: true })} today={sameDay} />);

    expect(screen.getByRole("img", { name: "Blocked" })).toBeInTheDocument();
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

    expect(screen.queryByRole("img")).not.toBeInTheDocument();
    expect(screen.queryByText("Next")).not.toBeInTheDocument();
    expect(screen.queryByText("implement")).not.toBeInTheDocument();
  });

  test("shows no icon for a gate that does not apply", () => {
    const task = buildTask({ specGate: "n/a", planGate: "APPROVED" });

    render(<TaskCard task={task} today={sameDay} />);

    expect(screen.queryByRole("img", { name: /^Spec/ })).not.toBeInTheDocument();
    expect(screen.getByRole("img", { name: "Plan approved" })).toBeInTheDocument();
  });

  test("adds the date when the task was updated on another day", () => {
    const task = buildTask({
      updatedAt: new Date(2026, 11, 2, 17, 45, 0).toISOString(),
    });

    render(<TaskCard task={task} today={sameDay} />);

    expect(screen.getByText("Updated 2026-12-02 17:45:00")).toBeInTheDocument();
  });
});
