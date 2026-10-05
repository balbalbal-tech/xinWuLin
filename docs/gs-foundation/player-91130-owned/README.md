# Owned fresh member at Player+91130

This independent component holds the actual header constructed by the proved `4d938c -> 4f44a4 / Player+91130` closure. It does not change fixed46 or construct the next +91158 member. The independent inventory remains **15 pending acceptance**; the prior +910d0 member's original cleanup remains **Unknown**.

## Exact shared change and evidence

The only shared source change is one fixed factory in `server/GS/AttributeConstruction/Recovered_FreshAttributeParts.cs`:

```csharp
public static Recovered_FreshVectorHeader Recovered_ConstructAt4f6aee() => new(0x4f6aee);
```

Before SHA-256 is `453f3f1c7d8e0e2ec3e0e5932ba13298e906f8965628263a8101ec5bd6e09503`; after is `c3f1203eb1dbbf64ef7bfeccea24e4cb5c2607c6869ce6df7cd3b113173bb580`. Exact before bytes and the single-line forward/reverse patch are retained. The accepted header constructor, existing factories and all other shared bytes are unchanged.

The nine-file +91130 static contract is copied byte-exactly from its frozen manifest `6d0b4ee513892e90eb55f32101b652533057761d41a60dff757d73cd3d052acc`. Seven of those files were new static payloads and may not yet exist in the selected read-only checkout. They are explicitly checked against a supplied frozen proof root when absent from a published checkout; ordinary missing dependencies cannot use that fallback. The two older proof dependencies and the minimal Attribute module/test closure are also pinned. The baseline contains25 files, of which24 are unchanged dependencies and one is the shared file with preserved before bytes. No Git HEAD is inferred from a partial checkout.

The original constructor has five complete helper FDEs and three witnessed QWORD zero writes at `4fa220/+0`, `4fa22b/+8`, and `4fa237/+16`. The wrapper calls the actual fixed 4f6aee factory, holds its returned `Recovered_FreshVectorHeader`, then records those three completed writes. Its outer source entry remains4f44a4, distinct from the held header's source entry4f6aee. It never substitutes an existing factory under a false native identity or accepts a success callback.

The represented range is24 bytes. Relative `[24,40)` remains Unknown and is not allocated by this member. Original class name, element type and native `sizeof` remain unproved; the accepted managed vector-shaped representation is not evidence for a native type name. Live observations read the held fields: null is source-known zero; an opaque nonnull value has unknown native bytes.

## Five actual reads and the original branch

Cleanup reads the same actual header in this order:

| Original site | Relative word |
| --- | --- |
| 4f44e0 | +8 |
| 4f44e8 | +0 |
| 4f6b1b | +16 |
| 4f6b26 | +0 |
| 4f6b3d | +0 |

Each read is recorded after obtaining that field's current value. The repeated +0 reads are not cached from the first read. The intermediate capacity count is represented as zero only when both captured operands are null. Opaque managed references are not converted to native addresses; other differences remain Unknown.

The original `4f6e63` branch uses the last captured begin value. If it is nonnull, the adapter refuses at the exact unimplemented `4f6e77 -> 4fa3ec` edge and retains the same header/owner. That callee is never called. If the last value is null, the original branch remains recorded as taken even when end/capacity or an earlier captured value is nonfresh.

After that taken branch, an explicitly NEW fresh-domain guard checks all five captured values and reads the three current header fields. These additional reads are counted separately from the five original source reads. Nonfresh end/capacity, earlier values or current values cause NEW domain refusal; they are not mislabeled as a native nonnull-release failure. The actual branch and Unknown intermediate difference are preserved.

For the admitted all-null state, the remaining source helper closure is proved empty, so the recovered fresh read/branch path completes with no source object write or allocation release. No dummy element-destructor callback stands in for an unknown hook. The source closure contains ten actual functions, as recorded in the immutable static proof; native EH, nonfresh cleanup and other parent callees' transitive effects remain excluded.

## NEW ownership and failures

Cleanup first enters `CleanupIncomplete`, closing both current byte access and old views. Failed source-read instrumentation, branch instrumentation, unimplemented-edge refusal, NEW domain refusal or NEW drop instrumentation retains the exact owner/header and executed read prefix. A retry starts a new attempt while copies of earlier observations remain stable.

After fresh source semantics complete, `BeforeManagedDrop` precedes the actual release of the wrapper's header reference. This is a NEW managed drop, not an original native free; the external header object is not modified. Success enters `Disposed`, clears the test hook, and makes repeated disposal inert. Source construction history and lifecycle summaries remain observable after disposal.

