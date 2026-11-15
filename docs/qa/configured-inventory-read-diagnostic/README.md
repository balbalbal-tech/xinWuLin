# Configured inventory read diagnostics

The existing visible status label now includes the current read diagnostic for Rejected or TimedOut. No hover-only control is required. The protocol admits only not_negotiated, not_ready, request_scope or stale_request rejection codes; the client timeout supplies the literal read_timeout. These are bounded plain-text diagnostics, not item eligibility or proof that a mutation failed.

The status text is recomputed each render. Loading, success and reopening do not carry the previous failure code. Existing last-confirmed snapshot wording is retained. No new request, retry, inventory operation or permission is introduced.

Validation: independent source review passed. Joint Client type compilation passed on 2026-11-15 at 14:56:50.198139 UTC in 59.093930 seconds; compiler exit 0, 1,867 pins unchanged, no remaining process group, empty stderr, 12 existing CS9258 informational diagnostics and no warnings/errors. Input manifest SHA-256: 04febc23c782147b6eaf0f7054aff5b68b21e77422a84d7c1fcb277dcc9a3e76. Output DLL SHA-256: 920666627c3ba43e58d6381a9486a5ac2fb77d59a949834d808c2aba6130ee84; it was not executed. The joint graph also contained independent map zoom and NPC copy changes, not included in this package. No application, native layout, network, Store or fault-injection run.
