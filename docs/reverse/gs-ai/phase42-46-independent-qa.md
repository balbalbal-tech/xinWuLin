# GS phases 42–46 independent verification and publication scope

This is a publication index and evidence summary, **not a publication receipt or CI result**. Root alone publishes after the separate Kill release. Original GS/Lua was never executed or emulated. No production AI, navigation/movement success, skill launch, original live-world data, or Unity–GS identity bridge is claimed.

## Independent executions

|Phase|Package|Scenarios|Checks|Native/source boundary|
|---|---|---:|---:|---|
|42|navigation-probe-companion|23|69|2 FDE, 344 + 98 = 442 bytes; 6 direct calls|
|43|navigation-validation-composition|11|54|No new native FDE; exact same-backing Probe/Validation composition|
|44|angle-table-companion|21|26|1 FDE, 346 bytes; 1 direct call; required Distance506118 102-byte boundary pinned, not implemented|
|45|angle-navigation-composition|9|44|No new native FDE; recovered Angle + Probe/Validation composition|
|46|original-direction-table-composition|8|219|No new native FDE; 512 bytes / 128 signed DWORD initial tables + 16 pointer bytes; 2 GLOB_DAT relocations|

All five projects were independently copied from SHA-verified frozen manifests, built with SDK 8.0.415 in private HOME/DOTNET/NuGet/TMP locations and empty package sources, then run as new pure C# executables. All builds had 0 warnings and 0 errors. Each **complete parsed result JSON, including all traces**, equals its frozen tests/result.json; original and copied payload pins were rechecked. Phase 44 additionally reports 953 storage/distance operations.

Phase 42 build took 2.61 seconds. Phases 43–46 sequential builds took 2.883 / 2.889 / 2.962 / 3.175 seconds (wall measurements); four runs plus build/copy checks took 12.423 seconds, used 3,416,064 allocated bytes under an 8 MiB cap, and ended with 102,273,024 bytes free. Dual serial locks were held and released; no Host/engine was run.

Author normal/poisoned-ancestor isolated build logs and expected result files are frozen formal QA payloads. They are preserved as **author evidence**, not substituted for independent execution. The independent logs/receipts remain local audit artifacts; generated bin/obj/private HOME content is excluded from publication.

## Important boundaries

- Phase 42 is a bounded 100-round, step-31 predicate. World flag equality rejects before proximity. Round-100 proximity can return 1. It does not issue a movement command.
- Phase 43 uses actual caller member +0x118 and canonical owner views on the same byte backing, not a hard caller=owner identity shortcut.
- Phase 44 preserves wrap32 shifts/differences, signed division, fresh table reads and tie/reflection order; no Atan2 or ordinary double Euclidean substitute. Invalid memory and native integer-divide fault equivalence are outside the supported domain.
- Phase 45 replaces explicit Angle fixtures with recovered Angle control, but Distance and WorldFlag remain explicit required fixtures, never implicit success.
- Phase 46 proves file-backed **writable initial** Sin/Cos values in the pinned EXEC x64 ELF through PT_LOAD, exported 8-byte OBJECT symbols, raw pointer values, all table bytes, and GLOB_DAT relocation records. Installing GOT→symbol in test memory is an explicit fixture projection, not a running native loader. Initial data does not prove live runtime immutability or complete world objects. Distance and WorldFlag remain required.

## Reproduction and path limits

Each package retains its exact frozen test project and source files at docs/reverse/gs-ai/<package>/. C# local relative links are preserved. Original static ELF verification still requires the separately held pinned original ELF and must never execute it. Frozen provenance/prior-manifest verifiers use original dated workspace-relative source paths; those historical paths are not silently rewritten during publication. They may require the recorded workspace layout when replaying provenance checks.

## Local independent receipts (provenance, not repository runtime dependencies)

- `gs-ai-navigation-probe-independent-review-20261028/receipt.json` — SHA256 `8bb03fdf573d39c899d1d06a56340013f284d757c82d25880654a77d63622b9b`
- `gs-ai-phase43-46-independent-static-review-20261028/receipt.json` — SHA256 `f62bfa9a85ffce8c91ef18bed9af55bb9c35a7cf728c1b9d5b0e318dd4fa4cc5`
- `gs-ai-next-independent-review-plan-20261028/actual43-46-result.json` — SHA256 `d31e306cdee98306816c52e9b2e3af8140085362171709a8a083b1d6033c5f0d`
