# Reached damage terminal scaling

This recovers the contiguous arithmetic at 5cb819..5cb8f1 of original 5c5d52. The owner starts with an explicitly observed signed64 processed amount, NOT Lua Z or record+44.

1. Consume the already returned signed32 result of 5cf9be. Add 100 with int32 wrap, sign-extend, multiply the amount with int64 wrap, then divide by 100 toward zero. Set the reached local34C flag.
2. Only after this write does the original call 5cfc74. Consume that signed32 result, retain the first result's low32 diagnostic local, multiply with int64 wrap and divide by 1000 toward zero. Replace a nonpositive result with 1.

The two methods deliberately preserve the call boundary; they do not preload both values or execute either callee. NEW managed stage checks reject out-of-order and duplicate application. There is no invented rollback of the first write if a later callee cannot run.

The 216 original bytes were independently matched to the pinned derived ELF and retained in slice.asm. Tests use a separate Int128 high-half multiply/shift oracle matching the original signed division instruction sequences, not the implementation's division expression. Signed32 and signed64 boundaries, negative truncation, wrapping multiply and sequential state are covered. The tested processed amounts and callee results are synthetic observations. No new source-data-to-processed-amount bridge is claimed.

## Remaining boundaries

The real 695 Lua source/record producer previously verified is unchanged, including its Lua5.4 compatibility limits. It does not authorize treating its damage_life Z factor as this amount. Before this interval, probability tests, multiple attributes and other branches remain unresolved. After 5cb8f1, attribute9B/94 and absorption branches still precede the existing life-bucket tail. This component is therefore NOT directly wired to that tail or Host, and it is not final damage. The evidence lane is investigating 5cf9be and 5cfc74 actual producers. No frozen runtime entry was edited; original GS was not executed.

Validation: 7685 checks passed; original guard120s/1024MiB total/768MiB process unchanged, 3.26s, no guard trigger. Only the standalone source component was compiled, not full Host/Client.
