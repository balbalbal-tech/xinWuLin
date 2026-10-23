# Source positive-duration deadline arithmetic

Scope: pure instruction-level comparison aid. No production caller, scheduler, inventory mutation, buff registration, item activation, or gameplay permission is added. This does not implement bandage use. Input duration is the final positive duration at the state-install boundary, NOT the raw item-table cell.

## Pinned evidence

Statically inspected unpacked GS ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Original instructions are retained locally for review, not distributed here. Nearest-symbol disassembler labels are not treated as function identities. The original binary was not executed or loaded.

- `0x70f638–0x70f63f`: input duration stored at state offset `0x2c`.
- `0x70f6b3–0x70f6e2`: distinct duration -1, positive, and non-positive branches. This model supports positive only; rejecting other inputs is a model scope boundary, not a claim that GS rejects them.
- `0x70f6e4–0x70f701`: for positive duration, read logical counter through `0x4d4a8a`, add in 32 bits, store absolute deadline at `0x2c`; then `0x70f71f` calls timed-list insertion `0x60b4ae`.
- `0x60b59a–0x60b5bc`: insertion targets attribute owner's list `+0xa98` through `0x60b7d0`; replacement/admission logic is outside this model.
- `0x60d013–0x60d028`: expiration scan reads the same list `+0xa98`.
- `0x60d03f–0x60d058`: CMP deadline,counter followed by SETB is an unsigned strict comparison. Equality does not expire. This is NOT signed-difference/wrap-safe ordering.
- `0x60d1de–0x60d253`: expired entry, when applied flag `+0x36` is nonzero, clears it and calls `0x710bfe`. Its dispatch at `0x710e55–0x710e5d` passes removal flag 1 to the registered attribute handler. `0x60d258–0x60d290` then advances/unlinks/deletes the state entry. Other events and owner checks are intentionally not implemented.
- `0x60ef6c–0x60ef8a`: query computes low-32-bit deadline minus current counter, returned as a signed integer. No clamp or wall-clock conversion is present in this slice.

## Important behavior

Counter addition/subtraction wraps at 32 bits even under checked C# builds. If start=0xffffffff and duration=1, deadline=0; with counter still 0xffffffff, the original unsigned comparison says expired. The model deliberately preserves that discontinuity instead of repairing it. RemainingRaw can be negative and is not a usable scheduling duration. Logical counter cadence can vary; no milliseconds or 18-fps wall-clock guarantee is supplied.

Bandage `1/0/1` source usable row 53 has effect `state_life_restore_per8f=10`, duration cell 10, replacement cell 1. Loader multiplies duration by 18; instance stores 180. But item effect consumer `0x74b1ac` reads NPC attributes 59 and 77, performs additional adjustments and invokes `0x710f22` before installation. Thus raw table 10/180 must NOT be fed directly into a new game runtime. Full Use admission, preprocessing, replacement groups, inventory debit ordering and final HP mutation remain unclosed.

## Tests

`tests/SourceStateDeadline` compiles the real helper with overflow checking enabled. Synthetic vectors cover zero/sign-boundary/max counters, positive duration 1/2/180/int.MaxValue, equality, adjacent counts, wrap, raw signed remaining and rejection of non-positive modes. Python independently models low-word ADD/SUB and unsigned borrow; these are synthetic vectors, not captured GS execution. The C# console invokes the actual helper, without stubs or a game process. Build/run outcomes are recorded with the candidate review receipt; no test result implies the full buff system works.
