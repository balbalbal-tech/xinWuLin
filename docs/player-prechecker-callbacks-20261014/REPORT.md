# Isolated Player pre-checker callback wrappers

Source report: player-prechecker-callback-study/REPORT.md, SHA256 e9415c13ba546910d91e0914a86feb77956a2a386d3332daba174c87a4f2ee64. Original ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The bounded original disassembly is retained under evidence; no original GS binary was executed.

## What is implemented

Recovered_PlayerPreCheckerCallbacks composes 51ec10, 4cd16a, 4e3452 and 4e7024 with the already-published IntrusiveLists node/append/unlink primitives. External pool resolvers and diagnostic calls remain mandatory synchronous boundaries. The typed NEW object map is fixed and injective; it binds actual persistent list/node objects, never synthesized queue state. Unknown addresses/objects must fail, not become successful no-ops. Caller serialization and non-reentry are normal-domain requirements; this class supplies no thread synchronization.

51ec10 receives member M=P+47120 at both known callsites. It reads accepted global frame via4d4a8a and DWORD M+40008; low32 subtraction must be unsigned and strictly greater than0x3f48 (16200). It then rereads QWORD M+40010 separately for null-owner, positive signed owner+178, positive signed owner+0c, mask10, mask40 and final owner+0c. The first +178 condition is only an index test. Owner is not silently replaced by P. The queue attempt uses the fresh final Player index, without inventing a second positivity gate. After any normal queue return, even zero, frame is read afresh and stored to M+40008. An exception prevents later reads/stores; no finally timestamp or rollback exists.

4cd16a freshly reads global+12a9e0 and calls the PLAYER pool resolver4d4f3c with that signed Player index. A null result returns0. A detached actual Player+5fa0 node is appended to global+130a38, returning1. Already-linked nodes invoke4e3452: signed Player+178 must be positive, then the index is freshly reread and the NPC pool at global+12a9e8 is resolved. Diagnostic uses level4, exact format address1361c32, Player+380 and NPC+ac or literal1361c30. Diagnostic is a mandatory external call; its normal return yields0. This is a save-queue attempt, not proof of any database write or durable save.

4e7024 uses the same Player+5fa0 node. Both links with DWORD Player+5fc4==0 returns untouched. Both links and nonzero invokes the original unlink primitive. Detached or unlinked node then writes5fc4=0 and appends to the actual Player+5f70 list. It does not substitute the unrelated Player+6028 list. Existing managed safety guards reject corrupt/aliased/sentinel/budget-invalid topology; arbitrary native corruption behavior is outside the supported normal domain. A failure after unlink/clear preserves those reached effects.

## Deliberate boundaries

No Host registration, default callback, timer, mutable-rate reinterpretation, socket timeout, HP85 send, checker invocation or database consumer is added. Real M initialization/owner binding, global/local queue lifetimes, Player/NPC pool membership, queue consumer and earlier Player-stage qualification remain necessary before live integration. These wrappers do not close those gaps. The earlier Player lifetime 28-file package is unchanged.

NEW mapping safety rejects duplicate/aliased object identities, duplicate addresses, sentinels as Player nodes and a list/node at the same supplied base address. It does not claim to validate arbitrary native pointer ranges. The source resolvers are explicit interfaces because their actual storage and lifetime are external; test resolver outcomes are fixture data only.

## Validation

Forty checks run real recovered IntrusiveLists objects with strict live-memory fixtures. They cover threshold equality/strictness, unsigned wrap/high-bit differences, all lazy owner/index/flags gates, six owner reloads and changed final index, successful/null/already-linked queue outcomes, exact diagnostic arguments and fresh NPC-index reread, fresh-frame-after-normal-failure, thrown diagnostic/pool failure, detached/linked-zero/linked-nonzero and same-list migration, empty/nonempty append order, alias/sentinel/missing map rejection and retained committed prefix under list-budget failure.

Three compiled negative controls intentionally admit threshold equality, store the old frame, or omit unlink. Each must fail the corresponding real test. Final Debug/Release runs occur only after source restoration. Actual commands, logs, fixed-main dependency checks and DLL/PDB source closure are in TEST_EVIDENCE and associated JSON files.
