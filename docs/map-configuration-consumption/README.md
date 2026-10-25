# Source-key selected production map preparation

The production `SourceSingleMapStartup.PrepareConfiguredMap` now consumes the pinned
693-row GS catalog, selecting by full `GS revision:map ID`. Callers supply a dictionary
of original input snapshots keyed by SHA-256, the existing independently authenticated
GS definition plan, and the original maps package. There is no map-specific registration,
name match, numeric-ID conversion, inferred filesystem path, or generated projection.

The selector rejects the 691 unknown associations before requesting any profile/navigation
witness. Only the two already explicit NEW associations can proceed. This is a callable
production preparation API, not default-launch wiring, runtime activation or proof that
additional maps are playable. Existing startup entry points and default launch are unchanged.

Important: `maps.v1.json.gz` contains parsed configuration JSON, not the original profile
bytes. It must not be serialized again and passed off under the original profile digest.
The new reader selects the original configuration/navigation digests, snapshots those exact
caller-supplied bytes, validates their hashes and existing byte budgets, and delegates to
unchanged `Prepare`. That existing path still compiles the shared domain plan, checks the
GS definition/worldset identity, decodes navigation, checks fresh-entry walkability and
projection, authenticates the original package and WOR, and preserves source coordinates.
The returned plan must also match the catalog's original domain-plan digest. Binding names,
profile/native entry positions, admission capabilities and initialization policies do not change.

Catalog identity: SHA-256
`cfe12c12aaf22273f53cfca03dc042b0bfaa38b4f0d9ad18364e5cef4e2c94da`.
GS: `5988037fa7f800370581c30c23d3b12a37655a9c`.
Implementation base: `a594960770f8e20b3ec2750d26ce72e9b6a2f5ee`.
Original `SourceSingleMapStartup.cs` Git blob: `fdd0039655a95473bbb6c316924e0c771a055e86`.

## Validation scope

    dotnet run --project tools/source-map-configuration-consumption/SourceMapConfigurationConsumption.csproj -- config/source-map-authoring/maps.v1.json.gz config

Actual new production reader and configuration probe compile with official .NET SDK 8.0.415:
0 warnings, 0 errors. The strict schema probe checks every source key: 2 explicit bindings,
691 rejected unknown bindings; exact original profile digests; missing navigation and altered
profile rejection; foreign/noncanonical key and altered catalog rejection. Receipt: `integrity.json`.
The exact Host project (`61175eff93097dc63156492c5d618ad32972f03b`) was evaluated with MSBuild:
both production files are included by its unchanged default Compile glob.

The full Host and modified startup file were not compiled against the complete dependency
graph in this isolated check. Original navigation/package preparation was not executed;
there is no claim of observed direct-Prepare/selected-Prepare plan equivalence. The code
requires the original plan digest, but that is not a substitute for a future execution check.
No listeners, original GS executable, gameplay regression, GUI or deployment ran.

## Additional bounded compiler closure

The new `PrepareConfiguredMap` method body now also compiles with 0 warnings/errors
against the actual current shared domain/profile/navigation sources, actual
`SourceMapDefinitionCompiler`/models, actual `MetricNavigation`, and the exact original
`SourceSingleMapPreparation` declaration. The unchanged `Prepare` call boundary uses an
explicit signature-only carrier which throws if invoked. This validates the new method's
references and type compatibility, **not** the complete startup class, package loader or
full Host. No old assemblies or invented replacement domain types were used. `Vec3` is
the exact declaration sliced from the current `Protocol.cs`, not a rewritten substitute.

Separately, both exact existing profile/navigation pairs passed the actual shared domain
compiler after digest-selected snapshot resolution. Direct and selected inputs produced
the identical original domain identities, map-definition values and projection identities.
GS100 native entry remains script `(1450, 2805)`; GS108 remains `(1396, 3202)`.
The original nav witnesses are `client/assets/maps/10025_quanzhou/navigation.json.gz`
and `client/assets/maps/10009_quanzhoufubei/navigation.json.gz`; their exact digests and
original plan digests are in `domain-integrity.json`. This supersedes only the earlier lack
of observed **shared-domain** equivalence. Host `Prepare`/package preparation, the full
Host build, runtime activation and gameplay checks remain unexecuted.
