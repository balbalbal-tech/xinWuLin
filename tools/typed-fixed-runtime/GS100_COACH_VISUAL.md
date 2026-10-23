# GS100 coach visual configuration, explicit NEW assignment

This optional configuration adds source template 中原马车船夫 to the two previously reviewed GS100 source selections. It does not replace the default single-source catalog or enable a map. The three original 泉州车夫 records retain their original region identity, name, script bytes and native coordinates. No transport, dialogue, shop, combat or collection capability is added.

## Evidence and choice

The original client worlddb was decoded using the pinned original schemas. Prototype 2301 and 2302 both reference model 4063, resource npc_10033; their decoded prototype rows differ only in charTypeId. This configuration explicitly selects 2301 for all three source-template instances. It does not infer east/west/north identity from source coordinates. The cross-version GS-to-client foreign key remains UNKNOWN. The original coach resource is real; its assignment to this GS template is NEW, not proof of original GS rendering.

The 12 actual original/converted resource files have SHA-256, Git blob and byte-size evidence. Original prefab links mesh, material and stand_188 animation GUIDs; material links the original texture GUID. Converted texture is byte-identical to the original. The existing pinned manifest reports 93 matched idle tracks, zero unmatched paths and no warnings. Buffer/accessor bounds and finite ordered animation input times were checked. This is not a renderer or animation visual acceptance test. Existing conversion metadata says duration 1.0, while stored keyframes extend approximately 1.866667; this batch preserves the existing asset and does not claim visual timing acceptance.

The original client row hashes use UTF-8 JSON, sorted keys, no whitespace and ensure_ascii=false, matching the existing evidence convention. These are decoded-row evidence hashes, not native row byte hashes. Source template hashes retain the separate raw-row/no-newline and raw-row-with-terminator meanings.

## Configuration consumption

Use the existing tools/source-contract-preparation/prepare_gs100_input.py with the same real maps, navigation, source snapshot, inventory, definition root and binding template inputs described in GS100_INPUT_RECIPE.md. Supply these three optional selection files:

- configuration/gs100-coach-and-shared-visual-catalog.v2.json as --fixed-catalog
- configuration/gs100-coach-and-shared-visual-evidence.v2.json as --fixed-evidence
- configuration/gs100-coach-and-shared-selection.v1.json as --fixed-visual-policy, plus its exact SHA-256 as --fixed-visual-policy-sha256

All are relative to tools/typed-fixed-runtime. Use a new --output directory. The policy lists all three precise source identities, not a wildcard. Its generic authoring path was introduced in the optional visual-policy batch. The prior drugstore source and explicitly temporary martial-trainer drugstore appearance remain unchanged.

Then run the production C# tool:

    dotnet run --project tools/source-contract-preparation/SourceContractPreparation.csproj -- --input ABS_PREPARE_ENVELOPE --maps ABS_MAPS_PAK --navigation ABS_NAVIGATION --output ABS_NEW_BUNDLE --export-fixed-origins true

This computes all derived hashes in the real planner. Do not copy the receipt's hashes into an unrelated launch. The generated launch still requires normal Load and Revalidate before use. This operation creates configuration files only, not native entities.

## Reproduce pure-code validation

The resource verifier reads user-provided original bytes locally; it does not download, execute original game binaries, or write outputs:

    python tools/typed-fixed-runtime/validation/check_coach_inputs.py --assets-root ABS_ROOT_CONTAINING_Assets_AND_client --worlddb ABS_WORLDB --unity-source ABS_UNITY_SOURCE_ROOT --decoder ABS_PINNED_decode_unity_worlddb.py --evidence tools/typed-fixed-runtime/validation/gs100-coach-resource-evidence.json

It validates the decoder SHA before importing this project's Python decoder, and validates the original C# reader/schema pins and worlddb before parsing. Original bytes and full raw rows are not included in this batch.

Prepare a prior two-source bundle and this new coach bundle, both with --export-fixed-origins true, then run:

    dotnet run --project tests/FixedCoachVisualPreparation/FixedCoachVisualPreparation.csproj -- ABS_PRIOR_TWO_SOURCE_LAUNCH ABS_COACH_LAUNCH ABS_MAPS_PAK ABS_NAVIGATION ABS_COACH_BUNDLE/public-contract.json.fixed.json

The test calls actual normal Startup Load/Revalidate, compares all 38 source records including scriptRawHex, verifies only three coach records become newly eligible, and roundtrips the actual exported shared contract. It does not construct fake runtime UIDs or native roots.

Actual author run: resource verifier 603 checks; C# test 91 checks; build zero warnings/errors. Preallocation-ready records increase from 3 to 6; 32 remain blocked by missing_visual_binding. The three coach records retain source kind 6 and unknown source HP/level. Source inventory is unchanged. These numbers describe configuration/planning, not entities already visible in a running game. No deployment or default selection was changed.
