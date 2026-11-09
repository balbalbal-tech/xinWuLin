# Dedicated publisher Actor click approaches before guide

Fixed main source:039fcb292877450b4a14786526ac12cb0dded2d0. Three production files only: NewRebindQueuedSessionRoot.Guide.cs, NewRebindQueuedSessionRoot.NpcActors.cs, NewRebindNpcActorSelection.cs. All428 source/project snapshots remain byte-equivalent to later maind04075afba66f27fbe57b05a8567e5eb209131c6 except these intentional changes. No directional-v2 stash is included.

## Actual feature

The explicit dedicated publisher display now routes a real NPC selection to the already validated coordinator Approach capability. It retains the original server-issued NPC snapshot/row, exact display identity, root generation and post-await checks. A single guide transition owns navigation and Begin; the existing handoff remains the only receiver. No ordinary Main hookup, terrain grounding, player avatar animation or login flow is added.

Each selection owns a short-lived cancellation token source. Right-click is consumed only while this display has an active selection; it cancels this intent, not a socket or a durable request already sent. Leaving the tree retires the same intent. The root checks cancellation before and after Begin, so a cancelled intent cannot mount a late guide. Finally clears the active token reference and disposes it. The previous one-argument Mount callback overload is preserved.

Approach retains its existing six-second Advance-loop bound and the unchanged15-second handoff deadline. It does not promise arrival at any distance. Real server navigation determines each persisted position, and server Begin still checks3D distance, segment, quest and owner. If an Advance was already committed, cancellation does not undo it; the same current owner confirms Stop before the attempt ends. The existing client fails closed on uncertain outcomes and does not automatically retry.

## Independent native verification

This new target reuses the previously successful native-stage04 with a new allocation baseline. The prior Probe/project/manifests and Test/Store/Core DLL/PDB were preserved, hash-verified, and left in the new preparation archive. All145 actual asset files remain unchanged. The complete47 Actor partials remain in the344-source compilation.442 actual inputs are pinned before/after; the173 actual runtime output hashes are recorded. Runtime checks compare loaded fixture MVID, matching PortablePDB and actual Probe source SHA, plus new Store output and the unique Shared/Mobile/Registry identities. Shared remainsba093232b3f5a71df671d9f96d8e4ecc23b254cdbc748f3baca3f6a1842961e6.

Four modes ran the same Probe and full production closure, each in a fresh isolated synthetic directory/TLS domain:

- normal-01:66 checks. Player starts about4m from the real source publisher. Camera ray picks the original server-issued row; actual Godot PushInput drives navigation. Events show State,Planned,three Advanced,Stopped,Pages,four Acknowledged,Applied. The same click-opened view completes all four page ACKs and explicit Accept using actual button input. There is no direct-entity second reopen. Final3D contact and persisted position are checked.
- cancel-01:51 checks. The server commits a real Advance and holds its reply. Actual right-click cancels the display intent; after the reply is released, Stop is acknowledged, no Pages or late view appear, the original scope stays valid, and the persisted step is retained.
- exit-01:51 checks. Actual RemoveChild retires the display during that same committed-response boundary. Stop/no late view/same owner and no rollback pass.
- timeout-01:50 checks. The actual source spawn is farther than the maximum six-second movement budget. Actual Advance steps occur, then Stop is acknowledged without Pages or late view. The same owner remains valid. This is a bounded failure to reach, not proof of an unreachable navigation destination.

Total218 assertions includes repeated setup/identity checks, not218 independent features. Fixture setup earns70 experience through real task1207 transactions, spends30 for level3, and traverses source navigation with elapsed time before opening the tested TLS session. Setup is distinct from the tested network approach, which uses the real RebindMobileMapSession stopwatch/UpdateWorld and guide route. Temporary certificate pinning is confined to the fixture, not production trust.

All four runs exited0 under the original120s /1024MiB group /768MiB process guard. Normal took55.75s with890188KiB group and783596KiB process, leaving only2836KiB below the process limit. This is a narrow observed pass, not a guarantee of spare capacity. Cancel/exit/timeout took32.35/32.10/45.15s. Monitored allocation after the final run was20,770,816B below24MiB; all modes rechecked the original2.25GiB preflight,2.125GiB early stop and2GiB reserve under the shared runtime lock. No failed run or resource retry occurred in this new target.

## Limits and artifacts

This does not validate the previously resource-stopped login scene, full Client, or directional-v2 target. The display remains a dedicated source-coordinate scene, not normal-world terrain alignment. Explicit cancellation after Begin has already returned server pages is protected by source gates but was not separately injected here; the tested cancellation point is an already committed Advance awaiting its reply. No new epoch/life mutation, rejected Stop or Unknown injection was added.

The seven accompanying files contain exact executed fixture/project/runner text and final hash/results evidence. They retain cloud absolute paths and require the pinned existing stage/assets/dependencies; they are not a portable one-command project. No private key, synthetic save, credential, DLL/PDB or raw network capture is published. Main application/publication is performed only by the designated integrator.
