# Actual bag controller confirmation prompt regression

Baseline: 41043d3fa8677d81e5fd4252a51b9c0369742fe9, not the older f632 exact closure.
The fixture compiles the complete Shared project (255 source files, 12 resources/content entries) and actual NewCombinedBagController and NewCombinedSelectedClient core production files. Public JoinAsync receives a controllable clock. FrameStream supplies canonical synthetic frames through the actual FrameCodec and records outgoing bytes. No private-constructor reflection, fake client/controller, Host authentication, real server persistence, native UI or scene acceptance is claimed.

The original NEW state/authority rules are unchanged. The candidate only replaces a stale request-to-confirm message after confirmation becomes unavailable with a request to verify again. Unknown outcomes and retired sessions keep higher priority. No ticket, instance, generation or wire rule changes.

Baseline execution under an explicitly NEW budget: 180 seconds, 2048 MiB group, 1536 MiB process; existing run_bounded.py and shared lock. Disk preflight 2.25 GiB, early-stop 2.125 GiB, total output budget 128 MiB. Offline restore and complete build passed; five assertions passed then expired_prompt_requests_new_verification failed. Elapsed 8.04 seconds, group peak668824 KiB/process532692 KiB, bounded_failure null. This is a real assertion failure, not a guard failure. Evidence: cloud workspace equipment-expiry-validation-20261109/complete.txt, its result JSON and disk.json.

Artifacts were isolated using SDK UseArtifactsOutput and ArtifactsPath; the old snapshot-tree Shared DLL retains SHA256 a0585dee4719427c2f2c7c151bf4ca69076b5e4d450a51d1af9a6f64fd1feb12.

Baseline disk fell from 2419605504 to 2403905536 bytes, below the required next-start threshold, so the original run stopped without a retry or a relaxed threshold.

## Candidate validation, 2026-11-09

After separately authorized removal of an unused installer restored disk headroom, the unchanged guard, shared runtime lock and resource budget were used for one candidate rerun. Offline restore and incremental build of the actual project references passed with zero warnings/errors; existing isolated Shared artifacts were reused. All 14 component assertions passed, including the exact expiry boundary, no send/state mutation on expiration, a fresh prepare restoring confirmation, and unknown-outcome priority after disposal.

- Exit 0; bounded_failure null; 3.51 seconds.
- Peak group RSS 285848 KiB; peak process RSS 149376 KiB.
- Disk before/minimum/after: 2504654848 bytes, above the unchanged 2.25 GiB preflight and 2.125 GiB stop thresholds.
- Current run and original failing baseline logs are retained under evidence/.

This is a text-only controller fix, not a change to tickets, authority, persistence, protocol, or temporary NEW rules. These component results do not claim authenticated Host, native scene, full online acceptance, or a clean full-client build.


## Close/reopen prompt lifecycle, 2026-11-09

The same actual controller is opened and closed by `NewCombinedSourceBagView`. A prepared action followed by successful Close/Cancel previously retained the old “please confirm” status on reopening even though the ticket was gone and the claim action was enabled. An expired ticket followed by close/reopen had the same stale text. The component reproduced the first failure at `cancelled_reopen_does_not_request_confirmation` on baseline 1ddb3a6d3; the original 14 expiry assertions remained intact and passed before the new failure.

The minimal fix restores the initial neutral status only when opening a closed, non-busy controller with no pending action or confirmable ticket. Repeated Open with a live ticket retains its confirmation prompt. Session retirement and unknown-outcome text still have priority. No cancel, prepare, confirm, wire, lifetime, item or authority logic changes.

All 26 component assertions passed with the same unchanged resource guard and shared lock. New coverage includes close/cancel and reopen, stale pre-close display rejection without send or root mutation, preparing a new ticket, expiry then close/reopen without additional wire messages, repeated Open with a valid ticket, and retired-session priority.

