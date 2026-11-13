# Clean published Client integration, 2026-11-13

Scope: zero production changes. One cumulative known-Client compile at fixed
3d0b64e70b408e7a9dcf52c47544ed9ee8a8e3b9/tree d1d6864c36193ffb68ae9f37e86f71f3c33aff9a.

The verified publication chain from clean48bd includes Capacity33, SkillSync38,
Map68, two documentation/test-only batches, and Journal Reset28. These contribute
six production-source updates to the known 1844-file subset. No unpublished
SourcePoint, hotkey or other candidate is included.

Result: csc exit0, 38.679s; whole39.184s; 12 informational CS9258 diagnostics,
0 warnings/errors. The original compiler process group closed. All protected
inputs stayed unchanged. Generated output:2480 files. Disk-only PE/PDB evidence:
4019 embedded source documents and20 selected method bodies, with checksums,
embedded bytes, method document/RVA and deterministic PE/PDB linkage.

Three reused dependency libraries retain their successful-stage identities.
Their original overall four-stage run remains failed because its Client stage
OOMed. No earlier failure is rewritten.

See tests/PublishedClientIntegration3d0.Checks for compact source/dependency
identities, original artifact hashes, projected diagnostics, method records,
exact generated bridge fragments and a pure-Python saved-record reader.

This is not a self-contained rerunnable build package. The public reader checks
only saved evidence consistency. Complete source, SDK, binary outputs and all
generated sources are not distributed. No output DLL/native/UI/Main/Host/Auth/
Store/network execution or full resource completeness is established. Native
constructor/GetImage and rendering remain outside this result.
