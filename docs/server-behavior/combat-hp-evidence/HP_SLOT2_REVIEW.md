# Ordinary slot-2 HP mutation and later zero predicate

Read-only static result. No original executable execution, builds, installs, or repository edits. Only this analysis-inputs directory was written. ELF: `SO2GameSvrD.unpacked.elf`, 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Address-based identifiers below are intentional: the reviewed helpers have no exact dynamic export name; objdump nearest-symbol names have been stripped from saved extracts.

## Supported outcome

For the single ordinary group-0 magic-10 path, caller-selected damage is capped to the current slot-2 value before mutation. The direct write adds its negative to slot 2. The helper does NOT itself impose a generic zero floor. A later ordinary dispatcher explicitly checks signed HP <= 0 for both receiver and attacker and emits an event; this is outside the attribute helper. The actual dead-state transition / death lifecycle is not established by this bounded review.

Let `T` be receiver/target, `B = T + 0x1c0`, and `A[i] = *(int32*)(B + 4*i)`.

## Caller cap and write

- `0x5c6083..0x5c60a1`: selected attribute array is `[2, 15, 17]`.
- `0x5cbb08..0x5cbb2a`: selected index is nonnegative `magic_index - 10` (magic 11 has immediately preceding normalization to 10). Magic 10 gives index 0 and slot 2.
- `0x5cbb2a..0x5cbb91`: load selected current attribute via `0x4d483a`; sign-extend to 64 bits; if that value is less than the pending 64-bit damage, replace the pending damage with the current attribute.
- `0x5cbbe3`: store the capped low 32-bit damage into the selected damage array cell.
- `0x5cc9b5..0x5cca0b`: only positive damage cells call `0x60abe0(B, selected_id, -damage, 1)`; direct call at `0x5cca06`.
- `0x4d483a..0x4d4854` is exactly the raw signed 32-bit indexed getter, with no hidden clamp.

Consequently, for initial `H > 0`, positive proposed damage `D`, no intervening HP changes, and no HP-special effects/callback changes, capped damage is `min(D,H)` and the direct write is `H - min(D,H)`. Nonlethal stays positive; lethal/overkill becomes exactly zero. For `H <= 0`, the capped damage is nonpositive and the positive-damage call gate skips the mutation. This is a conditional local result, not a full event-level invariant.

## Helper `0x60abe0..0x60b251`, only common write and slot-2 path

The common write occurs BEFORE attribute-specific handling:

- `0x60abfb..0x60acf7`: mode != 0 is signed saturating addition. Two positive inputs whose wrapped sum is nonpositive become `INT32_MAX`; two negative inputs whose wrapped sum is nonnegative become `INT32_MIN`; otherwise the 32-bit sum is stored. Mode 0 directly assigns the supplied value.
- Normal positive HP plus negative damage uses `0x60acc0..0x60acdf`, store at `0x60acdc`, i.e. `A[2] += delta` without an unconditional lower or maximum-HP bound.
- Attribute dispatch tests skip IDs 0xc1 and 0xc2, then `0x60addb` selects exactly ID 2. Other attribute cases were not analyzed.

Necessary slot-2 caveats/guards in order:

1. `0x60ade5..0x60ae35`: negative delta, signed `(A[0xa8] >> 6) == 3`, and probability helper `0x4d4a00(A[0x175]) == 0` cause `0x60e794(*(B+0xa90)+0x1c0, 0x64)`. Semantics of this state/effect are not named here; to exclude it, require `(A[0xa8] >> 6) != 3`.
2. `0x60ae35..0x60ae5d`: if `A[0x188] != 0 || A[0x189] != 0`, call opaque helper `0x609b7e(B)`. It was not expanded; an ordinary no-special-state vector must set both zero.
3. `0x60ae5d..0x60aeb7`: if `A[0x11b] > 0 && A[2] <= 0`, assign `A[2] = 1`, decrement `A[0x11b]`, and if the decremented count is <= 0 invoke `0x60e794(B, 0x117)`. This supports one-HP lethal prevention, not a named exported skill identity.
4. `0x60aeb7..0x60aef2`: if `A[0x11c] > 0 && A[2] <= 0`, assign `A[2] = A[0x11c]`, then invoke `0x60e794(B, 0x118)`. The preceding one-HP case can prevent this condition from being true.
5. `0x60aef2..0x60af2d`: only if delta < 0 AND resulting `A[2] > 0`, call `0xb17e64(B+0xa70, 0, 0, -delta, 0)`. Thus this event path is expressly skipped for HP <= 0. Its handlers were not inspected, so no claim that callbacks preserve HP.
6. `0x60af2d..0x60b009`: negative delta plus nonzero `*(*(B+0xa90)+0x1104)` enters a script/notification-style call path ending at `0x7edc15`. That back-reference and path are unexpanded. A minimal isolated direct-write vector can require this field zero. There is no direct alternate-owner HP write visible in the slot-2 branch.
7. Slot 2 exits through `0x60b245`; no direct zero-HP branch there transitions to a dead state. No entry immunity check precedes the common write. This does not disprove immunity or forwarding elsewhere in the larger combat flow.

`0x60e794` is a 74-byte loop that queries `0x60e6dc` and invokes `0x60b5cc` while the returned value is positive. These lower helpers were not expanded. Its calls must not be re-described as direct zeroing of the corresponding raw attribute.

## Later ordinary-dispatch zero/event decision

Existing `ordinary-dispatch-5b5dfc.asm` gives this bounded tail:

- Entry saves receiver to `[rbp-0x58]`; entity lookup from the attacker ID is `[rbp-0x38]`.
- `0x5b6083` invokes group-0 `0x5c5d52`. Optional group-1 and group-2 processing follow, then `0x5b61a2` invokes `0x6c2ae6`. That hook is unexpanded, so its potential HP changes must remain a caveat.
- `0x5b61a7..0x5b61c5`: read receiver slot 2 and test signed `<= 0`.
- If true, `0x5b61c7..0x5b6202`: choose event 5 when `(receiver[0x138] & 0x200) != 0`, else event 4, and invoke `0xb17e64(attacker+0xc30, event, receiver, 0, 0)`.
- `0x5b6207..0x5b6225`: independently read attacker slot 2 and test signed `<= 0`.
- If true, `0x5b6227..0x5b6262`: use the same event selector based on attacker flags, invoking `0xb17e64(receiver+0xc30, event, attacker, 0, 0)`.
- `0x4b9eee..0x4b9f07` is exactly the `+0x138 & 0x200` getter. Event 4/5's business labels are not claimed without callback registration evidence.
- `0x5b6267` returns 1 independent of these tests.

Supported endpoint: later signed HP<=0 event emission after ordinary processing. Unknown endpoint: actual dead flag/action transition, callback side effects, ordering with drop/task/respawn systems. Those systems were not inspected.

## Candidate local static vectors (not executed)

Under the no-special-state/no-intervening-change premises above:

- H=100, D=30 -> capped damage 30, direct slot2=70, later zero predicate false if unchanged
- H=100, D=100 -> capped damage 100, direct slot2=0, later zero predicate true if unchanged
- H=100, D=150 -> capped damage 100, direct slot2=0, later zero predicate true if unchanged
- H=0, D=30 -> capped damage 0, mutation call skipped

These vectors may test direct arithmetic and the later zero predicate separately. They must not claim full ordinary-combat or death-lifecycle equivalence.
