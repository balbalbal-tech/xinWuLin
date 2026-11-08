# Keep long NPC option text inside its original row

The existing read-only NPC view tried to size long labels before enabling text
clipping. Godot constrained that size to the untruncated text minimum width, so
the later ellipsis setting did not shrink the label. A real retained-widget
fixture with 200 source characters reproduced a label about 4.8 times wider than
the original option button (`before.log`).

This correction enables the existing clipping/ellipsis settings **before**
assigning the bounded width, for both source options and the separate NEW test
shortcut footer. Original text position, font, row height, button geometry,
source sprites and callbacks are unchanged. Full source text remains in the
label and the already wrapped tooltip. No NPC/task data, credentials, rules,
execution permission or server behavior changes.

## Validation (2026-11-08, cloud Linux)

- Pre-fix native run failed at the long-source-option horizontal bounds check.
- All 39 Godot 4.6.3 headless checks pass after the correction (`after.log`).
  Added cases verify both long-label paths, full source text, no side effects,
  retained bounds after 640×360, 1280×720 and 1920×1080 viewport resizes, and the
  exact original source read callback after keyboard activation. The earlier
  source-menu, local text reading, pending, retired and rejection checks remain.
- Component build compiles the changed production NPC view, keyboard partial,
  and original SourcePrefab/layout/drag dependencies with zero warnings/errors.
  Other dependencies use the earlier successful Release Client build. Only
  intentional CS0436 duplicate-type warnings are suppressed in overlay mode.
- `git diff --check` passed. No full Client/Host, Main-to-Host, Windows or GPU/pixel
  acceptance is claimed. Fixtures are synthetic, with no server task execution.
  No large build was started or retried.

Use the reproduction commands in `docs/qa/npc-read-keyboard/README.md`; the
component harness now runs 39 checks. This fixes the existing NEW text adapter
inside original widgets, not a claim that original gameplay has been recovered.
