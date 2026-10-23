# Generic single-map display domain: Phase A

Profile: `NEW-source-single-map-display-v1`. This batch implements a strictly validated **domain plan**, not a launch profile. It is not a new preview executable and does not open a listener or game. The next stages must connect the real Host/fresh-save initialization and client/authoring flow before this can be called usable.

## Actual consumer and boundaries

`SourceRuntimeMapBindingCompiler.CompileSingleMapPlan(configurationBytes, externalConfigurationSha256, originalDefinitions, navigationBytes)` is the source-aware consumer. It calls the shared domain compiler and then checks the source revision, selected world, definition identity and definition-plan identity against the real pinned original-table compiler output. Shared code has no Host/parser reference. Calling the shared compiler alone checks the pinned contract and navigation, not the original GS tables; it must not replace the source-aware consumer on Host.

The immutable result has a separate `SourceSingleMapPlanIdentity`, never `SourceWorldIdentity` or `SourceRuntimeMapBindingPlan`. `RuntimeActivationSupported=false`, `RuntimeReady=false`, and population readiness is explicitly `RequiresSourceInventoryAndVisualPlan`. The old wire validator, loader and default map resolver continue to reject this domain. Existing candidate schema3 remains diagnostic and unchanged.

Inputs are bounded before snapshots. JSON rejects unknown, duplicate (including case-variant), missing/null required and invalid nested fields. Native navigation uses the existing bounded decompressor and `NavigationMesh.FromJson`; scene, native asset/GUID/hash and original client revision must match the configuration and export pin. The original selected arrival must be inside the actual native mesh. Entry native coordinates are also projected using the existing binary32 display formula. Both projected axes must be bit-identical to the binary32 entry metrics; no relative tolerance is used. The entry need not equal the projection anchor. The definition stores this same binary32 entry value. There is no snapping, spawn replacement, fallback scene, inferred resource-id arithmetic or silent feature enablement.

Travel, combat, tasks, equipment preview and source owner-motion must each be explicitly false. Players must equal1, retained fixtures0, and the save policy must be `NEW-single-map-fresh-only-v1`. These are validated domain requirements, NOT a claim that future Host handlers have already enforced them. Actual capability denial and fresh-save initialization belong to the Host stage.

The plan identity includes its domain tag, the entire pinned configuration snapshot, exact navigation snapshot hash and projection identity. Consequently source/client revisions, units, map/resource/scene, entry evidence, projection, capacity, capability and future-save rules all affect identity. It cannot be substituted into the old negotiated wire domain. No wire fields or old serialized bytes changed in Phase A.

## First real configuration, not a per-map implementation

`config/source-single-map/gs108-map9-domain-v1.json` is the only real configuration supplied. Generic production code contains no GS108/client9/arrival119 whitelist. Data selects resource10009/泉州府北, the selected original119 arrival and the existing NEW .32/-.16 projection. Default `Resolve(9)` still fails; a validated plan carries its own definition without mutating the default map registry. Construction suppresses old map25-specific spawn offsets inside this new context, while preserving the old constructor behavior everywhere else.

The association is manually selected across versions. It is not a historical foreign key or original coordinate transform. Source/navigation evidence is detailed in `docs/source-world/third-map-candidate/README.md`. The scene SHA is inherited from earlier full-scene conversion evidence; this phase does not claim it freshly reread the whole original scene. Worlddb/scene evidence pins are assertions in the externally pinned reviewed configuration, not independently re-decoded original source files in this shared compiler.

GS source records remain untouched:255 source attempts,129 DAT anchors,109 projected anchors geometrically inside and20 outside in the prior real-source diagnostic. Those are not successful/live population counts. INI 铁甲虫 versus DAT 铁甲 remains unresolved, blocked or explicitly excluded with a reason at later source-plan preparation. Neither the configuration nor this phase invents a source inventory hash, visual association or ready population.

## Validation

The existing test executable has an explicit test mode:

`RuntimeMapBindings.Tests --single-map-domain DEFINITIONS CONFIG NAVIGATION_GZ RESULT_JSON`

It uses actual original-table definitions and actual map9 navigation. Tests cover all required fields recursively, unknown/duplicate/null fields, source revision/identity drift, unsafe resource paths, navigation source and input/expansion budgets, out-of-nav entry, illegal units/scales, capacity/capability violations, immutable snapshots and default/legacy-domain rejection.

One deliberately synthetic configuration changes only the client ID to25 against the same nav to show the generic constructor does not apply legacy map25 spawn offsets. It is explicitly NOT a second original map association and is not shipped as configuration. The actual map9 source/nav test is real, not synthetic. Existing v1/v2 and candidate3 result JSON/stdout are byte-identical to the published preceding batch.

## Remaining stages

1. Host/fresh-save: consume this validated context using a separately admitted full source/visual plan, new identity negotiation, one registry/typed-world and actual population initialization. Fresh-only saves bind the entire domain; no old save migration. Enforce disabled capabilities in actual request handlers and retain UID/membership cleanup semantics.
2. Client/authoring: carry and verify the new identity/context; only the new negotiated profile can admit its instance or load its map. Generate real explicit launch arguments, load source and fixed shared-placeholder contracts, exercise Host-to-in-memory-client packets. No map9 special branch or global whitelist opening.

No stage may mark the half-connected chain ready. SourceWorldWire v1/v2 acceptance and schemas1/2/3 remain unchanged until their separately reviewed integration changes.
