# Actual engine smoke observer

These two GDScript/scene files are verification-only, not the production startup scene. In an isolated client project copy, place them at `client/qa/configured_world_smoke.gd` and `.tscn` (the scene refers to `res://qa/configured_world_smoke.gd`). Build the actual client and use the matching Godot4.6.3 Mono executable, not a non-Mono binary. Ensure the normal Business scene and all configured assets are available.

Start the NEW server with a fresh isolated save and matching configuration/population files, then open `res://qa/configured_world_smoke.tscn` with the ordinary NEW client arguments. Start at map25. The observer uses public scene nodes, M/Escape key events and the normal world-map guide buttons; it does not alter product logic or call a private teleport bypass. Its75-second wait deadline must be paired with an external bounded process timeout. Stop only the server process created for this test afterward. Never use an old/user save.

The observer writes `runtime-logs/configured-world-smoke.json` and `CONFIGURED_WORLD_SMOKE_JSON`, exiting0/1. Also reject any `ERROR:` or `SCRIPT ERROR:` in the engine log even if the process returns0. The final recorded48 checks cover25→8→25 NEW guide travel and world-map UI; they do not prove arbitrary walking, combat, Windows GPU pixels or all29 renderings. See `docs/configured-world/INTEGRATION-RESULTS.md` for actual evidence and the retained first failure.

Do not commit tokens, generated saves, `.godot`, binaries or private runtime configuration. This README describes the verified cloud workflow; native Windows automation was not run.
