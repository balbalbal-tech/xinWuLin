# Same-arena INI file loading

This slice closes an actual file-to-owned-parser function. The original momentum member is selected through the closed VFS, its length is read from the selected file, and its bytes are read directly into the same INI arena slice consumed by the existing parser. The real package yields 17 sections and 152 keys. That returned lease drives the unchanged General/Specified loop to 16 rules and 464 WorldID bindings, then actually clears and returns the same INI body for a new generation.

This does not compose Player +0x871a8, set its attempt byte, publish native global rules, or reduce the 29 unresolved initial-member count. The earliest Player order gap remains the momentum constructor. Its gate, global ownership/publication and local writes are the next separate composition.

## Public API and ownership

`New_IniFileLoader(files, pool)` borrows a concrete `New_ClosedGsVfs` and `Recovered_KIniRecycle`. It does not own or dispose these containers. Use the loader, pool and passed leases exclusively during an operation; no concurrent or reentrant resource reuse contract is introduced.

- `Recovered_OpenAtF56b28(path)` implements the supported normal file mode, third argument zero. It opens through the actual bound VFS, acquires from the actual bound INI recycler and returns a live parsed lease only after normal file Release. The caller owns that returned lease
- `Recovered_LoadIntoAtF56db8(ini, file)` operates on the actual passed live leases. Their owners may differ from the loader's bound VFS/pool. It validates both actual leases, then performs the same load body. It neither transfers ownership nor releases them, including on exceptions
- `Observe()` gives a bounded diagnostic record for the latest operation. It holds no bytes, arena block, file handle or lease. A normal returned `ReadCount` is distinguished from `NotCalled` and exceptional `Unobserved`

A null wrapper result is a normal closed-namespace Missing or a normal short-read result; the diagnostic record distinguishes them. Explicit empty files allocate four bytes, perform Read(0), enter the real empty parser, reset its cursor and return an actual empty INI lease. Missing does not acquire an INI body. The prior observational Files API is unchanged; absence there remains Unobserved.

## Original source order

The complete wrapper span is `f56b28..f56be7`; its file-load body is `f56db8..f56e72`. Static witnesses include full-span hashes, branch bytes, direct calls and actual virtual table slots.

1. `f56b51 → f55a87`: Open(path, mode, third). The actual momentum caller `a8d3ff` passes both numeric arguments zero and path `148a6a0`, `\settings\player\momentum.ini`
2. With a nonnull file, `f56b61 → f56da2 → f59378` acquires a real INI body from the four-slot recycler
3. `f56dde`, virtual INI +8: actual Clear. It clears parsed nodes and arena resources but retains the old parser cursor and arena block size
4. `f56dfc`, virtual file +0x28: Length. Normal package length is selected metadata; loose Length performs its existing seek/tell/restore sequence
5. `f56e04/f56e14`: request length+4 from this INI's arena at +0x48
6. `f56e3f`, virtual file +0: Read(raw, length), where raw is that exact allocation. No Extract at Open, no intermediate byte array, no second LoadPlain/Clear/allocation
7. `f56e41/f56e49`: only equal count enters `f56e5c → f57192` with the same raw pointer and original length. Parser cursor reset at `f571ed` happens only at parser entry; success store follows the returned parser at `f56e61`
8. Normal false: `f56ba2`, virtual INI +0x10 Release, then null local at `f56ba4`. File Release at virtual +0x60 (`f56bc1`) follows, then null local at `f56bc3`. Success releases only the file and returns the INI

Native allocation-null and nonzero-third fallback branches remain in the evidence. The approved NEW managed allocator throws on budget/refusal/OOM; this slice does not relabel an exception as original return zero. Nonzero-third fallback and other file modes are not exposed by this API.

## Actual backing and knownness

The current owned parser allocates and traverses real arena/node backing. This slice reuses it. A normal Read(n) marks exactly the actual written n-byte prefix known, including zero-valued bytes. The remaining raw extent and four extra bytes stay unknown until individual parser delimiter stores write them. New CLR arrays being physically zero does not make those bytes source-known.

Short reads do not parse or reset the prior parser cursor. They retain actual copied bytes, file cursor and arena allocation in the direct API. The wrapper subsequently performs the original normal INI-before-file release order.

A throwing Read has no returned count receipt. Physical writes remain in the direct caller's arena, with `CountObservation=Unobserved`, `ReadCount=null`, and no parser entry. Unknown bits in this case mean unproved values/write extent, not untouched bytes. Direct tests cover loose and actual package copy boundaries before copying, after copying and after cursor storage. Package decoding/publication failure is also tested through the wrapper. No extra cache receipt interface was added.

Existing bounded plain-byte validation rejects embedded NUL after a full actual Read and before parser entry. The old LoadPlain convenience API keeps its original validation-before-Clear behavior exactly. Missing-equals and other existing parser limits retain actual already-written delimiters, cursor and parsed prefix before throwing. The parser is unchanged; this slice only extracts its existing tail into one shared `ParseFilledSlice` implementation.

## Failure and lifetime policy

