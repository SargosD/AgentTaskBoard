# Agent Task Board
<img width="1918" height="905" alt="Screenshot 2026-12-04 144652" src="https://github.com/user-attachments/assets/d8c8174d-143a-4fed-8fe5-cacf9e508e06" />
<img width="1914" height="904" alt="Screenshot 2026-12-04 115338" src="https://github.com/user-attachments/assets/6a492ffd-3394-44d6-bf13-7d4ca375e590" />

## What it is

A Kanban board (To Do, In Progress, Done) of the tasks an AI coding agent is working on. The agent
writes to the board through an MCP server; people only watch it in the browser. Each card shows the
task key, title, a short description, gate and blocked status, the next step and the current phase.

## Components

| Component | Path | Role |
|---|---|---|
| Backend | `backend/` | ASP.NET Core on .NET 10. Stores tasks in SQLite, serves them read-only at `GET /api/tasks`, hosts the MCP server at `/mcp`. Port 5080. |
| Frontend | `frontend/` | Next.js with TypeScript and Tailwind CSS. The board page polls `/api/tasks` every 2 seconds and proxies `/api/*` to the backend. Port 3000. |
| Database | `board-data` volume (Docker) or `backend/AgentTaskBoard.Api/data/board.db` (local) | SQLite file, created on first start. |

MCP tools (streamable HTTP, `http://127.0.0.1:5080/mcp`, no authentication, loopback only):

| Tool | Arguments | Result |
|---|---|---|
| `create_task` | `key, title, description, phase?, route?` | new task in To Do |
| `update_task` | `key` + any of `status, title, description, phase, route, specGate, planGate, blocked, blockedReason, nextStep, branch` | updated task |
| `delete_task` | `key` | soft delete; the key can be reused |
| `get_task` | `key` | the active task |
| `list_tasks` | `status?` | active tasks |

Keys look like `ATB-<number>`. Errors start with `NOT_FOUND`, `KEY_CONFLICT` or `VALIDATION`.

## Run with Docker Compose

Requires Docker with Compose. From the repository root:

```bash
docker compose up --build -d
```

- Board: http://localhost:3000
- Backend and MCP: http://127.0.0.1:5080 (`/api/health`, `/api/tasks`, `/mcp`)

Both ports are bound to 127.0.0.1. The frontend starts once the backend health check passes.

```bash
docker compose ps        # status; backend should be "healthy"
docker compose logs -f   # follow logs
docker compose down      # stop; tasks stay in the board-data volume
docker compose down -v   # stop and delete all tasks
```

After pulling code changes, run `docker compose up --build -d` again to rebuild the images.

## Run without Docker

Requires .NET SDK 10.0.404 and Node.js 24. Run each line in its own terminal, from the repository
root:

```bash
cd backend && dotnet run --project AgentTaskBoard.Api   # http://127.0.0.1:5080
cd frontend && npm install && npm run dev               # http://localhost:3000
```

The local database is separate from the Docker volume. Delete `board.db` to reset it.

## Checks

```bash
cd backend && dotnet build && dotnet test
cd frontend && npm run lint && npx tsc --noEmit && npx vitest run && npm run build
```
