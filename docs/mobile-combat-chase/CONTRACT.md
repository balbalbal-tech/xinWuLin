# NEW bounded received-hit chase for actual spawn 28732

Base: `beea1d03d133817cea4fdc9a1e4ab2e14a9a1511` in `balbalbal-tech/xinWuLin`.

This is a default-off temporary gameplay policy. It does not assert recovery of native AI4 target acquisition or native command3 combat dispatch. AI4's `KPickCorpseAI` object search must not be relabeled as proactive Player aggro. Only an actual persisted first positive skill impact can capture a target here.

## Admission and ownership

- Independent `CombatChase` authentication request/result and server/client `--mobile-combat-chase true` flags. Requires both Wander and Retaliation enabled and negotiated; those retain their existing Practice prerequisites.
- Only map8's configured source spawn28732 gains received-hit chase. Existing Density Wander motion for other configured NPCs is preserved. A Chase-enabled map8 rejects incompatible peers before loading/transferring.
- Capture the existing selection object, sender lease, actual Player runtime handle and root, actual NPC creation and root, and existing world/registry/instance ownership.
- One pending cause per actor across all NPCs, plus one captured actor for spawn28732. A newer positive impact cannot replace pending work. The first captured Player cannot be stolen by another hitter.
- Actor-wide observed CastSequence high water consumes causes that cannot be admitted or are cancelled. Cancellation never writes or later backfills a 701 receipt.
- Before execution and again during staging, the actor's whole persisted Retaliations last CastSequence must be smaller. Existing disabled-Chase behavior is preserved.

## Real motion, arrival and cancellation

- Stop any real Wander route on capture. Replan at most once per six accepted source frames using the captured actual Player root's latest same-map position. NEW endpoint adapter: inspect at most16 candidate points on a2.5m ring around that position, starting toward the NPC. Each candidate must pass the existing real navigation planner, same-source-region boundary and source queue guards. Only the original real FIFO writer may queue the selected route, followed by command2 establishment/215 publication. If no candidate is admissible, cancel; never teleport, widen the701 range or disable a queue guard.
- The underlying existing Wander navigation contract requires the entire route to remain in the same loaded source region. A rejected route cancels safely; no fabricated straight-line or cross-map route.
- Within existing 701 range3m, clear actual FIFO/current command/C/D/S/route metadata, set the actual live owner idle and publish217 before invoking the existing whole-persist701 damage/176/85 path. No new damage formula or native command3 claim.
- This NEW liveStop preserves NPC root/creation/registration, occupancy, position/facing, HP/MP/max/resources and counters. It does not call `RetireMetric`, dispose or replace the owner. Normal pre-existing idle regeneration may still change HP on later ticks.
- Target death, leave/disconnect, selection/lease/root replacement, map/instance/registry/world mismatch, NPC death/creation replacement, navigation failure, or elapsed monotonic time >=20s cancels. A current live matching NPC has its route cleared before capture release; a replacement creation is never stopped by the old context.

## Validation status

The integrated Host/test project and Godot client compiled with zero warnings and errors. On2026-10-17, the fifth actual-TCP run passed all three modes with natural exit0:

- `hit`:73 checks. The real GS35 first impact dealt90 damage, leaving NPC HP54. Capture remained pending, actual command2/215 advanced its authoritative position, and actual liveStop cleared FIFO/current command/route while retaining root, creation, registration and occupancy. Original701L2 then committed an8-damage receipt, changing Hero HP100→92, with actual217 before176 and actual85 health feedback.
- `expiry`:71 checks. A natural zero-damage attempt was retained in the record; the next natural positive root captured normally. After20,001ms on the fixture's legitimate monotonic clock, cancellation cleared the real route without retiring the NPC or writing a delayed701 receipt.
- `leave`:69 checks. Actual CharacterLeave during chase cleared the real FIFO and route, retained the NPC root, released capture and wrote no701 receipt.

Evidence: `chase-server-build-sixth.log`, `chase-godot-build-first.log`, and `chase-tcp-{hit,expiry,leave}-fifth.log` in the integration validation bundle. The frozen source hashes and test/log hashes accompany the deliverable. These counts describe those exact runs, not unexecuted wider scenarios.

The actual-TCP `tests/MobileCombatChase` executable has separate `hit`, `expiry`, and `leave` modes. It uses actual auth/create/261/level-up/learn35+46/portal flows, actual47/49 navigation and actual187 GS35 casts. GS35's original root range is144/32=4.5m; its first positive root hit can leave the HP144 target alive outside the existing701 range3m. The test inspects capture immediately after that first positive impact rather than waiting for the later child stage. The child retains its original96/32=3m range and normal death/cancellation behavior.

The test cools down before approaching, chooses an actually navigable point on the target's current4m Euclidean ring, and reaches it through real47 movement/native clock fences/49 arrival. It waits for a natural idle opportunity, rechecks the actual current positions, logs their distance, and casts only when that distance is3.5–4.1m. It never seeds RNG or mutates HP, position, owner identity or ledgers to manufacture chase success. Natural positive-hit attempts remain limited by realGas10; physical approach uses a bounded15s observation deadline.

Run arguments match MobilePracticeFuhu plus one final mode:

`dotnet run --project tests/MobileCombatChase -- <source-root> <maps> <fresh-output> <growth-root> <experience-root> <starter-root> hit`

Use a different fresh-output for `expiry` and `leave`.

### Retained failed experiments

- The first TCP fixture used Fuhu46 at long range. All12 actual saved casts hit with original pre-cap damage153 against targetHP144, producing HP0/dead. No live capture or701 receipt was possible; refusing dead targets was correct. The correction changes only the test consumer to GS35, not production damage, HP or RNG.
- The first GS35 test revision failed compilation because a local receipt variable named `root` collided with the source-root path variable. It was renamed `resolvedRoot`; production code was unchanged.
- The second TCP fixture approached by trimming4m from a navigation route. Remaining route length is not Euclidean distance, and subsequent cooldown time let idle wander move the target. Its explicit range assertion correctly failed before any cast. The test now selects and verifies a true navigable ring point after cooldown.
- The third TCP run reached actual3.999998m and produced a surviving90-damage GS35 root, but the pending-capture assertion failed. The fourth diagnostic run proved capture succeeded and same-frame route admission to the Player's exact point rejected, causing safe cancellation.
- The fifth run's exact read-only planner diagnostic established the rejection as `source_region_crossing`, with source Action0 and empty queue. Occupied-Player rejection was only an earlier hypothesis and is not claimed as the cause. The accepted near endpoint(34.6637566,51.6339765) remained in the NPC's actual source region. The production fix is the bounded near-target endpoint adapter above; all original navigation/region/queue gates remain intact. No liveStop early-return guard was changed because that hypothesis was not observed.

The wider two-Player theft, cross-NPC delayed-sequence, target-death and creation-replacement scenarios still need runtime regression evidence. The implementation contains the gates; code inspection alone does not establish that those scenarios passed.

## Launcher

The existing `scripts/Start-MobileRepeatedLocal.ps1` accepts `-MobileCombatChase` with `-MobileCombatWander -MobileCombatRetaliation` and prior Practice dependencies on both Server and Client. Shared launcher JSON reads/writes `MobileCombatChase` strictly as boolean. The ordinary launcher preserves that setting without enabling it. Existing defaults and batch launchers are unchanged.
