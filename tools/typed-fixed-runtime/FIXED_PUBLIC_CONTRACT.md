# Independent fixed public contract export

Depends on corrected PlanV2 and SourceFixedRosterV1. Startup retains the already validated fixed visual catalog, explicit initialization policy, projection and navigation identities. Only explicit v2 with a real policy yields a fixed contract. Template rows come solely from admitted fixed records, deterministic unique template identity order, preserving nullable source fields separately from NEW internal initialization. The combined planned instance ceiling is checked against 1800. This is not a claim all planned records allocate.

The existing production ExportPublicContract entry now writes a separate companion <dynamic contract path>.fixed.json when fixed contract exists. Dynamic contract bytes remain unchanged. Fixed output uses SourceFixedWire.Encode and validation, same-content idempotence, refusal on a different existing output, and temporary-file flush followed by no-replace rename. The two-file pair is not a transaction: after a second-file failure the valid first file can remain, and retry verifies it rather than overwriting it.

Clients use --mobile-fixed-contract for the companion, and independent --mobile-fixed-catalog/--mobile-fixed-evidence/--mobile-fixed-pin. New fixed client configuration must accept the exact validated subset of catalog bindings selected by this contract; unused pinned bindings confer no template, UID or map admission. Legacy dynamic count closure remains unchanged.

No authentication acceptance or packet emission is enabled by this export batch. Null policy means no fixed contract, not a synthesized policy. Ready mappings may be absent; no template is invented. Static checks only, no C# compilation or game run.
