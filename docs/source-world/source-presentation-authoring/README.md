# Offline source presentation authoring

This is a production **offline** authoring/preflight CLI, not a game launcher or a test-fixture generator. It calls the existing GS source reader, visual catalog parsers, `SourceWorldContractPreparation.PrepareBundle`, `SourceWorldStartup.Load/Revalidate`, and read-only Host argument parser. It does not run a process, decoder, script, listener, world, native root or Godot UI.

## Entry

Build `tools/source-presentation-authoring/SourcePresentationAuthoring.csproj` using .NET 8:

`dotnet build tools/source-presentation-authoring/SourcePresentationAuthoring.csproj -c Release -m:1 -nodeReuse:false -p:UseSharedCompilation=false`

Run its `SourcePresentationAuthoring.dll` with exactly:

`--input ABS_REQUEST --input-sha256 EXTERNALLY_REVIEWED_REQUEST_SHA256 --output ABS_NEW_DIRECTORY`

`request.template.json` is an authoring template only. Every token must be replaced; it contains no invented authorization hashes. A supplied SHA identifies the reviewed bytes, not their origin: obtain pins from the authorized review/source process, not by automatically trusting whatever file currently exists. The request pin is required even for direct managed calls to `Run`.

## Inputs and bounded first-version scope

The request names a pinned **source preparation envelope**, not a runtime launch file. The envelope supplies the four original uncompressed loose files, original maps package and navigation pins, exact source inventory/revision, explicit runtime-map-binding/definition inputs, population budgets and optional fixed initialization policy. Input request/envelope/catalog JSON rejects duplicate and unknown fields. All request fields must be present; only `fixedCatalogSha256` may be null when no fixed population is configured. Every mandatory pin is explicitly checked before use.

The original dynamic catalog and optional fixed catalog are independently pinned and strictly parsed. Existing mappings must be empty; this version refuses nonempty mappings rather than erasing or importing associations. The base envelope need not already contain schema 4. The real GS105 regression starts with the old profile and empty schema-2 dynamic catalog. The tool generates the new dynamic source evidence and schema-4 catalog itself, from the actual GS reader, rather than copying source rows from supplied descriptor evidence.

The separate `descriptorCatalogPath`/`descriptorEvidencePath`, each externally pinned, provide a previously reviewed placeholder descriptor through the existing strict schema-3 or schema-4 loader. `descriptorId` must name that catalog's placeholder. Its mobile map, prototype, model, scene, buffer, texture, animation and source-resource pins are not rewritten. The requested mobile map must already match. The tool does not guess a model from names, grant a new historical mapping, or change a descriptor's map context.

Modes:
- `fixed-placeholder`: generate fixed schema 3 and an empty schema-2 dynamic companion; source catalog must have no dynamic records, and explicit fixed initialization must already exist.
- `dynamic-placeholder`: generate schema 4; if the input explicitly includes fixed population, generate its independent schema-3 presentation as well. Unsupported fixed kinds remain blocked.

To explicitly display the GS105 herbs, place the five fields from the published `config/source-world-examples/gs105-herb-display-initialization.json` into the reviewed envelope's `inputs.fixedPopulation.initialization` (accepting only `[3]`) and refresh the externally reviewed envelope/request pins; the tool preserves that policy, source HP remains **5** while internal display HP is **1**, and no harvesting or combat capability is granted.

The first version supports the existing mobile maps **8 and 25** and their production runtime bindings. It refuses gzip loose inputs, map overlays, reader-compatibility overrides, join exclusions, population catalogs and shop-preview policies rather than dropping them. It preserves source facts, fixed initialization and budgets. Version/profile/mode and the generated visual references are the only intended semantic envelope updates; local input paths are rewritten to this bundle's byte snapshots. Derived expected plan hashes must be absent and are computed solely by production preparation.

All consumed paths are absolute and reject dot segments and symlinks. Files are individually bounded. Definition inputs are the four known production compiler inputs, not a recursive arbitrary directory copy. The actual source/package/navigation/definition/projection bytes used for preparation are saved in the new local bundle, then consumed from there. Client asset verification checks whole-byte Git-blob pins for the reviewed manifest, glTF, buffer and texture. This is not new structural/imported-animation verification; the client retains its own checks and rejects damaged known resources. No raw assets are committed with this tool.

## Outputs and startup selection

The output directory must not exist. A private sibling directory is atomically renamed to reserve the destination without replacing an existing directory. Writes use create-new semantics. On failure, partial output may remain for diagnosis, but **no READY marker is written**; nothing existing is deleted or overwritten. Do not consume an incomplete output.

The complete bundle contains generated catalog/evidence, `prepare-envelope.json`, the unchanged production preparer's `prepared/launch.json`, public contracts and receipts, `host-arguments.json`, `client-arguments.json`, `preflight-result.json`, `output-manifest.json`, and lastly `READY.json`. READY pins the output manifest; the manifest pins all preceding generated files and snapshots. It means offline preparation passed, not world membership, GUI rendering, combat, AI or game acceptance. Bundles include source-input snapshots; keep them local or within separately authorized distribution, not in source control.

Arguments are arrays, not executable shell strings. Nothing is launched. The client specification explicitly identifies `res://Business/Business.tscn` and the Godot `--` user-argument separator. It keeps `--business-world-profile mobile-decompressed-bootstrap-v1` and outer `--mobile-bootstrap-profile NEW-GS105-source-display-v1`. The new profile belongs only to the negotiated inner identity. Fixed-only mode includes its necessary empty dynamic configuration. Optional fixed configuration remains independently pinned.

The client currently connects to **127.0.0.1**; its business port and the generated Host port agree. Host output specifies the separate fresh save directory, projection, original maps, map-specific navigation and existing business-data path. The production Host parser validates the generated arguments without creating a save or starting a listener. Existing business-data contents and Godot imported rendering are not certified by this preparer. The default Main scene and all old launch defaults are unchanged.

## Code-level regression

Build `tests/SourcePresentationAuthoring/SourcePresentationAuthoring.Tests.csproj` with `-p:ClientOutput=ABS_EXISTING_VERIFIED_CLIENT_RELEASE_DIRECTORY` in addition to the build flags above. This references the real compiled client and GodotSharp assembly, not stubs. Run the test DLL with three absolute arguments: reviewed GS100 fixed request, reviewed GS105 dynamic request, and a fresh test-output directory.

The two real input runs use original source files. Tests independently compare regenerated source-row evidence against the previously reviewed source evidence, check original 38/10 fixed records and 0/351 configured dynamic attempts, verify the existing kind guard, parse actual generated client arguments, compare Host/client identities, hash every output, and prove no save is created. These are configured records/attempts, not original RNG selections or live NPC counts.

Negative cases include missing/null/malformed mandatory pins (including direct API request pin), unknown/duplicate fields, absolute-path/dot-segment/symlink violations, mismatched source/map/inventory/binding, unsupported safety-policy combinations, nonempty mapping, corrupt pinned asset, invalid port, late invalid projection, and existing output/save. Tests do not invoke BusinessMain, Godot scene initialization, networking or world activation.
