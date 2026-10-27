# Quest 1201 independent final persistence / authority review

## Result

49/49 independent executable checks pass on Linux .NET 8, with zero compiler warnings or errors. Seven additional source-order checks pass. The frozen source hashes are in `snapshot-pins.json`; the run output is `results/tests-final.json`.

This supersedes the earlier 26-check baseline for these exact source versions. The earlier failing Unicode test is retained in the previous review directory and is not rewritten as a historical pass.

## Confirmed fix

The outer aggregate inventory now uses a custom JSON converter with `StringComparer.Ordinal`, matching the inner model. Canonically equivalent but ordinal-distinct keys `é` and `e\u0301` remain separate. Independent create/update/history verification and cross-culture reopen checks pass under invariant, en-US and tr-TR cultures. Quantity and hash identities remain intact.

## Actual executable coverage

- Fresh-only saves reject old or nonempty profiles without importing or deleting them.
- One live lease, inventory/checkpoint CAS, and a real two-thread competing commit permit exactly one publication.
- Accept → source-bound condition dialogue acknowledgment → Submit yields exactly 70 XP once; reopen preserves the receipt chain.
- Seven injected filesystem I/O faults latch the store, suppress success acknowledgment, and require reopen. Recovery selects only a fully published state.
- Forged initial XP, source-policy mutation, rehashed nonfresh genesis, latest aggregate corruption, foreign files, and symlink roots are rejected.
- Invalid nonce followed by Cancel cannot subsequently complete; reissuing a dialogue retires the prior delivery; a wrong final-page index consumes the valid nonce; a direct client Talk intent is forbidden.
- Disconnect and epoch change invalidate delivery. Receipt and XP state remain unchanged for rejected interactions.
- Worst-case escaped Unicode inventory snapshots remain within the 16 MiB model limit and the separate 24 MiB aggregate limit. No production limit was relaxed by these tests.

## Windows boundary

The backend is explicitly `Windows-NTFS-process-crash-v1`, not a power-loss guarantee. Source review confirms canonical local drive paths, fixed-drive check before child/ancestor attribute I/O, NTFS requirement, reparse-point rejection, and MoveFileExW WRITE_THROUGH only, without overwrite or copy flags. Windows lexical rules were exercised as pure functions on Linux.

Actual Windows execution, Windows crash recovery, filesystem locking and Windows GUI behavior remain NOT_RUN. Source checks and Linux tests are not substitutes for those results.

## Recovery and scope limitations

Open validates the commit chain and latest authoritative aggregate; explicit `VerifyHistoryBytes` additionally verifies historical snapshot bytes. A historical snapshot corruption experiment confirms this distinction.

Ordinary repeated network requests are fail-closed rather than promised idempotent success replies. A committed operation followed by a transport failure must be reconciled by reading the current authenticated snapshot, not by granting another reward.

Only the separately authorized NEW quest 1201 policy is covered. This does not prove recovered original server eligibility/reward rules, all other quests, actual Godot interaction, or GPU presentation.

## Reproduction

Build `IndependentReview.csproj` with an existing .NET 8 SDK and the supplied offline `NuGet.Config`. Run the resulting IndependentReview.dll with two arguments: a new empty absolute fixture directory, then the absolute `snapshot/policy.json` path. The tests create synthetic isolated save data. Do not point them at a user's save directory.

No implementation source was edited by this review. No game engine, public listener, original executable, or user's computer was used.
