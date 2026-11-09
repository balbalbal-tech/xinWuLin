# CombatTest skill catalog source lookup index

## Scope

This is a component performance correction for the existing legacy CombatTest skill synchronization path, not a new skill, AI behavior, current default BAT performance claim, or full Host validation. Current production flow is PublishCombatTestSkillChanges -> ViewSkills -> DecorateCombatTestSkill. The full producer and each legacy page locate source definitions, and the decorator locates each source again. Only those three lookup expressions change. Command execution, ledger replay, skill authority, values, learned state, cooldowns, source identities and wire/save formats do not change.

CombatTestCatalog.Single now uses a lazily built ILookup over the fixed loaded generated source array. Each bucket still runs Single(predicate), preserving no-match and multiple-match InvalidOperationException type/message. The original TryGet/ToDictionary path is unchanged. An unrelated duplicate does not invalidate a unique query as a naive dictionary replacement would. The index stores only source record references, never learned levels, dynamic decoration or authorization.

The real generated array is 1245 fully materialized non-null records with distinct IDs. No current production writer to that generated array was found. The new constructor is restricted to this fixed array domain; it does not claim equivalent early-enumeration side effects for arbitrary lazy sequences, user predicates, null elements or concurrent source mutation. A synthetic materialized non-null duplicate fixture preserves query-time Single errors, order and object identity.

## Executed evidence

7758 checks passed under the unchanged 120s / aggregate1024MiB / process768MiB guard. The final target completed in4.02s, aggregate peak335360KiB, zero compilation warnings/errors, no guard triggered. Disk start2444550144B, minimum2444500992B. The full target budget is8MiB; all currently retained runs, inputs, copies and report files are counted together in final-manifest.json.

- All1245 source objects match by reference, including reverse-order input and unchanged TryGet results.
- All1245 entries at levels0,1,and each original maximum retain exact serialized JSON bytes.
- Two full1245 raw projections at levels1and2 plus every16/48-item page retain exact JSON bytes.
- Empty, unknown, negative, extreme-ID, same-object duplicate, distinct-object duplicate, unrelated-duplicate and reversed inputs retain Single results or exact exception type/message.
- Full raw Catalog.View output on both sides is rejected identically by the real codec for combat_test_derived_stage_only. Catalog.View is before Host decoration, so this is not a successful1245-row wire test.
- All733 unchanged nonderived raw snapshots at each of two levels are directly encodable: each11728-byte vector matches exactly. Their hashes are recorded in result.json. No snapshot normalization or fake decorator is used.
- The reused real Shared PE/PDB identity and current CombatTestProtocol.cs, CombatTestSkillSyncCodec.cs and Protocol.cs checksums were checked at runtime.

For the two-query/full-projection source lookup workload, the old predicate was instrumented at3100050 evaluations. The new lookup has2490 one-member bucket predicates by the verified canonical structure, not by instrumentation of a live service. Index construction is once per process and source order stays unchanged. Five alternating old/new timing observations are reported only as component measurements; timing is not an acceptance condition or a promised end-to-end speedup.

## Evidence limits and failures

The first attempt compiled but failed before assertions because copy-local was disabled, so the runtime dependency was missing from deps.json. Its log and prior project/run script are retained. Its original PE/PDB were overwritten before artifact-preservation instructions arrived and cannot be retrospectively attested as preserved.

The second attempt loaded the real Shared library but exposed the test's false assumption that undecorated derived views could be encoded. Its exact PE/PDB/deps/runtimeconfig and source are retained locally, with hashes recorded in preserved-copylocal-pins.json. The corrected final fixture preserves the full raw refusal and separately validates the unchanged directly encodable subset. Neither failure was a resource stop.

All three production consumer replacements were checked statically only. Their enclosing Service/BusinessServer files were not compiled or run in this target. No Host decorator, Host service, TCP, login scene, default BAT, world, Godot, frozen directional-v2 Actor, Item-OOM, ambient or fourth-model target was run. No native GS executed.

## Reproduction

The executed-project.xml records the exact isolated project and source closure actually compiled. The checked-in tests/CombatTestSkillCatalogIndex project is a portable path-parameterized equivalent of those four Compile items and the one real Shared reference. That portable packaging was statically checked, not rebuilt in this run. It requires an explicit prebuilt Shared DLL/PDB pair; it never falls back to a Host or Shared rebuild. Run only under coordinated resource guards, using a fresh output directory and a current matched source/PDB pair.

Build with SharedAssemblyDirectory set to the chosen directory. The executable takes OUTPUT_DIRECTORY SOURCE_ROOT SHARED_ASSEMBLY_DIRECTORY. SourceRoot must resolve to the same absolute source paths recorded in the Shared PDB for its three protocol documents. Do not copy historical runtime-success labels onto a different closure.
