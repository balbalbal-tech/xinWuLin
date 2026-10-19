# Refused movement input retires pending roots

## Correction

Based on sealed135 / official749eaf55dabb08b536872414a065574360fb9a7d. RefuseMetricInput previously removed the cast session, selected scope and runtime lease before Unselect could cancel the durable pending cast. The later dedicated cancellation therefore lacked its captured authority and entered global recovery. This pre-fix path was verified in source; no separate pre-fix TCP run is claimed.

The only production change preserves the original peer.EnterRecoveryMode first, then invokes existing practice and blade-root captured departure transactions, then the original Ready/SpeedReady clearing and RetireMobileSelection. Peer-local writer revocation remains expected for rejected input. Exact selected actor/scope/lease/backing checks and wholecommit failure recovery remain intact; the generic retirement method is untouched. Paid mana and previously committed impacts remain recorded.

## Actual bounded validation

One necessary Host/test build: natural0, zero warnings/errors,20.91seconds. The single fresh catalog10 Endurance TCP run passed34 checks, natural0. Strict recursive evaluation locked69 projects/1274 actual inputs,5 candidate leaves,13 runtime inputs,3 external build inputs and25 existence probes; all postchecks matched.

The actual source31 first impact hit42. While its172 continuation was pending, a single wire-valid49 carrying SpeedEpoch0 and IsKeepServerMoving=true was sent over the real socket at accepted Core649; the packet was rejected with InputRejected and the connection closed. Both fields make this a deliberately invalid request; the test does not identify which condition short-circuited first. The durable cast became cancelled/accepted_departure, preserving MP100→86 and the exact first impact. After accepted Core668, past due667, there was no second176 or RNG transaction and global recovery remained false. Same-Host login/selection then succeeded with no pending root or replay.

The probe observed exactly one rejected49 and one176 for this root. No clock, HP or seed was injected. This run observed a real hit; no live miss, death/540, or Practice six-skill matrix is claimed. The practice call is covered by source review of the same captured cancellation boundary, not an extra runtime scenario. No client renderer, shared contract, Store or resource change is included.

## Evidence and history

Natural build/tcp logs and actual exit files are preserved under validation/first, alongside BUILD_INPUTS and POST_READBACK. Three source-ready static drafts are retained; only FILES_REVISION3 was applied and run. Production and test inputs required zero runtime repairs. This final README is the sole post-validation documentation change.
