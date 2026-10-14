# NEW isolated Player lifetime and gate composition

This component is an independently composable managed adapter. It is not a recovered complete Player update, constructor, pool reuse, cleanup or OfflineLive implementation. It has no Host reference, network output or HP85 registration. Constructor knowledge does not authorize a visit. A caller must explicitly provide each opaque source segment; the default result is Unavailable and stops the visit. Supplied fixture segment outcomes are not runtime evidence.

## Source and exact ordering

Original ELF: SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Gate instruction evidence is existing docs/gs-checker-cadence-20261013/asm/4dc0c2.asm. Counter store evidence is player-counter-lifecycle-study; address claims below refer to its inspected disassembly. This validation executes managed recovery modules, not the original GS binary.

- Constructor reached store 4d964d in function 4d9010 writes signed -1 to Player+8731c. This adapter consumes that explicit store event once, without executing or asserting the surrounding constructor callbacks. It never runs on every metric tick or assumes login constructs a Player.
- Cleanup reached store 4db6e4 in separate function 4db5de writes -1. Adapter retirement is a NEW guard; pool reuse is not modeled. Checker owner reset remains the existing separate operation and must not reset this counter.
- OfflineLive's explicit reached-store boundary ends at 4dd146. Only successful explicit completion assigns low32(30*current target frame rate). The boundary must cover wrapper identity checks, 4cd320 qualification, flags and callbacks preceding the store. There is no default successful callback and no fixed18 or wall-time timeout.
- Prefix4dc0c2To4dc257 ends before the actual Player+178 load at 4dc25b. Then the mandatory resolver covers the original global NPC pool lookup/call4bb42e at4dc274. Null/unknown are distinct, neither reaches further work.
- Work4dc288To4dc353 is explicit; after it, flags+8720c bit0x10 is read at the original gate. Work4dc368To4dc640 is another mandatory boundary. These opaque regions contain real business callbacks and are not no-ops in this implementation contract.
- At4dc640, flag0x40000 is read fresh. Its special path compares signed global frame with signed Player+87208, then freshly reads flag0x80000 only if frame is greater. The qualifying special exit requires an explicit segment covering flag update4dcea8, callback4e7024, fresh link reads and optional notification64f77a; it always exits before checker. The other special cases go to the tail without ordinary51ec10.
- The ordinary branch reads link+2fc. Exactly -1 requires the explicit offline exit segment; other values require callback51ec10 at4dc79b. In particular -2 is not changed into a premature gate: the real checker subsequently rejects its negative link.
- The unmodified Recovered_PlayerCheckerTail performs the fresh signed counter loads/decrement/link retirement and calls the unmodified checker. The tests compose the unmodified Recovered_CheckerComposition. Its own link/NPC checks remain fresh; full-slot composition has not been replaced with an HP-only shortcut.

## Boundary contract and restrictions

Every required boundary is a non-null interface implementation. Zero/default outcome is Unavailable; unknown enum values throw. An explicit Exited outcome stops. Unknown memory reads must throw or be reported Unavailable, never return invented zero values. Exceptions propagate with already committed prefix mutations; the adapter's finally only releases its NEW reentry guard, not source state, caches or pending pairs.

The NEW owner is serialized and rejects reentry and post-cleanup visits. It does not implement constructor-to-first-visit transitive mutation closure, allocation reuse, dynamic Player migration, script invocation policy or a Region scheduler. It cannot turn NPC heartbeat5aaec4 into Player-stage permission. Binding a real Host still requires actual source-phase observations and implementations for all mandatory segments.

## Tests

The isolated fixture explicitly supplies its opaque segment outcomes and owns strict dictionary memory that throws for unknown addresses. Real checker slot8 is used because the original slot8 body is empty; normal advance to9 proves the real drain ran. Negative-link and missing-NPC tests leave that slot unchanged. This is a gate/ownership test, not validation of every ten-slot getter or emitted HP.

Coverage includes constructor/cleanup stores, owner-reset independence, counter1/2, default Unavailable at each required path, null/unknown NPC, bit0x10, signed frame/equality/strict-greater/already-set special flag cases, exactly-1 versus -2 links, callbacks mutating counter/link/NPC/flags, OfflineLive supplied mutable rate and low32 wrap, callback faults and reentry. Exact results, build commands, dependency pins and assembly hashes are retained in TEST_EVIDENCE.

Provider argument detail: Execute receives the stable Player identity as NEW context, not the original callee's `this`. For Call51ec10At4dc79b the provider must form Player+0x47120 (source4dc792) before invoking that recovered callback. The same member address is used by the offline branch at4dc73b. The special-exit boundary must preserve its original Player argument and reached link/notification rules. No supplied boundary may infer a successful call from a missing implementation.
