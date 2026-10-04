# GS first userdata and two tag stores

This stage follows the actual `f991cc -> f869de(16)` call after the fixed eleven-entry registration. It creates the first owned userdata, returns a view of its actual same-allocation payload, reuses the two proved `f8fef3` tag appends, writes their returned values into the payload, and stops before `f99210 -> f85365(-1)`. No userdata TValue duplication/upvalue, FILE/stdstream binding, finalizer callback, or original/native/Lua function body is implemented here. Exact function addresses remain the recovered names; no public Lua source name is inferred from the version literal. The checked ELF symbol table supplied no exact `f869de`/`f8eece` function-name mapping.

## Object identity and source writes

The original first userdata request allocates `16 + 40 = 56` bytes at `f8eef7`, with a null old pointer. The recovered object owns one actual 56-byte raw array and a matching 56-byte knownness array. Its 16-byte payload is a view at byte offset 40 of those same arrays. There is no second payload allocation and no string object standing in for userdata.

The original stores are retained in order:

1. `f8ef0c`: header `+20` mark DWORD = 0
2. `f8ef17`: header `+18` next = null
3. `f8ef27`: header `+10` length QWORD = 16
4. `f8ef2f`: header `+00` object tag DWORD = 0
5. `f8ef4e`: header `+08` denotes the actual same-allocation payload view
6. `f8ef69`: source `b0` increases by **53**, exactly `16 + 37`; allocation size remains **56**
7. `f8ecec`: next receives the actual old userdata bucket head
8. `f8ed0a`: the actual initial bucket publishes the new header object
9. `f8ed1d`: userdata count changes 0 -> 1

The userdata domain is the existing receiver `+70/+78/+80` domain, separate from the string `+58/+60/+68` domain. Initial size is actually 1, so `(payload_pointer >> 3) & (size - 1)` is zero for every possible pointer. The implementation uses this proved result without constructing native or CLR addresses. It rejects a second userdata or a different bucket domain. At `f8ed34`, unsigned `count=1 <= size=1` returns without resizing either bucket.

`f86a15` stores the userdata **header object** into the current stack payload. `f86a20` separately writes TValue type 0. The source rereads current top at the required points; after the actual limit check, `f86a5a` advances top, and `f86a61` returns the **payload view** from header `+08`. Header and returned view are distinct typed objects with the same backing owner. Type 0 is not nil type 1. The producer never initializes any of the 16 payload bytes; unknown CLR-zero bytes remain source-unknown.

The caller then executes existing `f8fef3` twice. These actual calls return tags 6 and 7 while retaining the same eight-row tag array, adding 128 source bytes each. `f991e5` writes 6 to payload `+8`; `f991f8` writes 7 to payload `+c`. The first eight payload bytes, reserved for later reference IDs, remain unknown. The userdata header tag stays 0. The next real missing behavior is the userdata TValue duplication at `f99210`, followed later by userdata upvalues and other distinct resource operations.

## Physical ownership, budgets, and failure prefixes

The bucket owner holds the actual new object even before native-style bucket publication, so every partially allocated/initialized prefix can be reclaimed. A separate typed userdata head array and evidence byte belong to the actual initial bucket. Stack userdata references have their own actual array and evidence bit; existing string/closure/table payload stores clear an overwritten userdata reference at the payload store, and userdata payload stores clear those old typed references. No raw pointer bits are fabricated.

NEW budget charges are 112 for object raw/knownness, 9 for one bucket reference/evidence slot, and stack Capacity × 8 for userdata reference slots. At startup argument 10000, the added tracked charge is `112 + 9 + 80480 = 80601`. The existing raw bucket bytes and cell flags are already charged and are not charged twice. These are held backing/reference-slot charges, not total CLR allocation or original GS heap size; object headers, the payload-view object, diagnostic receipts, JIT and runtime overhead are unmeasured.

