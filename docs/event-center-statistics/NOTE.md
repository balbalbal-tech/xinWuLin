# Original event-center counters

Fixed GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf, static disassembly only.

- D6D47C center construction calls D6D6FC reset; D6D76D calls D6D420 for center+0xA0: two U64 writes of zero at +A0/+A8.
- D6EC60 forwards its integer second argument to D6D442 with center+0xA0. D6D442 increments total modulo 2^64, then increments filtered modulo 2^64 only if the argument is nonzero. This argument is a classification flag, not an event ID. There is no per-event array, threshold, clock or log call in this leaf.
- E7D21A obtains the real center, passes Lua state and mode0 to D6DA36. D6DA36 resolves the event name and reads its actual watch count. A zero watch count calls D6EC60(center,1), then returns0; a negative count returns0 without updating statistics. Positive-count dispatch and player-switch gates are separate and must not be replaced by a counter-only success.
- D6DBC5 records classification0 after the actual D6DFAA dispatch and returns that dispatch's result. D6D774 similarly records classification0 after its real dispatch. Thus “TotalMinusFiltered” is the source total-filtered diagnostic, not proof that a callback succeeded.
- D6D330 independently computes unchecked unsigned total-filtered and filtered*100.0/total if total is nonzero; if total is zero it retains (double)filtered. The log format at15190A0 is `[EventCenter(C++)] %llu/%llu|%llu (%.2f%%) FireEvent has been hijacked`, arguments filtered,total,difference,percentage; category0x1000006. D6DBD4 calls this logger at D6DC29 only when the Lua argument count is zero, after its separate D6DFAA call. Record does not log or reset.

This module provides the original integer state/diagnostic arithmetic only. A real center owner must retain one instance and serialize access under its own gate; no global singleton or fake Lua watch count is introduced. Dispose is a NEW managed-owner lifetime boundary: all subsequent reads/mutations reject; native counter arithmetic itself is unchanged. Host/Fire wiring is separate. The small test uses reflection solely to reach U64 wrap boundaries. No original GS execution.

## Original String2Hash leaf for event module access codes

Lua registration name VA154BE3F (table file offset1898F30) resolves to E5699E. With at least one argument it reads string1, calls F566E9 and pushes the U32 result as a double; absent arguments return zero Lua values. The separate pure byte leaf processes C-string bytes until NUL, case-sensitive. Per byte it sign-extends to signed8, computes wrap32 `t=h+(i+1)*byte`, subtracts0x8000000B once if unsigned t>=that value, then assigns wrap32 `h=-17*t`; final XOR0x12345678. It does not lowercase or normalize slashes (those belong to the different F5680B leaf). Caller owns the actual Lua conversion/encoding; actual tostring(moduleId) decimal ASCII can use this exact leaf. Managed helper does not manufacture an event ID or access-code mapping.
