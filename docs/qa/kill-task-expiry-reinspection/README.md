# Recover unused expired Kill actions through explicit reinspection

The separate normal Kill coordinator still closed its task window when an unused
Accept/Submit capability expired. Ordinary Talk's recovery does not cover this
separate path. The added test fails on the old Kill coordinator (`before.log`).

At the same valid live contact, an expired **never issued** Kill action now becomes
an explicit reinspection prompt. It also handles a click racing capability expiry.
Expiry sends no request. A new Inspect is sent only when the player clicks; only
an admitted reply supplies fresh progress, root and executable capability. The old
3/3 readiness and reward totals are not copied into the recovery prompt as current
evidence. Fresh Submit still requires its exact durable receipt before displaying
reward totals. No kills, progress, receipts or rewards are manufactured locally.

Issued/uncertain operations cannot use this path: both the coordinator and the
Kill reducer's unknown lock are checked. Old action callbacks, changed map owners
and changed NPC generations cannot dispatch or restore the old action. The existing
active-read Refresh path remains unchanged, including its monotonic progress
validation. As before, a fully retired lease requires a new Inspect scope.

Only `New_DefaultKillClientCoordinator.cs` changes in production. No new gameplay
rule, server persistence, credentials, frozen NPC refs or task source conditions
are changed. This is NEW recovery UX for reconstruction leases, not a recovered
original-game timeout rule. Guide's separate coordinator is unchanged.

## Validation (cloud Linux, 2026-11-08)

- 33 exact-source coordinator/state tests passed. Added cases cover expiry before
  use, click-racing Submit, exact no-send proof, stale callbacks, explicit new-root
  read/execution, cleared expired evidence, durable receipt, map/NPC invalidation
  and pending mutation timeout. Existing strict monotonic kill progress, composite
  Talk/Kill unknown-result gate, identity/target/owner and receipt tests still pass.
- 21 native Godot checks passed with the actual Kill view/coordinator/state and
  original TaskForm. A real one-second Submit lease expires, then the player clicks
  Inspect, receives a new root, submits and sees only the admitted receipt totals.
  Existing progress, failed-read recovery, unknown outcome, source-art and invalid
  owner checks are retained.
- The new isolated native harness derives from NormalCompositeKillNative's actual
  control cases, but intentionally does not claim/test its Main admission hooks:
  it source-compiles the view/owned-input/coordinator/state/TaskForm/SourcePrefab
  dependencies so the changed code is actually exercised. The existing Main-hook
  harness remains untouched. Other dependencies use the prior Release Client
  assembly. Only intentional source-overlay CS0436 is suppressed.
- Both component builds passed with zero warnings/errors. Canonical task1205 data
  and synthetic admitted server replies were used. The shared 1208 route is not a
  separately completed gameplay run. No live TCP/Main/server-persistence, full
  Client, Windows or GPU acceptance is claimed. No large build was retried.
- `git diff --check` passed and resource-failure tests restored local UI assets.

## Reproduce

With the cloud toolchain loaded and prior Client dependency DLLs:

    dotnet build tests/NormalCompositeKillReview -c Debug -m:1 /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    dotnet tests/NormalCompositeKillReview/bin/Debug/net8.0/NormalCompositeKillReview.dll "$PWD/config/new-configured-world"
    dotnet build tests/KillTaskExpiryNative -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileKillSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    ln -s ../../client/assets tests/KillTaskExpiryNative/assets
    JX2_NORMAL_QA_CONFIG="$PWD/config/new-configured-world" XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/KillTaskExpiryNative --quit-after 1800

Skip an existing asset link. Use an isolated checkout for temporary missing-art
checks. Omit `CompileKillSources` only after a fresh full Client dependency build.

Branch stacks on `task-expired-action-reinspection-20261108` at
`3a534ffbdf73ff0f206523ef22e2a49142276907`, not directly on main.