Public production runs synchronously to normal completion or a stopped prefix. Internal, owner-bound advance steps support verification of every original store without exposing a public callback or partial-progress API. Tests inspect the real arrays, fields and references at each step. Stops after object charge, bucket publication, count publication, stack payload, or full-stack checks retain exactly the already-reached source effects. On stack failure, no payload return or tag-store success is manufactured.

Prefix Dispose drops borrowed references and receipts only. Stack Dispose drops its reference array but does not release bucket-owned userdata. Bucket-owner Dispose invalidates the object and every payload view by releasing their shared arrays; cold aggregate Dispose releases all actual owners. The historical source `b0`/count effects are not decremented by this NEW cleanup.

For the fixed normal path at startup argument 10000, final top is 1, userdata size/count is 1/1, tag last index is 7, and `b0=170192`. The source increase is `53 + 128 + 128 = 309`. Existing strings, closures, global tables and the string bucket retain their prior identities and contents.

## Original GC evidence, not executed behavior

The ELF also establishes the distinct source release path. Type-0 marking dispatches to `f8a47f`, which marks header `+20`. In `f8aab8`, a marked object with non-forced collection is retained and its mark is cleared. An unmarked object, or forced collection, is instead unlinked from the bucket at `f8ab36`, linked into its tag-row `+78` pending chain at `f8ab59/f8ab7a`, and then has `length + 37` and count deducted. Its memory is still held at that point.

`f8ad82` later removes pending objects from tag chains. `f8ac93` checks tag-row `+68`; a null gc method returns without a call, while a non-null one reaches an unrecovered function-call path. Only afterward does `f8ae14 -> f8b008(size=0)` release the **object base**, never its interior payload view. This source sequence is evidence only. The candidate does not run a collector, mark objects, drain tag chains, call finalizers, or claim these source release effects when performing NEW Dispose.

## Compatibility and reproduction

Exactly six shared files are changed, with full before bytes and six reversible deltas: BucketStorage, StackTablePush, StartupClosure, StringValue, ColdStorage, and HostLibraryRegistration. TagTable, old Capture, and the fixed string-upvalue domain are unchanged. The two new sources implement userdata storage/producer and the fixed caller prefix. Existing same-receiver CWT ownership is retained.

The new tests cover both object/view identities; all 56 source-byte observations; the 13 internal transitions and 14 cleanup cutpoints; metadata/body budgets; real bucket/read/count/stack/limit failure prefixes; mixed-type overwrites; foreign/disposed owners; actual tag6/tag7 stores; and zero NEW held backing after final cleanup. The independent ELF/byte model checks exact opcodes, source order, masked first bucket, non-resize decision, partial byte knownness, accounting, and the separate GC evidence.

The bounded affected before/current matrix covers BucketStorage, StackTablePush, StartupClosure, ColdStartup, BaseOpenTail and HostLibraryRegistration. It compares old JSON bytes, checks reversible source import and default project references, and regenerates static evidence exactly. No historical recursive matrix, Debug run, or whole-server build is claimed by this stage.

From the stage root after the serial build window is granted:

```sh
source /workspace/scratch/82170c2f696a/shared-game-dev-tools-recovery/env.sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_FOUNDATION_REPO="$PWD/../../target"
export GS_ELF="$PWD/../../analysis-inputs/SO2GameSvrD.decoder-verified.elf"
sha256sum -c docs/gs-foundation/lua-userdata-initialization/SHA256SUMS
bash tests/GsFoundation.LuaUserdataInitialization/run-tests.sh
```

Final staged acceptance: 43 managed scenarios / 542 checks; 1,560 independent source/byte checks across 10 outcome vectors and 14 phase snapshots; 35 exact compatibility checks; 14 clean Release builds. Six affected before/current suites produced 12 byte-identical JSON outputs. The prior eleven-entry source model also passed 24,897 checks against the exact before sources. The initial test-only nullable compilation diagnostic was fixed before this final successful run; no Debug or whole-server build is claimed.
