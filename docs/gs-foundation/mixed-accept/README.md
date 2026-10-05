# Bounded mixed accept/event observation

This candidate implements the fixed source order at `0x4abb42`: explicitly write the one output count to zero, execute the actual `0x4ab78a` accept batch, then append actual `0x4ab9ce` events to the same storage and count. The original helper, setup, ADD, Init, transfer, Release and native wait bodies remain the published implementations. This is an internal, thread-affine observation operation. It does not restore the original application caller or create authentication, encryption, a complete event pump or application sessions.

## Actual source effects and NEW ownership

The operation reserves bounded storage before execution. Its count is source Unknown until the actual combined reset; CLR default zero is not evidence. Batch accepts at most the actual Known acceptor parameter08 and available output capacity. Each successful helper writes directly into a pre-reserved private current holder. The real same-body setter from Known acceptor40 precedes source flags/body-row writes and count increment. No current owner disappears between helper return and a counted row.

The event provider uses `capacity - count`, writes into the same output suffix and increments that same count only after flags and key writes. Source full-capacity success does not resize scratch, clear its knownness or call the kernel. Scratch logical Count remains the requested remaining size; kernel N remains a separate actual observation. Kernel keys represent bound actual body/epoll-generation identities, not fabricated original native pointers. Padding and original raw pointer values stay unknown. Accepted and event roles are explicit distinct metadata, even when both rows refer to the same body.

Mixed-only admission additionally requires source epoll field20 to be Known, nonnegative and equal to the actual owned descriptor, including the full-capacity path. This is a NEW consistency restriction. Its exception is never source event result0. The standalone fresh event API retains its existing admission and runtime behavior.

The source batch result0 follows actual current/reverse-prefix cleanup; event is not called. Batch result1 proceeds to event: event0 returns combined0 while retaining every accepted owner; event1 returns combined1. These integers are results, not counts. A NEW exception has no combined source result, and keeps actual current owners, counted owners, partial output and actual provider results. Source rollback clears a row and decrements count before Release; a failed Release therefore remains in a private owning slot even when count is zero. Disposal scans all real holders, not the source count. A cleanup-pending or retired accepted holder cannot be taken as a usable connection.

## Retention, transfer and cleanup

`NewPrepareMixedAccept(capacity)` reserves an operation. `Recovered_RunOnce()` is admitted once. `NewTryTakeAccepted` transfers only the exact counted accepted wrapper after strict actual root, registration, candidate and body validation; it does not manufacture a wrapper or increment source refcount. Uncounted current holders and borrowed events are not takeable. Failure before a take leaves both the holder and take index intact. Whole-frame event scope still prevents Release of a taken owner until `NewEndBorrow()` has actually finished.

A failing undisclosed formal helper may retain its actual state in the bounded formal root. The bridge observes the actual first-free state slot before and after the unchanged helper while holding the same acceptor monitor. It captures only the newly retained matching state object from this call, with its PendingFailure journal. Neither slot number nor reused fd authorizes cleanup. If no such state remains, only that absence is recorded. Cleanup follows the captured actual state; if the formal root already finished it and the slot was reused, only that old state's completion metadata is consumed. No new Release is attempted on the replacement.

Lock order remains acceptor, candidate, body, buffer. The outer monitor spans the batch-to-event transition; the actual batch scope ends before event acquisition. The retained event scope is full-frame, thread-affine and exclusive. Other-thread shutdown waits for it. EndBorrow first captures bounded raw diagnostic bytes into already reserved arrays, then ends the event scope, then releases the outer monitor. Borrowed tokens permanently expire. Those copies contain no cleanup authority and cannot reconstruct a live token. If EndBorrow fails, no owner cleanup starts. Once it completes, cleanup attempts the matched undisclosed current helper and all current/countable owners in reverse order, continues after failures and retains failed real holders for retry. Source Release decrement/UnInit journals are the existing ones; there is no second decrement on retry. Matching cleanup remains available after acceptor shutdown. There is no finalizer or reaper; an abandoned explicit wrapper can remain retained in bounded roots.

## Application caller boundary

The source caller at `0x4865d7` can Release a connection while iterating readable/sentinel rows. The full-frame observation lease here forbids that, so the original caller cannot yet be attached. A future strategy needs an actual captured non-owning frame, then per-row actual live revalidation and a short borrow ending before that genuine owner's Release. Another occurrence of the body must be revalidated afterward. Arbitrary external flags/key values must never create access or cleanup permission; old tokens stay invalid. No such handler or future strategy is implemented here.

## Verification status

