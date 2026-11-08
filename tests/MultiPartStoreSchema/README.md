# Real Store multi-part profile bootstrap (schema15)

This slice changes the actual FreshCombatQuestStore, not a shadow writer or a
mock Store. New server-only CreateMultiPartEquipmentGeneric/OpenMultiPartEquipmentGeneric
entrypoints select NEW-all31-multipart-equipment-bootstrap-fresh-v1 / schema15.
Creation requires a new empty directory and the existing trusted ordinary creation
policy/deployment. Existing OS lease, durable snapshot/commit publication, complete
aggregate decoding, owner lease/CAS checks, commit-chain and recovery machinery are
unchanged. Existing profiles12/13/14 keep their selectors and omit the new nullable
partition completely. Cross-profile opens and implicit migration are rejected.

## Explicit second step: source-bound issuance

Fresh stores still start with partition version1/revision0, empty arrays and no
instance. The server-only ClaimMultiPartTrainingWeapon method explicitly advances
to version2/revision1. It issues exactly one training weapon through the real
NewOwnedTrainingWeaponPolicy (original weapon tuple0/5/29, pinned source row and
reconstructed stats), registers the full 64-hex-character ID at bag:0 and records
an owner/root-bound receipt. Its NEW claim policy is distinct from legacy training
inventory/effect rules. This is a temporary once-per-character grant rule, not an
original GS reward claim. No arbitrary item or location can be supplied by callers.

Authenticated lease, live-player and expected-root checks run under the actual
Store lock. Retired leases, stale roots, invalid/replayed IDs and second grants fail.
The durable commit changes only the independent partition and Store revision;
legacy inventory and training equipment remain untouched. History validation
requires exact empty genesis, the one authorized source-bound transition, or exact
partition preservation. Reopening verifies original source instance integrity and
location/identity conservation. Existing version1 files open without being rewritten;
only the explicit claim advances them. This is not a general multi-slot system.

No protocol/UI caller is added. A future Host route must separately validate reward
or NPC capability before invoking this server-only method. Equip/unequip, combat
effects, general inventory spending/trade and arbitrary multi-item issuance remain
unimplemented. The earlier candidate location planner is not connected to Store.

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

51 checks passed (including the original 31): real create/schema15; strict empty ownership; retired lease and
stale root rejection; real durable world update preserving partition; byte-identical
reopen; history verification; fresh-directory and cross-profile rejection; semantic
forgeries of instance/location/revision/version/missing partition or required revision/unknown or duplicate
field/wrong schema; original-DLL-produced schema13 fixture copied and opened without
migration; new builds creating/updating/reopening old12/13/14 without adding the new
field. Malformed recovery tests rehash only independent test copies' final aggregate
and commit so rejection reaches semantic validation, never edits a real player's save.

Additional checks cover real source-bound claim, lease/CAS/replay/once-only rejection,
old-profile refusal, full-ID/location conservation, unchanged unrelated partitions,
actual durable update and cold reopen, and semantic owner/source/location/duplicate
instance/rollback forgery rejection.

Original guard120s/group1024/process768MiB: exit0,bounded_failure=null,5.01s;
peak group418988/process248268KiB. First issuance test run compiled successfully and
reached the unrelated-update assertion, but the test compared ImmutableArray-backed
records by reference-sensitive equality after decoding. Fixed the test to compare
serialized partition values; no production weakening or runtime-protection change.
No resource or permission denial occurred and no protection was relaxed.

Run: dotnet run --project tests/MultiPartStoreSchema/Test.csproj
-p:UseSharedCompilation=false -p:BuildInParallel=false
-p:HostAssemblyDirectory=<validated Host Release dependency directory>
-- <repository with current config> <nonexistent test directory> <isolated old13 fixture>

Parent e70e56ccfdfdc24f5c773d08501dc0b300519f4b. No full Host/Client build, native UI,
TCP integration or legacy-player migration. Frozen candidates untouched.

Branch: dot/multipart-source-claim-20261108, stacked on schema15 bootstrap 1c1ff23b4.
Full Host/Client build, native UI and end-to-end player protocol were not run.
