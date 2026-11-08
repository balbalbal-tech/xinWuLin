# NEW keyboard access to the seven-page guide acceptance flow

The existing TaskForm can be operated with the keyboard, but the separate guide
DialogueForm left both of its actionable buttons unfocusable. This stopped
keyboard interaction partway through the actual 1206/1209 acceptance flow.

The original close and explicit page-confirm buttons now participate in a local
Tab/Shift-Tab cycle. Each newly admitted page starts on close; Enter on the
confirmation sends only the already-admitted page's ACK through the existing
coordinator. The existing visible-frame gate, nonce validation, pending lock,
owner checks and seventh-page server receipt remain authoritative. Waiting keeps
focus on close. Resizing preserves the current enabled confirmation focus.

Consecutive pages still reuse their noninteractive source frame while replacing
both old actionable controls. Retired controls cannot acknowledge a later page,
and an old focus path cannot transfer a confirmation to a new nonce. Source text,
page shield, original art, source page order, task policies and rewards are not
changed. No automatic acceptance, submission, visit or reward is added. The focus
outline/keyboard access is NEW usability behavior, not a recovered original
keyboard specification.

Only `client/UI/NewGuide1206DialogueView.cs` changes in production. No authority,
credentials, NPC refs, frozen candidates or server implementation changes.

## Validation (cloud Linux, 2026-11-08)

- 114 native checks passed for actual source quest1206 and separately 114 for
  quest1209. Each run traverses all seven original pages via Tab/Shift-Tab/Enter,
  verifies exact nonce once, disabled pre-visible-frame confirmation, waiting
  focus, resize focus, unchanged frame identity and rejection of old callbacks.
- Existing real-control mouse, original source text, capability-gated Accept and
  Submit, active/completed receipt, unknown-outcome close/rebind, missing art and
  invalid owner regressions remain covered. Server replies are synthetic admitted
  fixtures, not live TCP; receipt display does not prove live award persistence.
- Updated this old harness from the retired single-guide v1 deployment to the
  current canonical dual-guide v2 deployment and explicitly selected the quest.
  The previous fixture failed `guide1206_input_full_policy` before rendering.
  No production validator was relaxed to make the fixture pass.
- Component build compiled the changed production dialogue and real Guide view,
  coordinator, state, TaskForm and SourcePrefab/layout/drag dependencies: zero
  warnings/errors. Other dependencies reference the prior successful Client
  Release assembly; only intentional source-overlay CS0436 is suppressed.
- No full Client, live Main/TCP, server integration, Windows or GPU acceptance is
  claimed. No resource-protected large build was retried. Local resource-failure
  test assets were restored and `git diff --check` passed.

## Reproduce

With the cloud toolchain loaded and prior Client dependency DLLs available:

    dotnet build tests/Guide1206OriginalUiReview/Guide1206Harness.csproj -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileGuideSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    ln -s ../../client/assets tests/Guide1206OriginalUiReview/assets
    JX2_GUIDE_QA_QUEST=1206 JX2_GUIDE1206_QA_CONFIG="$PWD/config/new-configured-world" XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/Guide1206OriginalUiReview --quit-after 1800

Repeat with `JX2_GUIDE_QA_QUEST=1209`. Skip an existing asset symlink. Tests
remove/restore local UI JSON temporarily, so use an isolated checkout. After a
fresh full Client build, omit `CompileGuideSources` to exercise that assembly.

This branch stacks on `ordinary-task-dialogue-keyboard-20261108` at
`562dfaa970f76a6a1228bd33e6f95f5a580ab985`; it is not an independent main patch.
