# Agent Task Board

A board that shows the tasks an AI coding agent is working on. The agent changes the board
through an MCP server hosted by the backend; the web UI only reads it. At this stage the
repository holds the scaffold: a backend with a health endpoint and a placeholder frontend.

## Layout

| Path | What |
|---|---|
| `backend/` | ASP.NET Core minimal API on .NET 10 (`AgentTaskBoard.slnx`: `AgentTaskBoard.Api`, `AgentTaskBoard.Api.Tests`) |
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
