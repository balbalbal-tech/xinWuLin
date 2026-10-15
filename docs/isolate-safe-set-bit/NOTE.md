# SafeSetBit in the actual Isolate capability scope

Fixed GS registration 1E98D70 pairs string154BCDB (`SafeSetBit`) with E3345D..E3355B. The function returns one Lua number. Fewer than three arguments returns0. Value converts double to signed64 then retains low32; bit and setting convert to signed32. Only setting after conversion equal to1 sets the bit; every other setting clears it. Only bits1..32 change the value; invalid bits preserve the converted input. The result is signed32 expressed as a Lua number, including negative bit32 results. Invalid floating conversions reproduce the x86 indefinite result without undefined C casts/shifts.

The same existing Isolate module2 capability now supplies this pure function beside SafeGetBit during its guarded synchronous Player read scope, then restores both globals and the existing stack/budget/context. An internal pure-call entry uses that actual constructed module owner and completed first-three receipts for a bounded argument sequence. It does not call bt_SetBitTask or install SetTask. Existing real Host/task/lifetime tests continue to consume bt_GetBitTask.

## Actual remaining write boundary

The original Lua SetTask binding is E3B60B (registration1E9AD80). Argument3 is accessCode, default0; argument4 optionally supplies PlayerIndex. E3B708 hardcodes needSync=1 into 4E76E0. There is no Lua needSync=false option. The fixed task table gives2012 accessCode0 and3123 accessCode11; original bt_SetBitTask passes N_TASK_ACCESS_CODE, sourced from TASK_ACCESS_CODE_BIT_TASK. The original two-argument login call must not be silently changed into a no-sync write.

The recovered lower SetSaveVal7E6212 has a genuine needSync=false branch, used by ChatCtrl9E6A6A. It still validates access, writes the task, traverses all36 actual mission mapping slots, then reads fresh owner/link before skipping the sender. The already-owned fresh mission map gives real zero mappings, but positive mission dispatch remains unsupported. Current general Player change Fire is not ready; the native9-byte0x50 key/requested sender has no proven mobile consumer (mobile80 is mail,134 is a different quest structure). Existing durable four-key override excludes3123 and is a NEW Store publication transaction, not native immediate-memory setter behavior.

The next practical consumer is the actual ChatCtrl no-sync increment with its configured taskkey, same-P context, real access table and fresh36 mapping. Its durable mapping and error-prefix policy must be explicit. The login write chain remains blocked, and this pure calculation does not relax those gates.

## Validation

Driver1649 exited normally with code0. The private native build emitted no diagnostics; Host Debug had zero warnings/errors.66 actual Host/Isolate checks passed, including13 SafeSetBit argument/conversion/bit boundary checks and the existing original read-function/lease-retirement checks. Linux execution only. No Player task write or login event was executed.
