# Restore validated original Kill prelude in the ordinary TaskForm

## Verified gap

The canonical 1205/1208 input already validates seven original acceptance-prelude
pages against the NPC source choice and dialogue packet, including IDs, text,
hashes and order. `NewKillTaskClientOwnedInput.Preview` exposes these pages in the
older standalone Kill panel, but the ordinary `NewDefaultKillClientCoordinator`
did not carry them into the original TaskForm. Players saw the target prototype
and server progress without these existing original explanations. The new test
fails on the previous production coordinator (`before.log`).

Owned Kill definitions now carry the existing validated preview text as local
presentation data. Ordinary TaskForm appends it to the task condition area under
its existing explicit `来源前言（仅预览，不计击杀进度）` label. The original seven pages
remain in order and unchanged, including their source speaker/name markers. Both
current canonical preludes contain 363 source-text characters before numbering.
The existing original scroll region makes the whole prelude and rewards readable.

This is not QUEST_DESC: its missing-source explanation remains unchanged. It does
not grant a capability, require or emit page ACKs, prove acceptance, credit kills,
auto-submit or award experience. It restores an existing read-only source preview
to the ordinary entry point rather than changing the reconstruction's gameplay
policy. Expired/read-failure prompts still discard obsolete eligibility and do not
claim current progress through the preview.

No source JSON, source identity, NPC refs, task prerequisites, wire protocol,
server authority, persistent data or frozen candidates change. The new bounded
local string defaults empty for existing constructed definitions; null or greater
than6000 characters is rejected before presentation. The current exact canonical
source comfortably fits this bound and the TaskForm's existing text limit.

## Validation (cloud Linux, 2026-11-08)

- 51 actual-source coordinator/state/owned-input checks passed. Both1205 and1208
  retain all seven exact source page texts in order. Initial display still sends
  only Inspect, cannot execute without a capability and has null SourceDescription.
  Existing progression, monotonic kill credit, unknown-outcome gates, exact reward
  receipts and expiry recovery checks pass. Invalid presentation bounds rejected.
- 31 native Godot checks passed for1205 with real source-compiled TaskForm/view,
  coordinator/state/owned-input and SourcePrefab dependencies. All seven raw source
  texts are retained in the actual rich-text metadata; the original scroll region
  reaches the end without sending a request. Existing Accept/progress/Submit,
  source-art failure and owner validation regressions remain covered.
- Both component builds passed with zero warnings/errors. Modified production
  sources and their local dependencies are compiled; other dependencies use the
  prior successful Release Client assembly. Native source-overlay CS0436 is the
  only suppressed warning. No full Client, live TCP/Main/server or pixel/Windows
  acceptance is claimed. 1208 source projection is tested, not its full live run.
- Local missing-art tests restored their assets; `git diff --check` passed. No
  protected large build was retried.

## Reproduce

    dotnet build tests/NormalCompositeKillReview -c Debug -m:1 /p:UseSharedCompilation=false /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    dotnet tests/NormalCompositeKillReview/bin/Debug/net8.0/NormalCompositeKillReview.dll "$PWD/config/new-configured-world"
    dotnet build tests/KillTaskExpiryNative -c Debug -m:1 /p:UseSharedCompilation=false /p:CompileKillSources=true /p:ClientAssemblyDirectory="$PWD/client/.godot/mono/temp/bin/Release"
    JX2_NORMAL_QA_CONFIG="$PWD/config/new-configured-world" XDG_DATA_HOME=<writable-test-data-directory> "$GODOT_MONO" --headless --path tests/KillTaskExpiryNative --quit-after 1800

Use the cloud toolchain and an isolated checkout with the native test's
`assets -> ../../client/assets` link. The existing harness name is retained because
it also covers expiry recovery; no unrelated Main-hook test was removed.

Branch stacks on `guide-task-expiry-reinspection-20261108` at
`d4d889b7aec632fd6d8f932ebe5ea1b45fed2aeb`, not directly on main.
