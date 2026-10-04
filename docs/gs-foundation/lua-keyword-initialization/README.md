# Exact keyword initialization at 0xf9d5c4

This slice executes the finite original keyword loop against the already implemented, actual owned string objects and bucket arrays. Each word is really interned in the supplied bucket owner. A required resize must return normally before the same string object's +0x20 DWORD receives its marker. It does not establish a Lua VM, script registry, protected startup, or a working script runtime.

The authoritative decoded ELF is SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The complete 92-byte function at `0xf9d5c4..0xf9d620` has SHA256 `8a4f6cb8251bfb8e9dc6d053a8a65754264212bac58160963454cb745c72de95`. No exact function symbol was found; an adjacent `lua_dostring+offset` objdump label is not its original name. The name used here remains address-qualified.

## Source sequence and actual data

The source writes a DWORD index of zero at `f9d5d0`, jumps to the compare, and selects a QWORD pointer from `1c1e480 + 8*signextend(index)`. It calls `f8f065`, whose two calls are `strlen` and the already recovered `f8ed61` intern. After the intern returns, `f9d607` adds 3 to the DWORD index and `f9d60a` zero-extends AL. `f9d611` writes that result as a DWORD to the returned object's +0x20. The index increments at `f9d614`; the signed `JLE` at `f9d61c` repeats while index <= 0x11. Exit index is exactly 18.

The actual 144-byte pointer table has SHA256 `7ac00ab8429e55a202f9ac83a9868be30b9683f05cfa94925d4c5bb043a70367`. Its pointed-to strings, including their NUL terminators, total 93 bytes. The table proves this exact order:

`and, break, do, else, elseif, end, for, function, if, local, nil, not, or, repeat, return, then, until, while`

The respective DWORD markers are 3 through 20. The count and words are derived from these original instructions and data, not a generic Lua keyword list. `evidence/elf-witness.json` records every pointer, original address, exact string bytes, and individual SHA256. The collector reproduces all evidence directly from the fixed ELF without executing it.

## API and ownership

`Recovered_KeywordInitializationAtF9d5c4.Apply(Recovered_BucketStorageOwner owner)` uses the same actual owner, +0x58 size, +0x60 count, +0x68 typed heads, and borrowed `Recovered_TableOwner` accounting. It does not create an owner, enable storage, import a registry hit, or make a separate accounting copy. The existing bucket producer and `NewEnableStringStorage` must already have completed. Literal data alone never constitutes initialization.

`New_KeywordInitializationResult` is a value receipt with outcome, completed marker-write count, current source loop index, last real intern result, and any actual pending resize. `NormalLoopEffectsCompleted` means only that this exact 18-iteration loop completed in the bounded managed representation. The native function has no recovered semantic return code; this receipt is explicitly NEW. `NativeExecutionOccurred` is false.

Only the exact bounded source literal spans are used. Finding their first NUL provides the length consumed by the original wrapper. This does not implement arbitrary native pointer reads, general unbounded `strlen`, or null-pointer behavior. The existing StringStorage implementation supplies byte equality for the source `memcmp` branch and actual payload copying into distinct backing. No CLR pointer value is invented.

The new internal store checks same-owner identity and source index 0..17, then uses the node's actual `Write32` backing operation. No public arbitrary marker setter is introduced. Original +0x08, +0x10, payload, NUL, link identities and unknown +0x0c..0x0f bytes are preserved. The loop result and spans are value types. Compiled IL verifies the real intern/resize/store order and no added mandatory heap allocation in the loop after intern publication. Existing intern/resize allocations and NEW resource budgets remain exactly as documented in StringStorage.

The supported domain is NEW single-thread exclusive use of this owner and its borrowed receiver components. The method does not claim native race behavior or security against callers violating ownership. It adds no concurrent lock or implicit owner disposal.

## Failure and repeated invocation

On a normal fresh domain, the operation creates 18 actual nodes, grows 1 -> 2 -> 4 -> 8 -> 16 -> 32 buckets, and adds 989 to the single source +0xb0 counter: sum of each `length+37`, plus 248 for net bucket growth. The preceding two-bucket initialization's charge of 16 is separate. Source accounting wraps as an unsigned 64-bit value through the existing fixed source writers.

Preexisting strings retain their object identities. Each marker is still written to that actual object. A repeated whole invocation creates no additional nodes or arrays and adds no charge. Unrelated strings retain their markers and identity.

