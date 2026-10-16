# NEW bounded login-history persistence prerequisite

This adds real historical data for the recovered GetLastLoginTime read, without enabling the original positive-Player Lua event bridge. The Lua registration and actual task-manager execution remain a later paired step. The existing NEW NPC dialogue adapter is unchanged.

## Source and difference
Original GS E5E4CA reads signed32 Player+310 and returns that historical value, even zero. Original52184C loads the second DWORD of a12-byte record into +310; 524FE0 writes the prior session's +308 current-login timestamp into that record. +308 and +310 cannot be substituted. Complete raw FDEs were checked against GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The original constructor does not establish a proven fresh +310 zero. Fresh unknown therefore remains unrepresented rather than fabricated.

NEW Host admission timing: after actual runtime Prepare and existing connection/task bindings and pre-publication checks, before Publish, capture the configured TimeProvider's UTC Unix seconds. Save current into the existing business-world.json under the existing SaveDirectory lock/temp+flush+replace transaction. This is a Host adaptation, not an assertion of the original GS external save timing.

## Owner and persistence
Optional MobileLoginHistories maps exact character ID to immutable character generation/current timestamp records. Missing/null maps and absent rows mean unknown history. Old snapshots receive no fabricated historical value, migration or constant. A successful admission may record a real new current timestamp; only a later new authentication ticket has that genuine previous timestamp to read.

A ticket holds independent immutable per-character previous/current pairs. AuthResume on that ticket does not advance history. Same-data portal replacement preserves the actual Player bytes and checks their values, and character-generation mismatch refuses reuse. A new ticket copies previous from the last committed record and samples a new current value. Known zero and Unknown remain different in the Player representation; current Host timestamps are bounded positive signed32 Unix seconds.

The actual Player backing represents +308 and, only when known, +310. ReadPlayerLastLoginTime resolves a live registry handle and reads that Player; ReadMobileLastLoginTime also validates the actual sender lease. Unknown throws mobile_last_login_history_unknown. Retirement cannot read through an old lease. No current clock is sampled by the getter.

## Transaction boundary
The proposed history dictionary is copied, values immutable, and the complete next snapshot cloned. Write validates the original history reference and character generation before replacement. Only after durable success are State and ticket history updated. Prepare/pre-publication-hook failure or replacement failure leaves the historical record unadvanced and no object publication occurs.

Publish currently performs only the same exact Resolve/unpublished checks followed by setting Published. Binding preflights those checks in the same synchronous Host gate. Nevertheless an unexpected failure after durable replacement is not a rollback: the committed history prefix is retained and the peer is closed. Further same-ticket admission reuses its committed pair.

## Scope
No old GS executable was run. No task variable, event callback, menu, client packet or original Lua result is invented. No separate sidecar file or second-file transaction is introduced. The exposed read is the actual prerequisite for the forthcoming same-center positive-Player task-manager context, not a claim that this Lua context is already active.

## Validation of the delivered bytes
Actual Host TCP fixture driver2537 naturally exited0: Debug zero warnings/errors,40 checks. It covers fresh Unknown, current stored in the actual business-world snapshot, same-ticket AuthResume without advancement, another successful login ticket reading the previous persisted current from the actual Player, stale lease refusal, failed Prepare/pre-publication hook, failed atomic replacement (no map44 publication), signed32 overflow refusal, generation mismatch, and a real Host dispose/reopen followed by a new login/getter reading the disk-loaded history. Same-data portal preservation is established by the existing Player backing sharing and the binding equality check; no new full portal traversal test is claimed. The positive-Player Lua bridge remains unregistered in this batch.

The earlier10501 production compilation succeeded but its fixture failed to compile. It is retained as a failed attempt, not the final validation. Final source/project SHA checks matched all build inputs after2537.
