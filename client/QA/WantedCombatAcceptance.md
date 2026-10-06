# Owned wanted-world combat client

This is a NEW authenticated world-entity/combat extension. The original source
quest acceptance, target dialogue and death callbacks remain server-owned. The
first combat attributes and ownership policy are explicitly provisional NEW
values approved for later replacement. Nothing here executes the original GS.

The production client accepts actual owned entity IDs/generations, source map and
raw coordinates, exact combat profile/configuration bindings, authoritative HP and
ordered combat events. It never supplies a position, task, damage amount, random
result, clock, reward, death claim, or acting character identity in combat
requests. Authentication/selection supplies the acting character.

## Presentation boundary

`WantedCombatView` verifies the accepted six-file player1011 model closure before
loading. Its use for wanted targets is an explicitly NEW provisional visual
mapping. The neutral background and fixed display anchors are NEW; they do not
project, update, or represent verified GS map geometry/world coordinates. Actual
raw source coordinates remain visible as server data. No model is created for an
unknown player or absent target. Multiple source-created companions are bound by
their own full entity ID/generation; they do not borrow the main target's identity.

HP text and the stored snapshot update before cosmetic playback. Fresh
server attack/miss events are sequenced against its matching entity, using actual
source attack, hurt and death clips. Additional hurt/death audit events do not
apply damage or replay a second strike. Incoming pushes append to a bounded
cosmetic queue without restarting the current clip. Dense backlogs can fast
forward to the current authoritative pose; gameplay never waits for cosmetics. Dead entities can remain as server
provided tombstones. HP zero does not locally complete a quest or award anything.

The original UI still requires eight missing source files. The test scenes can
suppress UI and fonts while exercising the production controller/transport and,
separately, actual original model rendering. Such runs do not prove original UI,
manual mouse flow, original NPC model correspondence, terrain or navigation.

## Protocol and cancellation

- NEW 1960 StateRequest, 1961 OpenTarget, 1962 ChooseTarget, 1963 Attack,
  1964 Reply, 1965 server-only Changed, 1966 CloseTarget
- Every mutation echoes profile generation/revision, combat revision and entity
  identity/generation. Choice additionally echoes only opaque dialogue tokens
- Strict required fields, JSON numeric types, duplicate rejection, bounded
  collections, configuration hashes, stats and HP coherence precede pending
  consumption
- Connection/authentication/character generation, current page, local epoch,
  request ownership and revision fences reject unrelated or retired responses
- A newer valid Changed for the known profile retires only its owned pending
  command. It cannot bootstrap an unknown profile or borrow another request ID
- Close/return/logout/disconnect/character replacement cancel menu, playback and
  scene loading; generation fences prevent late publication of retired models
- Server Accepted and Saved are separate. A rejected source operation may still
  report the actual executed prefix; its snapshot/events are never fabricated

## Verification scenes

Run the already-built client with Godot `--headless --path client` followed by:

- `res://QA/WantedCombatEnvelopeAcceptance.tscn`: synthetic malformed/foreign/
  missing-field/revision/cancellation envelopes over the production controller
  and scripted TCP. Output: `WANTED_COMBAT_QA_REPORT`. This is explicitly not real
  host or source execution
- `res://QA/WantedCombatViewAcceptance.tscn`: production loader cancellation,
  repeated navigation, failure and no-invented-entity checks. Output:
  `WANTED_COMBAT_VIEW_REPORT`. It verifies original model file hashes but creates
  no synthetic combatants and makes no gameplay/rendered-model claim
- `res://QA/WantedCombatReplayAcceptance.tscn`: explicitly synthetic headless
  model-view boundary checks. A plays while B is queued, then B expires or its
  generation changes; the obsolete replay suffix is discarded and final poses
  follow the newest supplied snapshot. It also checks current-A removal and
  that a valid append preserves elapsed clip time. Output:
  `WANTED_COMBAT_REPLAY_REPORT`. Its synthetic identities/events are never used
  in the live-host scene or delivered video and make no gameplay claim

Real server/model acceptance is reported separately. A source build, test count,
render screenshot, or complete pass must be recorded only after that stage ran.

## Real server and original-model scene

`res://QA/WantedCombatLiveAcceptance.tscn` reads `WANTED_COMBAT_LIVE_CONFIG`
from a private host-created file. Required keys: host (`127.0.0.1`), port,
username, password, characterId. Optional mode: defeat (default), surrender, or
expiry. The fixture normally presents an encounter already created by the real
source acceptance/arrival path. Alternatively, `acceptLifecycle: true` opens the
real officer menu and accepts its opaque source option; `hostSignalPath` then
receives `accepted` so the friend host fixture can perform trusted arrival. That
file signal is test orchestration and never a client movement opcode. The expiry
mode writes `expire` to the same host-only signal.

Set `WANTED_COMBAT_LIVE_REPORT` for the sanitized report. Credentials, opaque
request/session IDs and dialogue tokens are not exported. With
`WANTED_COMBAT_RENDER=1`, run an actual display (not Godot's headless display) and
set `WANTED_COMBAT_CAPTURE_DIRECTORY`. The original UI remains suppressed; the
production model view captures actual host-driven idle/attack/hurt/death clips
and records pixel hashes and exact rendered entity generations. Its models are
explicitly provisional player1011 mappings, not verified source NPC models.

The live render scene alone adds `WantedCombatLiveHud`: a clearly labeled NEW
QA overlay using the engine's default font, displaying accepted server HP,
entity IDs, event damage, quest stage and actual wallet values. It is a sibling
of the untouched original UI, not a replacement for the missing source UI.
The rendered model check samples the center of the viewport outside every HUD
panel, so a text-only frame cannot pass model pixel acceptance.

For actual video, run the host and `run_wanted_combat_video.sh` in the same real
cloud desktop namespace. The script uses the already-installed `xwininfo` and
`ffmpeg` to record only the explicitly titled Godot window at 30 fps. A local
recorder handshake gates login until the first real window frame exists. It
captures the production TCP flow in wall-clock time; it neither fabricates
responses nor creates a video from still screenshots. The source acceptance,
trusted host-only arrival, actual attacks, source turn-in and relogin checks run
without requiring manual UI clicks. Original UI/manual mouse acceptance remains
outside the claim. The video wrapper does not build or install software.

The dedicated acceptance host may import a labeled NEW 1500-HP player profile to
survive the entire source-created companion encounter. Those HP are genuine
persisted server fixture data, not altered footage or a recovered source value.
The separate server acceptance keeps the 180-HP profile to test actual defeat.

Defeat mode attacks only host-admitted targets, main first and then actual
source-created companions, while sampling cosmetics independently of host attack readiness. It waits for the
remaining cosmetic queue only after the encounter ends. It checks
inactive server death tombstones, actual source-owned task1100, refresh and
relogin persistence. The host fixture must independently verify the durable
once-only death receipt and source rewards; screenshots alone cannot prove them.

Run `run_wanted_combat_regression.sh` under the shared serial build/engine lease
to rebuild the client from the existing pinned package cache and execute the
combat envelopes, production loader checks and prior target/turn-in/lifecycle
controller suites. This is not a package vulnerability audit. Accepted attacks
with a source suffix error keep their actual HP/events and explicitly display
that the follow-on effects did not finish; they are never shown as rolled back.
