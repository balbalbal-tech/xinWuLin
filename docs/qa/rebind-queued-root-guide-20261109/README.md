# Explicit queued root guide dialogue

## Independent scope

This new root feature begins with an already authenticated lobby and mounts the existing source DialogueForm beneath the sole queued root. `enableGuide` defaults false. The caller explicitly supplies its selected quest/NPC entity to `OpenGuideAsync`; the actual server still enforces source, position, level and quest authority. No Actor NPC mouse-selection handler or ordinary Main wiring is supplied by this slice. The existing readonly selector is not implicitly enabled.

The root owns exactly the coordinator's guide lifetime and one dialogue view. Concurrent opens are refused. A captured root generation and valid/in-tree/not-queued-for-deletion predicate are checked by the lifetime after acquiring its transition lock and after waits, before closing another dialogue or starting a request. Completion checks the same root again before mounting. Retiring the root retires its own coordinator/view, without reconnecting or transferring ownership.

The root change excludes the uncommitted `IsRetired` accessor from the stopped login-scene candidate. `RootGuide.cs` is the exact root source compiled for this feature and staged for publication, without that accessor. Login scene/configuration/credential UI/PackedScene are absent from the 88 Compile inputs. Existing stopped login-scene sources, project and manifest are preserved under the stage's before-independent-root-guide snapshot; that target was not rerun, trimmed or represented as passed.

## Actual failure and fix

The initial native run passed27 checks through actual authentication/Ready, valid publisher contact, one original dialogue view, close/reopen and the first mouse click. It then failed with ObjectDisposedException when the view had retired. This was a business failure, not a resource guard failure: exit1,39.62s, group729784KiB/process727844KiB. Full initial source and log evidence remains.

The root revealed a real exchange compatibility defect. DialogueController.Current reads exchange.Current during Waiting; the previous queued getter rejected all pending actions, causing the controller to retire itself while ACK was in flight. The new display-only ConfirmedObservation returns only the last confirmed facts, retaining closed/owner/active/connection/receive-generation checks. Only exchange.Current uses it. All sends still obtain CurrentObservation and require the original exact current snapshot and no pending request. No pending result becomes authority and no response/transaction check is weakened.

## Validation domains

The unchanged original native target, with that fix, uses genuine TLS, authentication/listing/selection, real task1207 progression/level3/NPC contact, the sole root Pump, original DialogueForm and actual mouse input at1280×720. It completes four ordered ACKs and a separate Accept, verifies actual persisted Active1267 without reward, and exercises real RemoveChild retirement and rejection of an old NPC selection afterward. It is not a default Main or login-scene acceptance test. Native mode tests no simultaneous task selector panel, narrow viewport, map-transition Actor hook or complete guide1268/1269 progression.

The additional independent console target directly holds Begin/ACK replies pending. It verifies confirmed display facts and Waiting remain readable while new Begin/Accept/Inspect are refused, completion invalidates the old send snapshot, and external owner loss still rejects display reads and retires the receiver. This is complementary protocol evidence, not a substitute for the native target.

Original guard120s/1024MiB group/768MiB process and runtime.lock remain unchanged, with startup free-space gate2.25GiB. Tests use only isolated synthetic credentials/certificates/stores. None is committed. No shared fonts, trust settings, whole-Client build or default protocol is changed.

## Final results

- Native r2:42 checks, exit0,34.85s; peak group751232KiB/process749292KiB, no guard failure.
- Complementary console r2:30 checks, exit0,33.11s; peak group753452KiB/process571996KiB, no guard failure. The first console build rejected an unused copied fixture helper under warnings-as-errors; removing only that unused helper fixed compilation. Its failed log and exact Program remain.
- Native88 and console68 actual Compile hashes match before/after. Native closure excludes all login-scene/configuration types. Historical assets/assemblies and stopped-scene snapshots remain. All runs use fresh isolated roots; no old results or saves were removed. No resource guard was relaxed.
