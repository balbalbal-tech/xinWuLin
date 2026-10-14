# Metric Player backing and Host link lease: consolidated static review

Status: PASS_STATIC_API for frozen review-snapshot-v11. This does not replace final SDK/test/negative-control/PDB-closure review. Reviewer ran no SDK and made no production changes.

Authority: `player-host-backing-candidate/review-snapshot-v11/MANIFEST.json` SHA256 c2e77c44db7a6641bc40ac79e4c37e008a1c2d1eb1bc82ce86cd00ac80b30dc5, eleven files. Independently verified hashes/lengths; the previous ten source/project/test files are unchanged from v10. V10 production is byte-identical to v8; v9/v10 affect only controlled cancellation tests. Existing source preimages were checked against retained official receipts; Idle AdditionalTests and Metric BoundaryTests changes were compared with fixed746 official contents.

## Source/API scope

Metric runtime uses the existing actual Entry.Player object and exact player/root pool membership. A finite 0x92e90 backing with per-byte known flags preserves unknown state; allocation's physical zero bytes are not source facts. Pool-index stores at0c/5f60/5fb8 and root association178/180 are explicit NEW admission mappings. Read widths/ranges, unknown bytes and retired owners fail closed. Opaque addresses identify this actual lifetime and are never recycled. This is not full native Player construction/reset/load.

Metric getters read the same canonical backing, including existing finite metric-policy observations. Known-byte count is maintained on actual bit transitions and resets on retirement. Idle keeps its old projection; its separate legacyFlags8721C reflection-compatible field is never used by Metric getters. Cross-mode tests preserve that boundary.

Source-domain link2fc stays unknown until registration. Host registration binds actual Host, Peer, Selection, runtime, Player object/address, character/selection/slot generations and bounded link0..1799. Long Peer IDs remain separate. Signed range guards reject invalid links before unsigned conversion or table access. The earlier cast-based checked-overflow issue was exposed by execution and corrected; initial static review had missed its exception-contract difference.

Prepare -> register -> Publish ordering is explicit. Registration/preparation reentry is refused. Admission failures revoke leases and retire prepared runtime. Normal leave, direct Metric failure and shutdown fallback revoke before disposal/reuse. Old leases cannot address a new Peer after numeric link reuse. Validation and enqueue use the same Host gate; existing exact actor-ticket/selection writer authorization remains. The internal sender adds no timer, checker, producer or packet permission, and its normal return is not delivery acknowledgment.

Ready uses the registered source link for Metric profiles, with all exact identity checks retained and only Ready status temporarily relaxed. Sample routing resolves current receiver identity and checks source link plus exact lease before existing SendMobile. Idle/static routing remains unchanged. This claim depends on existing synchronous Visit under the Host gate; it is not authority for deferred old sample replay.

## Cancellation-window correction

Follow-up review found Stop cancellation can precede Run finally/Unselect. A strict throwing sender check inside a sample callback could therefore promote ordinary peer closure to MobileTickLoop's global failure path. V8 preserves all Host/Peer/table/selection/generation/backing invariants as exceptions, then returns false only for an exactly current Peer whose Stop is cancelled. Ready and sample callbacks consume that ordinary lifecycle result; trusted capture/send wrapper still rejects it. Non-Stop identity corruption is not swallowed. Later cancellation remains governed by existing enqueue/writer gates.

The default-null internal sample seam has no network/configuration surface. Tests use actual production PeriodicTimer sampling under the Host gate, not reflected sample invocation or manual Poll. They prove ready/unknown-creature/current-lease facts before cancelling off-gate while Unselect is blocked. V9 waits only for the Stop flag inside the gate and observes cancellation task completion after release, including exception cleanup. V10 waits for loop completion or a subsequent accepted frame before checking server cancellation, eliminating an observation race in the negative-control target. Precise failure marker is emitted only when the server token is actually cancelled. These controlled test changes preserve the original assertions and do not add arbitrary sleeps.

## Legacy test-boundary diagnosis

An earlier unchanged MetricTransaction Release assertion failed after client disconnection; its shared text did not identify cases1..5. A later labelled diagnostic passed all five cases and did not reproduce that failure. Its cause remains unproven.

A separate single bounded CloseRetirementBarrier diagnostic uses real authenticated TCP/selection/Ready, then holds the Host gate and invokes actual Peer.Close. The retained result reports PROVED with6 assertions: client Connected=false and Stop=true while runtime/lease/Peer remain live; the original single Poll still does not retire them; releasing the gate permits actual Unselect/Peer removal and retirement. No direct Stop/runtime mutation substitutes for that diagnostic. This establishes that client closure is not a Host-retirement barrier; it does not prove the earlier individual failure was caused by that schedule.

V11 changes only the old test boundary: capture the actual lease before invalid input, retain immediate client-close assertion and original one Poll, then use existing bounded Until to require runtime dead, lease retired, scope cleared and Peer removed under the Host gate. Original retirement and reconnect assertions remain. There is no production semantic change or fixed sleep.

## Acceptance limits

Static/API review has no remaining bounded blocker. Actual long-Peer Ready/sampling, periodic cancellation windows, ordinary regressions, five compiled negative controls and restored dual-configuration binaries require their own final evidence review. In particular, intermediate successful runs do not certify final artifacts. No native constructor/load/checker scheduling, Task3097 save migration, original GS sync cadence, combat HP, new wire protocol, Windows execution or Git publication is asserted here.
