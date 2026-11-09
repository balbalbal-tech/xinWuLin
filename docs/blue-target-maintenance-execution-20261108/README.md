# Original cadence gate and live target-slot cleanup

The new partial file extends the same three-slot `BlueTargetPriority` owner used by actual damage-tail production and selection. `RunGateReached5b0f9b` restores the reached caller's signed global frame remainder gate: only `%180 == 0` calls5e1db8. A skipped call returns an explicit boundary5b1bb5; a completed cleanup returns boundary5b0ff6, not full NPC tick success.

`Maintain5e1db8` scans exactly three slots. Nonpositive indices are left untouched, not normalized. Positive indices resolve the actual supplied NPC pool. Missing object, different world from the freshly resolved ownerA8, or state140 equal to5/6 clears index and score. State5 short-circuits state6; this is equality, not bit flags. Other slots read a fresh frame and clear only when signed wrapping(frame-slotFrame)>270. Remaining slots freshly read ownerA8/index, then reread candidate index for distance; negative or>800 clears. Exactly270 and800 survive. Timestamp90 and adjustment9C remain after every clear.

No GUID check, candidate health check, fallback target or conversion to seconds/metres is invented. Callback changes to the slots are observed at later original reads. Exceptions retain earlier mutations; there is no retry or transaction rollback.

## Ordering boundary

This is NOT automatically run before selection. The real5aa094 calls AI58b392 first, then5af3cc and NPC148 member callback, then conditionally5afb1a containing this maintenance gate. A same-tick AI may therefore observe an old target before the later cleanup. Tests independently demonstrate that behavior; they do not elide the intervening callbacks or assert a complete live tick. The large caller's earlier gates and later work remain outside this reached component.

## Evidence

Read-only pinned original bodies:5afb1a `[0x5afb1a,0x5b4483)`18,793bytes SHA256 `60be0a732073d5c8299bf7380bbc86f318616f2045e12d6ab52d639b5ed24bbf`; complete5e1db8 is420bytes.4d4a8a reads global1C (20bytes, SHA256 `9d43199a050ecc2733fc57538f7394b1f005d38e7fc5092e54876dec8c7db66c`);4d4906 compares NPC140 with the requested state (36bytes, SHA256 `cb399702bc17d4ffbf7bc37f1b5616dd84bed9dd0fbcfb79ed6704602c56a344`). Original ELF SHA256 remains `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

No original executable, frozen chase/701 entry, script, constructor or Host was run. Pool/world/distance and frame inputs are explicit live dependencies, tested with isolated mutable owners. Source presence proves this path exists, not current Host scheduling or actual NPC binding.

## Recovery validation

The recovered work was preserved and extended with frame-counter sign-boundary tests, a live timestamp changed by the frame dependency, and an owner replaced during candidate state inspection. The final maintenance suite passed 362 checks in Release with checked arithmetic enabled. It ran under the existing shared runtime lock and unchanged 120-second / 1024-MiB aggregate / 768-MiB per-process guard (3.01 seconds, 306140 KiB aggregate peak, no limit triggered). The initial 357-check recovery probe used direct `dotnet run` before the historical guard was located; the final 362-check verification supersedes that probe and uses the required guard. No original executable or live Host was run.

Existing priority regression also passed 252 checks under the same shared lock and guard (2.76 seconds); see priority-regression.txt and its result receipt.

## Shared-owner lifecycle regression

The maintenance harness now compiles and invokes the same `ClearTargets5e20d2` implementation alongside damage insertion and priority selection. One sequence covers expiring one target, choosing a surviving target, resetting all targets, refilling all three slots with actual damage writes, selecting by the preserved signed modifiers, surviving the next 180-frame gate, and aging out at the later gate. It distinguishes maintenance-retained timestamps from reset-cleared timestamps.

Two dependency-mutation sequences cover reset/repopulation during lookup and reset during distance evaluation. The first requires the maintenance routine to retain the original looked-up candidate but reread the current slot index for distance and current timestamp for age. The second proves clearing does not resurrect old timestamps after a dependency resets the owner. These are explicit component reentrancy fixtures, not evidence that a live Host callback performs such a reset. No scheduler ordering or missing production caller is invented.

The combined suite passed 372 checks under the unchanged shared lock and guard: exit 0, 3.01 seconds, peak aggregate 309580 KiB, peak process 160640 KiB, no guard failure. The lifecycle-regression receipt records the exact final command.
