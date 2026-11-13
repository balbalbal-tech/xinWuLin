# Managed assembly evidence: 19-check regression

On 2026-11-13, the new two-source unsigned .NET fixture compiled and ran once under SDK 8.0.428/runtime 8.0.34 on Linux. Compiler, managed process, supervising tool terminal and read-only result reader all exited 0. The reported window duration was 1.271 seconds. Both compiler streams and managed stderr were empty; managed stdout was one complete 13,364-byte JSON line with 19 ordered checks.

The actual stream-loaded assembly reported an empty Location. The exact same output loaded by path reported the declared absolute path. Loaded metadata was preserved on failures; relative/noncanonical/missing files, wrong hash/name/MVID/size, malformed SHA and matching-hash invalid PE were rejected. Appending one byte to a declared copy left its PE name/MVID unchanged while changing its hash. A new explicit disk contract can describe that copy, but cannot establish the loaded memory image or actual mapped backing file.

Actual output identity: SHA-256 ab97e76805ecef51632998abfc71919aef5fdaac7cab764b0ab0e9a3db0eec49, MVID 0d78e7bf-ffd2-4299-a65b-c913c0cae081. No output binary is distributed here. The fixture reads raw declared-file metadata itself; a separate PE/PDB reader was not executed.

The actual source and logs were independently reviewed. The small runner reported both process groups closed; archived current visible process scans were empty. These observations are not historical PID-start/lock supervision, a hard RSS/disk/cgroup quota, or proof of unload collection. A later record-save shell127 is separately retained as bookkeeping, not hidden or treated as a runtime rerun.

The portable project wrapper is an unexecuted reproduction recipe around the exact tested sources. The bundled Python validator checks the retained projection only. See `tests/ManagedAssemblyEvidence.Checks/` for sources, expected labels, observed records and exact boundaries.

This does not establish any original resource, production cap-reader, Prefab/GetImage, K page, Godot/native16 or full-client result. The missing older Prefab test artifacts are not reconstructed. Existing cap-readjson publication remains a separate historical result.
