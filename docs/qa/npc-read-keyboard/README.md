# NEW keyboard access for the original read-only NPC menu

The existing source NPC menu buttons had keyboard focus disabled. This adds
Tab/Shift-Tab traversal and explicit Enter activation to the existing source
browsing/paging choices and close controls. The independent NEW test shortcut
footer is not added to keyboard access. No source choice, NPC candidate, task
credential, reward or execution authority is changed.

Opening starts on the original close control. Focus traversal itself does not
request anything. Enter uses the same generation-fenced read callback as the
mouse. While a read is pending, choices are disabled and keyboard focus returns
to close. A repeated activation cannot duplicate the pending read. Same-instance
menu rebuilds preserve an enabled focused row; passive rebuilds do not steal
focus from another panel. Old menu callbacks remain retired.

Keyboard focus reveals a clipped row with the minimum vertical movement through
the original option clipping region. Mouse-down focus does not trigger this
scroll, retaining the existing mouse/drag path. The original source sprites are
unchanged; the NEW keyboard focus outline uses Godot's theme instead of an empty
focus-style override. This is not claimed as original-client behavior recovery.

## Validation (2026-11-08, cloud Linux)

- A component build compiled **both modified production files**, the unchanged
  original SourcePrefab factory/layout/rendering files, source PNG validation,
  and option drag implementation. It completed with zero warnings and errors.
- The component references other dependencies from the earlier successfully
  built Client Release assembly. In `CompileNpcSources=true` mode, only CS0436
  is suppressed because the source types intentionally replace older types in
  that dependency assembly. This is not a full Client build.
- 19 Godot 4.6.3 headless checks passed; see `native.log`. Coverage includes actual
  viewport Tab/Shift-Tab/Enter input, source read and paging callback arguments,
  pending/repeated/retired callbacks, a genuinely overflowing original option
  list, focus restoration, no focus theft, disabled execution, and exclusion of
  NEW test shortcuts. Test responses and callbacks are synthetic; no server
  task, reward or gameplay action runs.
- `git diff --check` passed. Full Client/Host, Main-to-Host, Windows and GPU/pixel
  acceptance are not claimed. Large builds remained paused for memory diagnosis.

## Reproduce

From repository root with the cloud toolchain loaded and the prior Client
Release dependency build present:

    dotnet build tests/NpcReadKeyboard/NpcKeyboardHarness.csproj -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileNpcSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    ln -s ../../client/assets tests/NpcReadKeyboard/assets
    XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/NpcReadKeyboard --quit-after 600

Skip the local asset symlink command if it already exists. After a fresh full
Client build, omit `CompileNpcSources` to test the built production assembly.