- Baseline reproduction: ordinary assertion failure, bounded_failure null, 8.53 seconds; logs in evidence/lifecycle-baseline-1ddb/.
- Candidate: exit 0, bounded_failure null, 4.01 seconds; peak group 300916 KiB/process 161704 KiB; logs in evidence/lifecycle-fixed/.
- Candidate disk before/minimum/after: 2495111168 / 2484350976 / 2494779392 bytes. Shared-filesystem usage briefly changed by about 10.3 MiB, above the preliminary <1 MiB estimate but within the unchanged 128 MiB guard budget and above the original preflight/stop/reserve limits. No limit was relaxed.
- Offline restore and incremental build passed with zero warnings/errors. This does not replace the separately blocked full Client build or establish Host, native UI, rendered-screen or online acceptance.


## Pending Prepare reply across close/reopen, 2026-11-09

A controllable asynchronous FrameStream pauses the real client's Prepared response after its Prepare request is written. Busy correctly prevents another exchange while that response is pending, but closing then reopening the panel made the old code's `!open` test false again. The baseline 8d6cac740 reproduced this at `closed_epoch_prepare_not_adopted_after_reopen`: all prior 26 assertions plus three busy/close checks passed first. This is a normal assertion failure, not a budget or build failure.

The controller now captures its version when starting Prepare and compares it after the awaited result. A closed or changed panel generation follows the already-existing Cancel path and does not adopt the retired action. Already-completed preparation followed by repeated Open still retains its live prompt. Client protocol, server, transaction, nonce and persistence code remain unchanged. The existing Cancel failure/exception handling remains unchanged; this fixture verifies an acknowledged Cancel, not an additional Cancel-failure scenario or automatic successful retirement on an unknown result.

All original 26 checks and nine asynchronous lifecycle checks passed (35 total). The latter verify busy gating, no second request while waiting, retirement on the late response, unchanged owned root, exactly Prepare then Cancel on the synthetic wire, rejection of the old display, and a fresh Prepare in the new panel generation. No native UI or authenticated Host claim is made.

- Baseline reproduction: exit -6, bounded_failure null, 8.29 seconds, group/process peaks 678672/543256 KiB; evidence/async-baseline-8d6c/.
- Fixed candidate: exit 0, bounded_failure null, 3.76 seconds, group/process peaks 299856/160936 KiB; evidence/async-fixed/.
- Fixed disk before/minimum/after: 2458763264 bytes. The unchanged 180-second/2048-MiB-group/1536-MiB-process guard, shared lock, 2.25-GiB preflight, 2.125-GiB early stop and 128-MiB output budget were used.
- Offline restore and incremental build passed with zero warnings/errors. The separate full Client OOM and unknown-budget CombatTestNpc work remain outside this validation.


## Late-ticket cancellation fault contracts, 2026-11-09

This test-only follow-up supplements the preceding successful-Cancel coverage; no production source or protocol changed. The original 35 checks remain and four synthetic peer faults add nine checks each, for 71 passing assertions total. Each case pauses the Prepared response, closes and reopens the real controller, then lets the late response enter the existing Cancel path:

| Cancel outcome | Existing client contract observed | Visible safety state |
| --- | --- | --- |
| Rejected reply | NeedsResync; State null; not forced closed; OutcomeUnknown false | Session invalid; all write actions disabled |
| OutcomeUnknown reply | NeedsResync; State null; closed; OutcomeUnknown true | Outcome unknown; all write actions disabled |
| EOF after Cancel send | Existing frame-read exception enters Failed(false); State null; NeedsResync and closed; OutcomeUnknown false | Session invalid; all write actions disabled |
| IOException after Cancel send | Same Failed(false) contract; exactly one injected read exception | Session invalid; all write actions disabled |

All four return false from the obsolete Prepare without adopting a pending action, do not claim successful cancellation, preserve their failure indication after another close/reopen, reject both stale and fresh display requests, and transmit exactly one Prepare and one Cancel with no Confirm or retry. The tests distinguish the Cancel return-false path from the thrown read-failure path and do not reinterpret Cancel failure as a completed item transaction. The peer is synthetic; no real server transaction or network fault is performed.

The unchanged resource guard and shared lock were used once. Offline restore and incremental build had zero warnings/errors. Result: exit 0, bounded_failure null, 8.29 seconds, peak group 673416 KiB/process 537340 KiB. Disk before/minimum/after: 2458357760 / 2458349568 / 2458349568 bytes, within the unchanged preflight, stop and output limits. Exact logs are in evidence/cancel-faults/. These results do not constitute native UI, full Client, authenticated Host or end-to-end acceptance.
