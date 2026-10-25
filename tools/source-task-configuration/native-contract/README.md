# Native task contract: bounded static evidence

## Result and boundary

This is static evidence, not a new task implementation or runtime-admission rule. The original GS executable was never executed or loaded. Its verified compressed bytes were decoded only with bounded Python standard-library LZMA data operations, and read with installed readelf/objdump. No downloaded unpacker ran. The original and derived hashes, registered entry pointers, exact .eh_frame function ranges, and range hashes are in entry-evidence.v1.json. The binary itself is not part of this change.

All 11 relevant Lua name/function registration pairs were independently checked against the derived bytes. KTrigger::KillTrigger is an exact exported dynamic symbol at 0x7fac7c. Other helper names below are analytical labels, not recovered C++ names. Nearest-symbol labels from objdump have been stripped to prevent false attribution.

## Item observations

- DelItem at 0xe3e96b accepts at least four arguments; its first four numeric conversions supply the three-part item key and quantity. A fifth numeric filter defaults to zero. A negative quantity takes the nil-return path. The wrapper invokes helper 0x76a31e using player container offset 0x3a8 and location discriminator 2, then exposes a numeric boolean result.
- GetItemCount at 0xe3e554 invokes 0x766042 with the same location discriminator 2, three-part key, and optional filter default zero. Discriminator 2 is not named as a particular inventory region without additional evidence.
- Count helper 0x766042 iterates container records through 0x4a2746, matching record location and exact item key. Genre zero counts one per match; other genres add a signed 16-bit quantity at item offset 0x96. Nonzero optional filter compares signed 16-bit item field 0x74 against the filter.
- Delete helper 0x76a31e first scans availability, compares total with the requested quantity at 0x76a4bc, and only then enters its mutation scan. Thus it is incorrect to describe its ordinary default-filter insufficient-quantity path as necessarily deleting a partial amount.
- This is NOT proof of transactional atomicity. The mutation scan calls helpers 0x763654 and 0x769a8c without using their return values to verify a receipt; the current bounded analysis has not established all downstream side effects or failure behavior. No rollback is visible within this helper. Cross-condition Lua deletion remains separately nontransactional/unproved.
- Important contradiction: for a nonzero optional filter, the availability scan skips item field 0x74 below the filter (0x76a46f), but the mutation scan skips values above it (0x76a5e9). Default zero bypasses these threshold checks. Do not normalize these two predicates or extend the finding to arbitrary optional-filter calls.
- Deletion supports -1 wildcard key comparisons in this helper, unlike the exact count helper. The generic quest wrapper passes the source key; this observation does not authorize wildcard task admission. Record iteration order, zero-request behavior, downstream receipts, and external persistence remain unresolved.

## Trigger observations

- CreateTrigger at 0xe33bf1 converts type, source ID and custom ID. Its fourth flag is read only when exactly four arguments are supplied. The type check permits 0 through 4. It looks up an existing custom ID in the player's trigger container, calls helper 0x7fac58 on an existing object, creates through 0x8077c8, and attaches through 0x8013e4. The lifecycle effects of those helpers are not inferred from their call sites.
- Create helper 0x8077c8 obtains template data through 0x8155ce with the (type, source ID) pair, copies fields through setters, and sets six signed 16-bit parameters. SetParameter helper 0x7fa920 writes parameter i to trigger offset 0x16a + 2*i. Template lookup has an explicit fallback-copy branch from manager offset 0x30 when the lookup fails. The fallback contents and table-loader duplicate-row policy are not recovered here.
- KillTrigger at 0x7fac7c compares a nonempty trigger string at offset 0x149 with an event-object string via strcmp. Its mode field is offset 0x16a. Mode zero and mode one are different branches, not a universal increment rule. In one mode-zero subpath, parameter offset 0x16e chooses between adding helper 0x801316's result and adding one.
- Progress is stored in 16-bit field 0x172; threshold field 0x170 is compared using signed 16-bit branch semantics. The threshold-reached path calls 0x7fb53c. The target/map field names are only tentative until linked to the native table loader: mode-zero checks nonzero field 0x16c against object offset 0x70, while the mode-one branch checks equality when that field is zero, an asymmetry that must not be silently corrected.
- Threshold helper 0x7fb53c checks the string at trigger offset 0xa9 and calls 0x4b15e4 with object pointer offset 0x98 and string addresses 0xa9/0xf9. This establishes the call route, not the full script execution contract, running-trigger context lifetime, callback failure policy, or replay/durable completion behavior.

## Still blocked, with precise next evidence

No generic Killer predicate, item mutation during a read-only condition check, invented durable kill receipt, or automatic task admission is justified by this batch. Before executable admission, recover: native kill-table loader mappings and duplicate-ID policy; upstream event ownership/team/credit attribution; callback running-trigger context and removal lifetime; downstream item mutation and receipt/rollback behavior; inventory-region and iteration contracts. Lua condition/prize source evidence remains in the adjacent progress-source files. Compile/gameplay testing is not claimed for a documentation-only static analysis batch.