If a NEW allocation/admission limit stops the current intern, the keyword method stops before its +0x20 write. Earlier completed words remain marked. If insertion has already happened but resize fails, the current unmarked node, link, count and source charge remain; it cannot be represented as an original normal return. The native allocator's error handling remains unexecuted and unrecovered here.

`NewAbandonIncompleteResize(owner)` delegates to the existing concrete operation's NEW abandonment. It does not release or roll back any previously inserted string, marker, count, accounting or bucket array. The receipt's `LastIntern` is an immutable snapshot of the stop; `PendingResize.Result` exposes the actual later abandonment state. Repeated, foreign or stale abandonment is rejected by the same real owner. A receipt with no unfinished resize has nothing to abandon and rejects that call. Disposal of the bucket owner remains the actual release mechanism, preserving its borrowed TableOwner and source accounting history.

After a resize failure/abandonment, the StringStorage domain remains blocked. Calling the keyword function again reports `EarlierOperationIncomplete` at index zero. After a pre-node rejection without an operation, a separate whole invocation may revisit existing prior words and encounter the same budget again; that is not resumption or proof that the original native error returned successfully. No hidden retry, marker completion, or rollback is performed.

## Verification and compatibility

Run from the repository layout with .NET 8 and the fixed ELF:

```sh
GS_ELF=/absolute/path/to/SO2GameSvrD.decoder-verified.elf \
GS_FOUNDATION_REPO=/absolute/path/to/foundation-repository \
bash tests/GsFoundation.LuaKeywordInitialization/run-tests.sh
```

`GS_FOUNDATION_REPO` defaults to the current repository, accepting only the exact reviewed before or after variant. `DOTNET` optionally specifies the dotnet executable. The runner copies all build inputs into this repository's ignored `runtime/gs-foundation/lua-keyword-initialization` tree. It never builds inside the supplied read-only repository. Tests, obj/bin, logs, tampered compatibility fixtures and reconstructed dependencies remain under runtime.

The aggregate distinguishes historical proof from integrated behavior:

- It reconstructs the exact 163-file prior baseline. The only inverse production delta removes one `partial` token from the string object's declaration. The entire resulting file must match its pinned before SHA and complete before snapshot. Every historical source, test, checker and manifest retains its original hash.
- The unchanged StringStorage aggregate runs against that exact historical snapshot, recursively retaining the prior bucket/stack/tag/table proofs.
- The current assembly, with the new sixth partial source, runs nine unchanged earlier C# suites. Their 24 JSON outputs are compared byte-for-byte with historical outputs. Original old C# assertion sources are never modified.
- The prior strict StringStorage verifier directly rejects the new source set. It has not been weakened to accept arbitrary partials. The new exact compatibility manifest, required new source, one delta and complete snapshot are all mandatory; modified/missing/unknown variants are tested for rejection.
- A copied default project-reference graph builds and reruns the new suite and static verifier with identical output. Original ELF evidence regeneration is compared byte-for-byte.

New tests cover the exact first/last words, actual marker bytes, object identity, repeated calls, all/reverse/mixed preexisting words, shared TableOwner accounting, unrelated node preservation, source wraparound, missing initialization, pending fresh-table conflicts, lifetime cleanup, internal writer admission and compiled IL. Every one of the 18 words is separately stopped before node allocation, and separately after real insertion but before successful expansion (using actual fillers and a bucket cap, not a simulated callback). A separate Python byte-key model validates all 40 recorded normal/failure states against ELF-derived words and markers.

All original GS/native/Lua execution remains prohibited and was not used. No worlddb, script execution, host file opening, or next receiver initialization is included. The startup caller is `f8e518` stack -> `f8e524` buckets -> `f8e530` keywords -> `f8e53c` tag. Tag initialization already has a separate component; the first still-unclosed subsequent startup call is `f8e548 -> f861af`.

## Exact change scope

The only existing production file changed is `server/GS/LuaFreshTable/Recovered_StringStorage.cs`: the `Recovered_StringAtF8ed61` declaration gains `partial`. Before SHA256: `f7c27e6f419e892986ed2e2f214698fc0e3c1c5bbd01c84adc9fdda3a165daf7`. Its entire original function bodies and project file remain unchanged. The exact after SHA and reversible single substitution are in `evidence/shared-delta.json`; all prior manifests are preserved. The new production file is `Recovered_KeywordInitialization.cs` in the same assembly.

The freeze whitelist is `SHA256SUMS` (the manifest does not list itself). `evidence/acceptance-summary.json` records completed checks and the limits of validation. The external ELF is not copied into this payload. Temporary filesystem prefixes are replaced with `<repo>` or `<input>` in retained evidence.
