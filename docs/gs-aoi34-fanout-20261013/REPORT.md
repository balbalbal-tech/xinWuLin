# GS default-null 0x34 AOI fanout isolated recovery

2026-10-13. This is an isolated source-derived candidate ending at synchronous sender invocation. It does not run or emulate GS, wire Host/NEW32/NEW36, implement socket delivery, or invent a GS↔jian2Code bridge.

## Verified result

- Offline Roslyn compiler 4.11 / SDK 8.0.425 with explicitly pinned net8.0 reference assemblies: build PASS. No restore, NuGet, MSBuild, server, network, or original-target execution.
- 12 independent source-first fixtures: 3,552 exact raw-read/send events and 131 sends match the frozen oracle. The candidate executable receives only INPUTS.json; expected events are consumed afterward by a separate comparator.
- 19 additional focused cases use constructed sparse raw arenas, embedded head/tail sentinels, node-index chains and real player/NPC/secondary pool layouts. No prefiltered recipient array enters the production kernel.
- 10 compiled source mutants fail their designated behavioral assertion; compile/infra errors are not counted as kills. The baseline PE was rebuilt and all 19 focused cases passed afterward, followed by a complete final rebuild and 12-case record/comparison.
- Eight additional comparator-negative probes reject missing/duplicate cases, changed raw loads, missing head reads, incorrect sends, false backing identity, changed packet bytes and incorrect termination.
- Shared type identity is retained: IRecovered_CheckerRawMemory is owned only by GsFoundation.InplaceAttributeCallers, while IExternal_CheckerRoutingBoundaries is owned by GsFoundation.CheckerRouting. The new assembly references those real assemblies; it does not copy their type definitions.
- Final independent source/PE review PASS: it parsed PE metadata and call tokens without executing a PE, confirmed the harness calls the actual kernel and checked final restored source, DLL, actual and negative-log identities. See source/FINAL_REVIEW_RESULT.json and source/INDEPENDENT_SOURCE_REVIEW.md.
- Standard csproj/MSBuild build was NOT run or verified. Original-GS execution, native CPU emulation, socket delivery, client consumption and protocol bridge validation were NOT performed.

## Source boundary and implementation

Production: server/GS/Aoi34Fanout/Recovered_Aoi34Fanout.cs.

Recovered_FanoutConstructedNpc64844a specializes the original 0x64844a entry to constructed KNpc. It retains the source vptr read and vptr+0x10 target read. Only the proven 0x5d74e8 constant-return-1 leaf is recovered; the arbitrary native function pointer is never executed. The alternate sourceObject virtual +8/player-to-NPC path is outside this API and is not claimed as recovered.

The nullable byte[] overload preserves source-null then packet-null early returns. The Span overload is for a non-null routing borrow; an empty present buffer is a NEW rejection. The original net-command this argument is deliberately unused, since region modifier lookup uses the current global-function GOT binding.

The kernel retains:

- raw signed source world/region reads, subworld and region strides, current-region then eight neighbor order, repeated region-array and neighbor loads, valid neighbor zero, duplicates and self-neighbors;
- two embedded sentinel chains, exact Head/Next repeated loads, signed pool lookup including index zero, source-order player/NPC/global reads;
- player link/flag4 gates and pointer-identity self exception, plus the separate secondary gate without modifier or self exception;
- shared signed budget decremented for every visited body, including filtered bodies; Next after decrement; second head and neighbor/head reads even after budget exhaustion;
- live modifier34 first-QWORD load for each eligible player, then current sender capture, then current link reread; no adjustment read when method is null;
- the same packet backing storage across players, secondary recipients and regions, and the unmodified original signed length argument; normal sender return values are ignored.

New_Aoi34RoutingAdapter composes the real routing builder's whole-AOI boundary into this kernel. Direct sends still forward to the same external sender interface. Focused tests call the real Recovered_CheckerRoutingSource.Recovered_BuildAndRoute34 and validate the encoded 0x34 bytes reaching this raw fanout path. No existing production module was edited.

## Explicit NEW domain restrictions

