# 258 ordinary NPC template contracts

Baseline: frozen 257 integrated candidate; bind formal commit after publication.

## Executed configuration path

config/ordinary/npc-template-contracts.v1.json lists the five existing map/root-spawn/prototype/file/SHA routes. tools/generate_ordinary_npc_template_contracts.py reads the existing SHA-verified Adventure/Resources/canonical-creature*-v1.json files and emits immutable template records into the existing New_CanonicalCreatureState.cs. These JSON files are the existing reconstructed extraction layer, not old-GS raw tables. The existing extracted JSON is the metadata authority, rather than a second manually copied series of five validators. Run generator and --check against a complete checkout; --resources-root supports read-only source resources when working with a source-only overlay.

ReadTemplate now consumes that generated route and SHA. Runtime ValidateTemplate compares the complete template record to its generated metadata, substituting only the existing admitted spawn transform from the 257 shared catalog. Existing SelectCombatSpawn and SelectEnduranceCampSpawn still authorize their own finite scopes. Old file/hash constant APIs remain for existing callers.

## Origin and unchanged behavior

The five reconstructed resources and their source/display digest declarations are unchanged; this does not independently verify those declarations against upstream bytes. Registry, generator and managed validation are explicitly NEW policy, not a recovered generic GS loader. Existing extracted values for race/level/speed/weapons remain exact. No changes to source resources, spawn profiles, client presentation, runtime constructors, lifetime/registry ownership, heartbeat, script binding, navigation, AI, rewards or drops.

Unknown nonzero route spawn IDs now fail closed rather than falling back to a map default. The existing spawn=0 API retains the two map defaults. A noncombat template cannot claim the EnduranceCamp flag. Full original template SHA plus the narrow CRLF-to-LF portability rule remains mandatory; arbitrary metadata cannot enter through runtime packet fields or paths.

## Verification boundary

The focused test invokes actual production ReadTemplate, ValidateTemplate, SelectCombatSpawn and SelectEnduranceCampSpawn, tests all five existing extracted resources, per-field mutation rejection, route mismatch, hash mutation and CRLF compatibility. It does not instantiate native lifecycle state or start a game server. A private configuration-only variant changes sourceTemplateLevel in a copied extracted resource and updates its registry pin, regenerates and recompiles, and verifies loader/clone consumption. The variant is never shipped.

Current execution receipts and logs are separate from this source manifest. Do not reuse prior 257 PASS counts as 258 evidence. Final gameplay and full integration validation remain separate.

## Upstream provenance boundary

SOURCE_PROVENANCE.json classifies every template field. The formal256 audit explicitly did not establish a complete raw worlddb/table-to-canonical-JSON exporter. No such exporter or matching raw worlddb bytes were found in the restored257 source tree during this slice. Therefore spawn/prototype/model IDs, transforms, levels, race/camp/element/weapons and speeds retain the inherited extraction classification, not a newly verified old-GS table or Lua row. The SourceSha256/DisplaySha256 fields are inherited digest declarations, not independent upstream evidence. No Lua source is claimed for these fields.

The available old-GS npcs.original.txt and Recovered_NpcDefinitions reader use original template-name hashes and resource keys. They are not assumed to be identical to Unity/mobile numeric prototype/model identifiers. The old-GS AI/HP/skill/respawn fields must not be substituted into this renderer-oriented template without a proven cross-reference.

This change automatically derives its validator from the existing extraction artifacts instead of hand-copying a second authority. A future raw-worlddb or old-GS importer must pin upstream bytes, record table/column/row joins, reproduce these projections and distinguish NEW overrides. None of that upstream extraction is claimed complete here.
