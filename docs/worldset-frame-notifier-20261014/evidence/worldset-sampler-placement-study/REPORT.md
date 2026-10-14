# WorldSet sampler placement and frame notification: bounded static study

2026-10-14. Static only. No target execution/loading/emulation, SDK, Host edits, Git or publication. Existing sealed packages remain unchanged.

## Result and next boundary

The time24 sampler belongs inside WorldSet 0x6e7f4e, after its player frame notifications, service calls, conditional counter/config/file work and global mission callback; before local-time callbacks, active-region-count reset and per-world traversal. Calling it after Breathe does not reproduce this ordering. The full WorldSet FDE is 2037 bytes, [6e7f4e,6e8743), 470 instructions and 61 direct callsites. A separately authorized complete network helper 64e55c is only 95 bytes, [64e55c,64e5bb). Total byte-matched scope: 2132 bytes, two complete FDEs.

Important new finding: helper 64e55c emits native five-byte `60 + raw accepted-frame DWORD little-endian`. Its caller supplies a frame argument, but the helper ignores that argument and freshly reads global+1c. It probes the sender pointer, then freshly reads the pointer again for invocation. This offers a small independently recoverable network component. It does not establish a mobile6/7 clock producer.

A second new finding is the outer world's exact-zero return cleanup. The current managed WorldLoop accumulates Update results as active-region counts; the original outer does not. Existing artifacts are not revised here. The current mobile Host's EMPTY world-set domain does not exercise this populated-world discrepancy; this is a blocker for future source-compatible nonempty wiring, not evidence that current gameplay runs this wrong cleanup path.

## Fixed inputs and verification

Original ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. INPUT_IDENTITIES.json pins prior global-raw-counter24-study and recovered sampler. MAIN_IDENTITIES.json records official main6878b0d09b2ee02ed761c7eb71114d15914faf07 Lifecycle, WorldLoop and mobile codec bytes, verified against Git blob identities; remote receipts retained. MOBILE_IDENTITIES.json pins prior original jian2Code decompiled contract sources, unchanged from prior clock study's SOURCE_PINS. No new runtime claims follow from these reads.

extract_static.py reproduces full instruction windows from ELF PT_LOAD bytes and asserts contiguous decode and exact byte equality. ASM_RANGES, CALLS, BRANCHES, STRUCTURES, LSDA and LITERALS preserve evidence. Objdump nearest symbol labels are not treated as exact function names. Calls not recovered below remain mandatory opaque services, not assumed no-ops.

## 1. Before sampling, in actual order

All global base and pointer reads described as fresh must remain distinct. Arithmetic of native DWORD values wraps; comparisons explicitly marked signed must not become unsigned.

1. Entry6e7f4e: capture this in RDI. Zero nine DWORD timing slots at6e7f63..6e7f83; then call imported clock at6e7f8a and capture low32 baseline. No boolean success contract is proven.
2. Player iteration6e7f92..6e8027: cursor starts0 and first jumps to next. At6e7ffa freshly read global+12a9e0 pool, call4d56b8(pool,cursor) at6e8010; continue for any nonzero EAX, including negative raw values. Body freshly reads pool again and calls4d4f3c(pool,cursor) at6e7fb1. Null player skips. Read signed DWORD player+178; only >0 qualifies. Then freshly read global+1c into EDX, read player+2fc into ESI, freshly obtain global-function base, set RDI=base+2950 and call64e55c at6e7ff5. There is no positive-link check or frame&15 gate on this notification. This is not the later region Player visit.
3. At6e8027 clock low32 minus baseline saves timing0. Call4f2fdc() at6e8032, pass its EAX to c3aa84 at6e8039. Clock6e803e saves timing1.
4.6e8049..6e8099: freshly read signed global+172c4c; if >0, freshly read it again, subtract1 wrapping, freshly obtain base and write; freshly read again and if exactly0 freshly write global+172c48=0. No other branch writes these fields here.
5.6e8099..6e8237: call8fe8dc(fresh AntiPlug config). Nonzero then fresh frame+1c signed >= this+2d0c is required. If qualified,8feb6e(config) returns captured interval. When signed this+2d0c>0: fresh global+172bb8 increment/write; fresh read captured for equality against8fe8be(config); on equality call8fede0(config), freshly store result to+172bb8. Construct ofstream44b0f8; call6ee8d1(0x10,0x20), open44bfe8 `AntiPlugPicIdx.txt`, bool44aed8. If true, freshly read+172bb8, write int44b278 and close44bd98. Destructor44bac8 normal and cleanup. Finally fresh frame + captured interval*0x438 wrapping writes this+2d0c. Units of interval and constructor/config state remain unproved; do not invent defaults.
6. At6e8237 freshly obtain global mission array and call6eeb1e at6e8241. Clock6e8246 saves timing2. Only now is sampler reached.

