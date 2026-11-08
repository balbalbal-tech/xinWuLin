# Read-only held missile simulation from joined observed terrain

`SimulateObservedMovement` is a new partial entry on the finite missile owner. It
reads the currently held body identity, world/region, kind and velocity fields, asks
the joined read-only terrain probe for a fresh observation at the CURRENT position,
and executes the recovered substep, cell projection and region-resolution components.
The output is a predicted position/source return boundary plus the terrain package,
spatial identity and snapshot identity/revision evidence. No simulation result is
committed to a body, node list, active index, world queue or source occupancy.

Unknown terrain, collision observations, selector or neighbor input stops at the
corresponding stage. Terrain1/3 and observed collision nonzero preserve their distinct
source return2/1 meanings. Terrain5 does not itself block this substep. Type2 bypasses
the terrain read as the source does. Canonical current-cell/fraction checks retain
the query limitation;32768 normalization is not guessed. Potential cross-region
predictions do not perform membership migration or prove target readiness.

This is explicitly a simulation, NOT a delayed apply plan. There is no Apply method
or revision-token authorization. Matching geometry/identity does not prove two input
owners share a running Host epoch; concurrent changes can occur after observation.
The held owner remains under its original single-threaded discipline. Candidate scan,
collision side effects, phase changes, lifetime advancement and callbacks are not run.

Validation uses actual original PAK/static grid and public world topology, synthetic
dynamic WalkWorldSnapshot observations, and an actually held finite missile body/node/
index. It verifies unknown input does not predict a move,100 differing step arguments
produce expected positions with fresh revision evidence, and every body byte, active
count and actual member list stays unchanged. Occupancy5, missing/positive collision
observations and retired-world reads are covered without writing gameplay state.
The actual Host owner constructor/registration is never invoked.

Existing assemblies are referenced directly; no frozen dependency rebuild or source
edit is needed. Tests use unchanged120s/1024MiB group/768MiB process protection after
other routes release their windows. This adds a useful safe preview/debug path while
the legitimate Host session/epoch and write-transaction bridge remain unresolved.

Protected run passed310 checks in3.51 seconds; peak group371792KiB. No warnings/errors,
guard trigger or retry. Checks explicitly report actual static topology, synthetic
dynamic snapshots, unchanged held body state and HostIntegrated=false.
