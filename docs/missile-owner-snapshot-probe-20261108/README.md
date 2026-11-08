# Read-only bridge for an existing stationary owner snapshot

The source audit identified public InspectRegion on NewSourceStationaryRegionOwner.
`MissileOwnerSnapshotProbe` now has a concrete constructor taking that existing owner;
each Inspect invokes its public capture API rather than storing a copied overlay.
This does not create/register any NPC, add/remove occupancy or alter frozen code.

The capture result is the actual WalkWorldSnapshot type. The bridge checks expected
world/region, valid region count, stable identity and nondecreasing revision. It reads
raw X-major cells and Y-major overlays from that one immutable snapshot, applies the
recovered missile6cf71c leaf and returns terrain plus identity/revision metadata.
Missing cells stay unknown. Disposed/capture failures propagate with no cached result
fallback. The local gate only serializes bridge state; it does not extend the actual
owner's registry/region lock beyond snapshot acquisition.

This is deliberately READ-ONLY. No returned result authorizes a later movement write,
and revision checks do not prove no change happened after capture. No cross-owner
atomicity, full lifetime capability, candidate scan or runtime missile registration
is claimed. A production write bridge still needs the existing owner's lock/recheck
protocol. This step avoids creating a second mutable occupancy authority.

The explicit FromObservedReader seam is a NEW testing/observation interface. The test
uses real immutable WalkWorldSnapshot instances but synthetic owner identity/revisions,
not an actual registered NPC. It alternates overlay values across captures to detect
stale snapshot reuse, preserves unknown layers, rejects foreign/stale metadata and
propagates disposal. The constructor receiving a real owner is compiled but NOT
executed. No frozen registration denial was retried through this seam.

Validation references the existing GsFoundation.WalkStep DLL (SHA/size in assembly-input)
and its neighboring existing dependencies. It does not rebuild WalkStep/Host or any
NpcFreshConstruction dependency. This verifies API compatibility of the read adapter,
not that the assembly was rebuilt from today's source or live NPC entry/retirement.
The prior source-only audit remains the evidence for actual public capture behavior.

The isolated Godot import window was respected: only file edits/reads occurred before
release. The small component runs afterward under the unchanged120s/1024MiB group/
768MiB process guard. Exact results are in build.txt and its guard result. No Host,
Godot, original binary, gameplay loop or full Client build is invoked.

Protected validation passed208 checks in4.01 seconds, group peak335116KiB, no guard
trigger/retry. Build/run emitted no warning or error. Real-owner construction and NPC
registration were explicitly not executed. The window was released immediately to
other coordinated routes.
