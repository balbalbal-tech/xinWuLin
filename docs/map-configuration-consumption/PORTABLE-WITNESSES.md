# NEW portable map witness carrier

`SourceSingleMapStartup.PrepareConfiguredMapPortable` is an explicit opt-in production
configuration input. It accepts the pinned map catalog/full GS source key, independently
compiled GS definitions, manifest bytes plus their expected SHA-256, an approved canonical
absolute resource root, and the original package snapshot. It loads only the selected
original profile/navigation witnesses, then calls `PrepareConfiguredMap` and the existing
preparation pipeline. No default launch, listener, runtime policy or map binding is added.

The input format is **NEW-source-map-portable-witnesses-v1**, not an original GS format:
version 1, kind as above, and exactly two `files` entries with `path`, `sha256` and `bytes`.
The manifest's own expected digest must come from the caller's explicit trusted input;
computing a digest from unknown content and treating it as approved is not authentication.

Checked-in carriers, with resource root set explicitly to the checkout root:

- `config/source-map-authoring/witnesses/gs100-map25.v1.json`
  SHA-256 `3ca7b00f94543081ad4677312c6f7ce4a167067ccb33cd51b56327ca92c91c2c`.
- `config/source-map-authoring/witnesses/gs108-map9.v1.json`
  SHA-256 `f95781da91e8e69d960b968e08d763a5ad381854d1d76aeb5c8e17f76a592683`.

These are explicit references to existing files, not a filename-to-map inference rule.
Original profile bytes, navigation bytes, native entry positions, projections and domain
identities remain unchanged. The other 691 rows still fail catalog selection before any
witness access; name-only candidates never enter this path.

## Security boundary

Manifest input is limited to 16 KiB, depth 8, strict known fields, unique case-insensitive
property names and exact expected lowercase SHA-256. All metadata is validated before
opening a file: exactly the two selected catalog digests, unique paths/digests, positive
byte counts within original profile/navigation budgets, existing portable relative-path
policy and canonical root containment. It performs no directory scan or wildcard loading.

Actual reads reuse the unchanged `SourceSingleMapPopulationPreparation.ReadPortableRegularFile`:
Linux x64 only, `openat` with no-follow for every parent/file component, held directory
handles, regular files only, single hardlink and bounded exact reads. Unsupported platforms
fail closed; there is no normal file-read fallback. Each returned snapshot must have the
exact declared length and selected original SHA-256. The existing path validator changes
visibility from private to internal only; its rules and secure reader body are unchanged.

## Bounded configuration evidence

Official SDK 8.0.415 compiled the actual new loader and exact new startup method bodies
with real current shared/domain/GS definition/navigation types: 0 warnings, 0 errors.
As in the preceding closure, unchanged `Prepare` uses an explicit throwing signature-only
carrier and was never called; the full Host is not claimed compiled. Secure-reader and
path-validation declarations are exact source slices, not replacements; `Vec3` is also an
exact current declaration slice.

On cloud Linux x64, both carriers read their two original files through that actual secure
reader. The actual shared domain compiler then reproduced each existing original domain
identity. Receipt: `portable-integrity.json`. This is configuration/file integrity, not
Host package preparation, runtime activation, GUI, gameplay regression or deployment.
