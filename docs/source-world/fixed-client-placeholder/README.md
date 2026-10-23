# Explicit empty mapping, separate client presentation

This change does not alter default v1/v2 visual catalogs or existing launch configurations. It adds a fixed-population-only schema 3 catalog consumed by the existing Host fixed configuration and client fixed launch loader. Ordinary/dynamic catalog loaders still reject schema 3. Unknown GS-to-client mappings stay absent: `SourceFixedTemplate.Visual` and client `ISourceNpcPresentation.Visual` are null. `PresentationDescriptor` supplies display-only data and never creates a `SourceVisualBinding`.

## Explicit input and contract

The schema 3 catalog retains the existing exact source/asset evidence pins and descriptor validation. Its matching policy is `explicit-fixed-origin-identity-only`. Every source template must have complete pinned source evidence; missing source data is not equivalent to missing visual mapping.

- `missingMappingPolicy: fail-closed`, `clientPlaceholder: null`: only explicitly bound record origins have presentation.
- `missingMappingPolicy: client-placeholder-only`: `clientPlaceholder` must contain exactly `profile`, `sourceInventorySha256`, `sourceGsMapId`, `descriptorId`, `mobileMapId`, `reason`. Profile is `NEW-client-unmapped-presentation-v1`. The descriptor is a previously verified, single-idle, single-texture display resource. No profession-specific fallback is selected.
- Empty `mappings` and empty evidence `fixedOrigins` are legal only with the explicit placeholder policy. All source templates and descriptor evidence remain required. Existing nonempty mappings are strict and cannot be downgraded to placeholder when their pins, source, or origin are wrong.
- Explicit mappings group a verified source and descriptor with exact `originIdentities`. Each proof binds full source inventory, source row, region path/hash, original record index/offset/hash and computed origin. Name is not a runtime matching key. Duplicate, overlapping, cross-map and dangling scopes are rejected.

The new fixed identity is version 2, profile `NEW-fixed-region-presentation-v2`. Authentication already compares full fixed identities. Old peers reject this identity rather than interpreting it as old mapped data. Roster envelope version/opcodes remain unchanged. Template presentation fields are explicitly `OriginMapped` plus scope digest, or `UnmappedClientPlaceholder` plus fallback policy digest and null mapped identity. Existing prototype/model IDs are **presentation IDs**, never GS source template keys or gameplay authority. All three new optional fields are omitted in old v1 serialization; old digest sequence remains unchanged.

## How to select it

Use a separate preparation envelope, not a runtime bypass. Point `inputs.fixedPopulation.visualCatalogPath`, `visualEvidencePath`, and `visualEvidenceSha256` to the reviewed schema 3 files. Keep actual GS source files, input pins, runtime binding, navigation, projection, source initialization policy and budgets intact. Run the existing source-contract-preparation CLI with a new output directory and `--export-fixed-origins`. It computes derived expected identities through production C#; do not invent them.

Use the resulting normal `launch.json` on Host. Client uses its existing four explicit fixed flags: `--mobile-fixed-contract`, `--mobile-fixed-catalog`, `--mobile-fixed-evidence`, `--mobile-fixed-pin`, with the matching newly exported fixed public contract and evidence pin. The existing explicit fixed-world-v2 dynamic mode is still required for an empty dynamic contract. This code batch does not replace any default startup file or deploy anything. The companion portable GS100 catalog/evidence and preparation template are included but are not selected by any default launch. Replace the four explicit absolute-root tokens in the template with your actual repository, GS-source, existing preparation-input, and definition-input roots before using it. Tokens are authoring placeholders, not a runtime interpolation or validation bypass; unresolved tokens fail. Existing empty dynamic evidence/binding files come from the already published GS100 preparation author, with exact pins retained. No derived expected plan hash is prefilled; production C# computes it.

## Safety boundaries

Source coordinates, scripts, name, source kind and nullable HP/level are retained. Navigation, original source evidence, accepted source kind and explicit noncombat engine initialization remain necessary for preallocation. The public shared admission entry also rejects any configured mapped origin that has not been bound, independent of Host call order. Only a genuinely unconfigured origin may use placeholder presentation.

Placeholder prototype/model never grants dialogue, shop, task, combat or transport. Fixed clicks remain in the existing fixed-source branch; preview requires its separate origin/script/capability receipt. A corrupt explicitly bound resource remains an error, not a reason to fallback.

The Host canonical owner consumes the separate presentation descriptor but the existing root factory still consumes GS lookup/native coordinates and explicit initialization policy only. No source-kind or movement/combat capability changes occur here. Managed root construction tests do not prove world membership, socket delivery or game rendering.

## Reproduce code tests

Build/run `tests/SourceFixedOriginScope/SourceFixedOriginScope.Tests.csproj`. It uses synthetic records and executes real shared/client APIs, including exact old wire JSON bytes and digest captured from pre-change production blob `176362bd293e033c98e19f7c8c2b6f7ce58f9fbe`, old loader/template identity, scope rejection, and mapped-to-placeholder downgrade prevention.

Build `tests/SourceFixedPlaceholderPreparation/SourceFixedPlaceholderPreparation.csproj` and run its DLL with five absolute paths: new preparation envelope, original maps package, exact navigation file, nonexistent output directory, and prior reviewed normal launch file. It reads the real inputs through production Prepare/Load/Revalidate. The reviewed GS100 fixture expects 38 original records and 20 templates, compares all original record identities/positions/scripts/names, and checks full contract codec roundtrip. Through the existing `Jianxia2.BusinessHost.Tests` friend it creates and retires real recovered managed root leases in the actual shared budgeted pool. It checks pool/root/FIFO/source-kind/actual position and releases every root even if a later assertion fails. The leases use unique test-owned UIDs, not the live common UID allocator; this is factory/pool lifecycle verification, not full world-epoch or authenticated membership activation. It does not execute an original GS binary, start a listener, create world membership, or run Godot.

Its `synthetic-wire-instances.json` uses synthetic transport UID/generation for pure client replay. These are not deployed runtime identities. Original raw GS assets are not included. Supply the authorized original input files and exact reviewed visual/navigation evidence; absent input files are a blocker, not substituted data.
