# Complete observed blue-target owner reset, 5e2022

`BlueTargetOwnerReset.Run5e2022` restores the missing whole-owner reset leaf. It writes zero to DWORD +08, DWORD +0c, BYTE +10, DWORD +00 and DWORD +04 in that order, then clears 12 bytes each at +78/+84/+90 and six bytes at +9c. Unlike the narrower 5e20d2 target reset, adjustments are cleared too. All other bytes, including padding and any supplied tail, remain unchanged.

Independent evidence is the already present `docs/reverse/gs-ai/phase2/payload/evidence/5e2022.asm` and `phase3-ledger-pins.json`, previously cited by the narrow-reset report. The permitted original ELF SHA256 is ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Complete function [5e2022,5e20d1) is 175 bytes, SHA256 05be9cb1df18fc92e3b2cfcc98379cdddb164533b6becdc0209e3972d58336a1; read-only `verify.py` checks both pins. No quarantined worktree, caller audit, denied commit or full script was an input. This implementation does not contain or recover a caller.

## NEW adaptations and boundaries

The input is an explicitly observed mutable managed byte span, not an allocated native actor. A NEW preflight rejects spans shorter than 0xa2 before any write. Span.Clear supplies the normal zero-fill behavior; native invalid-memory or partial-fault behavior is not emulated. Tests read little-endian slots back into the separate priority component solely as a NEW observed-state adapter. This does not bind a live owner, create a constructor, integrate Host, or resolve frame/index/distance units.

Actual Host integration remains separate: current ordinary retaliation uses NEW millisecond/meter and generation-scoped permits, while recovered target behavior needs native owner/index/frame observations. No mapping is inferred here and no live client/Host test is claimed.

## Validation

2970 checks pass for all writable offsets, preserved unrelated bytes and tails, zero/all-high-bit patterns, idempotence, every short-span length, sliced backing-memory fences, empty selection and post-reset neutral-adjustment damage insertion. The existing shared runtime lock and unchanged `tests/qa/active-click-current/run_bounded.py` 120s/1024MiB group/768MiB process guard are used. Build: exit 0, 3.01s, group peak 303476 KiB, process peak 158100 KiB; no guard triggered. Static verification is also guarded. No original executable was run.
