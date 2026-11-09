# Explicit queued guide Begin / ACK / Cancel

## Delivered capability

The existing authenticated queued handoff now supports explicit Begin1267/1268/1269, page acknowledgement, and Cancel using its original GameConnection, receive lease, Pump and globally correlated pending request. No second stream reader or fabricated guide exchange is added. No scene or default Main invokes these methods automatically. Accept/Visit/Submit/Restore integration is not added by this slice.

Begin is **not readonly**: the existing server can create durable reviewed-guide Genesis when its actual level, contact, owner and root prerequisites hold. This change leaves all existing server authorization and store transactions unchanged. It does not accept a quest, grant a reward, bypass prerequisites, or operate a user's real save in the fixture.

Pending records carry the exact guide operation. Replies must match protocol/nonce/request, allowed action result and monotonic root; source page counts and text-byte SHA256 are checked. This hash check establishes consistency of the server-supplied text, not independent original-source provenance. ACK can only be constructed from the private copied pages from this owner's successful Begin and an exactly issued current snapshot. Caller mutation of the returned page array cannot change the ACK source. Begin/Cancel, Inspect and Movement.Read retire the old page source; rejected guide actions clear it. Copied/stale observations and missing page indices are refused locally without sending.

Cancel rejection is not treated as success: the connection and page capability retire. OutcomeUnknown yields a dedicated non-definitive exception and retires the connection without retry. Only that exact new exception was added to the existing known-protocol rejection filter, not arbitrary IO exceptions. Failure completes pending TCS in finally even if connection disposal throws; Dispose finally releases cancellation registration and deadline as well.

## Actual evidence: 60 checks, seven TLS sessions

Final `runtime-r4.log` runs the existing successful console-stage03 target with the unchanged guard. This is independent of the interrupted Godot client-scene target; it contains no scene code, Godot double, native UI or rewritten scene test. The interrupted native stage and uncommitted scene candidate were not executed or published.

The fixture performs real earlier task1207 acceptance/dialogue/submission, earns70 EXP, spends30 to reach level3, and uses authoritative movement to the real1267 NPC. It stops the old setup before first1267 Begin. After real credential authentication, selected-character authorization and unified route admission:

- Normal traffic uses the actual service: Begin creates Genesis and returns four original source pages; all four ordered ACKs succeed; Cancel succeeds; the stored quest list stays empty and experience unchanged (no Accept/reward).
- A caller-mutated reply array does not alter the private ACK payload.
- Cancel invalidates pages. New Begin works on the live owner. Movement.Read invalidates pages; another Begin legitimately reopens. Inspect also invalidates pages.
- Actual1268/1269 requests remain rejected while their prerequisites are unmet. This is not a successful1268/1269 quest-completion claim.
- Six additional sessions authenticate/select via the real server. Negative-only TLS reply mutation injects wrong nonce, request ID, OutcomeUnknown, page text hash, and Cancel rejection; owner-loss uses the actual active predicate. Each retires the receiver and old capability. These injections are labelled adversarial protocol checks, not successful business operations.

The normal route/service is not replaced by a fake exchange. Test setup uses isolated synthetic identity/save data, not production credentials. The existing borrowed fixture uses a certificate-pin callback for its isolated TLS transport; this does not modify or validate the unfinished production client-scene TLS policy.

## Results and preserved failures

r4 exited0,60/60,37.12s, group769620KiB/process587288KiB; original120s/1024MiB-group/768MiB-process guard reported no bounded failure. The same shared lock and2.25GiB preflight were used. 66 explicit Compile-input hashes are captured before and after; this inventory does not enumerate every transitive ProjectReference or prebuilt Host assembly. Three new runtime roots total4840749 bytes; source/snapshot/evidence additions remain within the approved estimated6MiB incremental budget. No old logs/saves were removed.

Initial run failed compilation only: fixture used the wrong Genesis record member and a nonexistent generic quest phase. It never executed runtime. r2 then passed the real business flow and nonce/id checks but stopped on the newly introduced OutcomeUnknown exception escaping the old Pump rejection filter. Its exact source/hash/log remains. The narrow production filter correction made r3 pass55 checks. Final r4 retains those cases, adds the two later-guide prerequisite cases and movement/page retirement checks, and exercises the final Dispose code. Injected Dispose-throw behavior itself is not separately tested; the finally guarantee is source-reviewed.

`prepare.py` preserves old console Program/project/manifest before constructing this independent protocol closure. `tests/RebindQueuedHandoff/run.sh` supplies the same original toolchain/build/runner path with a new fresh root. No full Client rebuild, scene retry, test-model switch, increased RSS/time limit, or process split was used.

Only the two queued transport production files and this test/evidence set belong to the commit. The unrelated unvalidated client-scene, its config/tscn, root IsRetired accessor and its resource-stop evidence remain uncommitted and are excluded.
