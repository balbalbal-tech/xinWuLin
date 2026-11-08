# Reached DC capacity gate, 60b3c6

This component runs on the same finite A98 owner and records constructed through source capture and 70f511 fields. It does not alter frozen NPC registration, instantiate an original NPC pool, or integrate the Host.

Only DC-nonzero records participate. Query each record's 6166da family in order; exact equality to the caller's family returns immediately, including zero equal to zero. Otherwise count each qualifying record. At count greater than three, restart from the current head and call 60b5cc once with the first current DC record's skill ID. Read next after each query, rather than using a topology snapshot. A no-op removal dependency does not trigger another removal in this invocation.

The selected node is NOT deleted here. Native 60b5cc/60ca00 has its own lookup, identity and eligibility rules (including ID-zero and byte37 exclusions), and associated-effect cleanup may recurse. Supplying that dependency is explicit; tests deliberately use no-op/recording/failing dependencies, not fake successful cleanup. Full 60b4ae/60b7d0 registration and whole receiver execution remain open.

Tests use the actual construction component to create DC records from an explicit D2=12 / whitelist-hit fixture. This is not evidence that original skill695 sets DC. The separately recovered fixed whitelist does not include695; that conclusion also depends on the real family-map and clean construction domain. The component does not force a DC flag for695 or claim it is the original695 effect.

NEW safety: owner reentrancy is rejected and dependency exceptions poison this finite owner, preserving partial effects without replay. These are managed-domain safeguards, not recovered native exception semantics.

Evidence: complete original FDE [60b3c6,60b4ae), 232 bytes; static only. Parent evidence batch971ca478f includes the downstream selection boundary. Synthetic tests cover capacities0..8, every first-match position, equality-zero, other-list exclusion, callback append visibility, no-op deletion, zero skill, and failure/replay handling. No original executable is run.

Validation: 145 new checks and 12,506 existing strength-comparison checks passed. Each test took3.01 seconds under the unchanged120-second/1024MiB aggregate/768MiB process guard; no protection fired. Complete original FDE232 bytes independently matched its SHA256 pin. No full Host/Client build or gameplay acceptance claimed.
