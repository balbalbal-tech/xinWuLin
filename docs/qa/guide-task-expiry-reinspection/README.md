# Keep guide acceptance and turn-in recoverable after unused permit expiry

The independent Guide coordinator was not covered by the preceding Talk and Kill
recovery changes. Its unused Accept/Submit capability could expire while reading
the window, closing the window and forcing the player to select the NPC again.
The new actual-source regression fails on the previous coordinator (`before.log`).

At the same admitted character/connection/position/live NPC contact, an expired
unused action now becomes an explicit fresh-inspection prompt. A click racing
expiry also offers this prompt rather than dispatching an expired action. The old
qualification/progress and reward totals are not presented as current evidence.
Only a player click sends a new Inspect, and only a newly admitted server reply
can supply the new Accept/Submit root and capability.

Recovery does not skip the original seven acceptance pages, perform a client-side
Visit, assert arrival at the target, auto-submit or grant a reward. Submit still
requires the exact durable server receipt. Pending Execute/page ACK uncertainty
cannot enter this path, and same-owner rebinding cannot unlock it. A changed map
or dead/changed NPC retires the retry. Exact unused displays receive only no-send
proof, never a manufactured persistence receipt. Page leases are not treated as
unused Accept/Submit capabilities.

Only `New_Guide1206ClientCoordinator.cs` changes in production. Source data,
prerequisites, target policy, rewards, validator, persistent state, credentials and
frozen NPC refs remain untouched. This is NEW recovery UX for reconstruction
leases, not a claim about the original game's timeout behavior.

## Validation (cloud Linux, 2026-11-08)

- 56 actual production coordinator/state checks passed with the current canonical
  dual-guide v2 source, covering both1206 and1209 independently. Each recovered
  Accept traverses the task's own seven exact page IDs/texts/nonces and requires
  the final receipt. Expired Submit then recovers through a fresh root and exact
  source reward receipt. Added negative cases preserve pending ACK uncertainty,
  same-owner rebind lock, map change and dead NPC handling.
- 120 native Godot checks passed separately for each task using actual view,
  coordinator, state and original TaskForm/DialogueForm. A real one-second Submit
  lease expires, the player clicks reinspection, receives a new root, explicitly
  submits and sees only the admitted receipt totals. Prior source page fidelity,
  keyboard/page isolation, missing art and invalid owner regressions remain.
- Both actual-source component builds passed with zero warnings/errors. Console
  tests compile coordinator/state and actual presentation contracts against the
  prior successful Shared assembly. Native tests additionally compile real view,
  TaskForm, DialogueForm and SourcePrefab dependencies; other dependencies use the
  prior successful Release Client assembly. Only intentional native source-overlay
  CS0436 is suppressed.
- Replies are synthetic admitted fixtures. No live target-arrival/server
  persistence/TCP/Main, full Client, Windows or GPU acceptance is claimed. No large
  protected build was retried. Local resource-failure assets were restored and
  `git diff --check` passed.

## Reproduce

With the cloud toolchain loaded and prior dependency DLLs:

    dotnet build tests/GuideTaskExpiryReview -c Debug -m:1 /p:UseSharedCompilation=false /p:SharedAssembly="$PWD/client/.godot/mono/temp/bin/Release/Jianxia2.Shared.dll"
    dotnet tests/GuideTaskExpiryReview/bin/Debug/net8.0/GuideTaskExpiryReview.dll "$PWD/config/new-configured-world"
    dotnet build tests/Guide1206OriginalUiReview/Guide1206Harness.csproj -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileGuideSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    JX2_GUIDE_QA_QUEST=1206 JX2_GUIDE1206_QA_CONFIG="$PWD/config/new-configured-world" XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/Guide1206OriginalUiReview --quit-after 1800

Repeat native run with `JX2_GUIDE_QA_QUEST=1209`. The native directory needs its
existing `assets -> ../../client/assets` symlink. Use an isolated checkout for
missing-art tests. Omit `CompileGuideSources` after a fresh full Client build.

Branch stacks on `kill-task-expiry-reinspection-20261108` at
`75a2bc881314d73ed55e370df1f56baa61c5c7f5`, not directly on main.