The 8 MiB NEW length domain is checked after actual Clear and Length, before length+4 allocation. It excludes native DWORD overflow/huge allocations. Arena block-size growth still precedes later allocator refusal. Existing 16 MiB aggregate arena and 32 in-use INI profile limits remain unchanged.

The direct API never cleans up caller-owned resources on an exception. Their source prefixes remain inspectable; later calls use their actual retained state and cursor. For example, a failed loose Length restore leaves the actual cursor at EOF, and a later call really short-reads.

The wrapper never publishes a result after an exception. Its explicitly NEW exception policy attempts INI cleanup, then file cleanup. A previously attempted failing normal Release is not retried as if it had returned normally. Instead, the narrow bridge drains that unpublished resource physically. A single exception is rethrown with the same object and dispatch information. Multiple failures are reported in operation, INI cleanup, file cleanup order. If an emergency drain itself refuses, that component reports its normal-cleanup then drain errors. This is not a reconstruction of native allocator hooks, unwind tables or host I/O error behavior.

Both cleanup bridges validate actual owner and current generation. They accept current-generation states already released, cached or destroyed/retired after a partial Release. They remove the exact current body from its slots/active tracking and actually scrub/drop INI backing or detach file handles. A stale lease cannot drain a body that has since been acquired with a new generation. Cleanup of one unpublished body preserves unrelated active handles/leases and other cache cells. File cleanup preserves cache-owned decoded data and namespace-owned loose bytes until their real owner is disposed.

Retained raw blocks have nullable backing and knownness arrays, both actually scrubbed/dropped. Public file views use generation checks and hold no byte backing. Returned rule owners hold independent real General/vector/map state and outlive the released INI. These guarantees are tested with retained references; this is not a claim of immediate CLR garbage collection or native free-hook equivalence.

## Exact shared changes

Only these two production files change; existing project files, KIniFile, KTabFile, ByteContract, Files, package cache and momentum sources are unchanged:

- `Configuration/Recovered_KIniResources.cs`, before `49c73598a516b89943b56df792dc9c48683ced4722bf372df9f475504217a183`: friend declarations, Live-checked internal state entry, targeted owner/generation cleanup, and extraction of the existing parser tail. The complete old LoadPlain validation/Clear/allocation/copy prefix stays byte-identical
- `VfsPackOpen/New_ClosedGsVfs.cs`, before `88c9a48d47be184691f54c15122370b6b4ba0571ad043f1595854de0bf7d6cdd`: friend declarations and one guarded unpublished-lease drain bridge. Existing Open/Length/Read/Release/Dispose method bodies stay byte-identical

`evidence/shared-delta.json`, saved full before files and unified diffs pin every exact replacement and both after hashes. The new loader project references Configuration and VFS one way. No existing csproj is changed.

## Verification and reproduction

Use an already installed official .NET 8 SDK environment. Set `GAME_DEV_ENV` to its setup script, and set `ELF`, `PACKAGES` and `LOOSE_NPCS` to the authorized original ELF, package directory and supplied loose npcs.txt. All commands below run from this slice's root or an independently copied source snapshot:

```sh
source "$GAME_DEV_ENV"
python -B tools/gs_ini_file_load/check_whitelist.py --published-root "$TARGET"
python -B tools/gs_ini_file_load/run_checks.py --elf "$ELF" --packages "$PACKAGES" --loose-npcs "$LOOSE_NPCS"
python -B tools/gs_ini_file_load/test_compiled_mutants.py --settings "$PACKAGES/settings_s.pak" --output runtime/mutants-review
python -B tools/gs_ini_file_load/run_history.py --elf "$ELF" --settings "$PACKAGES/settings_s.pak" --output runtime/history-review
python -B tools/gs_ini_file_load/prepare_isolated_validation.py --published-root "$TARGET" --output runtime/fresh-review
```

Then run `run_checks.py` from `runtime/fresh-review` with the same external input arguments. The test runner uses normal project references and accepted serial `-m:1`; no reference substitution or original GS/native/Lua execution occurs. Bare parallel restore/build remains the previously reported unexplained exit-1 boundary and is not claimed to pass here.

Current and fresh builds run the new suite plus 15 unchanged behavior suites: owned-reader, INI resource, VFS, package cache, old materialized file release, Pak, strict Tab integer, Tab ASCII-tail, Specified, General, INI getters, Configuration, Files, registry and registry nodes. Original-package result JSONs are compared byte for byte. Existing historical manifests/checkers are unchanged. `prepare_history.py` restores the exact prior VFS (76 files), resource (134 files) and owned-reader (154 files) snapshots using saved before bytes selected by each original hash, then the original strict checkers and core Debug/Release tests run there.

`validation.txt`, `current-results.json`, `snapshot-results.json`, `history-results.json`, `history-bridges.json` and `compiled-mutants.json` record final results. Deterministic failure hooks execute real preceding operations and then throw; they do not supply read counts or substitute successful readers. Real process OOM, asynchronous failures, concurrent users, arbitrary native callbacks and native exception equivalence are not claimed to have been tested. Full-server integration and publication are independent parent checks.