## 2. Sampler and immediate continuation

6e8251 freshly reads frame+1c. If frame&15 !=0 jump6e82c5. Otherwise time(NULL)44b9d8 at6e8267 returns full64 T, captured on stack; fresh global base, low32(T) committed to+24 at6e827d. This is exactly the already recovered sampler boundary; return-1 is not checked.

6e8280..6e82c5, only on sampled branch: localtime44b868(&captured64T), capture pointer. Read DWORD minute tm+4 first, then hour tm+8. Call getter d5f486, then d5f93a(instance,capturedHour,capturedMinute). Call getter d6d65a then d6ec8a(instance,originalTmPointer). No null guard. Minute/hour remain captured across first getter; the second callback gets the original pointer and could observe mutations. Failures do not roll back global+24.

At6e82c5 clock saves timing3. Fresh nActiveRegionCount pointer, write DWORD0 at6e82d7. Initialize index0, jump to condition6e8396. This reset occurs after optional localtime callbacks, not before notifications or sampling.

## 3. World traversal and exact-zero cleanup

Condition6e8396 freshly reads signed count from g_GlobalValue (different object from g_GlobalVariable), loops while count > signed index. Each body re-reads this+0 world-array base; world address = base + signextended(index32)*0xc70. Call6d9762(world) at6e8306. Any nonzero result bypasses cleanup. Exactly zero executes all three in order:

