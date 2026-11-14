# Quest1202 rejected progress must not advance presentation

The cumulative task-record model already rejects count/phase regression and conflicting facts at the same revision. Previously its caller ignored that rejection: a higher-revision packet with lower cumulative count could pass the projection's structural/revision check, fail cumulative admission, yet still advance the client's revision/hash and replace its status. A correlated response could also proceed to ConfirmOutcome/Show despite rejected cumulative facts.

The client now propagates cumulative admission success. Rejected unsolicited Progress returns before changing revision/hash, status or an existing pending request. A correlated response is projected into a local variable, then must pass cumulative admission before becoming snapshot, confirming an outcome or displaying a new view. On rejection it retires the old view only if that same request remains last; it does not clear a later request. Existing Close/Invalidate semantics preserve the unified adapter's unknown-mutation barrier. Retirement is not a claim that a server operation was cancelled or failed, and does not automatically retry it.

The previous admitted cumulative record remains intact, allowing a subsequent valid non-regressing record in that owner to be admitted normally. Authority remains with the original typed projection and model; no packet format, accepted scope, capability, reset rule or persistence operation is added.

Checks reuse the actual cumulative model for higher-revision count/phase regression, same-revision conflicts and later valid progress. API compilation reuses the existing real task-client integration source closure with the changed complete 1202 client, and explicit surrounding Main/context/resource facades. Only the pure cumulative model check is executed, not the Godot client or Main. Real network ordering/native UI are not validated here.

## Verification 2026-11-14 UTC

203 fixed inputs, manifest SHA256 `b0f88c78e6c3732f79f51e92b5590b4843f86f7718627f707302ee51c20f6a54`. Actual Client/API compile, pure compile and pure run exited 0, total 1.762 seconds. No diagnostics/timeouts; process groups empty; inputs unchanged. The pure run verifies existing model rejection/recovery; client propagation ordering is compiled and source-reviewed, not executed in Godot.
