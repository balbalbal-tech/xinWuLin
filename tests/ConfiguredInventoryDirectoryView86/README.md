# Directory names View86

This is the exact 86-check native fixture used against compiled Client f9f83ac6 / Shared640eaacf; the project now has a repository-deliverable ActualClientDirectory property. This new project wrapper has NOT yet been replayed. No source class shadowing.

Prepare a private application containing these source files. Build with dotnet8/Godot.NET.Sdk4.6.3 and `-p:ActualClientDirectory=<verified production output>`; verify all four copied Debug DLL SHA values equal that output. Import the empty fixture with official Godot4.6.3 headless BEFORE copying the 23 exact original assets from asset-inputs.json. Never import through a symlink to production assets. No .ctex is needed or permitted.

Set BAG_VIEW_OUTPUT to a private existing output directory and BAG_VIEW_CLIENT_MVID / BAG_VIEW_SHARED_MVID to independently verified actual production MVIDs; these must be frozen before execution, not inferred by the probe from whatever assembly happened to load. Run headless. Check exact expected.json order, four copied product DLLs again, no ERROR:/SCRIPT ERROR: in compile/import/engine logs, and no .ctex or claimed raster screenshots.

Controlled reply bytes are fixture input, not live server item grants. Unknown, empty, mixed known/unknown, timeout/rejection, owner retirement, paging and actual GUI click coverage are separate from Main/TCP. HasChar and rectangles do not prove raster/ink fit/Windows.
