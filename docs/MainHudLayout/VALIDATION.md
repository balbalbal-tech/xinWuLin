# Final HUD validation — 2026-10-09

## Exact combined build

Base main `7aded5c9493961b1cc912b6a679a4cbb02c1d46d`. The independent tree
inherits north5579, east843, quest-admissiona8, pure-pathmath90ac, host-path0e and
published audio7aded by per-file preimage and postimage hashes. The HUD patch
changes no movement algorithms, protocol, server rules or original existing
atlas/prefab bytes. No account or gameplay save is included.

Complete Godot4.6.3 C# client build: **0 errors,2 warnings**, elapsed1m38.28s.
Both warnings are NU1900: the environment's read-only NuGet vulnerability cache
could not be accessed. Audit was not disabled.420 source/scene/new-map build
inputs were recorded before and after and are unchanged. See BUILD.log.

## Actual rendered/input acceptance

Mesa llvmpipe OpenGL4.5/GLES compatibility on the verified cloud display.
The scene refuses a headless display and renders original Quanzhou10025
(6965 batches,5475 sprites,887 textures) and an original character model.

**MAIN_HUD_LAYOUT PASS:1754 checks,65 button pointer clicks.**
1280×720,1300×585,1920×1080,1024×768 were rendered and all four final screenshots
were actually inspected by the implementer and an independent reviewer. Images
are internal QA evidence, not replacement UI artwork. There was no recording.
The renderer emitted one unsupported-VSync warning, no rendering error.

Coverage includes:
- visible journal/system actions; distinct/on-screen targets; no movement focus
- actual Godot pointer dispatch, original modal opening/closing and click blocking
- UI1.25scale, world zoom and continuous resize of one HUD with visible skill slots
- exact original portrait keys1..4 and unknown-key hiding
- current-task sorting, completion/removal/new acceptance and long-label bounds
- saved versus unsaved higher task revisions, same-revision saved refresh,
  cross-character isolation and retirement/relogin clearing
- original source map corners/center, inverted Godot Y, source edge clamp and
  following crop; visible map clicks consumed without actions; outside/invalid
  map rectangles remain world-clickable
- enabled/disabled manual upgrade visuals and intent count

The values and UI callbacks are explicitly **synthetic; TCP=false**. This is not
an authenticated Host/TCP gameplay test or a rerun of prior movement suites.
See GLES.log and client/QA/MainHudLayoutProbe.tscn.

The unchanged TaskJournalAcceptance scene also exited0 with52 existing
journal checks, including original row clicks, navigation callback ownership and
long descriptions/scroll positions. It ran headless as a behavior regression,
not visual proof. Its initial launch without writable XDG data directories failed
before loading the scene; the corrected scoped-data-directory run passed. See
TASK_JOURNAL.log. OriginalPlayerUiProbe's expected portrait/quest placeholders
were updated; that larger scene was not rerun in this group.

The source clamp transcription was independently compared over20002 axis
positions; a separate reviewer compared10005 random two-dimensional points.
Both found equivalence with the recovered source formula. The original
MiniMapForm prefab's map texture/parent rotations are identity; its ShowRoleMap
is246×206 and source MapSetting25 is1440×864, doubled by the original client.

## Still unavailable

Chat sending/channels, opening the large RoleMapForm, minimap navigation and
NPC/path/team/facing markers are not implemented by this patch. The bottom
region displays real service notices. The map follows the original local crop
but remains read-only, with a neutral original self-position dot rather than an
invented facing. Unbound MP/energy/social actions remain explicitly unavailable.
