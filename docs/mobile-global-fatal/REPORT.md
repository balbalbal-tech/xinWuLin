# Fatal mobile heartbeat closes every affected transport

2026-10-15. NEW host safety policy, not a claim about original GS disconnect behavior.

## Production change

ContinueMobileMetric already freezes the whole host after an unsupported/unknown source heartbeat. Previously it entered recovery on every peer but closed only the faulting peer; other clients could remain InMap and locally predict indefinitely. The fatal loop now calls Close on every peer after EnterRecoveryMode. Existing EOF handling retires client scopes and prediction. No correction49/64, retry, actor mutation, or persistence operation is added by this loop. Existing faulting-runtime retirement remains intact. An internal nullable test observer sits at the actual ContinueMobileMetric entry; production leaves it null.

The exact preimage is the frozen metric-queued-suffix-binding-next overlay, SHA256 011fc6a84bc91f893c5d8b8d23a34483f324e4b28930e8d0e99b5e6f074379ba. No Bootstrap/diagnostics/typed-region code was rolled back or modified. The isolated test source is copied from that suffix batch's complete passing Host source.

## Actual two-peer validation

Driver41588 naturally exited0. Debug build:0 warnings,0 errors. Actual TCP fixture:31 assertions passed.

Two production MobileBootstrapClient facades register, create/select characters and enter the actual Host map. A healthy tick observes actual player heartbeat visitation order. The earlier visited facade calls real RequestRepeatedPath; an input fence establishes receipt before injection and its original local operation is still moving at the fault boundary. At the later player's real Continue entry the fixture reflects the existing private WriteCurrent method to mark the actual held root's non-bridged +d2 byte Unknown. It verifies the byte is Unknown and lets the real source heartbeat read it. LastFailure must contain Unknown held field +d2. The hook never throws an artificial failure or directly sets a latch.

After this fault the fixture sends no further walk47, stop49 or Ping. Both actual connections independently close; both facades pump to Disconnected. Both runtime handles are revoked, old ordinary/remote registries become inactive, Presentation empties, and movement/ordinary/remote/HeroAttribute references clear. The preserved repeated-path state is retired, ActiveOperation null and Motion.Moving false. Calling Advance/TryComplete on the old operation changes nothing and produces no actions. Both disconnected facades reject new walk/stop requests. The unpublished recovery latch remains sticky.

The test uses a controlled TimeProvider and the existing real PollMobileBootstrapOnce seam; no timer is substituted in the production client (the client clock remains constant so keepalive expiry cannot cause the result). This validates production network facade retirement; renderer hide/free follows the existing BusinessMain/AdventureView path documented in mobile-refusal-lifecycle-study, not a fresh graphical Godot run.

Initial driver68319 compiled cleanly but exited134 because fixture cleanup did not handle the expected ordinary_unpublished_snapshot_shutdown rejection from DisposeAsync after fatal world state. That failed run is retained in the working evidence, not counted as passed. The final fixture catches only that exact shutdown exception when the host recovery latch is already set. Production code was unchanged between these runs. This task did not run a separate pre-fix executable.
