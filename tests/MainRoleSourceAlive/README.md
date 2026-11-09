# Roles display-source lifetime and explicit Actor bridge candidate

## Three-file production scope

QueuedNpcRoles adds IsRoleSourceAlive for the original immutable roles snapshot and its private owner. It checks the current character, connection, map, epoch, active owner, connected socket and receive generation under the handoff state gate. Pending is deliberately not a display-source expiry. Once a legitimate source observes owner/scope failure, the source latch stays retired; an owner callback exception latches before propagation. Null or foreign snapshots do not poison a legitimate source.

The ordinary roles IsCurrent send/selection gate still requires pending=null in addition to all those identity checks. It no longer invokes an unprotected second active callback. RoleActions exposes IsSourceAlive for the exact original EntityGroup, and CanChoose adds the existing busy gate without creating or consuming a Selection. Actual TrySelect and transaction permissions remain unchanged. A selected source becoming usable again after an ordinary pending read settles is source provenance, not a once-only Submit capability.

Root.RoleActors is a new explicit source-coordinate bridge candidate. The caller supplies original groups; duplicate/foreign inputs and unsupported models are rejected before AddChild. All model paths are checked before mounting, so a request containing unverified 1071/4064 reports its entity/prototype/model rather than silently dropping it. Only the three previously validated model pairs are accepted. It reuses the existing unique npcActors field, preserving v1/v2 mount exclusion. Entry.Reference holds the original EntityGroup, not a synthesized v1 row. The long-lived Actor predicate uses source-alive; a click while the session is busy returns false without retiring the display. A successful click opens the root's explicit role menu only, with no automatic role selection, approach, Begin or Submit.

The Root bridge is statically reviewed and completely compiled here, but not dynamically exercised. This deliverable does not claim that unknown-model preflight, model loading, camera picking or Actor-to-menu input was run.

## Real TLS console: six modes, 103 checks

All first attempts exited 0 with the same final production source:

- pending: 14. A real production Host.Open/Serve TaskState reply is held after the server prepares it. Display source remains alive, while CanChoose, TrySelect, current selection and a second Inspect are blocked by pending. The real reply is released and reconciled; source selection becomes valid again.
- owner: 16. The actual client owner predicate returns false during pending; returning true afterward cannot revive the old source. The already-issued Inspect still reconciles.
- throw: 15. An actual owner predicate exception is propagated only after latching the source retired; later true does not revive it.
- second-throw: 15. CanChoose's later owner query throws; it follows the same protected helper and cannot bypass the latch.
- scope: 16. A real Movement.State response is changed to a wrong epoch. The actual client rejects it and retires the owner/source. This is an exact bad-response protocol test, not an actual authorized server map transition.
- reselect: 27. The production Host and its directory are closed, then Host.Open reopens the same persistent domain and selects again over new real TLS. Character/map remain the same, persisted connection generation and map epoch increase, and the retained old group's provenance cannot revive.

Each session also verifies copied/null/foreign group rejection, only one real Inspect while pending, owned TLS completion without deadline expiry, and retirement. The 103 total includes setup/identity assertions; it is not 103 independent scenarios. Local receive-generation rollover is enforced by the source check but not separately injected as a new reader. The reselect case proves real new connection/epoch ownership instead. Temporary identity setup and certificate pin are isolated fixture data, not production credentials or PKI changes.

The console compiles 83 real sources. It checks the unique successful roles Shared, Store and Core at runtime by SHA; static Portable PDB document auditing matches all 83 source hashes. No Actor, Root node, Godot scene, font or menu is run in this console target.

## Separate complete Root compilation

The second new independent target compiles all 353 actual C# inputs, including six Root partials and all 47 ActorView partials. It includes the reviewed Root menu, combined ActionGuard/Completion lifetime and the exact new source-alive/RoleActors files. Zero warnings and errors; all 353 source hashes match the Portable PDB. The old menu Probe is compiled as an unchanged dependency but is never executed. No font/model copies or runtime shortcut were used to obtain a native result: there is no native result in this target.

The compile manifest retains some inherited historical preparation keys such as target_scope and historical_probe_not_executed. Those are not the final validation scope. Its current source count/status and this final manifest distinguish the actual compile-only command from prior menu execution. The console's historical source map likewise is not a substitute for its explicit actual_compile list.

## Identity, budgets and dependency order

Patch SHA-256: a05b1c717b7b38f109ae2d4f8a1812e2ccfa9a80f81f21fd002cd657e73b0d09. The source-alive/action files are based on the reviewed roles/actions candidates. Root.RoleActors additionally requires the reviewed Root.Roles, Coordinator and Root-owned menu candidates. Existing v1 ActorSelection/ModelPath and cleanup are reused unchanged. The unique successful complete roles Shared remains 61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf; no new role DTO is source-defined a second time.

The two independent targets have separate original limits: console 8 MiB cumulative allocation; compile-only 24 MiB. Both retain 120 seconds, 1024 MiB group RSS, 768 MiB per process, 2.25 GiB startup and 2.125 GiB early stop with runtime.lock. No limit was changed after either began and neither had a failure or retry.

Console final-run allocation: 4,313,088 bytes. Six elapsed times range 6.52–9.79 seconds; maximum process RSS 571188 KiB and group RSS 573120 KiB. Compile-only: 14.58 seconds, group 798876 KiB/process 612404 KiB, final-run allocation 14,688,256 bytes. Final packaging allocations are recorded in results.json. Free space after both runs was 2,479,087,616 bytes.

The final manifest records 173 console inputs/198 outputs and 449 full-build inputs/187 outputs, plus metadata and exact production. It does not claim every runtime map asset was separately prehashed. All original full Client/login, v2, Item OOM, audio and fourth-model restrictions remain untouched. No main write or publication occurred. The next real Actor/Root/menu combined runtime requires a separate resource assessment and cannot be inferred from these results.
