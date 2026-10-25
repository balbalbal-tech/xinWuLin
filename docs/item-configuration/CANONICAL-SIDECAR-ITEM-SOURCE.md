# Canonical source-item sidecar default

SourceItemCatalog.LoadDirectory(directory, trustedPolicySha256) now explicitly selects authenticated full-item configuration. This closes the optional StarterStory source-item-grants sidecar's implicit loose-original fallback without editing StarterStory or task compilation files.

The existing three-argument overload and all validation/derivation bodies remain unchanged. Explicit configuration=null still selects independent raw verification, with a named LoadDirectoryRaw wrapper for clarity. Shipping already supplies explicit canonical configuration. Both canonical and raw paths keep policy SHA256, path/symlink defenses, source authority/commit/file pins, row identity, shared LoadCore capability parsing, saved identities, argument arities and equipment admission.

The deliberate input-contract change is only that omitted configuration no longer means raw files. A deployment sidecar referencing sources absent from the authenticated canonical snapshot now fails closed instead of reading them from disk; there is no fallback. Standalone tools that intentionally verify loose files should call LoadDirectoryRaw or pass explicit null. The currently materialized runtime's sole omitted-configuration caller is StarterStoryCatalog's optional sidecar; no task file was modified.

Static evidence reconstructs both shipping-policy tables to their whole-source SHA256/Git blob/length, with identical decoded source records and header hashes. No optional sidecar fixture was materialized, so this is source-binding/compilation evidence, not a claim that any particular sidecar deployment was exercised. Actual Host compile and PDB checks are recorded separately; no gameplay tests or Host/GS execution occurred.