The caller supplies declaredGlobalFunctionIdentity and attests constructor-owned provenance: the table was initialized by 0x6483e4 and has its default-null slot34. This is a prerequisite, not historical construction proof performed by a read-only kernel. The kernel does not initialize, own, rewrite, or freeze the raw table. It verifies the observed GOT identity at every eligible player and still reads the actual slot34 first QWORD.

Changed global-function identity, nonzero slot34, unsupported virtual target, other opcode, absent owner declaration and invalid managed shape are NEW managed guards. Nonzero methods are neither treated as no-op nor executed. A midway rejection leaves all earlier synchronous sends issued; it does not roll back, advance the rejected body, retry, or fabricate success. The original GS would instead attempt its member-pointer dispatch.

Checked address arithmetic and raw-provider readability faults are NEW safety boundaries. Invalid pool objects that the source dereferences without a null gate still reach the corresponding read and fault; they are not silently skipped. A null receiver-NPC lookup that is never dereferenced on this null-modifier path is not given an invented rejection.

The normal domain is stable readable objects, serialized synchronous execution, no reentry/concurrency/alias mutation, and no sender retention or mutation of borrowed storage. Scripted changes used to observe fresh sender/link/table reads or midway refusal are explicit test probes outside that normal-domain guarantee. They do not establish runtime mutation, threading or reentrancy support.

## Negative checks

The 10 real compiled mutants remove the self exception, remove budget consumption, stop neighbor processing after exhaustion, reject pool zero, collapse repeated Next loads, ignore nonnull modifier, reuse the earlier link, copy packet per recipient, read null-method adjustment, or select +0x130b28 instead of +0x130b20. Each fails a designated behavioral check. See validation/negative-checks.json.

## Evidence and reproduction

source/ contains original assembly excerpts, contracts, ELF/data hashes, independent frozen inputs/expected traces, the source preparation script and comparator. The source author froze these before reading candidate production. Small prior evidence dependencies are copied under source/dependencies with their original paths and hashes. The large original ELF is not copied.

DEPENDENCIES.json pins prior source module files and the checker-routing candidate prerequisite. Prefer repository paths; exact-hash workspace candidate paths are a development fallback. The dependency is explicit: this package does not pretend CheckerRouting was already published when it was built.

Run from the project/workspace root, substituting local paths:

    python3 docs/gs-aoi34-fanout-20261013/reproduce.py --root . --sdk <local-dotnet-8.0.425> --out <local-output>
    python3 docs/gs-aoi34-fanout-20261013/source/compare_actual.py <local-output>/logs/actual.json
    python3 docs/gs-aoi34-fanout-20261013/negative_checks.py --root . --sdk <local-dotnet-8.0.425> --out <local-output>
    python3 docs/gs-aoi34-fanout-20261013/source/verify_evidence.py --root . --elf <original-SO2GameSvrD.unpacked.elf>
    python3 docs/gs-aoi34-fanout-20261013/negative_comparator.py <local-output>/logs/actual.json --output <local-output>/logs/negative-comparator.json

The candidate workspace uses the same commands under its overlay/docs path. The reproduction script verifies every dependency and SDK reference hash, uses an exclusive .sdk-owner.lock, refuses a preexisting dotnet process, and invokes Roslyn with /nostdlib+, /checked+, /warnaserror+, /deterministic+ and explicit references. It preserves separate prerequisite assemblies and records exact commands, response files, source hashes, dependency hashes and final PE hashes. The negative script restores the baseline in a finally block and retests it.

Final baseline identities:

- Production source SHA256: 04f9ede592b11867239b5ec2553911e5946304f9022e1ae2f248dbfa3a60de54
- Kernel PE SHA256: f87e1c9709bef5bc1adbaeaba6b966b1ca0b97dd279859c4655d35360ffc2a25
- Harness PE SHA256: 7de5a802a5125c4c04502e769077b7ece50fb812339d3bb54c554b01216d73a5
- Frozen input SHA256: f609e2100216c167995c212297bfea3ab375be348e1543ce4bebb688d635488c
- Final actual SHA256: febdad31c6097bc63453b52c23e33432bd6dbdb8da61dfd364fc99f36e2a5b45

These are isolated recovered-normal-domain results, not native invalid-memory equivalence, transport delivery, Host integration or a full game-client/server restoration claim.
