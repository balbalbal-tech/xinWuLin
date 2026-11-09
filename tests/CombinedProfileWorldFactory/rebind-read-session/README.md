# Explicit schema18 read-session factory

Fixed dependencies: equipment/UI boundary f6320e29a and NPC Active/publication-fault tests 73c1e851 (production schema18 remains 8641dee28). Merge 5fb94d289 joins those histories; no Store production changes in this slice.

`CombinedRebindReadSessionFactory` is trusted server composition, not the existing playable character factory. It creates only a new absolute directory or opens an existing schema18 root through the actual strict Store. Named CareersV2 remains required. Its separate identity pins schema18, profile, manifest, creation policy and read-only capabilities. It cannot be mistaken for the schema16 equipment session identity.

The session owns the actual Store lifetime but returns only an immutable descriptor (character, name/career, root revision/hash and total XP), with equipment explicitly disabled. No Store, AggregateLease, task handler or mutable snapshot escapes. Reads and disposal share a lock; completed disposal revokes later reads. There is no account authentication, WorldSave wrapper, lobby registration, map entry, wire route or UI entry here. No capability is inferred from having read a descriptor.

The actual-root component extends the previous schema18/16 rejection checks with three careers, fresh creation, exclusive-open rejection, same-directory overwrite rejection, wrong creation identity rejection, cold reopening, close revocation, missing-path and relative-path rejection. Existing actual16 roots still cannot be opened as18. It compiles current Store/Core and actual new factory source, reusing pinned remaining Host assemblies; it does not run a full Host or Client.

Default entrypoints and old saved bytes are unchanged. Schema18 equipment remains forbidden. The NPC's separate 170 Active/fault checks are inherited evidence, not counted as rerun here.

Validation: 41 checks passed (17 inherited boundary checks plus 24 read-session checks), 12.79 seconds, exit0, no guard trigger. Group peak704708KiB, process peak520908KiB under unchanged120s/1024MiB/768MiB guard and shared runtime lock. Current source component compiled successfully; no full Host/Client build, UI rerun or schema18 TCP route is claimed. Test roots were new isolated directories; no actual user save was read or migrated.
