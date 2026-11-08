# Restore original Talk acceptance prelude as readonly source guidance

The ordinary 1204/1207 TaskForm previously omitted their four original acceptance
prelude pages. These are distinct from the condition dialogue pages acknowledged
later to advance actual task progress. The owned NPC source already contains and
validates their text hashes and source identities; the Talk packet identifies the
acceptance group but only projects condition pages into executable presentation.
The added actual-source regression fails on the previous coordinator.

The coordinator now reads optional prelude text from its already validated owned
input once during Bind. For the supported pair it requires the publisher's exact
source choice, matching quest/packet acceptance group, PRESENT before-Accept group,
four contiguous source page IDs and normal non-behavioral page semantics. It adds
the exact ordered text to the task conditions under
`来源接取前言（仅预览，不推进任务）`. The existing original TaskForm scroll region
keeps the whole preview and reward area accessible.

It does not put dialogue into QUEST_DESC; the missing-description notice remains.
Reading the prelude sends no ACK or mutation and grants no capability. Actual
condition dialogue, acceptance/submit, root validation and persistence receipts
are unchanged. Optional mismatched/unavailable/oversized source is omitted rather
than invented, truncated or used to block task inspection. The current canonical
four pages are complete. The helper does not expand support to other quest IDs.

Only `New_DefaultGenericClientCoordinator.cs` changes in production. Source files,
handshake identities, NPC refs, prerequisites, credentials, frozen candidates,
wire protocol and server execution remain unchanged. This is a NEW readonly source
presentation, not newly recovered original server dialogue execution semantics.

## Validation (cloud Linux, 2026-11-08)

- 55 actual-source coordinator/state checks passed. All four acceptance pages of
  both1204 and1207 are compared against the original NPC source text and order.
  Initial preview still emits only Inspect, has no action capability and keeps
  SourceDescription null. Mismatched/non-numeric optional packet group fixtures
  omit the preview while preserving inspection. Existing actual condition ACK,
  Accept/Submit, durable receipt, unknown-result and expiry tests remain passing.
- 37 native Godot tests passed for1204 with source-compiled coordinator/state,
  real views and original TaskForm/DialogueForm/SourcePrefab controls. Raw original
  prelude texts remain in rich-text metadata, the scroll reaches the end without
  sending an action, and later actual condition ACK still uses its original nonce.
  Existing missing-art and invalid-owner regressions remain covered.
- Both component builds passed with zero warnings/errors. Changed production
  source and local dependencies are compiled; other dependencies reference the
  prior successful Release Client DLLs. Only intentional native source-overlay
  CS0436 is suppressed. No full Client, live TCP/Main/server, Windows or pixel
  acceptance is claimed.1207 source projection is tested, not its full live run.
- Resource-failure assets were restored and `git diff --check` passed. No protected
  large build was retried.

## Reproduce

    dotnet build tests/NormalTaskReinspectionReview -c Debug -m:1 /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    dotnet tests/NormalTaskReinspectionReview/bin/Debug/net8.0/NormalGenericCoordinatorReview.dll "$PWD/config/new-configured-world"
    dotnet build tests/NormalGenericNativeReview -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileGenericSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    JX2_NORMAL_QA_CONFIG="$PWD/config/new-configured-world" XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/NormalGenericNativeReview --quit-after 1800

Use the cloud toolchain and isolated checkout with the existing native test asset
symlink. The tests temporarily remove/restore local original UI JSON.

Branch stacks on `kill-task-source-prelude-20261108` at
`9681f2f646d55ed0676a0e344e463a7368a228b7`, not directly on main.
