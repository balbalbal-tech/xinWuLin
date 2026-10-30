# SourcePrefabView failed-construction ownership

This native Godot test references the actual full built Client DLL, not a copy of
SourcePrefabView. Build the full client first, then this harness. The default
ClientAssemblyDirectory points to ../../client/.godot/mono/temp/bin/Debug; pass an
explicit path for an independently built full product. Its DLL closure is copied
by assembly references. Copy the unchanged original NPC resources listed by the
QA resource manifest into this test directory; assets are not new publications.
The test changes only its own LegacyNpcMainWindow.json and restores it in finally.
Do not link these private test assets to the application's resources.

The positive control builds a valid original NPC view, injects malformed component
layout into a second direct factory call, catches the original exception, then
fails because the failed SourcePrefabView remains attached. The old exit also
reports 15 leaked CanvasItems. No broad view-level preflight is involved.

The final test covers both Create/default lifetime and CreateFromJson/exclusive
lifetime using seven failure sites: component collection, sprite border, image
color initializer, missing text font, missing image, missing input font after a
ButtonGroup allocation, and JSON syntax. It requires original exception types,
no secondary cleanup error, immediate failed-root removal, and an already created
sibling's original texture/shared font still usable. A fresh valid original view
must then construct and tear down normally. Acceptance requires no engine ERROR,
WARNING, RID or ObjectDB leak diagnostics, not just exit 0.

The ownership boundary is the two factories only: new native nodes and renderer
resources created during their Load call. Successful views retain the existing
lifetime policy. SourceFonts global cache, caller/parent trees, existing siblings,
and resources created elsewhere are not disposed. CloneSubtree and later layout
operations are outside this factory transaction. This is cleanup plus rethrow,
not protocol admission, structural validation, or a fallback renderer. Stack
exhaustion, process termination and allocation failures without a returned handle
are not claimed recoverable.

Requires Godot 4.6.3 Mono / .NET 8. Uses static exported original art only; no
original client, APK, Lua or GS execution. Normal users retain server.bat/client.bat.
