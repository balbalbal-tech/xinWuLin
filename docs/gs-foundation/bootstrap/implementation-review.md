# Minimal GS bootstrap: independent read-only implementation review

Reviewed 2026-10-03 UTC. Scope: `server/GS/Bootstrap/Recovered_ConfigBootstrap.cs`, `tools/GsConfigInspect/Program.cs`, `tests/GsFoundation.Bootstrap/Program.cs`, plus the staged FileSource/INI/PAK dependency implementations needed to trace reads. No source edits or test execution by this reviewer. No GS execution, servercfg content reads, or worlddb/derivative reads.

## Result

The bootstrap's principal fidelity and dataflow boundaries are sound: no claim of original Init completion; ServerReady is always false; required version reads use the original key/default/zero rule; package enumeration is sequential 0..31 with stop-on-gap/empty and continue-on-mount-failure; selected-source decode/parse rejection does not fall back; ambiguous Path/cwd behavior is explicitly unsupported. No INI value or PAK virtual path reaches a host-filesystem read API in the reviewed bootstrap call graph.

Two resource-limit defects and one normalized-filename guard defect were reported immediately and corrected during this review. The 09:57 UTC final reread confirms all three are resolved in code. No remaining blocking finding in the requested scope. Final producer tests still require refreshed execution evidence; this review does not claim to have run them.

## Reported defects and remediation status

### Corrected by producer: repeated successful package mounts amplified retained memory

Initial code constructed `new Recovered_KapkArchive(candidate.CopyBytes())` independently for every package-list key. Because keys 0..31 can legitimately repeat a package name, a single large supplied archive could produce 32 retained whole-archive copies despite the 512 MiB supplied-input cap. Each archive constructor also copies its input. The original cap test used an absent `same.pak`, so it did not exercise repeated successful mounts.

The reread confirms a per-Inspect `Dictionary<SuppliedInput, Recovered_KapkArchive>` and reuse of the immutable archive object for later successful references. Each configuration key still gets its own mount observation and successful mount index. This fixes the retained 32x archive-byte amplification without changing lookup order.

This is bounded input/archive storage, not a promise that total process heap stays below 512 MiB: copies, indexes, extraction outputs and parser objects still have overhead.

### Corrected by producer: CLI enforced aggregate limits after reading all inputs

Initial CLI read and copied the entire explicit binding list before `Inspect` checked aggregate bytes or package count. Multiple individually legal 512 MiB files could exhaust memory before the aggregate rejection; up to34 package bindings could also be read before rejecting the package-count limit.

The reread confirms:

- `Parse` counts package bindings and rejects the 33rd before entering the read loop
- Main maintains `totalBytes` and passes the remaining aggregate allowance to the reader
- The opened stream's length is compared with both per-kind and remaining aggregate limits before allocating or reading its byte buffer

These changes address the reported order-of-check defects. Opening the next explicit file to determine its stream length is still part of the authorized explicit-file adapter; its content is not read after a budget rejection.

### Corrected by producer: forbidden basename check preceded path normalization

Initial CLI `Parse` compared `Path.GetFileName(host)` with `servercfg.ini`, while `ReadExplicitNonSecretFile` later used `Path.GetFullPath(host)` for the actual file access. A caller-supplied lexical alias such as `.../servercfg.ini/.` could lose its final dot segment during full-path normalization and designate the banned basename after the original check had already passed.

This is a hole in the CLI's stated accidental-credential-selection guard, not an INI/PAK-controlled arbitrary-read vulnerability. It requires an explicit CLI host argument. The example was derived by static review; no such file was read and no reproducer was run.

The final reread confirms complete option validation now checks `Path.GetFileName(Path.TrimEndingDirectorySeparator(Path.GetFullPath(host)))`. `test-cli.py` contains a nonexistent/synthetic `servercfg.ini/.` fixture and expects the credential-scope error before any file access. The guard change closes the reported lexical alias; it does not make the separate symlink checks race-proof.

## Confirmed fidelity contracts

