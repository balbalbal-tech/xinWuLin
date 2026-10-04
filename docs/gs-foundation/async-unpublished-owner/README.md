# Unpublished Async object ownership

This slice constructs the existing actual managed `KG_AsyncSocketStream` and closes the caller's direct-destructor lifetime. Each body has one opaque owner. `NewDiscard` executes the existing `Recovered_Destructor` and then `NewDropOwnership`, retaining the original source reference count of 1 and unknown field +0x98. The source-known byte count stays 144. The vtable value is inert source-role metadata on that same body; no CLR or native vptr is changed. The old reference-counted `Recovered_AsyncStreamArena` remains unchanged and continues its separate Release→FreshCleanup path.

The native caller allocates 0xa0 bytes at 0x4ab62c and constructs at 0x4ab63a→0x4aa182. On a failed unpublished path, initialized flag -0x2c remains zero; 0x4ab70e skips UnInit. Calls 0x4ab73b→0x4aa2ae and 0x4ab743→deallocation at 0x13543c0 destroy the object, then 0x4ab75b closes the still caller-owned accepted fd. The entire 28-byte destructor only restores `_ZTV20KG_AsyncSocketStream+16` (0x1c20790). It does not decrement a reference, clear fields, close a fd or write +0x98.

The dynamic symbol table aliases allocation address 0x1355000 as both `_Znwm` and `_Znam`, and deallocation address 0x13543c0 as `free`, `cfree`, `__libc_free`, `_ZdlPv`, `_ZdaPv` and both nothrow forms. The direct call addresses establish allocation/deallocation, but cannot uniquely identify C++ scalar/array spelling. This slice deliberately makes no such source-expression claim. Existing frozen reports are left unchanged.

This implementation owns CLR objects, not native 0xa0-byte allocations. Removing ownership is observable; neither immediate GC nor native deallocation execution is claimed. It has no finalizer because this slice acquires only managed objects and exposes no native resource installation. Explicit disposal executes the recovered direct-destructor source writes. An abandoned arena is eligible for ordinary CLR collection; no abandoned-owner destructor execution is claimed.

The 1..32 live-object budget, dictionary, lock, opaque owner, discard statuses and failure probes are NEW management. A fully completed constructor is disposed on every later publication exception. There is no source cleanup for failure before constructor completion. Budget admission occurs before object construction. Repeat disposal and concurrent object/arena disposal retire each tracked body exactly once.

A body with non-null buffer/data or descriptor other than -1 is refused before removing its owner. This includes descriptor 0, which is valid in the original native domain. The guard never uses a scalar to close an OS resource. Arena shutdown first checks all tracked bodies and then destroys them. This all-object preflight is a NEW atomic admission policy; the original caller has a single-object cleanup path, not a recovered batch shutdown. On refusal, the same owner, source prefix and budget remain available. No public operation can produce this unsupported state; the refusal fixtures alter metadata only and do not own a real fd or receive buffer.

Fixed-capacity source tracing can saturate without throwing. Cleanup has no user callback or growable log. Counters accumulate actual completed constructions and destructions under the arena lock. Tests compare the real existing constructor's 27 writes, one actual destructor vtable write and one managed drop marker; the FreshCleanup marker must never occur.

`NEXT-DEPENDENCIES.md` distinguishes this completed lifetime from Init failure cleanup, full UnInit, receive-buffer ownership, source fd transfer and epoll registration. Exact byte/call/binding checks are in `tools/gs_async_unpublished/verify_elf.py`; the original input is read as data only.

## Validation

Set the official SDK environment and use serial compilation:

```
source /workspace/scratch/82170c2f696a/shared-game-dev-tools-recovery/env.sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
bash tests/GsFoundation.AsyncUnpublished/run-tests.sh --managed-only
```

For the additional pinned original-byte proof, set `GS_ELF` and `GS_NETWORK_VERIFIER` and omit `--managed-only`. `tests/GsFoundation.AsyncStream/run-tests.sh` checks the unchanged prior lifecycle and its original evidence. The new suite passes Debug and Release with 8 scenarios and 13,086 assertions each. The unchanged prior Async suite passes both configurations against the before and current sources, with 8 scenarios and 9,124 assertions per run. All six builds have zero warnings/errors. Four new static tests and seven unchanged prior static tests pass. All 15 bounded ownership mutants compile and are killed by assertions; compile failures and timeouts do not count as kills. Detailed results are frozen beside this report. The parent performs the clean latest-main integration build separately; this worker does not claim that result. No test executes the original GS, vendor code, Lua or world/config-derived inputs.
