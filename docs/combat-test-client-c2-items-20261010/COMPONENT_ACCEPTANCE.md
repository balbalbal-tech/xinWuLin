# C2 component acceptance, 2026-10-10 UTC

The historical R4 component producer completed all 14 stages with zero process failures, hard engine errors or resource-guard failures. The full Client compiled in 250.13 seconds with zero warnings and errors; four PE/PDB reports checked 470 unique handwritten source documents.

There were 2,910 runtime assertions: 273 new inventory boundaries and 2,637 rerun C1 assertions. The latter comprise two 104-check decoder suites, 32 lifecycle checks, 109 NPC-ring and 62 approach checks, 159 path-ownership checks, 30 NPC-menu checks, 57 original-monster checks, 23 recovery checks, 96 skill-bridge checks and 1,861 skill-UI checks.

The inventory suite completed all twelve cases. It used synthetic authoritative replies, original controls and real outbound TCP. Its newly recorded disputed timeout window contained exactly one current-owned Quest283 read (opcode 2450), and no mutation retry. Native cleanup completed with zero active loads, zero child or orphan nodes, and all owned native UI/view objects freed. See the separate Boundary acceptance for the full matrix.

This run was headless and launched no Host. The C2 real-controller live entry was compiled but not executed by this component runner. No pixel review, audible-sound check or original skill-effect coverage is inferred.

The prior run's 248-check failure and subsequent exit -11 remain historical failures. It did not record the disputed frame, so this run cannot establish that earlier frame's opcode or independently prove the earlier native exit's cause. The production bytes were unchanged; the new run used the stricter recorded-frame checks and bounded fixture cleanup.

COMPONENT_ACCEPTANCE.json contains the exact source, build, DLL/PDB/MVID and result identities, together with each actual stage count. It contains no account identifiers, raw frames, saves, logs or private execution configuration.

The final R6 Live QA and its separate 278-check real Host run are recorded independently. R4's inventory production and Boundary QA bytes are unchanged in the final source, but its 2,910 assertions are not presented as a rerun under R6.
