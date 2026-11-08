# Actual original DialogueForm mouse controls and authoritative TLS

This opt-in view binds the real selected-client dialogue controller. The retained original DialogueForm frame, textures and fonts display original4/2/1 source pages. A separate explicit confirmation area acknowledges the current page. Text/page-shield clicks do not create an ACK. The last acknowledged page exposes a NEW explicit Accept prompt, not an automatic acceptance or reward. Waiting retains the existing frame with a disabled consumed control; the next actionable page replaces its button/generation.

`prepare.py` deterministically adapts the verified controller fixture into a Godot Probe. Only its direct ACK/Accept triggers become actual mouse events on the original form. Real TLS, Directory selection authorization, MapJournal, Store/Core,1207/manual-level preparation, timed authoritative navigation, original three-task progression and cold receipts remain in the same fixture. The engine compiles the actual view/client/controller, server sources, and complete Ui/SourceFonts/SourceIcons/SourcePrefab closure. It does not load a synthetic task service or a second network reader.

Run, in an agreed exclusive slot under the existing guard/lock:

- `python3 tests/RebindGuideDialogueNative/prepare.py <fresh-stage>`
- `bash tests/RebindGuideDialogueNative/run.sh <repo> <fresh-stage> <verified-host-dll-directory>`

The native probe's arguments are repository, fresh root, and maps. The generated fixture is derived from `tests/RebindGuideDialogue/Program.cs`; the source digest and generated probe digest are recorded. No default Main/GameUi/Host registration is added. This validates local actual Directory authorization bound to TLS, not the separate production wire-login prefix, which is a later integration.

Lifecycle: normal view Close clears its binding then sends controller Cancel. Destroying a still-bound view retires its controller and unique client; it is not a cosmetic panel switch. A future unified container must use an awaited detach/cancel path before destroying the view. Closing during an in-flight action or losing owner retires the connection rather than resetting uncertain authority. A readonly TaskForm refresh changes the admitted reply ID and invalidates old dialogue pages; no automatic ACK/reopen follows.

Evidence: first build failed due duplicate registry types in the formal full Client and Host references. The corrected test compiles the actual required UI sources instead, with no stubs or relaxed checks. Next native run exposed an actual missing MouseFilter.Stop binding on the legacy confirm button; the view now explicitly binds it. Both ordinary failures are retained. Final native run passed269 checks in57.19 seconds with the unchanged guard,0 compilation warnings/errors, and no engine errors. Full client build and default game entry remain untested by this slice.
