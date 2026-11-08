# Keep ordinary task reinspection available after unused action expiry

## Player-visible problem and behavior

An ordinary generic task's unused server capability could expire while the player
was reading its task window. The client retired the capability and closed the
window, including when the player clicked Accept/BeginTalk/Submit just after
expiry. The player had to select the source NPC again. The added regression fails
on the previous production coordinator (`before.log`).

The coordinator now replaces this expired, **never issued** action with an
explicit read-only reinspection prompt, provided the same character, connection,
position and live NPC generation still match. The prompt explains that the old
qualification/progress is expired and does not carry forward the old reward
presentation as current evidence. Clicking it creates a new Inspect request;
only the next admitted server reply can grant a new actionable capability/root.
No automatic request is sent on expiry, and no expired token/root is reused.

This handles both idle Tick expiry and expiry racing a click on Accept, BeginTalk
or Submit. The original display has a precise no-send proof only when no request
was ever created for it. Old display callbacks cannot execute or replace the new
prompt. A pending Execute or page ACK remains uncertain after timeout and cannot
use this recovery path. Changed/dead NPCs, changed map/owner and old read callbacks
remain blocked. Existing readonly retry failure behavior is retained.

This is NEW recovery UX for the reconstruction's server leases, not a claimed
original-game timeout rule. It changes only
`client/Business/New_DefaultGenericClientCoordinator.cs`; no task prerequisite,
source NPC reference, reward, capability validator, persisted state, credential or
frozen candidate is modified. The separate Guide and kill coordinators are not
changed by this patch.

## Validation (cloud Linux, 2026-11-08)

- 43 actual production coordinator/state checks passed with canonical 1204
  bindings and synthetic admitted replies. Added cases cover idle expiry, exact
  no-send proof, retired callbacks, fresh-root read/execution, Submit click race,
  Talk expiry, map change, NPC generation/death and uncertain page ACK timeout.
  Existing persistence-receipt and unknown-outcome guards remain covered.
- 30 native Godot checks passed using real TaskForm/DialogueForm and the actual
  coordinator/state. The new test waits for a real 1-second capability lease to
  expire, sees the original window's enabled reinspection control, clicks it,
  admits a fresh root and confirms the resulting action uses that root. It also
  retains the prior original-source, keyboard, missing-art and owner regressions.
- Both component builds succeeded with zero warnings/errors. They compile the
  modified production coordinator and real state; the native build also compiles
  real view/TaskForm/DialogueForm/SourcePrefab sources. Other dependencies reference
  the prior successful Release Client build. Native source overlay suppresses only
  intentional CS0436 duplicate source/reference warnings.
- No full Client, live server/TCP/Main, Windows or GPU validation is claimed.
  No large/resource-protected build was retried. Test-local resource failure
  changes were restored and `git diff --check` passed.

## Reproduce

With the toolchain loaded and prior Client dependency assemblies available:

    dotnet build tests/NormalTaskReinspectionReview/NormalGenericCoordinatorReview.csproj -c Debug -m:1 /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    dotnet tests/NormalTaskReinspectionReview/bin/Debug/net8.0/NormalGenericCoordinatorReview.dll "$PWD/config/new-configured-world"
    dotnet build tests/NormalGenericNativeReview/NormalGenericHarness.csproj -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileGenericSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    JX2_NORMAL_QA_CONFIG="$PWD/config/new-configured-world" XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/NormalGenericNativeReview --quit-after 1800

The native test directory needs its existing `assets -> ../../client/assets`
symlink. Run in an isolated checkout because resource-failure tests temporarily
remove and restore local source UI JSON.

Branch stacks on `guide-task-dialogue-keyboard-20261108` at
`027db54fe86ca4e8f3a8692039dd02c29ae7a121`; it is not an independent main patch.
