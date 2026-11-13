# Lazy route tooltip regression (tests only)

Run `python3 -B validate_recorded.py` to verify the immutable recorded evidence.
This default command reads only files in this directory; it does not compile, run
C#, use Godot, or claim compatibility with an arbitrary current source tree.
Optional `--repo /path/to/repo` requires the five **exact recorded f28 sources**.

On 2026-11-13, the fixed-f28 fixture compiled and ran successfully: eight flows,
23 complete JSON observations. It executes the production _GetTooltip override,
the exact FillMapList closure and five other View methods, plus complete
Catalog/WindowState/DirectoryLabel files. The 4 logs are byte-exact; only JSON
metadata paths are made portable. Compiler streams and runtime stderr are empty.

Coverage includes a retained button using updated coordinates, query/rebuild
retirement, catalog/owner changes, target-becomes-current, Close/reopen and
current/disabled/no-route rows. All lookup observations preserve recorded view
state. Catalog/owner changes also invalidate generation; this does not isolate
each short-circuit term or prove independent catalog-reference rejection.

Godot controls, BuildWindow and lifecycle wrappers are doubles. Actual hover
delivery, native lifetime/disposal, full View/Main, network and resource access
are not tested. Production changes: zero. No production defect is claimed.

The earlier source-identical r1 proposal was not executed. Its static command
record incorrectly normalized a relative request; r2 corrected that metadata
before execution without changing C# or expected outputs.

For a fresh offline reproduction, provision the pinned .NET 8.0.428 toolchain and
run `python3 -B prepare.py --sdk /path/to/dotnet-sdk --output /fresh/output`.
It only creates RSP/runtimeconfig/COMMANDS files. It does not start or supervise
processes. Execute the printed commands manually under an appropriate supervisor
with isolated HOME/XDG/TMP, GC512MiB and 30/15 second stages, 90 seconds whole.
Capture both streams and exit codes, then use compare.py on the new run stdout.
This portable recipe has not itself been executed. Historical PE/PDB hashes identify
the recorded build; relocation can change outputs. No SDK or binary is included.
