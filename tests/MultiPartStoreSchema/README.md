# Real Store multi-part profile bootstrap (schema15)

This slice changes the actual FreshCombatQuestStore, not a shadow writer or a
mock Store. New server-only CreateMultiPartEquipmentGeneric/OpenMultiPartEquipmentGeneric
entrypoints select NEW-all31-multipart-equipment-bootstrap-fresh-v1 / schema15.
Creation requires a new empty directory and the existing trusted ordinary creation
policy/deployment. Existing OS lease, durable snapshot/commit publication, complete
aggregate decoding, owner lease/CAS checks, commit-chain and recovery machinery are
unchanged. Existing profiles12/13/14 keep their selectors and omit the new nullable
partition completely. Cross-profile opens and implicit migration are rejected.

## Deliberately bounded first step

The new multiEquipment partition has version1, revision0 and empty instance/location
arrays. It is a **bootstrap profile, not playable multi-part equipment**. No grant,
import, source qualification, equip/unequip, network or UI entrypoint exists. All
nonempty ownership/location arrays and all other partition revisions reject.
Every new-profile historical aggregate is checked against this invariant; ordinary
world commits preserve the actual current partition. Therefore the only permitted
ownership transition in this phase is empty→empty. This does not claim general
multi-item conservation or integrate the earlier candidate planner into the Store.
A future version must add source-bound issuance and location receipts explicitly;
it cannot silently populate this bootstrap schema.

The real aggregate decoder still rejects duplicate JSON properties, unknown fields,
wrong schema/profile/marker identity and bad content hashes. Old profiles reject
even an explicit new partition field. A caller cannot pass a new partition into
public Store mutations. No existing save was overwritten or migrated.

## Actual validation

The test's Store project compiles every actual production Store source file and
its actual level-table resource into All31ManualLevelAggregate.dll, referencing
only the original project's existing dependency DLLs. The test process references
that newly built assembly and the existing Host dependency metadata; it does NOT
run the old Store implementation or rebuild/start the Host. No fake Store classes.

31 checks passed: real create/schema15; strict empty ownership; retired lease and
stale root rejection; real durable world update preserving partition; byte-identical
reopen; history verification; fresh-directory and cross-profile rejection; semantic
forgeries of instance/location/revision/version/missing partition or required revision/unknown or duplicate
field/wrong schema; original-DLL-produced schema13 fixture copied and opened without
migration; new builds creating/updating/reopening old12/13/14 without adding the new
field. Malformed recovery tests rehash only independent test copies' final aggregate
and commit so rejection reaches semantic validation, never edits a real player's save.

Original guard120s/group1024/process768MiB: exit0,bounded_failure=null,7.78s;
peak group418576/process247784KiB. First test-engineering attempt failed GenerateDepsFile
because a broad DLL reference pulled the old Store assembly transitively into its
own replacement build; fixed to the eight direct dependencies from the real csproj.
No resource or permission denial occurred and no protection was relaxed.

Run: dotnet run --project tests/MultiPartStoreSchema/Test.csproj
-p:UseSharedCompilation=false -p:BuildInParallel=false
-p:HostAssemblyDirectory=<validated Host Release dependency directory>
-- <repository with current config> <nonexistent test directory> <isolated old13 fixture>

Parent e70e56ccfdfdc24f5c773d08501dc0b300519f4b. No full Host/Client build, native UI,
TCP integration or legacy-player migration. Frozen candidates untouched.
