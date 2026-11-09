# Roles-v2 complete Shared build and bounded ABI probes

Local-only main153022 Shared project build, with its full default Compile and original resources/content; only appended source is the seven-file role candidate's shared/New_RebindNpcRoles.cs. Output/intermediate redirected externally. No main writes, production substitutions, direction-v2 stash or Item OOM changes.

The compiler recorded265 Compile inputs including three generated sources, and11 embedded resource items. All311 pre-recorded source/project/resource pins still match. Complete Shared build succeeds zero warnings/errors. Actual new DLL SHA61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf; runtime MVID1f690030-b057-4c23-a13b-6c64dbe26692. New roles DTO/codec reside in this real Jianxia2.Shared assembly, not the Test assembly.

One old caller compiled against the verified old ba093232 Shared executes five checks on old output, then the identical caller DLL executes five on new Shared: unchanged null-NPC Join wire, Join roundtrip, v1 codec roundtrip, Level+NPC rejection, and the actual four-parameter Split call. Old/new combined wire SHA equal. Runtime Location/MVID/SHA printed in both. This proves these particular binary callsites, not every exported ABI.

A new caller references only the complete new Shared DLL and passes eight checks: role type assembly identity, separate v2 identity, roundtrip, wrong version/v1 identity/scope/noncanonical/budget rejection. This adds distribution identity coverage, not a repetition or replacement of earlier68 Host TLS component tests. Host packaging, Actor/UI, missing Ready and combined Level+roles server execution remain untested.

First two runs had normal baseline-fixture errors: RuntimeMapId must use RuntimeMapId(1), then Split requires at least one valid actor. Both logs/source/DLL/PDB retained in first-caller/second-caller; no production edits or resource failures. Final r3 passes,4.52s/group288748/process143752KiB. Initial complete Shared compilation15.08s/group616380/process462752KiB. Cumulative11,722,752B<24MiB; original120/1024/768/lock/2.25 preflight/2.125 early stop/2GiB reserve unchanged. Lock released.
