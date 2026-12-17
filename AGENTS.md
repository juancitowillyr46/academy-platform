# AGENTS.md

Instructions for Codex and other agents. The project rules live in `CLAUDE.md`, so they are not repeated here.

## Before any task

1. Read `CLAUDE.md` at the repository root and follow all of it.
2. Before working under `apps/api` or `apps/mobile`, read the `CLAUDE.md` of that folder too.
3. Documentation is indexed in `docs/README.md` (in Spanish). Read only what the story needs.

## Differences for this agent

- Where `CLAUDE.md` names a command such as `/openspec-propose`, use the skill of the same name in `.agents/skills/`.
- Wireframes live in an artifact, not in the repository. When a story cites a board («boceto N»), the Product Owner or Claude gives you a folder with its `.dc.html` files: plain HTML with exact sizes, colors and texts. Use it as the visual reference and never copy it into the app. If no file is given, ask; do not guess the design.
- Reply to the user in Spanish.
- Do not commit, push or merge without the user's approval.
