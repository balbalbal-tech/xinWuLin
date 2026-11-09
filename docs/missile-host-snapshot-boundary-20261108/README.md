# Actual Host route to the read-only missile snapshot bridge

This follow-up corrects an overly broad potential inference from a public engine
owner API: the current Host does not expose that owner directly to our component.
The bridge compiles against the public type, but no caller was wired by that commit.

## Exact current route

SourceWorldPopulation.Fixed creates SourceFixedSharedRegionSession only when the
fixed population MembershipProfile is non-null. It passes the session into
MobileOrdinaryMapEntry.CreateFixed. SourceFixedRootLease.CreateShared eventually
enters NewSourceStationaryNpcRuntime.CreateShared. This is a conditional profile,
not proof every Host population uses the shared owner.

SourceWorldPopulation.fixedSession is private. SourceFixedSharedRegionSession itself
and its InspectRegion method are internal to the BusinessHost assembly, and the
engine owner is a private field. The public engine owner constructor of our bridge
therefore needs a legitimate supplied owner or an assembly-owned observation callback.
No public Host getter or diagnostic wire endpoint was identified in this bounded route.
The existing tests' private reflection is not an integration contract; this lane did
not reflect out a private owner or instantiate a new registration fixture.

## Important data gap: live snapshot static cells are unknown

The session constructor taking New_MobileWorldRegionOwner builds definitions using
`new uint?[512], new int?[512]` for each region's raw and trigger cells. Those arrays
contain null, not zero. The readonly engine snapshot can expose real mode0 occupancy
changes while still having no observed static terrain at all.

6cf71c reads the raw cell before deciding whether it can return or read overlays.
Consequently a null raw cell must produce unknown even if1170/1570 is known. Feeding
only a real occupancy snapshot does NOT by itself restore live terrain decisions.
Our real-PAK adapter proves static decoding in an independent fixture; it does not
prove those cells were installed in the live Host owner. Combining the two implicitly
would cross world-slot, region-index, source-map and lifetime boundaries without proof.

## Feasible next hook, and prerequisites

A same-assembly, read-only diagnostic method could use the existing session's
InspectRegion through an explicit callback into MissileOwnerSnapshotProbe. It must
be called only for an already admitted session and check the exact current world/
epoch. No second region owner is needed. Such a method alone would still often
return unknown because raw cells are null. It is not a movement/collision writer.

Before gameplay admission, separately establish authoritative raw-grid installation
or a proven same-world/same-region join with original map data. Preserve nullable
unknowns, revision/lifetime and the existing lock order; do not use display coordinates
or PAK enumeration order as region array identity. Any movement commit needs a fresh
owner-controlled check after the read. Profile coverage must be explicit.

## What was and was not done

Five exact source files were hashed and the current callsites/access levels/unknown
array construction were checked by audit_host.py. This was lightweight read-only
work; no Host/engine/compile process, registration replay, reflection, source mutation
or frozen operation was attempted. No claim that the current running Host has this
profile or that runtime invocation passed. This deliverable is a concrete interface
and data blocker with a safe future hook, not a second snapshot wrapper.
