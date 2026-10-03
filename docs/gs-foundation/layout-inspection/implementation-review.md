# Integration implementation review

This document records implementation checks, not a claim of an independent reviewer.

- Production added only one internal layout-composition source plus the optional request/report/API/CLI hook. Existing MapInspection source is unchanged: the accepted descriptor is the internal same-invocation object already established by point inspection.
- The layout adapter has no filesystem, process, native, Lua, callback, report-import or CWD API. Only the existing pure byte-based module is called; its source and all RegionConstruction/PathContext sources are excluded from the delivery whitelist.
- Caller observations are required, copied, bounded and fingerprinted including trailing bytes. The public request exposes neither byte arrays nor held mutable layout objects. The report's root/prefix input and held-state fields contain length/hash/provenance only.
- Layout results preserve upstream map success, completeness and status. The CLI retains its existing conjunction for all old features and adds the layout conjunction. Both malformed-present-member and first decode-failure scans are tested beside a separately completed layout; CLI exit remains2.
- Prefix-helper NEW rejection is handled by the unchanged actual layout module. Reports summarize its held constructor-only state and earlier checkpoints; no constructor objects are inferred from source file presence.
- Actual RegionConstruction byte observations and actual held list/sentinel reference equality feed the digest. Unknown and typed-node observations are never serialized as known0. An independent Python oracle checks all canonical bytes for the original540, edited4 and partial540 cases.
- Existing source-byte hard caps and CLI sequential symlink checks are reused. Observation bytes also participate in the combined512MiB limit. Layout budgets are explicitly backing-payload accounting, not an exact CLR heap claim. Summary working buffers and encounter maps are bounded by the accepted count.
- Existing ten old assertion source files are copied unchanged for isolated execution. Only dependency names are appended to their five runner scripts. No historical manifest is rewritten.
- Exact historical default-output checking pins every original Bootstrap/CLI source and builds copies inside this staging runtime. It explicitly skips when supplied a later baseline, rather than calling current-vs-current comparison historical proof.
- Original source inputs are hashed before/after tests; all edits and symlinks used to test host guards are runtime fixtures. No file under target is written by this worker, and no Git action is performed.
