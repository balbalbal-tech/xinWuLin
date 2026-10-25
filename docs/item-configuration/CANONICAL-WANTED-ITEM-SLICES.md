# Canonical wanted-quest item row slices

The wanted turn-in and lifecycle services (construction and trusted import paths) now use the same six admitted item row slices reconstructed from authenticated full-item configuration. A reusable CanonicalItemSourceRowBytes adapter validates physical origin, bounded size, canonical raw-row hash and the consumer's exact CRLF-terminated slice hash. No tuple lookup substitutes for physical-line evidence.

TurnInItemCatalog.LoadCore retains the existing row-length/hash validation, GB18030 parser, required CRLF ending, first-seven-field checks, complete raw fields, source-row identity and Lua reward arity. The exact six pins and template/saved inventory contracts are unchanged. Public LoadVerified still reads independently pinned loose slices and delegates to the same parser for source-verification consumers. This is not expanded item admission, reward execution or GS semantic reconstruction.

Static verification reconstructs each of the six slices and matches its pre-existing length/SHA256. The entire pinned parsing/template suffix is byte-for-byte unchanged. Actual Host compilation and PDB source checksum verification are separate from gameplay execution; no gameplay tests or Host/GS startup occurred.

## Remaining raw paths found in audit

- StarterStoryCatalog's ten-file source provenance closure still includes weapon.txt; its optional source-item-grants deployment sidecar calls raw SourceItemCatalog.LoadDirectory without canonical injection. These belong to the active task lane and were not edited concurrently here.
- WantedWarrantSource retains its warrant row in a finite multi-file Lua-source assembly provenance closure. That row's role is evidence for the compiled script adapter rather than the six-template item catalog; no assembly source bytes were changed.
- Public/direct raw verification entry points remain intentionally available: SourceItemCatalog.Load/LoadDirectory without a supplied configuration; GsFullItemCatalog.Load; equipment/consumable VerifySources raw overloads; GsWeaponSourceCatalog.Load/Parse; TurnInItemCatalog.LoadVerified. Their existence is not a shipping loose-file fallback in migrated consumers.
- Deployment selections, capability manifests and admission policy files are distinct authorities and intentionally remain independently authenticated; they are not replaced by raw full-item configuration.