First production compilation succeeded. The initial test compile found one CS8602 nullable assertion; its full source, one-line patch and build log are preserved. Only the test's already-observed CapturedBatch dereference was annotated. Three new-suite build attempts occurred: one initial test compilation failure, then successful Debug and Release builds (0 warnings/errors) and runs. Each successful run passed 13 scenarios, 259 assertions and 34 actual own-loopback clients. Production bytes did not change after the first compilation.

The unchanged Batch and EpollEvents tests passed before/current in both configurations: 8 builds and 8 runs, all successful. Batch remained 8 scenarios/169 assertions/42 actual clients; EpollEvents remained 11/291/28. Exact stdout comparisons are recorded in `evidence/regression-comparison.json`; they are observations, not assumptions. The scoped static verifier passed 38 before pins, 36 unchanged dependencies, 10 contract groups, 8 unchanged resource method bodies and 8 negative inputs. Published original byte evidence passed 20 ranges, 8 direct calls, 3 function hashes, 3 indirect sites, 7 branches and 5 corrupted-input refusals. Compiled mutants were proposed but not executed; the parent bounded acceptance to these tests and its later independent fresh verification. Worker evidence does not claim that later parent acceptance or publication has happened.

Real tests use only owned IPv4 loopback. They exercise actual EAGAIN and actual duplicate-ADD EEXIST, same-body owning plus borrowed output, preserved partial rows, full-capacity retained scratch, current/helper failure roots, old-state slot reuse, cleanup journals and concurrent shutdown. Native negative epoll_wait/event0, EINTR, rare native Init0 and close errors are not deliberately forced in this suite. Their source branches remain static evidence, not claimed runtime observations. Fixed test probes observe real steps or inject NEW exceptions; production never treats them as success callbacks.

There are two production shared edits and one new production file, no old test changes, no project-reference changes and no new native exports. The new test assembly has its own precise Linux friend identity. Internal/friend access is trusted implementation visibility, not a security isolation boundary. NEW output capacity is 1..32; existing real formal/registration/buffer budgets still apply.

## Source-only acceptance commands

Use the existing approved SDK environment, serial compilation, no shared compiler and the agreed .NET window. From this candidate's root:

```sh
source /workspace/scratch/82170c2f696a/shared-game-dev-tools-20261004/env.sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
python3 -B tools/gs_mixed_accept/check_whitelist.py --published-root ../../target
python3 -B tools/gs_mixed_accept/verify_scope.py --published-root ../../target
python3 -B tools/gs_mixed_accept/verify_source_bytes.py --elf ../../analysis-inputs/SO2GameSvrD.unpacked.elf --reader ../../target/tools/gs_network/verify_elf.py --published-root ../../target
dotnet build tests/GsFoundation.MixedAccept/GsFoundation.MixedAccept.Tests.csproj -c Debug -m:1 -p:UseSharedCompilation=false
dotnet runtime/gs-foundation/mixed-accept/bin/tests/Debug/net8.0/GsFoundation.MixedAccept.Tests.dll
dotnet build tests/GsFoundation.MixedAccept/GsFoundation.MixedAccept.Tests.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet runtime/gs-foundation/mixed-accept/bin/tests/Release/net8.0/GsFoundation.MixedAccept.Tests.dll
```

For independent validation, copy only the exact whitelisted source/evidence and unchanged dependency files into a new location. Keep build products outside the frozen source list. `run_new.py` and `run_regressions.py` write result files, so use them only in a disposable copy after freeze. A clean main build requires the latest main source with only the three production overlay files applied. There are no project-reference or Compile Remove changes, and no need to reuse any earlier binary/cache.

## Parent portability correction

The first parent source-only copy was nested under `runtime/mixed-parent-source`. Its whitelist and original-byte checks passed, but `verify_scope.py` incorrectly filtered absolute path parts and therefore excluded every production input because an ancestor was named runtime. The parent had not yet run production tests. The final verifier removes this runtime predicate completely from the `server/GS` source traversal. ROOT/runtime is outside that traversal already. Any extra `.cs` inside server/GS, including a child directory named runtime, is rejected because SDK default Compile globs can include it.

The first proposed correction used relative parts; the parent identified that it would still hide genuine production sources in server/GS/runtime. That superseded tool and its five path observations are explicitly saved as intermediate evidence, not the final guarantee. Six final Python path cases reproduce the original ancestor-path failure, pass the final tool in the same copy, leave ROOT/runtime artifacts outside traversal, reject an extra source in server/GS/runtime, reject another unlisted production source, and pass again after only those extras are removed. The original tool, original freeze metadata, final one-line patch, parent failure description and reproducible scripts are preserved in `evidence/parent-validator-correction/`.

Production and C# test bytes are unchanged. No .NET build, run or MSBuild evaluation was used for this tool correction. The original 13/259/34 and 8-build/8-run evidence remains unchanged.
