# Optional Windows original-script preflight

This standalone command does not run during normal game startup. With installed
Python 3.9+ and Windows PowerShell 5.1+ (or PowerShell 7), from repository root:

    powershell -NoProfile -File scripts/Test-OriginalLuaDependencies.ps1 -SourceRoot "D:\GS-original"

SourceRoot is the existing parent folder containing script/ and, when available,
settings/. Do not point at script/ itself. No archive download, extraction, install,
Lua execution, GS process, SDK build or gameplay occurs. Source bytes are read only.
Results go into a new runtime/lua-preflight-TIMESTAMP-ID directory. The script prints
both dependencies.json and reader-paths.json locations.

No hand-written index is required for the default playerlogin root. The bundled
playerlogin-fixed-index.json is a bounded 308-path original Git-blob index for
GS revision 5988037fa7f800370581c30c23d3b12a37655a9c. It is extracted from the
verified source-recovery graph, includes 278 script and 30 settings paths, and
retains source-tree spelling. It contains no local machine paths or full 8512-file
inventory. Missing settings resources are explicitly reported if only script/
is available; no substitute files are invented.

For another already fixed index or root, use -IndexPath and -RootPath. Both existing
path/blob and gs_path/git_blob index formats are supported by the Python tool.
-Python accepts an installed executable, not a command expression. -OutputDirectory
selects a NEW report directory; an existing path is rejected to avoid overwriting.

Exit 0 means the potential lexical closure passed the tool's checks. Exit 2 means
inspect the generated report for missing/OID-mismatched files or dynamic edges.
Other failures return an error and do not start any game. A matching original root
does not prove Lua execution or actual composed-reader support. In the current
fixed playerlogin closure, dynamic Include calls at gm_script.lua:25 and
functionlib.lua:195 remain unresolved even when all original files match, so exit2
is expected until those dynamic references are separately analyzed.

The exported reader-paths.json can feed the actual aggregate Read(path) preflight.
It does not itself run a managed reader. See docs/lua-dependency-preflight/README.md
for the scanner's lexical scope and limitations.

Validation is a focused actual PowerShell invocation of the production entry,
which in turn launches the actual Python scanner against temporary fixtures.
It checks report/path export, OID failure exit2, refusal to overwrite, the default
index and default unique output path, and unchanged original source bytes. It does
not establish a Windows-native DLL or game launch result.

Validation driver19833 naturally exited 0: all 9 actual PowerShell/Python checks
passed under PowerShell7.6.7. Windows PowerShell5.1 syntax compatibility is maintained
(no newer PowerShell constructs), but a native Windows process run was not performed.
