# Fixed configuration closure, verified scope

Confirmed production-ready fixed visual mappings: 0. This is not a claim that 48 fixed NPCs are in game. The generic production pipeline and its required deployment data are separate deliverables.

GS100 source map name is 江南区\泉州 (map_list line9), not 泉州府西. Recovered input contains 38 records in36 record-bearing regions,20 template keys; source declares no dynamic sorts. GS105 is 江南区\泉州府西 (line29),10 records in9 record-bearing regions,one template 藏红花, source kind3 and display name 草药. These are fixed gathering objects, not proof of implemented ordinary dialogue-NPC or gathering gameplay.

All48 record byte sequences can be reconstructed from original key/name/nativeXY/raw fields/script plus the original terminal NUL and match recorded SHA256. This integrity check does not recreate missing full region files or prove unverified client foreign keys. The current text manifest has693 maps but only48 imported fixed records. Historical3814 decoded records and8692 unresolved region files are metadata, not this checkpoint's recovered input or successful runtime entities.

## Required production inputs

- Existing source-world launch JSON, absolute maps package and navigation paths, four loose source files and their content hashes: map_list.ini, settings/npcs.txt, npc_replace_name_old.txt and npc_replace_name_new.txt. Original GS repo revision remains5988037fa7f800370581c30c23d3b12a37655a9c. Full region/package integrity is rechecked by Startup.Load; JSON record fragments alone are not sufficient.
- Runtime binding configuration and pinned map definition inputs. Current GS105→mobile8/resource10008 is ApprovedNewPolicy, projection identity eac6e17156ce1fce1553e4d765a6c56c3fae759911dcbb4ff3b71f9d7e61fcba. GS100→mobile25/resource10025 remains IdentityOnly with Unknown projection. The offline proposed coordinate formula is not an approved production binding.
- Current Startup still restricts source inventory to3b2f7785a5bc0128106f7131504ebae17786645d3c7b52634e03f6645eced4bd and navigation to554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47. Switching map number does not replace those witnesses. GS100 needs its own verified inputs and explicit generalized pin contract before activation, not copied GS105 hashes.
- planVersion2 plus fixedPopulation: version1, maximumRecords, expectedPlanSha256, independent visualCatalogPath, visualEvidencePath, externally supplied visualEvidenceSha256 and explicit initialization. The policy must specify NEW-fixed-noncombat-display-v1, internalLevel/internalHp/acceptedSourceKinds/reason. No shipping policy/config has been supplied for these fixed records here. SourceKind/HP/Level remain independent original nullable facts.
- Independent FixedIdleOnly catalog and original-resource evidence, including scene/buffer/texture/material/mesh and idle animation hashes. None is currently confirmed production-ready. Old npc_10070 offline profile is not a verified historical GS→Unity foreign key; the resource owner is checking that chain separately.
- Source105 fixed capacity10 fits default20. Source100 fixed38 does not fit default20; the separate PopulationLimits increment adds an optional generic ceiling rather than a map branch. maximumFixedRecords38 and fixedPopulation.maximumRecords38 remove only the capacity obstacle, not mapping/projection/navigation/inventory gaps.
- Pure-fixed source100 additionally needs the explicit fixed-world-v2 empty-dynamic catalog mode and its client counterpart, not a fabricated dummy monster template. Both public contracts must be generated from real inputs after pins are recomputed. The fixed companion export is <dynamic contract output>.fixed.json.
- Client launch uses old source-world inputs plus --mobile-fixed-contract, --mobile-fixed-catalog, --mobile-fixed-evidence, --mobile-fixed-pin. Pure-fixed mode additionally uses --mobile-dynamic-catalog-mode fixed-world-v2 and explicit dynamic evidence pin. Full fixed identity must be accepted by the Host; flags alone grant no UID.

## Read-only gap tool

report_fixed_closure.py accepts --catalog <text-shard manifest>, optional repeated --map-id, optional --launch, and --output <new file>. Default reports every map. It verifies map-shard byte/hash/path bounds, rejects duplicate JSON/map IDs, and checks recovered record hashes. It reports imported records separately from historical declarations and per-map binding/projection/capacity/policy/input blockers. It never sets runtimeReady from field presence, never creates mappings or map branches, and never runs the game.

Current GS100_GS105_FIXED_GAPS.json was generated without a deployment launch JSON, so configuration absence is explicit. Its confirmedProductionReady=0 is a lower-bound verification statement; runtimeReadyNotComputed=true prevents treating this static report as a production admission calculation. Source region files marked missing remain separate from unresolved files; neither is silently filled or counted as recovered NPCs.

Validation: full693-map manifest loaded,48 reconstructed record hashes matched, GS10038/GS10510 counts checked. No C# compilation, native/world activation or game acceptance performed.

Correction v2: only omitted/null populationLimits selects defaults. Explicit non-object, empty object, missing or unknown fields, booleans and out-of-range values are rejected. Five synthetic boundary tests cover this. The tool does not compute actual pool admission; poolAdmissionNotComputed is explicit. Production Startup remains authoritative.
