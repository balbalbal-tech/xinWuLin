# Observed prepared-strike v2 client: bounded validation and remaining acceptance

Date: 2026-11-11
Status: development source batch; default activation remains off; full Client and player acceptance are incomplete.

## Scope and base

The production change is exactly six client sources: two additions and four modifications. It introduces the explicit schema14 option `--configured-world-observed-prepared-strike NEW-configured-observed-prepared-ordinary-strike-v2`, normal/lobby Join propagation, reply dispatch, Tick and keyboard entry, a typed owner-bound state, observed binary sending, and shared ordinary-attack reservation gates.

- Add `client/Business/NewObservedPreparedStrikeClientState.cs`.
- Add `client/Business/New_ConfiguredWorldMain.ObservedPreparedStrike.cs`.
- Modify `client/Business/New_ConfiguredWorldLaunchOptions.cs`.
- Modify `client/Business/New_ConfiguredWorldMain.cs`.
- Modify `client/Business/New_ConfiguredWorldMain.Lobby.cs`.
- Modify `client/Business/New_ConfiguredWorldMain.All31.cs`.

No Host, Shared, Store, project file, default launcher/BAT, or other lane source is changed. The existing Godot Client project includes these sources through its default Compile set. The required Shared types, observed sender, ordinary life/pose code and schema14 Host route already exist in the repository.

Source review began at `1a1a5d288a5a1f890e02173223e33e868efef794`. Publication compatibility was checked at [main `5c5b14b3`](https://github.com/balbalbal-tech/xinWuLin/commit/5c5b14b3d8f121d27771f29bc60a0ef132eb7ffe): the four modified targets still have their expected base blobs, and the two additions are absent. The two commits after `c15546a3` are documentation-only. The full seven-commit interval from the source-review base also includes equipment, Manual and Host fixes; those changes must be retained, not replaced by a historical checkout.

## Behavior and temporary-rule boundary

T selects the current real target, 2 requests preparation, and 3 requests cancellation. The v2 option excludes the old v1 prepared mode and requires matching ordinary-life, pose, reaction and owner identities. It does not enable schema22/23.

The preparation duration is the existing NEW 300ms rule with zero additional resource accounting. Settlement still uses the existing ordinary attack authority and its 750ms cooldown. Preparation acknowledgement is not a damage commitment: later pose, target, range, cooldown or authority checks may reject settlement. This batch does not restore original player-skill learning, levels, MP/qi cost, charge/recovery rules, the original skill bar or original701. A cancellation response is not proof of original resource or cooldown refunds.

The response deadline is 30000ms of processing time. Receive checks it before accepting an Open or terminal response; input checks it before reserving or mutating; the sender checks it before resetting the wait and after asynchronous completion. Preparing acknowledgements do not reset the preparation wait. A timely Cancel starts its own response window. Expiry means the result is unconfirmed and retires the connection through the existing failure path. It does not mean the server did nothing, and it does not trigger an automatic replay.

A same-owner, same-life terminal response can be processed after death while new actions remain forbidden. New life, connection, map, epoch or combat-instance identities cannot inherit the previous operation. Cancellation before the Prepare acknowledgement sends nothing and says so. Synchronous send failure diagnostics are retained rather than overwritten by progress text.

## Completed bounded evidence

1. The complete real launch-options parser and new typed client state were compiled with the real current Shared project and exercised successfully: 196 emitted checks, including repeated setup checks, with 116 distinct check names. Coverage includes opt-in and mutually exclusive launch modes, exact Join dependencies, wire envelopes/codecs, owner identity, request sequencing, terminal deduplication, and Unknown locks. This is a pure-component result.
2. Eight byte-exact members from the new Main partial were compiled and exercised successfully: 46 checks with 46 distinct names. They cover Join, owner lookup, Tick, deadline rejection, Receive, retirement, Send and the keyboard handler. Cases include 29999/30000ms boundaries, Receive-before-Tick and Tick-before-Receive, synchronous send failures, delayed completion, death-before-terminal, and legacy Busy gating.
3. Both bounded runtime batches completed with zero exit codes for their separate loaded-identity and test processes. Their source/build/result correspondence was independently reviewed and accepted. The excerpt result is no longer pending independent review.
4. All six proposed production files were checked against their expected byte counts, SHA-256 values and Git blob identities. The four modified-file diffs remain limited to this feature's hooks and gates.

The excerpt suite uses explicit world/life, clock, input/UI, All31 consumer, connection/write and graceful-callback doubles. It does not run an actual Godot Main instance or the real All31 consumer. Its success does not establish real socket ordering, the real graceful barrier, authoritative HP import, or the complete Main composition.

The Main/Lobby/All31 integration changes remain statically reviewed. The new partial's surrounding declarations/property and its composition with the complete Client were not compiled as the actual Client by these two batches. Existing failures or successful tests of other source batches are not evidence that this complete Client passes.

## Publication and minimum remaining validation

This evidence supports retaining the six-source feature as an explicit, default-off development batch. It does not support a playable-release, full-Client-build or end-to-end acceptance claim. This note accompanies the development batch and adds no test source, private runner, raw receipt or launcher change to the six-source scope.

Immediately before a repository write, recheck the current head, four base blobs, two additions' absence, dependency identities and final six-file hashes. If a target or dependency changed, inspect/rebase the affected narrow hunks and revalidate them. After writing, verify the selected files and documentation at the resulting commit.

Before calling the actual Client build verified, compile the real production composition with current dependencies and actual Godot assemblies in a separately bounded, suitable environment. A repeat of the unchanged resource-exhausting full-Client build is not the default next action. A narrower semantic check may help diagnose the closure, but it must retain real declarations and references and must not be reported as a full Client build.

Before enabling the feature by default or claiming player acceptance, run the actual schema14 directory-owner path: Join and target selection, preparation/ordinary-attack exclusion, cancel before/after acknowledgement, movement/death/owner/map interruption, exactly-once result consumption and complete authoritative HP publication, deadline/disconnect behavior, and graceful close with an admitted write. Verify both hit/rejection outcomes and no duplicate damage. Do not extend that acceptance claim to schema22/23 or original701.

