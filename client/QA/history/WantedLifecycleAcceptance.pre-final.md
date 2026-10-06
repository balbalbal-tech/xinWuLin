# Wanted lifecycle controller acceptance

This is a NEW authenticated business protocol and logical officer entry. Original
NPC dialogue prefab presentation is wired with the explicit speaker 捕头 and
unchanged server source text/options. Genuine source art is still unavailable;
headless verification does not claim UI rendering, fonts, models, mouse input,
screenshots, original GS execution, NPC creation, movement or combat.

The production controller enters directly from the authenticated business actor,
without importing a legacy target or turn-in assignment. Unknown lifecycle
profiles display unknown task, inventory, wallet and timer values. Known states
come only from the canonical server profile. Selected name/map/world coordinates
are a pending source selection, never an invented live NPC identity.

## Controller guarantees

- Opcodes 1950–1953 are state/open/opaque choice/close requests; 1954 is a reply;
  1955 is server-only Changed, empty RequestId and RequestOpcode=1955
- Every mutation echoes server ProfileGeneration and Revision. No task, calendar,
  random draw, clock, map or amount is supplied by the client
- Required JSON properties and strict numeric tokens apply throughout envelopes,
  profiles, all task slots, inventory, selections, triggers, menus and events
- Connection/authentication/character generation, RequestId, owned operation,
  local epoch, profile generation and revision all precede pending consumption
- A fully validated newer Changed for the known profile retires only that
  lifecycle's own pending request/menu. It leaves unrelated requests untouched
- Close, return, logout, disconnect and actor replacement fence late results
- The timer is server-owned. 1800 wall-clock seconds is an explicit NEW policy;
  native GS timer units remain unknown

## Scripted envelope scene

Run the already-built client with Godot --headless --path client
res://QA/WantedLifecycleEnvelopeAcceptance.tscn. Set
WANTED_LIFECYCLE_QA_REPORT to a report path. This uses the real production
BusinessMain/GameConnection over scripted loopback TCP, and injects deterministic
invalid receive envelopes. It is not real BusinessServer/source execution.

Coverage includes every missing required nested property, quoted numbers and
task values, duplicate JSON, malformed JSON, foreign and old ownership fences,
unknown initial state, menu ownership, repeated choices, close and stale replies,
server push versus pending ownership, logout/disconnect/actor replacement, and
zero loaded original or substitute presentation assets.

## Real BusinessServer scene

Run the already-built client with Godot --headless --path client
res://QA/WantedLifecycleLiveEnvelopeAcceptance.tscn. Set
WANTED_LIFECYCLE_LIVE_CONFIG to the private host-generated connection JSON and
WANTED_LIFECYCLE_LIVE_REPORT to a sanitized report path. Connection JSON fields:
host (127.0.0.1), port, username, password, characterId, mode (cancel or expiry),
and hostSignalPath (expiry only).

The fixture must import an explicitly known idle canonical profile with no held
warrant, source-compatible level/time/daily values, space for one warrant, and
nonnegative reputation. The test authenticates, selects the owned actor, opens
the original officer menu, accepts through its opaque choice, verifies selection,
actual held warrant, running timer and registered region resource, then either:

- Uses the original 我不杀了 → 我就不杀，你可以把我怎样！ confirmation
- Writes "accepted" to the host-only fixture signal file and waits for the actual
  host TimeProvider/timer to emit an unsolicited expiry update

The client never sends an opcode to advance time. Both modes verify actual task,
reputation and inventory changes, refresh, return to the shared business wallet,
logout, reconnect and reload the committed profile. These scenes must be run by
the lease owner; their presence is not evidence that they passed.

## Recorded controller verification

The official Godot .NET 4.6.3 build completed with zero warnings/errors. The
scripted production-controller envelope scene passed 212 assertions. See
WantedLifecycleEnvelopeReport.json, WantedLifecycleEnvelopeRun.log and
WantedLifecycleVerification.json for the result and tested-source/binary hashes.
The real BusinessServer scene is compiled; its runtime results must be recorded
separately by the coordinating fixture owner.
