# Dedicated publisher Actor selection

This slice adds an explicit `NewRebindQueuedSessionRoot.MountNpcActors()` entry.
It is not called automatically. The default readonly root, ordinary Main and
ordinary equipment connection are unchanged. It does not retry the stopped
login-scene target.

The root captures the negotiated `NpcCandidatesSnapshot` and its original row
references. It creates at most three Actor entries, retaining each row as an
opaque selection reference. Only the fixed publisher prototype/model pairs
1067/4024, 1068/4066 and 1069/4067 are allowed. Their expected resource names are
cross-checked against the existing source catalog, then loaded through the real
manifest-aware SourceModelLoader. Missing or mismatched art fails without a
placeholder. This is static publisher presentation, not live NPC combat state.

The production picker projects the actual Camera3D ray and uses each actual
ActorView's current source-mesh bounds. It returns the nearest original row,
not a reconstructed entity ID. Hidden, dead, behind-camera, out-of-viewport,
retired and non-current entries cannot be selected. Concurrent clicks while a
selection callback is pending are rejected. The mouse entry consumes only an
unhandled left click that actually hits a current entry. Root callbacks route
that same snapshot/row through OpenNpcGuideAsync and the existing guide
transition semaphore, which rechecks current ownership before issuing Begin.
No new reader, connection, credential, transaction or permission is created.

Mount copies authoritative source XYZ into display `(X,Y,-Z)` and uses source
heading. It does not use MapLoader's source-ground adjustment. The hosting
scene controls its visual transforms. Consequently this is a dedicated
source-coordinate presentation, not proof of terrain-aligned ordinary world
placement. Server contact/range validation still decides whether Begin succeeds.

Retiring or removing the display releases only its own Actors. Root retirement
also retires this display, and cleanup remains chained to the existing guide
and selector cleanup. The static candidates are not a live death/respawn roster.

## Verification domains

The native Actor fixture source-links the exact production picker, actual
ActorView partials and real three NPC assets. Its opaque references test
presentation mapping, not authenticated TLS authority. The native fixture does
not compile or run the root, login scene, task configuration or credential UI.

The root partial and root retirement changes are statically reviewed only.
The prior published 28db3581a console evidence proves the real TLS snapshot/row
and serialized selection gates; it is historical evidence, not rerun here.
There is no combined TLS -> root -> Actor -> dialogue native execution in this
slice. No ordinary Main integration, production login deployment, full Client
build or test-suite pass is claimed.

Final native results and exact cross-worktree source provenance are recorded
with the linked fixture evidence. Root staged content is preserved separately
without the unverified login-scene `IsRetired` accessor.

## Final native evidence

See `tests/RebindNpcActorSelection/README.md` and `results.json`. Fixed Actor donor f10627e1541555d95cacb5d5ad5ec6de0f1cfbf7 supplied the existing thin closure; the exact task production adapter was source-linked and its loaded PDB identity checked. Final 68 overlapping checks passed in 8.55 s; group peak 653948 KiB and process peak 494668 KiB, unchanged 120 s / 1024 MiB group / 768 MiB process guard. Earlier runs 48/64/66 are retained, not added together as separate coverage. Actual SubViewport.PushInput dispatched a left click to the adapter. This is a headless engine input event, not a desktop click or rendered-pixel assertion. Selection uses CPU-skinned mesh AABBs, not triangle/collider equivalence. The pending callback is completed for cleanup after retirement; its asynchronous return value was not independently asserted.
