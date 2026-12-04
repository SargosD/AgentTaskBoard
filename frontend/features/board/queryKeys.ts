export const boardKeys = {
  all: ["board"] as const,
  tasks: () => [...boardKeys.all, "tasks"] as const,
  history: () => [...boardKeys.all, "history"] as const,
};
