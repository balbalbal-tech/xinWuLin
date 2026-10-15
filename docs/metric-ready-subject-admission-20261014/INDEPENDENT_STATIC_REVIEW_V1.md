# Ready-deferred Metric subject admission: static review

PASS_STATIC_API, execution pending. No SDK/Git or frozen133 changes by reviewer.

Frozen input `mobile-ready-subject-admission-candidate/review-snapshot-v1/MANIFEST.json` SHA256 b099045a7ca5789ad676efa40556997b382e162fc5064e5773dcd3a956929ac8: three lengths/hashes independently match. PLAN.md SHA256 ff8b462f8a5788a0ed47ecc13f042cc98d428c838c92f270f37f21945d830614. Compared the entire sole production change against frozen133 MobileBootstrap preimage052956cce2aa3d045dada764a7345075b117bb8d9630c076f7bd80b9625f90bb; read complete new test source/project.

## Static cause

Existing sampler TryDetachReceiver changes activation19 to18, without resetting cursor. Visit gates on nonzero activation, not receiver presence, and still invokes every subject's update. Frozen133 registers each Metric subject at selection. Therefore a leave/reselect can admit an unready replacement into the residual18-visit window and reach ContinueMobileMetric/SaveMobileMetric before45. This is a proven control-flow possibility; baseline execution is still pending.

## Production change

Only MobileBootstrap.cs changes. Metric selection retains normal prepared/published root, canonical Player and exact lease plus Subject reference; it postpones sampler insertion until actual45. Idle admission remains unchanged. This is an explicit NEW adapter admission policy, not a recovered full native Ready/occupancy event.

Ready validates the exact lease, successfully appends its own subject, records local ownership only after success, then revalidates lease/Stop after the default-null test seam before receiver attachment. If current Peer is closing, the normal false result returns through finally. Attach success records ReceiverIndex and Ready as the membership commit. Finally removes only this invocation's successfully added exact subject when no commit occurred. Add refusal does not authorize deleting an existing subject; attach refusal does not remove a competing receiver. Post-commit sending stays outside this compensation and follows normal lifecycle retirement.

Existing RetireMobileSelection removes by exact Subject object, so pending retirement's absent-subject result cannot delete another member. Duplicate45 exits before adding. Host gate prevents ordinary asynchronous selection/close finally from interleaving membership mutation; off-gate Stop cancellation is explicitly rechecked. Source activation/cursor algorithms are untouched. Compensation is membership cleanup, not fabricated restoration of source activation history.

## Test plan/source review

- Same test source on frozen133 baseline and fixed tree, both Metric profiles: real TCP Ready/leave/reselect, verify actual activation18 with no receiver, then18 controlled real Breathe visits. Baseline requires18 Player heartbeat/save increments; fixed requires zero Player heartbeat/resource/root/save changes while the static subject receives18 visits. Prepared Player/lease remain the same across Ready.
- Actual45 adds subject then receiver, next real visit advances once. Two duplicate45 packets followed by a same-stream JSON Ping fence test no new membership, output or cursor reset.
- Pending same-character reselection and disconnect verify exact old lifetime retirement with static subject preserved.
- Synthetic capacity subjects are explicitly test-owned, never ticked and never described as configured NPCs. Add refusal must preserve the full prior list, cursor, activation and receivers; invariant failure remains observable at Host join.
- After-add receiver conflict, precise-current Stop and injected IOException target the precommit interval. Assertions check only the new subject is removed, no actor output/Ready/receiver identity commits, competitor survives, and source cursor/activation is not reset. Competitor cleanup uses ordinary detach19->18. Cancellation tasks are observed outside the Host gate.
- Proposed compiled negatives target eager add, omitted cleanup, omitted post-hook Stop check and duplicateReady bypass. They must fail designated assertions after successful compilation, then restore exact source and rerun.

No static blocker found. Actual baseline causality, regression preservation and final binary/input closure remain required before final acceptance. No new multiplayer pool, full82 body, asset completion, task load, checker scheduling or combat synchronization is claimed.
