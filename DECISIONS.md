# Decisions — Agent Task Board

## Kit build

| Item | Value | Source |
|---|---|---|
| Product version | Outstaff Onboarding Tool `2.1.201+ccf2b4a` | ProductVersion of `%LOCALAPPDATA%\OutstaffKit\OutstaffKit.Bootstrap.Cli.exe`; installer `OutstaffOnboardingToolSetup-2.1.201-ccf2b4a.exe` |
| Kit revision | `ccf2b4a5d82ef7eeb701883c82020c37a32255dd` | workspace `.claude/kit-baseline.json` (`flash_commit`), same commit as the `+ccf2b4a` build suffix |
| Crew kit revision | `a4b8aea2a4f1afa0cb758b55c3dc60c655a01dc1` (dotnet-crew 0.3.0, injection) | `%LOCALAPPDATA%\OutstaffKit\crews\crew-kit-revision.txt`; `.claude/crew-composition.json` |

The installed build has no `build-info.txt` beside the launcher; the files above carry the same three facts.

## How the integration works

- A task starts in the kit's feature route as before; the board adds no entry point. `tasks/<KEY>/STATE.md`
  stays the source of truth and the card mirrors it.
- A PostToolUse hook (`board-sync-reminder.py`, Write|Edit|MultiEdit) fires only on `tasks/ATB-<n>/STATE.md`
  and injects one line: create the card or update it. It never calls the board and fails open.
- The `board-sync` skill says what to send: first STATE.md write → `get_task`, NOT_FOUND → `create_task` +
  `update_task`; later writes → `update_task` with the changed fields (status, phase, route, gates, blocked,
  next step, branch); the human's "the task is done" → `status=Done`; deletion ritual → `delete_task`
  (soft delete, key freed, card kept for the history panel).
- One backend process serves the MCP endpoint (`http://127.0.0.1:5080/mcp`, five tools, stateless streamable
  HTTP, errors `CODE: message` with KEY_CONFLICT / NOT_FOUND / VALIDATION) and the GET-only read API, over one
  SQLite file. The UI polls `GET /api/tasks` every 2 s, has no controls that change data, and shows a banner
  when the API is unreachable.
- Board down: retry once → say `BOARD UNREACHABLE: <op> <KEY>` → add `Board sync: PENDING ...` to STATE.md →
  stop before the next status until the human chooses "start the board and replay" or "continue pending".
  While the line exists the hook only notes it, so one outage raises one alarm.

## Alternatives rejected

| Alternative | Why not |
|---|---|
| Backend reads or watches `tasks/` | A file drop the UI picks up instead of agents acting through MCP; couples the board to free-form STATE.md text |
| Hook calls the board itself | Same objection: a script would parse STATE.md instead of the agent sending facts |
| CLAUDE.md rule only | Nothing fires at the moment STATE.md changes |
| Sync calls added to the installed feature skill | Installed files stay as installed; the kit's drift detection would flag it |
| Write endpoints on the HTTP API or UI controls | A second write channel next to MCP |
| Board tools in `ask` | A prompt on every sync; board writes are the product, unlike tracker writes, which stay drafts-only |
| Hook fails closed like git-guard | A broken reminder would block STATE.md writes; a missed reminder costs less |
| MCP over stdio | A second process per session on the same SQLite file; one HTTP process serves agent and UI |

## Workspace configuration changes

| Change | Ticket | Reason |
|---|---|---|
| `.mcp.json` at the workspace root: `agent-task-board`, http, `http://127.0.0.1:5080/mcp` | ATB-4 | Registers the board for sessions started at the root; nothing goes into this repo |
| `settings.local.json`: `enabledMcpjsonServers: ["agent-task-board"]` | ATB-4 | Approves the project server once instead of asking every session |
| `settings.local.json` allow: `mcp__agent-task-board__*` | ATB-6 | Syncs run without a prompt on each STATE.md write |
| `settings.local.json` PostToolUse Write\|Edit\|MultiEdit → `board-sync-reminder.py` via `C:/Python312/python.exe` | ATB-6 | The trigger; an absolute interpreter so the Windows Store alias cannot swallow it |
| New `.claude/hooks/board-sync-reminder.py` + `test_board_sync_reminder.py` (15 tests) | ATB-6 | The reminder and its tests |
| New `.claude/skills/board-sync/` (SKILL.md, evals pressure-1..6) | ATB-6, revised 2026-12-04 | What to send and the failure procedure, written test-first; key picking removed — the key comes from the route, agreed with the human |
| `CLAUDE.md` Routes: one line sending each sync point to board-sync | ATB-6 | Makes the skill reachable from the index |
| `settings.local.json` allow: `Bash(git show:*)`, `Bash(git merge-base:*)` | — | Read-only git the installed self-review and reviewer run to pin a diff |

Unchanged: the guard hook registration, the deny entries from onboarding, and every installed skill, hook,
agent profile and the doctor. Doctor: 40 pass, 0 fail with the board running (2026-12-16).
