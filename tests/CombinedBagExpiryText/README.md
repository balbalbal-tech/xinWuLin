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
