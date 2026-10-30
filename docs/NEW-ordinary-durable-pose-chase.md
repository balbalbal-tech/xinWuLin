# NEW ordinary durable pose and direct chase (schema 11)

This is temporary **NEW** gameplay, not recovered original GS AI or attack arithmetic.
It extends the existing ordinary two-BAT (`server.bat` / `client.bat`) route and does
not enable any Field AI map, bundle, whitelist, or controller.

## Behavior

* Only a successful positive, nonlethal hit on a living source-eligible movable,
  combat-enabled monster arms one retaliator for the authenticated player.
* One direct navigation candidate is evaluated each 200 ms, at 2 m/s (0.4 m per
  tick). There is no accumulated catch-up, alternate path search, or proactive
  aggro. A repeated hit on the same life does not restart its retaliation timer.
* Stop at 1.2 m. Outside the 12 m source-spawn leash, or if the direct navigation
  step is blocked, stop in place and retire that pursuit. Never heal or teleport
  home on leash/blocked stop. A later valid hit may re-arm it.
* Preserve source height for native 2D navigation; road navigation can supply its
  resolved height. Store validation still bounds each displacement and height.
* Retaliation damage, line of sight, and hit presentation direction use the same
  durable pose as player hit geometry, not the original spawn coordinates.
* Player death stops movement presentation immediately; no further movement
  transactions or damage are accepted for the dead player.

## Authority and persistence

Ordinary schema 11 owns a sparse active-map pose partition in the same character
aggregate as combat and player life. Pose-only commits advance aggregate revision
and pose revision, not the combat checkpoint. The source `MonsterRow` is immutable.
The store requires the actual owner lease, map journal, expected aggregate root,
pose revision, target generation, and a distinct authoritative movement-geometry
capability. The latter is not the player hit-geometry callback.

A new map epoch (including reconnect, travel, or player revival) resets monster
poses to source-spawn/idle while preserving the existing combat HP/generation.
This version does **not** resume offline AI or claim cross-epoch pose persistence.
Death also projects idle without a dead-player coordinate transaction.

The launcher uses `runtime/saves-new-world-ordinary-pose-schema11-v1`. No old save
is imported, migrated, reset, or rewritten. Explicitly pointing at an older schema
must fail; create a fresh character instead.

## Wire contract

`63057`, `NEW-ordinary-durable-pose-v1`, announces full and incremental pose pages.
The join response advertises `OrdinaryPoseMode`. Both combat and pose snapshots are
bound to character, connection, map/runtime map, map epoch, world revision, combat
instance, combat revision, and checkpoint. Each row includes entity/generation,
life ID, target revision, XYZ, heading (degrees), and moving state.

A full snapshot is at most 30 pages of 32 rows and publishes atomically, including
dead candidates as idle. A delta has one page and names its exact base pose
revision. `Total` always counts the entire candidate roster. Equal pose revision
is allowed for a full rebind to a newer combat-health root; regressions are not.
The host sends full pose after health (including accepted movement-command revision
changes), and delta after each actual pose commit. Ordinary attack requests must
include the accepted `RuntimePoseRevision`; the server captures and validates the
current durable pose again before committing damage.

## Verification scope

The isolated C# chase/protocol harness tests speed, diagonal distance, stop/leash
boundaries, coincident and nonfinite inputs, and framing/fence shape rejection.
Host/core/store/client integration and Windows two-BAT launch require their own
current-run evidence; old test logs are not evidence for schema 11.
