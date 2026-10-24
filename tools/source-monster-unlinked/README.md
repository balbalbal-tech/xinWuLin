# Unlinked source component import

This companion exporter reads only maps whose main authoring import is blocked. It independently parses original DAT and region bytes through the same existing strict GS parser. It does not synthesize missing INI fields, select sort winners, fabricate model mappings or activate runtime NPCs.

Arguments: source-root, maps-package, effective-map-inventory, raw authoring coverage.json, output.json.gz, and optional explicit-loose-overlay-root. All paths are absolute. The optional overlay admits only inventory-listed original loose files matching byte count, SHA256 and Git blob SHA1.

`verify_unlinked.py BASE_GZIP_CONFIG UNLINKED_GZIP RECEIPT_JSON` performs bounded decompression, encoded/decoded pin validation, exact blocked-map membership, template references, origin identity and native coordinate/count integrity. The receipt is stored alongside the output. Read this supplement in addition to, not instead of, the main placement configuration. An unlinked record is not a successfully resolved spawn plan.

For the fixed source snapshot, main import has 443 dynamic records, 32261 candidate native points and 3716 fixed records. The separate unlinked supplement adds 18 dynamic records, 672 candidate points and 98 fixed records. Combined configuration coverage equals the original inventory's 461 / 32933 / 3814. All 693 map keys and 4952 physical template rows are retained. There are 631 strictly imported maps and 62 maps requiring source/configuration resolution. Those 62 retain exact reasons: 40 missing INI observations, 17 missing DAT observations, 3 missing sort-name fields, 1 duplicate section and 1 strict DAT size mismatch. “Missing” refers to the supplied fixed source observations, not a claim that no file exists anywhere in the repository.

Runtime activation remains zero throughout. Source map key is sourceRevisionSha1 + ':' + sourceGsMapId. Exact source coordinates, raw template identities and scripts remain unchanged. Client model mapping and task contact selection require separate explicit contracts.
