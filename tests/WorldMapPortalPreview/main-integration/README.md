# Static portal highlight integration

Public5c509a621e5788e93e21ba81d2898f2025df8938 merged onto153022340fa997fe64f188e251cb7d87e473fa72. The sole conflict is resolved by retaining the complete existing plain locate button and adding the new highlighted preview after it. Two notice lines are also retained. Existing filtering, incoming references, distance, current-position draft and travel permissions are unchanged.

Pure original tests plus10 static binding checks pass; full current31-source View compilation contains all9 partials and integrated helpers. Source pins unchanged after execution, zero compile warnings/errors. This validates pure geometry/static bindings/compilation, not native scroll/marker events, fullClient or travel admission. Hidden or stale rows are rejected by source gates; the helper checks source/selected map and original catalog row identity. It never sends movement.

Pure3.26s/group344940/process194096KiB,471040B<8MiB; View4.01s/406448/250068KiB,888832B<12MiB. Original120s/1024/768, shared runtime.lock and2.25/2.125/2GiB thresholds unchanged. No Shared/Host/v2 target compiled or restarted.
