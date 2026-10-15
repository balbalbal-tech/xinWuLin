# Player pool order prerequisite

This finite component is not enabled in Host/WorldSet. It does not turn the current two Player slots into the original full pool.

Source: fixed GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Existing player-counter-message-study and its review cover Find 4d4f3c (61B), Next 4d56b8 (182B), and block Next 4a2746 (102B). This batch also read initialization f60fc2, Add f611be, Remove f6108e and Clear f61318 from the same full static disassembly.

- Entries contain position→slot at +0 and slot→position at +4, 8 bytes per entry. Initialization sets both to i. Slot zero is the iteration sentinel.
- Add increases count before moving the slot to the active end. Remove fills the removed position with the last active slot, updates the two inverse positions, then decreases count. Order is not sorted or stable-list removal. Clear resets only count and retains permutation.
- Read-only Next preserves two fresh divisor reads, fresh block-count/array reads, block stride16, and fresh multiplier read. Find reuses CheckerRouting's existing exact leaf, now shared as a static overload. It preserves index0 and returns the actual pointer-table entry; no fabricated Player object.
- Mandatory raw memory must supply actual qualified identities and reached fields. Missing reads propagate. Negative address positions are outside the NEW managed normal domain. Division errors propagate. No retry or rollback.
- Managed mutation storage supports serialized, owned normal-domain operations only. Invalid indices reject before mutation instead of reproducing native diagnostic calls. Native allocation failure and concurrent/alias mutation are not emulated.

Still required before Host admission: original block initialization and slot-zero policy across blocks, pool registration/retirement ordering, and an explicit NEW mapping from exact current Registry Player lifetime/address to source pool membership. RootSlot, receiver link and source pool index are not implicitly interchangeable. This batch neither scans Registry arrays nor claims full original Player occupancy.

Validation: one Debug build and 15 targeted checks: permutation deletion order, clear/re-add, sentinel refusal, cross-block fresh read trace, shared Find boundaries and missing-field failure. This is a prerequisite only; no runtime raw24, original WorldSet loop, network packet or AOI change.