Construction instrumentation is limited to before the shared header factory, after the actual returned header is held, and before wrapper publication. No failure is claimed inside the unchanged shared constructor's individual writes. Partial knownness therefore progresses from zero to three recorded writes at the return boundary.

An unpublished construction failure triggers explicit NEW rollback. If rollback succeeds, the original operation exception is rethrown unchanged. If rollback also fails, the aggregate retains the operation exception first and an exception containing the exact failed owner second. Retry releases that same owner; it never constructs a replacement. Test reflection that poisons or repairs private header fields is explicit test machinery, not automatic production repair or recovered native EH.

## Completed bounded validation

The isolated suite covers the real returned-header identity, exact public factory/metadata,24 known bytes and16 unknown placement bytes, three construction hooks, seven cleanup hooks, the two-by-seven retained rollback matrix, actual begin/end/capacity poison, changing begin between reads, captured/current NEW guards, old views, copied histories and retry. It also checks that prior +910d0 cleanup stays Unknown and that no Player-ready facade or next-member implementation appears.

The final Debug/Release run passes11 groups,3,918 assertions and62 bounded failure cases per configuration, with zero warnings/errors and byte-identical full managed stdout/stderr/JSON. Its golden was created by the actual first Debug pass and matched by every later passing run. The original15-member-FDE/138-negative verifier, strict adapter mapping and exact shared delta also passed. The minimal16-file Attribute before tree and current tree both pass Debug/Release, each with14 groups and713,693 assertions. All four original Attribute managed stdout/stderr streams match byte-for-byte; the old test and fixture bytes are unchanged. Build-log timing/path differences are not claimed identical.

The final bounded mutant round compiled a passing baseline and all14 mutants. Each mutant then failed an explicit behavioral assertion; no environment error, timeout or compilation failure was counted. An earlier attempt stopped at mutant03: it had printed a valid read-prefix assertion, then continued into a later unmatched test injection and aborted. The strict runner did not count that aborted result. The new test harness now returns1 immediately after its first explicit assertion, preserving unexpected/environment exception propagation. Exact before test bytes, the one-line reversible patch and that unsuccessful attempt are retained in test-harness-revision.json. Production code and the shared factory line did not change. After this test-only revision the new suite was rerun in both configurations, with full successful stdout/stderr/JSON unchanged, then all14 mutants were run again.

Across the first pass, necessary before/current runs, the unfinished attempt, the final harness rerun and final mutants, all27 actual builds have zero warnings/errors. managed-first-pass.json remains the historical receipt for the earlier test bytes; managed-validation.json records the final31 source/tool/project input hashes and the sole test-source difference. No unrelated historical component matrix was rerun. The final source-only freeze is byte-checked and contains no build output. The worker has not rebuilt that final freeze; its independent fresh managed run and whole-server acceptance are reserved for the parent and remain pending here.

Use the approved SDK with `DOTNET_GCHeapHardLimit=0x20000000`, `DOTNET_PROCESSOR_COUNT=2`, `UseSharedCompilation=false`, `DOTNET_CLI_USE_MSBUILD_SERVER=0` and `MSBUILDDISABLENODEREUSE=1`. Validation outputs must be new directories under this candidate's runtime. The original static verifier uses the already approved ELF bytes; there is no new binary expansion. Its proposed shared-before hash remains historical and is checked separately by the exact delta tool after the new factory is added.

Original GS/native/Lua execution, worlddb, paused column16, fixed46 modifications and following +91158 are excluded. Target and both earlier frozen artifacts remain unchanged.

## Reproducing the finite checks

From a source-only copy, run the two static mapping/delta checkers and the frozen ELF verifier, then run `run_checks.py --new-only --elf <original-ELF> --output runtime/new-checks` with the approved SDK environment. This requires no PAK and never runs the ELF. To reproduce the necessary old regression, use `prepare_history.py --published-root <accepted-source> --proof-root <frozen-static-proof> --output runtime/before-source`, `run_before.py --root runtime/before-source --output runtime/before-results`, then `run_checks.py --legacy-only --before-results runtime/before-results --output runtime/current-results`. The14-mutant runner is `test_compiled_mutants.py --published-root <accepted-source> --proof-root <frozen-static-proof> --output runtime/mutants-check`. All tools are under `tools/gs_player_91130_owned`; each output directory must be new. `--proof-root` is optional when every exact static dependency is already present in accepted-source.
