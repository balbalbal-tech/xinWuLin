# GS100 immutable fixed-NPC seed candidate

This is an isolated, read-only data component. Its four production source files are retained byte-for-byte under `production/`; they are **not compiled into the existing Shared/Host/Client projects**. The namespace remains `Jianxia2.Shared.SourceWorld.FixedNpcs`, but that namespace is not evidence that the Shared assembly contains the component. No existing project, source303 path, live actor, wire type or startup switch is modified.

## Source and semantics

The source revision is `balbalbal-tech/gs` commit `5988037fa7f800370581c30c23d3b12a37655a9c`. The factory accepts 42 exact byte witnesses: the complete 699,994-byte NPC table, original map routing and name-replacement inputs, and 36 positive region members. It produces 38 immutable fixed instances using 20 source templates, preserving 28 instance names and 30 requested script paths. Five pawn-shop instances remain separate source origins, names and scripts even though they share one source template.

All 54 raw table cells, original physical row identity, signed native XY, complete fixed-record bytes, name/key slots, script payload, uninterpreted raw72/raw74/raw76 words and hashes survive. Native direction is Unknown/null, every selected client resource is null, and all 11 capabilities are false: runtime, display, combat, dialogue, shop, scripts, AI, quests, drops, respawn and native writes. Requested scripts are not resolved or executed bindings. No source-GS executable, Lua or PAK archive parser is run by this test suite.

The finite native evidence supports blank HP reader default 0 followed by initial base assignment/max-and-current setter input 1, and blank level reader default 0 followed by WORD assignment 0. These are initial assignments, not final or future live vitals. Kind override sentinel 16 is not level. Col48 remains the original `BodyRadius` header; its script-consumer conflict is Unknown. Native coordinates are not projected or moved. No client resource or source-sprite/Unity relationship is selected.

The full pinned table is authoritative, but only selected caller-catalog rows are cross-validated. An altered unused caller row cannot change the byte-derived plan, so this is **not complete catalog authentication**. The 504 unavailable region observations are not proof of no NPCs in those original regions. Only the 36 supplied positive regions are covered.

Explicit NEW validation policies include deterministic ordinal-region/record ordering, strict ASCII integers rather than general native `atoi`, strict roundtripping GBK and NUL/padding checks, and bounded script payloads. They are not claimed as complete original-engine replay.

## Focused verification

- Original frozen Program: 581 checks, including 53 expected rejections, 0 warnings/errors.
- Independent extended Program: 695 checks, including 121 expected rejections. This includes the original suite plus 114 checks/68 rejections, not 695 additional checks.
- Independent byte parsing covered 4,952 data rows × 54 columns, 36 original regions and 38 records. Added checks include every witness bitflip, malformed fields/boundaries, immutability and 40 independent signed-byte name-hash vectors.
- The new staging runner has separate actual executions recorded in `tests/SourceFixedNpcSeeds/evidence/VALIDATION.json`. Original and extended Programs and the original project/NuGet configuration remain byte-identical; a new runner is not substituted for their historical execution evidence.
- The original first run rejected the table's seven empty-key descriptive rows. The delivered helper correctly retains these unselected 54-field rows while still rejecting empty selected keys. The original and extended final runs pass. Historical source and audit evidence remain separate.

No full-product build, old source303 runtime regression, display, interaction, GUI or gameplay activation is claimed by this checkpoint. Historical 293-file unchanged-source checks do not replace runtime regression tests.

## Reproduce without shipped binaries

Requirements: Python 3, .NET SDK 8, and the three already-built compatible managed dependencies `New.GsSourceSpawnCatalog.dll`, `Recovered.GsFiles.dll` and `Recovered.GsPak.dll` from the repository's `server/GS/SourceSpawnCatalog` dependency chain. No DLL/PDB files are shipped. The measured dependency hashes are historical identities, not the only allowed hashes across SDKs or build paths. Every run records the dependencies it actually uses and whether they match the measured baseline; other build identities are not pre-certified.

Run from any working directory, replacing placeholders with actual locations:

    python3 tests/SourceFixedNpcSeeds/run.py --suite original --catalog-binaries <CATALOG_BINARY_ROOT> --output <NEW_EXTERNAL_OUTPUT_ORIGINAL> --dotnet <DOTNET_8_EXECUTABLE>
    python3 tests/SourceFixedNpcSeeds/run.py --suite review --catalog-binaries <CATALOG_BINARY_ROOT> --output <NEW_EXTERNAL_OUTPUT_REVIEW> --dotnet <DOTNET_8_EXECUTABLE>

Use the absolute runner path if not in the repository root. Output directories must not exist and must be outside the repository. The runner copies exactly four source files and the chosen unchanged Program into the original test layout, verifies all pinned inputs, builds only that small test project with project-reference builds disabled, and retains build/test logs and input identities. It does not build Shared, Host or Client. Do not directly build the archived `original/` project in place: its preserved relative layout is recreated by the runner.

The fixture ZIP contains 41 original files for 42 virtual-path witnesses. The old/new name-replacement files at this revision are byte-identical, so both virtual target paths use the same original file; each pin is verified separately and both keys are mounted by the unchanged test Program. The complete NPC table has its own original gzip member and is already included in the 41-file count. Every file inside the ZIP is byte-identical to the original reviewed package. No PAK/ELF or private runtime/login/save data is included. External `maps_s.pak` is identified by source revision/hash but is not needed for these focused tests or represented as bundled.

Only environment-location metadata in the source-input, prior-facts and measured-dependency JSON copies is normalized. All witness pins, table rows, fixed records and assertions remain unchanged; original and derived identities are recorded in `VALIDATION.json`.
