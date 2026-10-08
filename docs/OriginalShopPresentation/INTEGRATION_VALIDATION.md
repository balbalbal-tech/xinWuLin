# Combined client shop QA viewport verification

The full Godot client builds with the additive shop component, the headgear icon overlay, and the previously accepted life-learning, detached quest and teacher-reference additions. The final build has zero warnings and errors.

## QA-only correction

The original standalone shop probe passed in an unscaled window, but failed its quantity-increment pointer check in the full client's stretched window. Its synthetic pointer positions were already viewport-local; `Input.ParseInputEvent` interpreted them as window positions and transformed them again. The unchanged compiled probe passed all 71 checks with an identity root transform, isolating the coordinate-space mismatch.

This forward fix changes only the QA event injection: nine mouse/key events now use `GetViewport().PushInput(event, true)`. Production view/model code, retained prefab graphs, project settings, window stretch, server behavior and transactions are unchanged.

## Final verification

After rebuilding the complete client, the normal project settings passed the shop's 71 real event-routing assertions and the icons' 96 presentation assertions. The same DLL also passed eight existing headless regression scenes: NPC approach 56, NPC deadlines 32, task journal 18, life journal UI 17, effect contracts 479, role preview 192, storage boundary 41 and crafting boundary 16. Shop and life-journal model tests and source guards passed. The four client/shared DLL/PDB hashes were unchanged across final tests. The included JSON records all 285 client/shared source/project inputs and binary hashes.

The first QA-only rebuild was terminated with compiler exit 137. A sequential retry with a bounded .NET heap and workstation GC succeeded without source changes.

## Limits and retained diagnostics

The first default-window failure is retained as evidence. The identity-transform run is a diagnostic only; final acceptance uses the unchanged normal project/window settings.

Fresh Godot import exited successfully but is not clean: it reported six diagnostics for three unchanged raw Unity `.anim` witness files. Their exact paths and hashes are recorded in the validation JSON. No source bytes were changed or hidden to suppress these messages. Runtime scene logs are clean.

All shop rows and icons used in these UI probes are explicitly synthetic presentation fixtures. No original merchant stock, currency rules, purchases, buybacks, item grants, equipment behavior or live bag integration is admitted. No complete real-server quest journey was replayed for the unchanged host.
