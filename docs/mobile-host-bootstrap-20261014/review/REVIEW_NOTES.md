# Independent bounded Host review checkpoint

Read-only source, baseline diff and actual test-report review. No reviewer SDK, no GS execution. Current report is pending fixes/retest, not final acceptance.

## Reviewed boundaries

- BusinessServer Run rate-limits frames before selecting the one mobile-profile parser. Opcode45 reaches DecodeLoadMapFinish before legacy JSON Handle; only explicit account/character controls reach strict JSON. Unsupported profile opcodes close, with no payload sniff/fallback.
- MobileAuthority requires active exact account/ticket, selected-character ownership, saved business state, no recovery/travel terminal and fixed map100. Character selection restricts this incomplete body projection to the initial empty male1011 policy.
- Profile is immutable per Host/Peer. Mobile profile suppresses the old lifecycle timer and movement bind; AdventureWorld producers skip mobile peers; outbound Enqueue applies an opcode allowlist. Legacy profile follows the unchanged branches and real TCP regression.
- World42/44/82/83 are actor-bound at Enqueue. They retain selection stamp and exact Ticket object, then pass stamp identity and Ticket.PublicationGate validity at the start of the actual socket write. Unselect changes the stamp. Revocation on another connection sharing the same ticket object cannot authorize an old queued82. Bytes already in flight cannot be recalled, as documented.
- Binary45 requires selected authority, then attaches receiver without resetting the shared cursor. The initial42/Hero82 sequence is explicit NEW adaptation. Creature82 is only published from source-qualified sampling, and known state prevents repeated82.
- Unselect detaches only that peer's receiver and clears its scope. It does not broadcast83 for the shared static creature. A separate explicit retirement boundary sends83 to currently known recipients and hides the fixed subject; this is NEW fixture retirement, not a recovered source expiry producer.
- Empty45 has no wire epoch. The facade's captured local loader epoch prevents stale callbacks; it cannot identify an old raw45 arriving in a later valid pending selection window. No overlapping maps or full stale-packet solution is claimed.
- The production facade is Godot-free and explicitly headless. Main UI remains unchanged. Hero CharPrototype900 is a declared unproved headless input; codec/Host success does not establish original prototype identity or rendered resources.

## Evidence checkpoint

At checkpoint, all18 declared current files matched the Host integration manifest; all6 saved baseline files matched both stated SHA256 and Git blob identities from fixed commit4478d39d2cbd7e628f10d76b64909dc1b8dceaa8. Debug/Release real Host reports each contained37 unique ordered passing checks. The test references actual BusinessHost and links actual GameConnection/facade; synthetic client-only tests are separately labelled.

## Findings requiring closure

1. ControlReplies survived reconnect/connection retirement although pending/world state was cleared. Old replies could retain prior account data, consume64-entry capacity or collide with caller-reused request IDs. Worker added explicit queue cleanup and production-facade synthetic reconnect coverage; actual rerun pending at this checkpoint.
2. Allowed JSON control replies can contain requestId:null: AuthResult Dictionary.Remove(null) throws ArgumentNullException; ActionResult/Pong .Length throws NullReferenceException. Pump's fail-closed filter does not catch those. Requested explicit facade-local version/request-ID validation and malformed1002/1009 probes, rather than widening catches or changing the old Shared parser.
3. Formal wrapper pinned display projection but not the headless test projection, while test assertions compared production values to the same mutable input. Requested fixed test-projection SHA/source linkage and exact ordered37 Host/updated client test identities. Worker introduced Python guards with negative mutation tests; final identities/reports must be rechecked after the last facade fix.
