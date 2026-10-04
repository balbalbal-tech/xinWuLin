# Actual initialized Async reference release

This internal resource slice closes the source caller's single initial reference lifetime. It uses the same actually constructed `KG_AsyncSocketStream`, its real receive buffer and data identity, and the matching accepted candidate. Source Release decrements the actual `+0x20` DWORD from 1 to 0, calls the existing actual UnInit, restores the source vtable through Destructor, and drops the managed body. It does not publish an installed connection or introduce an unregistered production accept route.

The baseline is `e802c991286db13c88443f6b392effce1bd0e1e5`. Exactly two existing production files change: the unpublished arena refuses pending zero-reference cleanup even when buffer/fd fields are empty, and the resource session retains its actual original owner identity and permits a nested partial implementation. Existing Init, UnInit, candidate, Buffer, DataAlias, setup and project-file bodies are unchanged. The new implementation adds one Async partial and one fixed Linux composition file. `baseline.json` records complete before SHA-256 values and unchanged dependencies.

## Source distinction

Vtable address-point `0x1c20790 + 0x10` contains `0x4aa144`. This Release calls `0x4a39da` on object `+0x20` at `0x4aa15b`; `lock xadd` followed by decrement computes the post-count. Only equality with zero at `0x4aa163` calls `0x4aa62c`. That zero-count path calls UnInit at `0x4aa64b`, Destructor at `0x4aa65e`, and source deallocation at `0x4aa66a→0x13543c0`. Release then returns 0 at `0x4aa17a`. The successful accept helper's batch caller provides additional identity evidence: its rollback invokes vtable slot `+0x10` at `0x4ab928` and `0x4ab9a7`.

This differs from failed ADD/Init cleanup. The caller's flag is still zero, so `0x4ab70e` skips UnInit; `0x4ab73b` directly invokes Destructor, then `0x4ab743` deallocates and `0x4ab75b` closes the caller-owned descriptor. That path leaves source count 1 and preserves Init's partial field prefix. It remains covered by unchanged historical tests. The native deallocation address has `free`, `cfree`, `__libc_free`, `_ZdlPv`, `_ZdaPv` and nothrow aliases. Direct calls do not identify one original source-level delete spelling. The `0xa0` allocation at `0x1355000` likewise has both `_Znwm` and `_Znam` aliases.

Managed removal from the original arena and `NewDropOwnership` represent actual managed lifetime and budget accounting. They are NEW bookkeeping around the source Destructor/deallocation boundary, not additional recovered source calls or claims about CLR collection timing.

## Fixed API and ownership

`NewLinuxAsyncResourceRelease.Recovered_Release(actualSession, matchingAccess)` is internal. Its inputs are the existing privately constructed, synchronous, creator-thread resource session and candidate access. Before decrement, it validates both session lifetimes and both directions of actual candidate/body pairing, successful Init provenance, and the same body's real source count. This slice admits only count1 with no consumed reference, or count0 with its previously committed cleanup journal. Other counts are unsupported; no source AddRef or configurable count is introduced.

The first successful actual call returns `Released` with source return0. A call resuming an earlier managed failure returns `CleanupResumed` with no claimed source return. After completion, the same still-valid private session may return NEW `AlreadyReleased` with no source return. That response compares only cached completion identities; it does not access dropped source fields. An ended session is rejected. Creating another session from the removed original owner is rejected by the existing owner lookup.

The initial owner remains accountable for the same actual source reference until this operation completes. Event identity is not implemented here and must never manufacture or consume a source reference. No generic callback, replacement native descriptor, readiness token, alternate Async type or public installed-owner factory is added.

## Managed failure continuation

The actual decrement and `Pending` journal commit have no intervening allocation, callback or injected failure. Exceptions after that point retain the count0 prefix, original arena entry and remaining actual resources. Neither source count restoration nor original native exception recovery is claimed. Public owner disposal and arena shutdown refuse both pending states after the session ends, including the state where actual UnInit already cleared buffer/data/fd.

Partial UnInit failure uses the previously proved matching retry semantics: it can preserve earlier source clears while retaining an unreleased actual buffer and descriptor. Once this Release's real UnInit returns, an immediate allocation-free journal store records `UnInitCompleted`. A later managed fault resumes only Destructor/removal/Drop. It never decrements again or repeats an already completed UnInit. This journal is independent of generic `ResourcePhase.Uninitialized`: if a caller explicitly called UnInit before the first Release, source Release still invokes UnInit again.

Before direct destruction the implementation requires count0, this release's completed UnInit journal, resource-empty source and actual owner fields, and exact original arena/body membership. Destructor, exact entry removal, completion bookkeeping and Drop have no injected fault or allocating callback between them. The final source-count witness is an actual DWORD write; the journal is not used as a surrogate reference count.

The NEW allocator budget remains payload≤65536, storage≤2MiB and object/reference budgets inherited from arena ObjectLimit 1..32. Actual storage charges payload+8; 31 maximum payloads fit and 32 do not. This slice returns those existing budgets through real Buffer Release and arena entry removal, without changing allocator behavior.

## Validation and limits

The fixture obtains real owned IPv4 loopback candidates, executes fixed mode0 setup and reads each actual 44-byte envelope, then independently calls the internal Init/Release core. It performs no epoll ADD, dispatch or original code execution. It observes normal actual close and same-handle retirement; rare native close failures, fd0 and abandoned-owner finalization are not runtime claims.

Run `bash tests/GsFoundation.AsyncResourceRelease/run-tests.sh` with the authorized SDK environment. For data-only source evidence set `GS_ELF` and `GS_NETWORK_VERIFIER`, then run `python3 -B tests/GsFoundation.AsyncResourceRelease/test_evidence.py`. The source proof covers atomic decrement, exact-zero branch, Release return, actual cleanup call order, batch Release identity and allocation aliases. Static checks also enforce the exact two shared edits and unchanged project graph.

Debug and Release each pass 8 scenarios / 203 assertions / 21 actual own-loopback candidates. The three affected historical suites pass before/current in both configurations (12 runs): AsyncStream 8/9124, AsyncUnpublished 8/13086, and AsyncInitResources 9/492 with 51 real candidates each. All 14 final baseline builds have zero warnings and errors. Four static groups pass, including 29 bounded corrupted-evidence cases. All 11 bounded mutants compile and exit nonzero; some observed terminal errors are cleanup refusals, so no claim is made that every intended primary assertion was the terminal failure. Compiler failures and timeouts do not count. Final evidence is recorded in `evidence/validation-summary.json`. Historical freeze manifests describe their original snapshots; they are not rewritten or silently reinterpreted as current source-scope checks. The parent performs any latest-main clean server build separately.
