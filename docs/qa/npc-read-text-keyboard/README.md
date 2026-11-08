# NEW keyboard reading of long NPC source text

The original NPC text clipping adapter only handled mouse wheel and drag.
Long source text could therefore remain unreadable to a keyboard-only user even
after option keyboard access was added. This change binds unmodified PageUp,
PageDown, Home and End to the existing text scroll region while the open NPC
menu owns keyboard focus.

PageUp/PageDown move by 80% of the text viewport with overlap. Home/End move to
the existing bounds. These are local reading operations: they do not select an
option, request a different server page, grant task authority, or execute any
NPC feature. A tooltip on the retained source body explains the keys without
changing its source text. Pending reads allow reading the already displayed
text, just as mouse scrolling does. Modified keys and another panel's focus are
left alone. Closure or replacement during bounds refresh retires the operation.

This is NEW keyboard behavior, not a claim of original-client restoration.
NPC data, frozen candidates, credentials, server rules and source art are unchanged.

## Validation (2026-11-08, cloud Linux)

- The component build compiled both modified production source files plus the
  unchanged original SourcePrefab/layout/drag dependencies. Zero warnings and
  zero errors. Remaining dependencies use the earlier successful Release Client
  assembly. Only intentional duplicate-type warning CS0436 is suppressed for
  the explicit source-overlay configuration.
- 31 Godot 4.6.3 headless original-widget checks passed, including the prior 19
  keyboard-menu cases. New cases use genuinely overflowing source text and real
  viewport keyboard events: PageUp/PageDown, Home/End, bounds clamping, modified
  keys, other-panel focus, pending read, closure during refresh and closed view.
  No extra read callbacks occur. See `native.log`.
- `git diff --check` passed.
- No full Client/Host, Main-to-Host, Windows, GPU/pixel or screen-reader acceptance
  is claimed. Fixtures are synthetic. No large build was started or retried.

Reproduce using the component commands in
`docs/qa/npc-read-keyboard/README.md`; the same harness now runs 31 checks.
