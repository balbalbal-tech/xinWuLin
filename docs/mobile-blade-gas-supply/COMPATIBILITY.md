# Existing save compatibility

Catalog18, world versions48–50 and their full digests remain unchanged. All13 skill definitions and source recipes remain unchanged. Existing saves with absent/null GasSupplies and GasPolicyId load exactly as legacy no-refill state, retaining spent Gas and every old accepted/impact receipt. No migration, automatic top-up or new fresh suffix is introduced.

The first successful explicit supply stores its old-policy GasBefore and new-policy GasAfter with exact owner/Gas revisions, operation/hash, scope, last accepted cast sequence and timestamp. Later casts freeze the new current policy. Cold validation interleaves the bounded supply receipts with casts and rejects a policy-only grant, removed/forged receipt, invalid order, stale revision or mismatched balance. Missing capability on an older server leaves the original cast behavior available while the new button remains unavailable.

This is a NEW temporary test convenience, not recovered native Gas medicine or an NPC service. Pending casts cannot be refilled, accepted skill cost is not refunded, and refill never shortens the skill cooldown.

Actual Host cold-load/first explicit supply/post-supply cast/final cold passed; oldcatalog18/world50 identity and old frozen cast stayed exact.
