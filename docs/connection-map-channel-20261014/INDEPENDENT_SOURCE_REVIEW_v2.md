# Source-only review: connection/map channel v2

Status: BLOCKED for the replacement-owner exception case below. No final test/build/publication PASS is issued.

Reviewed only the stable four-file review-input-v2 snapshot. MANIFEST SHA25662dc830c25a491b1710d61d2699baee5ffea036749f344610cf47209c21ff8ed and all four recorded byte lengths/hashes match. No mutation/source working tree was read, no SDK/runtime was launched and no candidate was changed. Compared the two production files against the prior published HP inputs.

## C1: stale Pump catches a callback exception and retires the replacement

MobileBootstrapClient.Pump captures pumpGeneration and checks it before each dequeue. However its catch block still unconditionally calls Fail. Fail clears the current facade state and calls Connection.Disconnect(false), with no generation guard.

Reproducible control-flow scenario from the reviewed source:
1. Pump admits a valid85 for the current hero and attributes.Apply commits the raw HP write.
2. A PropertyChanged callback successfully calls the facade ConnectAsync, establishing a replacement connection/generation, then throws an InvalidOperationException (or another exception matched by Pump's catch).
3. Apply exits through its finally. HandleWorld's post-Apply identity checks are skipped because the exception propagates.
4. The old Pump catches the exception and calls Fail against the new owner, clearing/closing the replacement before the while generation guard is revisited.

The existing replacement test returns normally from its callback, so it does not exercise this path. This is directly within the claimed protection that an old Pump cannot retire a replacement owner.

Required correction: before converting a caught packet error into current-owner Fail, verify that the Pump's captured generation still owns the facade. If it was replaced, leave the replacement untouched and end the old invocation; do not dequeue replacement packets. Preserve existing same-generation failure behavior and the old admitted packet's committed prefix. The author should choose the explicit stale-error reporting semantics and test them rather than silently broadening exception swallowing.

Required focused regression: use the actual socket replacement callback sequence, then throw a caught exception after replacement succeeds. Verify the new transport remains connected, its queued packet is untouched until the next Pump, the new owner is not failed/retired, and the old raw write remains committed even though its callback did not complete. Do not incorrectly require AppliedMessages to increment after a throwing callback: its increment is after callback normal return.

## Other inspected paths

TakeIncoming distinguishes Empty from Closed and makes state checks/dequeue under the narrow transport lifecycle gate. Packet handlers and callbacks run after that lock has returned, so callback-driven disconnect/reconnect is not blocked by this new gate. A packet already admitted before closure may finish; cancellation/notice at the next packet boundary prevents another queued dispatch. Dispose-before-notice socket state is checked separately. Idle connected sockets retain the map. A normal-return replacement callback advances facade generation and the old Pump stops before consuming its new queue. Known Leaving packet handling and unknown-opcode rejection remain in place. Loading EOF tests exercise retirement before CompleteMapLoad/45.

The reviewed tests use real Host writes and TCP receive queues for EOF, invalid header, truncated body and replacement. The fragmented-frame/FIFO transport test is separate. Final source identity, new focused test, restored dual-configuration runs, negative controls, PDB/input closure and final seal remain required.
