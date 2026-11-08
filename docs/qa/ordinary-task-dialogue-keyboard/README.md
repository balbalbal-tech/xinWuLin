# NEW keyboard confirmation of ordinary condition dialogue

The ordinary generic task flow could reach its retained DialogueForm from a
keyboard-enabled TaskForm, but the explicit page confirmation still had keyboard
focus disabled. The generic condition dialogue now exposes only its existing
close and explicit confirmation buttons to Tab/Shift-Tab and Enter.

Each newly shown page starts on close. The existing actual-visible-frame,
current-owner, exact-page, waiting and disabled checks remain unchanged. Enter
uses the existing confirmation callback and exact admitted nonce. Once issued,
confirmation is disabled and focus returns to close. The source page shield
remains non-focusable; clicking the source text/page still does not acknowledge.
No page advances on focus, no last-page automatic submit/reward is added, and
closing does not resolve a pending mutation.

Only `NewDefaultGenericDialogueView` production code changes. The coordinator,
state machine, source bindings, page leases, credentials, source dialogue text,
NPC data, frozen candidates and server rules are unchanged. This is NEW keyboard
access to existing original widgets, not recovery of every original task.
Guide1206's separate dialogue view is not changed by this commit.

## Validation (2026-11-08, cloud Linux)

- 26 native regression checks passed using the actual generic client view,
  coordinator, state machine and retained TaskForm/DialogueForm. The fixture loads
  the repository's canonical 1204 definitions and exact source dialogue, then
  injects synthetic admitted replies. It is not a live server/Main test.
- Keyboard cases verify safe initial focus, Tab/Shift-Tab without sends, explicit
  Enter with exact nonce once, pre-visible-frame rejection, pending duplicates,
  source-page click isolation and last-page Ready without automatic submission.
  Existing source text, accept/submit, uncertain outcome, invalid owner and
  missing-resource recovery cases remain covered.
- Two old harness assertions expected the action slot to be hidden after a
  receipt. Current production already supports explicit read-only reinspection;
  those assertions now allow that existing Inspect presentation while strictly
  checking that no additional request was sent. No production behavior was
  changed to satisfy those assertions.
- Component build compiles the modified dialogue plus the real generic view,
  coordinator, state machine, TaskForm and SourcePrefab/layout/drag source with
  zero warnings/errors. Other dependencies use the prior successful Release
  Client assembly. Only intentional CS0436 is suppressed for source overlay.
- `git diff --check` passed; resource-failure tests restored their local assets.
  No full Client/Host, live TCP/Main, Windows, GPU/pixel or 1207 gameplay acceptance
  is claimed. No large build was started or retried.

## Reproduce

From repository root with cloud toolchain loaded and Client dependency build:

    dotnet build tests/NormalGenericNativeReview/NormalGenericHarness.csproj -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileGenericSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    ln -s ../../client/assets tests/NormalGenericNativeReview/assets
    JX2_NORMAL_QA_CONFIG="$PWD/config/new-configured-world" XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/NormalGenericNativeReview --quit-after 1800

Skip an existing asset symlink. The harness temporarily removes/restores local
source UI JSON for existing failure tests, so use an isolated checkout. Omit
`CompileGenericSources` after a fresh full Client build to test that assembly.
