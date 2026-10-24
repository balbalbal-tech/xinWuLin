# All source maps: generic configuration authoring

This is an authoring/catalog consumer, not a runtime map loader. The same existing `SourceMapDefinitionCompiler` authenticates the original three GS definition inputs and the pinned derived effective-map catalog. It exports all 693 source map definitions, including 318 candidates selected by server1. It never turns worldset selection into a claim that the map is loaded.

`maps.v1.json.gz` is deterministic gzip. The tool consumes that exact compressed format in `verify`, with a 2 MiB compressed and 16 MiB decompressed limit. Verification re-derives every row from pinned source witnesses and explicitly supplied binding evidence, rejects duplicate JSON fields, and compares both full decoded content and deterministic compressed bytes. It does not merely count records. Output uses CreateNew, not overwrite.

Commands, run from a checkout with .NET 8:

    dotnet run --project tools/source-map-authoring/SourceMapAuthoring.csproj -- export DEFINITIONS_ROOT PRIVATE_BINDING_INDEX OUTPUT.json.gz
    dotnet run --project tools/source-map-authoring/SourceMapAuthoring.csproj -- verify DEFINITIONS_ROOT PRIVATE_BINDING_INDEX OUTPUT.json.gz

`DEFINITIONS_ROOT` contains `raw/maps__map_list.ini`, `raw/servercfg.ini`, `raw/maps__worldset_1.ini`, and `effective-map-catalog.json`. These are caller-owned locators to exact pinned bytes, not embedded cloud paths. The private binding index has version 1, kind `NEW-explicit-map-authoring-inputs-v1`, and at most 16 bindings. Each binding supplies absolute `configurationPath`, `configurationSha256`, `navigationPath`, and `navigationSha256`. The index is a local authoring input, never a public client contract. Configuration and navigation are checked by the existing strict single-map domain compiler, then joined to the exact source-definition identity.

An empty binding array remains valid: all map definitions are still exported with client association, projection, navigation and entry blocked. This checked-in catalog includes the two previously reviewed explicit NEW associations GS108→client9 and GS100→client25. Their original cross-version foreign-key relationship is unknown. The other 691 entries keep `clientBinding: null` and an explicit blocking reason; no coordinates, projection scales, arrivals, resources or native footprints are guessed.

Every source map is keyed by full source revision plus source GS map ID. Duplicate stems remain separate source IDs. Each row preserves worldset/raw-line evidence, WOR/INI/dynamic observations and incomplete fixed-region evidence. Those derived observations do not claim that this authoring pass decoded all original region payloads. Monster placements and NPC origins remain separate exact-origin catalogs, not name-only joins. Unknown source model mapping remains null with an explicit NEW unified-fallback policy reference, not an invented original model association.

The catalog deliberately says `runtimeActivation: false`, `allOriginalRegionPayloadsVerified: false`, and `allClientResourcesVerified: false`. It grants no combat, tasks, shops, dialogue, travel, listener, player entry or client readiness. Original native footprint remains unknown. GS100's existing source-kind6 zero/zero initialization defaults are NEW policy, not recovered source HP/level. This catalog does not modify those initialization profiles.

Validation for this batch is compilation plus configuration export/re-import integrity only. No new gameplay, network, GUI or broad functional regression was run, following the user's request to finish configuration coverage before testing.
