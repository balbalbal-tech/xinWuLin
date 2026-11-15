# NEW move into a witnessed empty bag cell

## Exact scope
This is not arbitrary empty-cell movement. In the ordinary storage keeper session, choose an already withdrawal-witnessed singleton and then an enabled “见证空格”, and confirm. An enabled destination must have been vacated by the immediately preceding saved deposit, bandage disposal or witnessed-cell move, with matching player and actor revision cuts. Unrelated intervening mutations retire this witness. The source cell vacated by a successful move can serve as the next witness. Existing nonempty swaps retain their original protocol and meaning. A source-reachable example is: withdraw A to establish its bag location, deposit B to vacate its cell, then move A into that witnessed cell. This sequence was source-reviewed, not played.

The new optional version-2 EmptyMoves ledger has 256 bounded receipts and uses independent opcodes 2427/2428. It changes only two bag cells and the operation ledger/owner revisions, not items, equipment or warehouse rights. There are no grants, consumption, refunds, rewards or combat-resource changes. The private whole-root proposal is validated and capacity checked before the existing atomic commit route. Exact immutable command replay is separate from the current view. Unknown results retain the original command for a manual check, not automatic retry or replacement targeting.

## Evidence and scope of review
Source review covered exact adjacent-cut vacancy witnesses, real withdrawal source location, later storage/disposal history, unchanged old swap semantics, frozen player prefixes, and exclusive revisions. Sparse dictionary absence is never vacancy evidence. Existing warehouse sessions do not retain a complete bag preimage; crafting and legacy equipment records do not record all subsequent cell changes. General empty-cell movement therefore remains unavailable rather than weakening conservation.

UI source review covered old callbacks and synchronous confirmation reentry. The confirmation token is captured after its own intentional retirement; a normal same-state redraw does not retire it again. New gestures, page changes and panel retirement invalidate the captured confirmation. This is control-flow review, not an executed native UI test.

All 23 packaged production sources match exact successful compiler input pins. The baseline is the published bandage-disposal source graph at main f542ba73. Active-skill targeting behavior is unchanged.

The wire view contains only the EmptyMoveRevision counter and at most one eligible cell, not the ledger. The 256-record count is not a byte-budget guarantee. Each staged action measures the actual serialized whole root including retained snapshots, retains existing protected reservations and the 8 MiB reader cap, and checks the actor-data budget. It has no pending completion that needs a new reservation. Future lesson/upgrade snapshots may duplicate history and must pass their own actual capacity admission; they are not guaranteed by this check.

## Actual type compilation
- shared: started 2026-11-15T05:52:12.430118+00:00; 9.098s; exit 0, no timeout, no warnings/errors; input SHA256 `921bb92a249af1249d838f80bd97a66581255daaa3ac2c3576a6c03f1662cb2a` (453 pins), unchanged after run, process group empty. Output SHA256 `fd583a9ea785bfc61921088c3b0435efb6f6d9785d6cfb3de07b420ef849bd47`. Output not executed.
- online: started 2026-11-15T05:59:09.116658+00:00; 34.091s; exit 0, no timeout, no warnings/errors; input SHA256 `9ec55739a6a6deeb1c8e24e4c5e923a72b90f6c5cca76b6ee48ed2fd201ea614` (1217 pins), unchanged after run, process group empty. Output SHA256 `a8121dbc74df625b272aa84d3b8c2ed4d72ea82e3ac378fc551d4efec3e83387`. Output not executed.
- client: started 2026-11-15T06:01:40.245460+00:00; 65.859s; exit 0, no timeout, no warnings/errors; input SHA256 `5dc8e7a8e147f2a514608a411d5b3b4d550bfb0752a19d14f6b74996082d8531` (1845 pins), unchanged after run, process group empty. Output SHA256 `a8a0f9b90e02a465db627a1daa206708d726bbfb86332e2bcb460ceeee38b11f`. Output not executed.

Shared and Online each reported one existing informational diagnostic; Client reported twelve existing informational diagnostics. No warning or error was emitted. No separate synthetic fixture was added.

## Outstanding acceptance
No Host/Store/application process, real save, crash/reconnect transaction, network session, native layout or mouse/keyboard gameplay was executed. Successful type compilation and source review do not establish runtime persistence/replay or native interaction correctness. This first cut supports only witnessed empty cells, not all empty cells. Record/capacity limits may reject a later operation; no unlimited-history promise is made.
