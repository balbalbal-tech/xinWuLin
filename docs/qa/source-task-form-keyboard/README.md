# NEW keyboard access to the retained ordinary TaskForm

The ordinary configured talk, guide and kill adapters use the retained original
TaskForm. Its buttons previously had keyboard focus disabled. The form now
allows Tab/Shift-Tab traversal of its existing close, back and currently enabled
action controls, with Enter invoking the exact existing callback.

Opening always focuses close, not Accept or Submit. Action disabling after an
issued request returns focus to close. Disabled/hidden actions are excluded from
the cycle. Tooltip refresh on viewport resize preserves the focused button when
it remains mounted and enabled. The focus outline is NEW theme feedback; the
original button art, labels, layout, source description and rewards are retained.

`Allowed`, `Issue`, snapshot validation, owner checks, exact-request settlement,
issued-request latches, uncertain outcomes and all controller/server capability
logic are unchanged. Closing still only dismisses presentation. No credential,
frozen NPC candidate, task prerequisite or reward logic is changed. Keyboard
access neither creates authority nor resolves an unknown operation.

## Validation (2026-11-08, cloud Linux)

- All 70 checks in the original TaskForm native regression harness pass. The
  original mouse, stale owner, unknown result, settlement, replacement adapter,
  missing-resource and recovery cases remain intact.
- Added actual viewport keyboard cases cover all four existing actions:
  Accept, Submit, BeginTalk and Inspect. Each verifies safe initial focus,
  explicit Tab/Enter, exact snapshot/action once, duplicate blocking, unknown
  outcome exclusion, close/reopen without unlocking, and viewport-resize focus.
- The changed production TaskForm source compiles in the component overlay with
  zero warnings/errors. Its unchanged contract and other dependencies use the
  earlier successful Release Client assembly. Only intentional CS0436 duplicate
  type warnings are suppressed in explicit overlay mode.
- `git diff --check` passed, and the resource-failure tests restored their input
  asset. No full Client/Host, Main-to-Host, Windows or GPU/pixel acceptance is
  claimed. Controller fixtures are synthetic; no server task/reward runs.
  No large build was started or retried.

## Reproduce

From repository root with the cloud toolchain and existing Client dependencies:

    dotnet build tests/NormalSourceTaskRegression/SourceTaskFormHarness.csproj -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileTaskFormSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    ln -s ../../client/assets tests/NormalSourceTaskRegression/assets
    XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/NormalSourceTaskRegression --quit-after 1800

Skip the asset symlink if already present. Omit `CompileTaskFormSources` after a
fresh full Client build to test the built assembly. The harness temporarily
removes and restores its local TaskForm JSON for the existing resource tests;
run against an isolated checkout. `native.log` records the final 70 checks.
