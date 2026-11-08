# Opt-in manual-level unified wire

This slice resumes the pre-existing Level wire work on schema18. A separate
63156 join and v2 identity explicitly negotiate task, movement and manual-level
handlers under the same map lease and receive gate. The v1 default is unchanged.
Level requests cannot supply XP, cost, target level, position or elapsed time.
Prepare/Confirm uses a server-issued random intent and exact root CAS; task or
movement requests cancel pending Level authority. Rejected wrong confirmation
also cancels the pending capability. Uncertain commit results retire the owner
and are never automatically retried. Handshake failure disposes all handlers.

The client serializes Level requests with its existing task/movement gate and
rejects stale queued observations locally. Confirmation requires the immediately
preceding Prepared observation. The service remains backed by the existing
source cost/experience rules; no temporary progression rule is added.

Validation uses actual selected directory/TLS/map ownership, alongside the
unchanged v1 task/movement suite. Added checks cover insufficient earned XP,
confirmation without preparation, cancelled requests, stale queued observations,
strict request round-trip, prohibited XP fields and exact cold persisted bytes.
This is a protocol/negative-boundary slice, not a claim of positive wire upgrade
coverage, a user-facing cost confirmation UI, a full Host/client build or default
rollout. Positive earned-XP Prepare/Confirm and truthful cost UI remain follow-up
work. The separately committed authority fixture already covers legitimate
original 1207 XP and source-cost upgrades at the server-service layer only.

Run with the existing shared runtime lock and unchanged guard: 120 seconds,
1024 MiB aggregate RSS, 768 MiB per process. The script records the executed
fresh local root. Choose a new runtime directory for a repeat; runtime state is
excluded from Git (it contains test credentials and access tokens).

2026-11-08 result: 489 actual-source profile/TLS checks passed, exit 0,
25.33 seconds; peak group RSS 748888 KiB, single process 562912 KiB.
No guard trigger and no compilation warning/error. Evidence is retained.

Replay/nonce follow-up: 551 checks passed in 26.59 seconds, exit 0, no guard
trigger (group 765180 KiB, single process 581176 KiB). Two actual Level-channel
attacks now verify owner retirement and exact cold bytes: a previously used
request ID and a task-handler nonce supplied to Level. The original v1 movement
nonce attack remains covered separately. This does not add positive XP coverage.
