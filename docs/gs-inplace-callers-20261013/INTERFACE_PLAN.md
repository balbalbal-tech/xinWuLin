# Additive in-place slot1..6 callers

Two new production files in namespace `Jianxia2.Server.GS.InplaceAttributeCallers`:

- `IRecovered_CheckerRawMemory`: Read8/16/32/64 with an opaque ulong address and exact-width unsigned result. Providers are synchronous read-only, may observe the actual checker at every load, and must not reenter or write to checker. Tokens are not dereferenced in the managed process.
- `Recovered_InplaceAttributeCallers`: six distinct public void `Recovered_RunSlotN(Span<byte> checker, ulong npcAddress, IRecovered_CheckerRawMemory memory)` entry points; this is not a dispatcher. Each receives the complete borrowed 448 B view. Calls only the already sealed native BYTE-count helper overloads.

No old production source is modified. No local count, copyback, pending/cache copy or expected-value injection. Slot1 QWORD calls the actual ThreePair in-place overload.

Owner resolver: nested flags, signed NPC+13c, GOT QWORD, pool pointer QWORD, negative-index gate, signed pool count, array pointer, entry QWORD, in that order. Retain only the resulting owner identity through the original slot.

Slots1..3 preserve the native null-NPC early return before shape validation; slots4..6 do not turn null into a successful return. NEW guard at the first reached zero-base dereference prevents a port accidentally mapping base0+offset as a legitimate object. In slot5 this applies only when stage4 reaches owner+92a90, after any successful prefix. Slot6 retains the native whole-slot owner-null return.

Normal domain requires nonzero readable base objects and nonoverflowing address addition at each reached load; guards outside it are NEW managed behavior, not native fault equivalence. Count0..5 only; shape validation is NEW and does not add a count5 capacity shortcut. No concurrency or lifetime claims.

Tests independently freeze JSONL gzip input and expected files. The production raw-port harness logs complete 448 B snapshots before real raw reads and final views, including source faults. It must not load expected files. Old six caller tests run unchanged against the original sources and new helper dependencies. Direct local Roslyn uses fixed net8 refs under flock; no restore/MSBuild claim.
