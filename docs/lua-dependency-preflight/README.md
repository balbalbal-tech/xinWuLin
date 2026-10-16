# Fixed Lua dependency preflight

Read-only Python 3.9+ tool. It never invokes Lua, GS, a game loader or a compiler.
Use an existing trusted path-to-Git-blob index and original source bytes. An index
is a JSON array with `path`/`blob` or `gs_path`/`git_blob`; optional `file` is a
relative on-disk path. Otherwise the original path is used below --source-root.
The existing uploaded-folder index schema is accepted; its `source` field is
ignored, so machine-specific paths are never followed. Duplicate conflicting
paths, traversal, invalid Git IDs and symlinks escaping the source root reject.

From repository root, with an original folder containing script/ and settings/:

    python tools/modern_lua_business/preflight_dependencies.py --source-root ORIGINAL_FOLDER --index FIXED_INDEX.json --root "\script\global\playerloginin.lua" --output dependency-report.json --paths-output reader-paths.json

Multiple --root options are supported. If only script/ is available, references
to absent settings/ files are reported, not silently substituted. Default path
string encoding is CP936; --path-encoding can explicitly select another encoding.
File contents are never re-encoded before hashing. Original byte length plus Git
blob header are hashed exactly. A mismatched source is not scanned as trusted.

The report follows the existing source-recovery graph vocabulary: nodes, edges,
missing and dynamic. All edges are POTENTIAL lexical references, including those
inside uncalled functions or inactive branches. They are not proof of top-level
execution. Tokens skip comments and treat quoted/long strings atomically; multiple
calls on one line and multiline calls are supported. The fixed GS Lua4 quoted
string rule consumes the slash on an unknown escape. This is a lexical scanner,
not a general Lua parser or alias/value-flow evaluator. Only bare Include(...)
and Import(...) calls are recognized; dynamically aliased calls are outside scope.
Literal concatenation/expressions, undecodable paths and incomplete tokenization
are surfaced as unresolved rather than guessed.

Exit 0 means this potential closure has verified bytes and no detected unresolved
edges. Exit 2 means missing/mismatched resources, dynamic edges or declared-reader
gaps. It does not mean original gameplay can run. The report contains logical
paths and IDs, never local absolute source paths or the entire source index.

## Actual reader integration

--reader-paths accepts the same JSON string-array format as the existing aggregate
EXACT_PATHS preflight. It checks declared path coverage only. --paths-output writes
that format using original backslash-prefixed paths, including missing targets,
so the actual aggregate test can iterate its real composed Read(path) callback.
Use that managed preflight to prove catalog resource checks and transformations
really succeed. No static source-tool result substitutes for it.

This tool extracts the closure purpose/schema from the existing recovery scan,
while replacing its line-regex scanner with string/comment-aware tokenization.
The aggregate's production reader/loader remains unchanged.

## Verification

    python tests/LuaDependencyPreflight/check.py

11 tests cover comments/strings, multiline and multiple calls, function-body
potential references, dynamic operands, long literals, cycles, malformed bytes,
file/ID gaps, unsafe index paths, legacy uploaded-index schema, declared coverage,
and CLI exit/export behavior. No SDK is required.

A local run over the existing verified playerlogin graph found 308 exact original
files and 704 literal edges, zero missing/OID mismatches, and zero gaps against the
aggregate declared 308-path list. Two original dynamic calls remain visible:
script/global/gm/gm_script.lua:25 and script/lib/functionlib.lua:195. The report
correctly remains incomplete rather than claiming they are resolved. Large local
source inventories and the full report are not part of this small tool release.
