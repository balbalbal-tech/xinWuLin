# Coordinate-walk native input/lifetime regression

This independent Godot component regression compiles the current 21-file map UI
closure, with loaded PE/MVID, PE/PDB pairing and PDB source checks. It tests finite
and invalid coordinate drafts, real Enter/mouse input, synchronous request
ownership, and retirement across a controlled focus-out notification, closing,
and changing the map/owner. No authoritative movement, server, full Main startup,
pixel acceptance, or previously failed four-leg circuit is exercised.

Preparation creates a fresh thin sibling stage. It retains the existing 150MiB
free-space preparation margin above 2GiB, copies current small source files, and
reuses the completed 42-check map-current-ui-direct-stage resources/dependencies
via links. The project and compiler configuration are unchanged. The complete
old stage is hashed before and after; its source, assets, binaries, and evidence
must not change. There is no editor import, cleanup, or overwritten old stage.
New physical file data is limited to 30MiB; the total free reserve remains 2GiB.

After coordinated approval, prepare with `prepare.py --stage <fresh-sibling>`.
Run `bash tests/WorldMapCoordinateNative/run.sh <fresh-sibling>` only under the
existing shared runtime.lock and unchanged run_bounded.py 60-second / 2048MiB
group / 1024MiB process guard. The run script also checks old-stage integrity and
new-stage size after a normal test failure, without relabelling that failure.

Text drafts and the focus notification are controlled fixture inputs. Enter and
button activation use actual Godot viewport events, not a forged movement call.
The catalog contains explicit test rows for existing map IDs 25 and 8; no source
data is claimed for invented fixture portal/NPC entries (there are none).

## First preparation/build result

The first guarded attempt failed at compile time: Godot exposes the focus-out
notification constant as `long`, while `Notification` takes `int` (CS1503).
No UI test ran. The guard did not trigger; the old completed stage remained
byte-identical. The source fix is an explicit `int` cast for that known constant,
not a change to the notification or the assertion. The failed stage and its
`validation.log` / receipt are retained, and any rerun uses a separate fresh
stage and separately named log.

## Final component result

The corrected fresh r2 stage passed **60 checks** against 21 current UI source
files. The build had zero warnings/errors; actual Godot Enter and pointer events
exercised coordinate validation and request ownership/retirement. The focus-loss
case uses a controlled notification, not a claim of OS-level desktop automation.
No Host or authoritative movement ran, and this is not a full Client or rendered
pixel acceptance result.

The unchanged guard returned exit 0 in 6.27 seconds, no protection trigger,
peak sampled aggregate RSS 441164 KiB and process RSS 275960 KiB. The completed
base stage stayed byte-identical. Both attempts together produced 25174395 bytes
(below 30MiB); approximately 2.29GiB remained free after the run. Receipts, the
first compile-failed source/log, and the successful run evidence are retained.
The unrelated failed four-leg circuit sources/evidence remain uncommitted and
were not changed, replayed, or made part of this acceptance result.