- `ConfigurationReadSuccess` is defined as package INI parsed plus required GS version read nonzero. Requiring package-config availability here is a clearly labelled NEW inspection criterion; original Init ignored the package-loader return
- `ServerReady=false` is returned unconditionally; lifecycle is not started, relative `version.ini`/Upper is explicitly excluded, and full Init/external services are marked unimplemented
- Required file query is `\\settings\\gs_version.ini`; section `version`, key `GameSvrVerion`, default0. Missing key yields getter status0 and value0; zero fails, negative nonzero values are accepted. Bounded integer overflow rejection belongs to the documented NEW parser subset
- Package Path and numbered-name getters both use64-byte capacity, matching the independently checked original call sites
- First missing or empty numeric key terminates enumeration; key32 is never requested. Missing/invalid supplied packages are recorded and later keys continue. Successful mount indices exclude failures
- The bootstrap distinguishes all-named-packages-mounted from configuration-read success; missing catalog entries are explicitly not claimed to be disk absence
- Version read selects exact/lowercase loose observation or the first matching mounted archive. Decode or later INI parse failure is reported without retrying another archive or a replacement loose source
- Empty/missing/relative/dot-component Path, trailing separator, and non-leaf package names are outside the accepted subset. The code does not trim a trailing separator, invent cwd fallback, or silently claim to reproduce the original malformed join
- Separator mapping between `/` and `\\` is confined to virtual catalog identity and matches the existing byte-source adapter. It is not host path traversal or cwd resolution

## Host-file read dataflow

The only bootstrap CLI content read is `ReadExplicitNonSecretFile(binding, remainingBytes)` for host filenames directly present in CLI arguments. All such reads finish before `Recovered_ConfigBootstrap.Inspect` consumes any INI/PAK content.

Inside Inspect, virtual package names only select immutable `SuppliedInput` entries; archive construction receives byte arrays. Configuration query paths are fixed audited byte literals. `Recovered_GsFileSource` uses supplied-memory loose files and mounted archive objects. Its archive dependency exposes a separate `Open(string)` helper, but Inspect/FileSource never calls it.

Consequently an INI Path such as a host-looking absolute directory cannot cause discovery, directory scanning, or opening a file absent from the explicit catalog. A malicious or colliding archive member can affect only the supplied content selected by hash, not trigger host reads.

The CLI's symlink/reparse checks are ordinary pre-open checks, not a race-proof hostile-filesystem sandbox. Do not broaden the no-INI-driven-read result into a claim of security isolation against another process concurrently replacing explicit host paths.

## Regression source review and remaining execution boundary

1. Final C# tests now supply one valid PAK at all 32 keys, assert 32 mounts with `UniqueMountedArchiveCount==1`, and retain first-key version provenance
2. Final CLI test source asserts 33 explicit package bindings fail during option validation before the nonexistent first input is read
3. Final CLI test source includes the normalized forbidden-basename alias and expects rejection before file access
4. Existing stop-at-gap/blank, selected-source no-fallback, zero/negative version, original typo key, unsupported Path/cwd and ServerReady=false tests remain
5. At this reread the CLI oversized-file fixture checks the per-file 8 MiB INI cap, not the aggregate remaining-byte branch. The aggregate guard itself is correct by inspection. A small first input followed by an exactly 512 MiB sparse PAK would exercise aggregate rejection before content allocation/read without a multi-GiB test workload

The producer owns execution of these tests. This report intentionally records source review, not test-run success.

Final reviewed SHA-256 fingerprints:

| File | SHA-256 |
|---|---|
| `server/GS/Bootstrap/Recovered_ConfigBootstrap.cs` | `05739f011ef8047fff952cd2e56f5c9ca651d46422a2aff97629a56bcd304b11` |
| `tools/GsConfigInspect/Program.cs` | `faba9d85c4355fe03a00fa92bcb2ac50159a86663fe772ab00b9ee807acecffa` |
| `tests/GsFoundation.Bootstrap/Program.cs` | `49de028557d14a7907b2785b7cb72adb5be61f045564916128dfe8e96eb6673e` |

No wider business behavior, filesystem discovery, optional-version implementation, or original-runtime startup is needed to close this review.

## Producer final resolution and rerun

After the reviewed snapshot, the final code also bounds caller enumeration with Take(35); its fixture proves an infinite input yields only35 objects before rejection. The cache remains keyed by the actual immutable SuppliedInput object, never SourceId; a same-label/different-path/different-bytes fixture proves the second archive remains distinct and supplies its own version. The CLI aggregate test now supplies a small INI followed by an exactly512MiB sparse PAK and verifies rejection before package content allocation/read. The documented file-kind and symlink checks are explicitly sequential, with no malicious-filesystem sandbox claim.

The producer's final rerun passes10 C# scenarios /54 assertions,17 CLI checks and23 direct ELF checks; both build graphs report0 warnings /0 errors. Recorded final output is under evidence/, while the review fingerprints above continue to identify the earlier read-only reviewed snapshot. The delivery SHA256SUMS identifies the final files.