- At6e8349 call f6108e(this+2d10, freshly resolved world's DWORD+0xc minus0x10000 wrapping).
- At6e836b call6dd7ac(freshly resolved world address).
- At6e838d call6d8bac(freshly resolved world address).

Index increments wrapping at6e8392. Dynamic count is re-read each condition; world base is re-read before each helper. No caller accumulation of Update return into nActiveRegionCount exists. A callback may change base/count; replacing with a fixed collection snapshot changes semantics. The world-update body and cleanup helpers are outside this study and mandatory.

## 4. Tail retained as mandatory outer dependencies

After traversal:8dc32e(fresh extension object,fresh frame); a4a504(fresh global-function object,fresh global+24);6e8a42(this). Clock saves timing4. Fresh frame&15==0 calls81c3da(this+18). Fresh frame&0x3fff==0 enters diagnostic world/player/NPC count logging: dynamic world count/base, world+0xc!=-1,6d9106(world),c_str44c0f8(world),f6029c;4d532e(fresh PlayerPool),4d527c(fresh NpcPool),6eebae(fresh global+12a9f8). Exact strings are in LITERALS.

Clock timing5;77dc06(fresh global+12aa00); clock timing6; a1a6c0(global+172d48),a2d3f0(global+172db0),a78d2a(global+172de8), each freshly resolved; clock timing7;af176e(fresh rank object); clock timing8; final clock. Unsigned low32 elapsed >1,000,000 computes backward differences of timing slots and logs with fresh frame. Do not omit tail services or fabricate timing locals when presenting a full-function implementation. Complete direct callsites are in CALLS.json; timer labels are analytical.

## 5. Exceptions and prefix state

Main LSDA at1996674, raw bytes and decoded ranges retained. Type table omitted. [6e8191,6e81e2) has action0 landing6e81e4: destroy ofstream then unwind. Other listed ranges have no landing. There is no catch-all false/zero conversion. A later failure preserves earlier notifications, decrements, config writes, sampler+24 write and completed world cleanup calls. Neither helper nor outer establishes rollback/retry. Native faults are not equated with ordinary managed exceptions. Sender callback normal return value is not inspected by outer, and is not delivery acknowledgement.

## 6. Complete 64e55c network appendix

At entry RDI/ESI/EDX saved. Saved RDI and EDX never subsequently read. Packet local[0]=0x60 at64e56f; fresh global+1c read at64e57a stored unaligned packet+1. Then fresh global+130b20 read64 at64e587. Zero skips sender and returns normally. Nonzero triggers another fresh global+130b20 read at64e59a; no second null guard. Invoke captured second pointer at64e5b2 with EDI=captured link raw32, RSI=packet address, EDX=5. High-bit link values retain raw32 ABI; no link eligibility filter exists here. A first valid pointer followed by zero/changed second pointer must not silently reuse the first or turn into no-op. Unknown target resolution stays mandatory.

Example payload for frame0x11223344 is `60 44 33 22 11`, irrespective of outer EDX frame argument. Payload frame read precedes both pointer probes. There is one indirect invocation, no direct calls, no packet timestamp/epoch/float and no source-capacity queue in this helper. No native runtime execution was performed.

## 7. Mobile contract comparison

Fixed official MobileClockCodec and original mobile GAME_OPCODE/GameSessionHandler/MoveProver are included. Original enum6 is SMSG_SYNC_MOVE_TIME,7 is CMSG_SYNC_MOVE_TIME, so direction matters too. Handler6 reads U64 and calls MoveProver.SetServerSysTime. MoveProver uses monotonic realtime*1000 and offset arithmetic, establishing milliseconds, not accepted frames. Its outgoing tick writes clamped deltaTimeView and surplusTime floats then U64 SyncServerSysTime; existing contract7 encodes F32/F32/U64. This separate movement clock is not AppTime Unix time. Current codec6 payload8B and7 payload16B cannot be replaced with native60's4B frame payload. Neither frame/18 nor seconds*1000 is a proven source adapter or scheduling rule. The helper supplies no delta/surplus/epoch information. Original GameSession binding remains in the prior fixed mobile clock study; no broad mobile graph was reopened.

## 8. Concrete minimum implementation recommendation

First recover the 95B frame-notifier as a standalone source-compatible component with required fresh raw reads and indirect sender resolution. Test ignored input frame; payload-read-before-probes; first-null skip; changed second target; second-null rejection; raw high-bit link; sender exception and prefix effects. This requires no fabricated constructor, world array, modern mobile mapping or Host cadence.

For sampler integration, implement a separate bounded WorldSet outer coordinator, with explicit mandatory provider interfaces for player next/find, raw config/counters, pre-services, mission, full64 localtime/callbacks, dynamic world count/base/update/zero-cleanup and tail services. Existing sampler can be called exactly after mission/timing2; preserve its saved full64 sample for continuation. Clock baseline/timing locals must survive the split. A restricted test domain may assert AntiPlug predicate false and finite player/world traversal; unsupported observed branches must fail explicitly, not silently skip. This is test scaffolding until live providers are source-qualified.

Existing Lifecycle accepted-frame gating/message-before-main sequencing is reusable as a named, limited outer seam. Existing sampler bytes/contract are reusable. Existing WorldLoop snapshots, count-return interface, NEW generations, optional callbacks and EMPTY Host cannot supply missing native state. No source-qualified live world-array/pool/config/sender initialization has been established. Therefore no safe one-line Host hook is recommended. Small next work is notifier + explicit coordinator tests, followed by source proof for live providers; not unrestricted business recovery.
