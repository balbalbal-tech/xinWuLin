# Combined inventory and original skill-visual acceptance

This checkpoint uses one newly compiled Client containing the already published inventory and original GS35/GS36 visual adapters. Its only new production change is the skill panel's explicit capability description. The original skill-UI acceptance probe was extended, and a separate three-file real Host probe was added.

These new combined results close the earlier “combined validation pending” boundary recorded alongside the standalone inventory, FX and launcher checkpoints on base `d01d203ae48e5b34753f9c65d8c6a7b9f33c349a`. Those older records keep their original scope and are not rewritten.

## Actual results

- **Components: 2,987 assertions across 15 stages.** The full Client build had zero warnings/errors; four linked PE/PDB pairs covered 476 unique handwritten source documents. All component stages passed under this combined producer. See [component acceptance](COMPONENT_ACCEPTANCE.md).
- **Real Host: 451 assertions, 14 explicit operation intentions, one continuous Client.** Original registration, character creation/selection, town readiness, NPC preparation, native field/map/monster loading, original skill controls, inventory actions, two visits to the field, final return and normal logout all completed.
- GS35 and GS36 each used the original male-1011 action against a separately spawned white rabbit. Each real server result inflicted 50 damage and killed its current rabbit. Each visual operation observed 123 original tracks, one impact/Hurt/Death sequence and one audio Finished event within the unchanged original timing budget. The first and second rabbit generations were 1 and 2. The second rabbit came from normal return-to-town and NPC departure, without a direct reset operation.
- Original inventory controls equipped gloves and later the sword. GS78 and one pure-blue potion then completed through the normal controller. The potion restored MP from 68 to 70 and changed one stack from 99 to 98.
- After both processes exited normally and the kernel reported no owned children, a bounded read-only audit of the stopped save confirmed the 14 matching receipts, the unique potion use, item conservation and return to town. The three exact read buffers were SHA-bound before, during and after the audit. Before/after metadata checks matched all four Client-side and fourteen Host-side PE/PDB pairs.

Component and real-Host counts are separate test scopes. Neither count includes independent review checks or prior standalone inventory/visual results. See the `live/` evidence for exact identities, receipt scope, gesture evidence and reproduction entrypoints.

## Input and authority boundaries

The real probe drives the original retained controls and BusinessMain/GameConnection path. The Host owns inventory, HP, damage, resources, revisions and persistence. It does not seed characters/items, inject a successful reply, call a reset command or retry a cast to obtain a hit. Before a physical press, the probe may reacquire a currently valid control within its original single deadline. Once a press starts, it does not replay that intention. All six item gestures and all three HUD gestures each had exactly one physical down.

## Coverage limits

- Native headless behavior was measured. There are no rendered screenshots or pixel acceptance claims in this checkpoint.
- Audio nodes and Finished events were observed with the Dummy driver. Audible sound was not assessed.
- Original GS35/GS36 action and rabbit-impact coverage is for male model 1011 and target model 10025. The four other monsters retain only the separately measured GS35 cast-only scope. Model 10001 and female visual adaptation are untested here.
- Caster-death retirement is covered by the component fixture. Neither of these two real casts killed the player, so this Live run does not establish that real outcome.
- The final save audit parses stopped file bytes. It does not open a new connection, execute a cold Host load, recompute the complete combat ledger or validate its intent digests.
- All original process, time, memory, disk and error gates remained active. Earlier failed attempts remain distinct historical evidence; this success does not rewrite their diagnoses.

## New code scope

Modified: `client/UI/GameUi.CombatTestSkills.cs` and `client/QA/SkillUiRebuildProbe.cs`.

Added: `client/QA/BusinessMain.CombatTestC2FxLiveProbe.cs`, `client/QA/CombatTestC2FxLiveProbe.cs` and `client/QA/CombatTestC2FxLiveProbe.tscn`.

The scene is `res://QA/CombatTestC2FxLiveProbe.tscn`; its private output directory is supplied through `COMBAT_TEST_C2_FX_LIVE_OUTPUT`. The real Host output directory uses `COMBAT_TEST_LIVE_HOST_OUTPUT`, and the normal connection port is passed after `--` as `--business-port PORT`. Exact tested bytes and producer identities accompany this checkpoint. No credentials, private character/operation identifiers, raw saves/logs or execution authorization files are included.
