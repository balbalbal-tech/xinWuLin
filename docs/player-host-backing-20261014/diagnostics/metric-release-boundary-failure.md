# Incomplete regression: MetricTransaction Release

The script session71189 terminated with exit134. Release compiled with zero
warnings/errors. The log passes routes0..6, durable reopen, 10800 durable callback
frames and save-failure stages, then fails BoundaryTests.cs44. Debug previously
passed66572 assertions. This Release run is a failure, not partial acceptance.

The common assertion covers case1 invalid speed acknowledgment, case2 stop-keep
server-moving, case3 invalid walk epoch, case4 invalid Y mirror, and case5 truncated
walk. The log does not identify which case failed. No specific input is inferred.

Static ordering permits a race:
- MetricV1 RefuseMetricInput signals Peer.Close only. MetricRepeatedV1 has separate
  synchronous RetireMobileSelection behavior which this failing suite does not use.
- Peer.Close signals an asynchronous CloseLoop. It cancels Stop and closes Client.
- Run reader finally later locks Host gate, calls Unselect and removes the Peer.
- Client Connected=false observes transport closure, not completion of that server
  finally. The test polls one callback and immediately demands registry retirement.
- Poll authority does not inspect Peer.Stop, so that poll is not a finally barrier.
- The new sender validator does inspect Stop and cannot send on the cancelled Peer,
  even during a possible pre-finally interval. Lease retirement still belongs to
  Unselect and is ordered before registry retirement there.

This is a plausible existing test-observation race, not a proven explanation of
this execution. No production fix or weakened assertion has been applied. Suggested
next diagnostic retains the existing assertion and records the case, transport
reason, Stop state, exact lease identity/retired flag, registry liveness before and
after its poll, with observations under the Host gate. Further SDK execution waits
for parent scheduling; JSON currently owns it.

## Independently identified new production risk

The new v5 sample call uses a throwing sender validator, including Peer.Stop. If a
closing Peer still has an unretired receiver and unknown creature, an accepted
sample reaches that validation during the pre-finally interval and throws.
The actual MobileBootstrapLoop catches unexpected source failure by cancelling the
server token/stopping the listener. This is a distinct real new-entry risk; it is
not excused by the old assertion's asynchronous observation issue. A normal closed
Peer must be dropped without throwing while true identity/backing corruption must
remain exceptional. Ready has the same new validator and needs the bounded normal
close outcome too. Proposed and under review: retain every identity invariant,
make only an exact validated Peer.Stop cancellation return false, preserve throwing
rejection for explicit sender callers, and use false to skip sample/handle Ready.

## v10 execution, 22:21–22:22 UTC

New full Debug suite passed221 assertions/four groups, including the real periodic
loop closing-owner window and survivor Peer. The independently instrumented old
Metric Release suite then passed66572 assertions/11groups. For every case1..5,
both recorded observations showed client closed, Peer removed, Stop set, no held
scope/runtime/link, dead runtime and retired lease. Thus this diagnostic run did
not reproduce the earlier failure; it does not establish its exact input/cause or
prove that the old assertion is repaired. Its original assertion remains unchanged.
The new normal-close production correction and the old non-reproduced assertion
failure are recorded as separate findings. Both initial failure logs remain.
