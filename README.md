# Agent Task Board

A board that shows the tasks an AI coding agent is working on. The agent changes the board
through an MCP server hosted by the backend; the web UI only reads it. At this stage the
backend stores tasks in SQLite, accepts changes through the MCP server at `/mcp` and serves
them read-only at `GET /api/tasks`; the frontend is still a placeholder.

## Layout

| Path | What |
|---|---|
| `backend/` | ASP.NET Core minimal API on .NET 10 (`AgentTaskBoard.slnx`: `AgentTaskBoard.Api`, `AgentTaskBoard.Api.Tests`) |
| `backend/AgentTaskBoard.Api/data/board.db` | SQLite database, created on the first start (not in git) |
| `frontend/` | Next.js (App Router, TypeScript); proxies `/api/*` to the backend |

## Prerequisites

- .NET SDK 10.0.404
- Node.js 24 with npm

## Run

Backend, listening on `http://127.0.0.1:5080`:

```bash
cd backend
dotnet run --project AgentTaskBoard.Api
```

Frontend, on `http://localhost:3000`:

```bash
cd frontend
npm install
npm run dev
```

The frontend forwards `/api/*` to `BOARD_API_URL` (default `http://127.0.0.1:5080`), so
`http://localhost:3000/api/health` reaches the backend without CORS. Check either side with:

```bash
curl http://127.0.0.1:5080/api/health
curl http://localhost:3000/api/health
```

Both answer `200 Healthy`.

The tasks on the board, as JSON (an empty board answers `[]`):

```bash
curl http://127.0.0.1:5080/api/tasks
curl http://localhost:3000/api/tasks
```

## MCP server

The backend hosts an MCP server (streamable HTTP, stateless) at `http://127.0.0.1:5080/mcp`.
It is the only way to change the board.

| Tool | Arguments | Result |
|---|---|---|
| `create_task` | `request: { key, title, description, phase?, route? }` | the new task, status `ToDo` |
| `update_task` | `request: { key, status?, title?, description?, phase?, route?, specGate?, planGate?, blocked?, blockedReason?, nextStep?, branch? }` | the updated task |
| `delete_task` | `key` | the task, soft-deleted (`deletedAt` set); the key can be reused |
| `get_task` | `key` | the active task |
| `list_tasks` | `status?` | the active tasks ordered by id |

In `update_task` an omitted field stays as it is, an empty string clears an optional text
field, and `blocked: false` also clears `blockedReason`. Keys follow `ATB-<number>` by
convention. A failed call returns a tool error whose text starts with a stable code:
`NOT_FOUND`, `KEY_CONFLICT` or `VALIDATION`, followed by `: <message>`.

The endpoint has no authentication and listens on the loopback address only.

The database lives in `backend/AgentTaskBoard.Api/data/board.db` (connection string
`ConnectionStrings:Board` in `appsettings.json`) and survives restarts. To reset the board,
stop the backend and delete that file; the next start creates an empty one.

## Checks

Backend, in `backend/`:

```bash
dotnet build
dotnet test
```

Frontend, in `frontend/`:

```bash
npm run lint
npx tsc --noEmit
npx vitest run
npm run build
```

`npm test` runs `vitest run` once; it never starts watch mode.
