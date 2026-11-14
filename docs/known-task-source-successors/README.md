# Known source-task successors

Adds a usable local source browser to the existing first-task HUD, not a new quest executor. Users can open the source description, view the next known source task or return to the first task, then explicitly locate its publisher through the existing published source-point map interface. The three supported chains are 1201→1202→1203, 1204→1205→1206 and 1207→1208→1209. No task follows these chain tails here.

Each successor requires its fixed canonical source-fields SHA, an exact one-element questReqQuests predecessor, matching original career mask, and the pinned publisher entity/spawn/prototype/map/source SHA/name/coordinates. Those hashes come from the already saved fixed NPC catalog (decoded SHA 511d9812c6467a7487029caf199b00c59957f333afbba1762b040e942daed380), not an inferred ID+1 rule. Original level minimum, maximum (0 means no maximum), raw career mask and publisher coordinates are shown as source facts, not player eligibility. Existing source discovery's validated binding/starting anchor remains required.

The feature does not read completion packets, automatically accept a task, send a quest request, move, teleport, acknowledge dialogue, change balances, or add 1267. Task execution remains behind existing server validation and manual controls. Source-map opening retains the existing CancelClickAttack/CloseNpc behavior, not a new travel action.

Display callbacks carry the exact displayed object and UI generation. Owner changes hide the panel and retire selection; closing or losing focus revokes old UI handlers. Main rechecks current transport/character/career/binding/map owner before selection or source-map entry. New source selection also invalidates old source-map intents using a local revision; the original life/transport/map/current-source gates remain.

Verification is intentionally narrow: actual three changed source files compile against official GodotSharp with explicit surrounding Main/context/binding/world declarations, and actual source reading runs against the fixed saved catalog with the original extracted canonicalization methods. This is not the complete Main build or native UI/layout/input validation. No Godot output, Main/Auth/Store or real server is executed. Runtime publisher availability is not inferred from the source preview.

## Checked 2026-11-14 UTC

Frozen input manifest: 178 pins, SHA256 `82c0834647553e82cc990259c55d614d828082793c9eb3dd76a75ae27d866158`. API compile, pure compile and pure run all exited 0 in 2.664 seconds; no timeout, all process groups empty and all inputs unchanged. Source selection revision is included. Surrounding facade declarations are compile scaffolding, not proof of full Main integration. Native layout/input and real source-point display remain untested.
