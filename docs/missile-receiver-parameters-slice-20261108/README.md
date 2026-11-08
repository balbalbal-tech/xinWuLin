# Held receiver parameter preparation and sequential advance

This independent component changes actual held missile E8/EC bytes. It is not a receiver implementation, damage result, candidate producer, or Host integration. No frozen entry or registration source is changed.

## Original evidence

Reuse the complete, pinned e25d96 and identity getter in [the previous source directory](../missile-receiver-history-slice-20261108/source/SOURCE_PINS.json). `source-check.json` freshly verifies 3897 original bytes and complete FDEs against the same derived ELF. Original code was not executed.

- e26669..e266d2 clamps held E8 to 0..100 and negative EC to zero; EC has no upper bound here. This occurs after history filtering, AI notification and the candidate NPC+95 write, none of which this API performs.
- e266d2..e266fa clamps the observed local step to 0..100. Its selector45 / attribute override producer remains external, not invented.
- Raw +6C nonzero selects sequential receiver arguments, including values 2 and 255. This differs from other original branches that require exactly 1.
- After either sequential receiver call returns, e26887 rereads held E8, adds the already-clamped local step with int32 wrap, and stores it without clamping. The next candidate preparation clamps again. No receiver return test controls this write.
- e268a9 then reaches the existing five-slot history tail. Tests compose advance and actual history writes in this order; they do not pretend to invoke 5b4484.

The two APIs are explicit reached-address operations, not proof of eligibility or temporal authorization. Caller must have reached the stated original boundary, retain the same owned object, and serialize execution. Canonical active identity, local-step and branch checks are NEW safety guards; they cannot prove a callback previously executed. Raw pool indices are not generation capabilities. No callback, concurrent access, object replacement or original virtual skill dispatch is reconstructed.

The zero-byte spatial branch is intentionally not implemented. Receiver callbacks, AI notifications, skill rules, target relation gates, application budgets and live Host entry remain outside this slice. The test's held bodies are supplied observations, not recovered complete native constructors.

## Validation

`tests/MissileReceiverParameters` exhaustively combines eight edge values for E8, EC and local step across raw modes 1/2/255. It checks all unrelated bytes, sequential increment before next clamp, composition with actual history, wraparound, raw-zero rejection, invalid local-step rejection and retired identity rejection. Uses the unchanged 120s / 1024 MiB total / 768 MiB process guard; no full Host/Client build.
