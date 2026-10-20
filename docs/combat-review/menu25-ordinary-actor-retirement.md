# Ordinary actor ownership revocation

## Defect and fix

`OrdinaryObjectActorAdapter._Process` returned immediately when `Current()` became false. If a registry or binding was revoked without a subsequent packet or explicit `Reconcile`, the adapter retained its displayed actor children and pending loads indefinitely. Child actors, name labels and overhead-health nodes were not removed merely because their registry had been retired. This was a real ownership leak, not a change to monster stats or respawn rules.

The invalid-owner frame now invokes the adapter's existing idempotent `Retire` path before returning. This invalidates publication, cancels pending creations, detaches and queues old actor subtrees for release, and clears displayed ownership. Existing asynchronous `finally` cleanup still owns semaphore disposal until active loads drain. Repeated invalid frames cannot retire a distinct adapter or a replacement sharing the same UID.

## Unchanged contracts and original difference

No wire ingestion, creation identity, full82 refresh, 83 removal, server HP, death/revival policy, resource binding, targeting or observer skill protocol changed. The original ordinary receiver's lifecycle remains authoritative. The fix is NEW Godot owner teardown only, closing presentation lifetime after that owner is revoked. It does not infer respawn from HP or manufacture a new life on duplicate82.

## Evidence

`tests/OrdinaryActorRetirement/run_probe.py --dotnet /absolute/path/to/dotnet` extracts the current production `_Process`, `Current`, `Retire`, `Release`, and deferred-disposal methods into a small executable harness with explicit non-rendering doubles. Seven checks pass: valid frame behavior; revoked scope removes actor subtree; no advancement after revocation; idempotent cleanup leaves same-UID replacement intact; owner loss cancels pending creation; active load defers disposal; normal revocation is not an asset failure.

Mutation comparison against the preceding round2 adapter fails at `revoked scope releases actor subtree without future packets`. Thus the passing test is not satisfied by the previous early return.

The real Godot `OrdinaryObjectsAcceptance` probe additionally checks frame-driven scope retirement with a loaded actor, queued deletion/detachment, repeated retired frames, and cancellation of a candidate held before publication. This probe was updated but not executed in this lane; root owns the serialized full client build and Godot acceptance. The focused harness is not evidence of rendered visual parity, imported assets, or live client/server behavior. No original binary or blocked source was used.
