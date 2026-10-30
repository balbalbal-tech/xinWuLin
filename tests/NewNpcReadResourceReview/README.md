# Original NPC read-view resource boundary

This developer-only Godot regression calls the actual production `NewConfiguredNpcReadView` with controlled read-only result DTOs. It uses the original `LegacyNpcMainWindow` and original images/fonts. It does not connect to a server, create quest capabilities, execute source scripts, or prove the cause of a user's historical screenshot.

Build the current production Client first. `NpcResourceHarness.csproj` defaults to its Debug DLL directory relative to the repository root, or accepts `-p:ClientAssemblyDirectory=/absolute/built/client/directory`. Copy the six resources listed below from `client/assets/ui/source` into this test's private `assets/ui/source` directory before running. They must be ordinary independent copies, not symlinks or hardlinks: this test temporarily damages only its private JSON and temporarily moves only its private PNG, restoring them in `finally`.

- LegacyNpcMainWindow.json
- NPCduihua_bg02_f7a14d2dce.png
- UI_BG_2_75b384c0e0.png
- UI_BG_9edae7ec1a.png
- UTM CAFETA_85_04d2424978.ttf
- simhei_aa4560dd8f.ttf

Use Godot 4.6.3 Mono and .NET 8. Serialize this test with other project QA. Bound the harness build and headless engine to 120 seconds each, 2 GiB group/1.5 GiB process RSS. Normal game launch remains `server.bat`/`client.bat`; this is not another player launcher.

The preserved original-product positive control mounted the complete original NPC window, then failed because valid JSON with a non-array `components` field raised `InvalidOperationException`, outside Main's typed local-art catch. The fix admits the model before touching resources and expands only the local layout construction exception translation. Invalid protocol/model inputs remain outside the local resource catch, including when a texture is simultaneously missing. Any partially mounted panel is removed before the typed local error is returned.

## Final verification scope

The view-only catch initially passed26 functional checks but still emitted one malformed-node engine error and27 leaked CanvasItem warnings. That intermediate run is not the final acceptance. The final two-file change adds NPC-only structural validation before native allocation and passes26 checks with zero ERROR or WARNING lines, including short sprite vectors and invalid-contract-plus-missing-texture cases. Full Client Rebuild101.88s0W0E; harness3.01s0W0E; native1.50s exit0. The harness uses the exact final Client DLL.

This is not a claim that the generic renderer is exception-safe for every possible image/font decoder failure. No generic renderer behavior was changed. No original GS/APK/Lua was executed.
