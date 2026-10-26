# NEW map 170 increment and 168 regression

The existing configured-world BAT/menu26 now selects `maps.NEW168-170.v1.json` with an independent `runtime/new-configured-world-road168-170-v1-save`. Prior saves are not migrated, deleted or reset. `-NativeOnly` still chooses the original29 catalog/save. Both ends must use the same config and explicit navigation mode. The prior single168 CLI mode remains limited to168; the new explicit registry admits only168 and170, never169 or arbitrary source maps.

This increment admits31 maps:29 retaining original native navigation, plus168 and170 using explicitly NEW radius-zero point-agent navigation on verified original road geometry. It does not recover original radius/height clearance, dynamic obstacles, original GS pairing, battle/quest/AI behavior, or opaque baked lighting.

## Actual cloud engine acceptance

Godot4.6.3 Mono headless run `20261026T154413Z` passed25→168→170→25 using the actual UI/input pipeline and TCP host. There were65 ground clicks,334 authoritative samples,1128 rendered samples and1124 adjacent display segments. Offline geometry audit exited0; no float-representation fallback was needed. The two invalid targets left both position and revision unchanged. Fresh-save/config identity was checked. Engine exited0 and all owned processes stopped.

170 mounted9,332 original renderers,112 source textures and319 original road triangles. Its NEW entry is(30.81443920597059,0,15.549697909108614).168 mounted6,094 renderers/98 textures/250 triangles and passed a full movement regression. This proves scene nodes and decoded resources, not GPU pixels or Windows physical-input/PowerShell execution. The source population for168/170 is empty; only explicitly NEW guides are added.

Client SHA256:41e2e895c2ad7dde0df817deb55c4d4e42900960335c5ee7808716876ad18560.
Host SHA256:6cae5239b04643e9ba2b464a446516b1863be2720457a8b5dcc9c0b6755ac3ed.
Shared SHA256:caffd95467e2a35f7628b6311469893915eb0a622a82c2c6d71d49393a2f38b3.

Shared184/Host695/Client1126 explicit inputs compile with zero warnings/errors and match their PDBs.346 generated Godot script paths were verified within the physical project.27 new pure checks and the prior168 suite of60 checks pass; the independent TCP suite has7 checks.

## Preserved first failure and harness repair

The first engine run safely refused a symlinked character asset before mounting25. Production symlink refusal was not relaxed. Root retained the old symlink layout and materialized20,719 regular hardlinked files in real directories; all source bytes remained unchanged. The second run then passed without recompiling or changing product code. The staged test recipe is corrected to the same physical-directory/regular-hardlink policy, with8 fixture tests covering collisions, idempotence and symlink/output-boundary rejection.

Other scene resources remain pending.31 is not a completion fraction over189 configuration entries. All-scene completion and all-NPC task interaction are not claimed.
