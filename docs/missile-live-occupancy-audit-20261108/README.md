# Real held NPC occupancy path and remaining missile integration boundary

This is a read-only source audit during the isolated Godot probe window. No build,
Host process, NPC registration or frozen operation was attempted. The accompanying
JSON pins exact file hashes and source locations; audit.py can regenerate it.

## Positive source evidence

NewSourceStationaryRegionOwner owns one New_OwnedOccupancyState per region and passes
that exact state to OwnedWalkWorld. Registration orders actual node append, member
count update, AddAt6cfab6(mode0), then authority commit. Retirement orders node unlink,
count decrement, RemoveAt6d048c(mode0), then authority retirement. These are actual
writes in the source implementation, not just StepPlan projections. Root/pool identity,
owner generation, cell/world/region and non-kind4/action0 checks constrain admission.
The owner is explicitly a NEW finite fresh-unpublished-region lifecycle, not a
replay of every original initial-spawn path.

InspectRegion(region) acquires registry then region gates and calls World.Capture.
Capture reads the current shared sourceOccupancy planes when that backing exists;
it does not keep using the original constructor overlay copies. WalkWorldSnapshot
exposes immutable raw cells and overlays plus Identity/Revision/Map/Region metadata.
This is a concrete public read boundary a future missile observer can use, without
writing another overlay or editing occupancy leaf semantics.

FiniteWalkStep.PlanAt5bbd96 is DIFFERENT: it calls CreateShadow and records proposed
remove/add writes. Seeing AddAt6cfab6 in that planner alone does not prove live state
changed. No plan result should be used as the current terrain authority.

## Why the current missile component is not that authority

MissileMutableRegionTerrain constructs its own private occupancy from observations.
It is correct as an independent finite owner, but attaching it beside the already
registered stationary region would introduce a second mutable copy. The current
missile lane must not claim it sees real NPC enter/leave merely because it reuses the
same recovered leaf. The source stationary lifecycle supplies mode0 only under its
explicit non-kind4 restrictions; it does not justify synthetic mode2/1570 activity.

## Concrete next integration contract

1. Use an existing admitted NewSourceStationaryRegionOwner, not a newly reconstructed
   root/pool bypassing the frozen registration chain. Capture via InspectRegion each
   operation, validate exact owner lifetime/world/region and consume its raw grid plus
   current1170/1570 bytes with6cf71c rules, never QueryStaticBarrier/6cf854.
2. Preserve snapshot Identity/Revision. A separate read followed by missile write is
   not a transaction: for production require an owner-controlled operation under the
   existing registry→region lock order, or an explicit revision recheck before commit.
   Do not claim atomicity from two independently locked snapshot calls.
3. Keep original caller mode selection outside the leaf. The existing owner admits
   non-kind4/action0; do not use it to certify kind4 footprints or moving NPC entry.
4. Prove admission and retirement on an already authorized runtime fixture, then show
   a missile observation changes1170 after actual entry and after retirement, including
   stale lifetime rejection and concurrent-change handling. Only then claim runtime
   visibility. No candidate scan or hit result follows from terrain visibility alone.

## Blocker

Constructing/registering those runtime roots depends on the frozen NpcFreshConstruction
chain and registry authority. No new source evidence changes the prior action denial,
so this audit does not instantiate, retest or alter that route. Existing public reads
suggest a future bridge, but present static evidence cannot prove a runtime fixture
exists or authorize replay of blocked setup. A purely snapshot adapter without the
lifetime/revision contract would not close the live integration gap.

Original Ready evidence from the separate region-occupancy-producers audit confirms
one ordinary path: region membership→kind-based Add→receiver registration, with Add's
return untested. That source callsite is not interchangeable with the NEW finite
owner's fail/retire transaction policy, nor proof of all leave/movement branches.

Validation here is source-only: five files hashed, required callsites located and
registration/retirement textual order checked. No gameplay test or full build passed
is claimed. The deliverable is a precise integration plan/blocker, not a feature
completion. All runtime files remain unchanged.
