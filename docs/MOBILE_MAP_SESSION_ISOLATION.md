# Facade map/session isolation: queued ready45

The production `MobileBootstrapClient.CompleteMapLoad` validates the current
map epoch before admitting empty opcode45. Admission alone did not protect a
write waiting on `GameConnection`'s writer semaphore: local character leave or
logout retired the map, but that queued45 had no map cancellation token and
could still be emitted after retirement.

The minimal fix passes the existing map-owned cancellation token to
`SendPacketAsync`, exactly as movement writes already do. `RetireScope` cancels
it and creates a fresh token. No packet layout, GS behavior, lifecycle ordering,
or temporary gameplay rule changes.

This cancels writes still queued before socket write admission. It cannot undo
bytes already written, and intentionally does not cancel a partially admitted
frame midway through a socket write. Connection write-failure handling belongs
to GameConnection's separate transport tests.

`tests/MobileMapSessionIsolation` links production facade/connection sources and
uses a synthetic loopback TCP peer. A reflected private writer semaphore creates
the controlled interleaving: ready45 queued, leave/logout retires scope, writer
released. The wire must contain no retired45. Then leave acknowledgment,
reauthentication when needed, reselect, current45 and normal map entry verify
that a replacement scope is not cancelled by the retired one. The fixture also
covers delayed auth responses during and after logout. It does not claim a
production host run, recovered GS behavior, Godot rendering or visual acceptance.

Validation: Debug and Release each passed 23 checks against the final transport
fix (SHA256 62b8e7d0e2c608065de94b292644926c5ed22cbfc70e7250ceeaf3777748cc71);
10 additional Release runs passed. Replacing only the facade with its original
source reproduced the expected queued45 failure (exit 134); restoring the fix
passed again. These final results supersede the earlier f5106a7a transport
validation, retained separately for audit.
See `MOBILE_MAP_SESSION_ISOLATION_TEST_EVIDENCE.json`. Run:

    dotnet run --project tests/MobileMapSessionIsolation/MobileMapSessionIsolation.csproj

For a negative control, use the unchanged facade: the fixture must fail at
`retired_queued45_never_reaches_wire_1014` (or the equivalent CharacterLeave
opcode label), while the fixed facade must pass all checks.

Source-boundary caution: the mobile client can send empty45 before its OnLoadMap
handling for a same-instance44. Empty45 has no map request identifier. This
client-side token cannot distinguish an old45 already in flight on the same
connection from a later load window. This patch therefore claims only the
queued-write cancellation above, not general wire-level map-transition isolation.
See the separately reviewed map-transition isolation source study for that
boundary; this patch does not alter server admission or infer a new wire field.
