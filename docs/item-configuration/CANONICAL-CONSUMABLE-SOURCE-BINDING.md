# Canonical consumable source binding

The shipping ConfiguredConsumableCatalog now verifies its existing five selections against the authenticated full-item configuration through GsFullItemCatalog.LoadCanonical, matching the equipment consumer's existing source path. It no longer rereads six loose original item tables solely to construct the shipping verification catalog. The deployment selection file and its exact identity check remain required.

The canonical adapter reconstructs and verifies complete GB18030 table bytes, byte length, SHA256, Git blob, headers, physical lines and raw row hashes. The consumer adds the same pinned six-table manifest identity guard used by equipment. The raw source-byte VerifySources overload remains available and delegates to the same consumer loop.

Selection entries, profiles, duplicate/tuple admission, source-row comparisons, derived definitions, immediate percentage effects, replacement-state restrictions, stack limits, cooldown metadata and all gameplay rules are unchanged. Configuration remains evidence, not permission to grant/use new items. This is not original GS behavior reconstruction.

Static validation checks all five selection rows against both canonical cells and original GB18030 bytes/hashes. The entire original verifier loop, selection parser and Derive suffix are unchanged. Compilation and PE/PDB linkage verification are recorded separately; no gameplay/functional tests or Host/GS execution are performed.
