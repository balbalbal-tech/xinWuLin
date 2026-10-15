# Canonical Creature server v2: static/API review

Status: PASS_STATIC_BOUNDED; runtime execution and final build/PDB closure pending.

Input: canonical-creature-ordinary-candidate/review-server-v2/MANIFEST.json
SHA256 6f931240cd32535e0c07c42f90180f3fa72c9496e3b47aa3de701ec23f7b3496.
Seven source/test files and twelve frozen dependency files were independently checked against their pins. Only stable snapshots were used for the conclusion.

## Findings

One v1 issue was identified: checking age only against creation time allowed age1000 followed by500 after a clock rollback. V2 closes it with a TimeSpan high-water mark committed after complete body construction; failed/reversed attempts do not move it. Successful construction followed by enqueue drop retains the observation and does not imply delivery. Tests cover1000→500 rejection→1500 recovery, equal times, sub-millisecond reversal and uint boundary.

No remaining static/API blocker was identified in this bounded chain:
- One Host-owned canonical Creature survives observer leave/reselection. Capacity remains one concurrent selected Player. Serial A→B→A tests distinguish server identity retention from new client creation identity.
- All49 properties have explicit NEW named policy/resource inputs; output-array allocation is not used as initialization evidence. Source configuration identity is pinned, including exact display hash. Six opaque zero values are restricted-profile policy, not original defaults.
- Health updates check live identity, expected revision and ranges before replacing one immutable resource record. HP0 and dead derive from the same captured resource snapshot. Revision changes do not emit82/84/85.
- Existing deferred Ready membership and exact Player lease checks remain. Creature emission uses an accepted source sample only for a current unknown receiver. Age-domain refusal closes that receiver and returns without throwing through the shared heartbeat loop.
- A distinct audience, authentication mode and save marker preserve older profiles; canonical profile disables47/49/57 and56 rather than advertising unsupported movement. Production CLI passes the selected audience to save admission.
- Explicit object retirement removes its subject and sends83 to qualified known recipients. It does not reconstruct the Creature or attach its lifetime to a Peer. Dispose denies the new capture/update APIs.

## Test-plan and evidence limits

The frozen test source exercises real TCP authentication/selection/45/discovery through the production facade and ordinary registry, all49 wire fields, no-refresh-after-health-update, concurrent admission rejection, serial observers, residual18 unready visits, stale sender, explicit83, age refusal isolation and exact Stop-before-Unselect sample handling. Pure tests check immutable observations and invalid transaction prefixes.

Its TestClock deliberately supplies an inert timer; accepted visits invoke the real production PollMobileBootstrapOnce/Breathe seam under controlled time. This is not evidence that a real PeriodicTimer callback was executed. No SDK or product tests were run by this reviewer. Dynamic results, negative controls and final artifact identity still require review.

Peer.Enqueue remains void and may drop during Stop/recovery/revocation/capacity transitions. CreatureKnown records the existing attempted-admission behavior after normal return, not delivery acknowledgement; writer ticket fences remain authoritative. Rendering evidence belongs to the separate client/engine scope. Raw weapon3035 preservation does not prove weapon rendering, nor do these server tests prove an HP bar. Original server defaults, native occupancy, combat, persistent NPC state and live HP-update scheduling remain outside scope.
