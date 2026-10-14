# Global +0x24: sampled time producer and bounded write survey

Static-only follow-on finding, 2026-10-14. No GS execution/emulation, SDK, code change, Host wiring or broad DB/script investigation. Earlier sealed reports correctly retained this field as unknown within their inspected scope; those artifacts are unchanged. This independent report records new producer evidence.

## Result

**The confirmed producer stores the low32 bits of imported `time(NULL)` into `g_GlobalVariable+0x24`, at0x6e827d.** It is a periodically refreshed seconds-valued time sample, not the accepted-frame counter, a millisecond timer or an incrementing private counter. The callsite is in WorldSet update0x6e7f4e and runs when the currently read accepted-frame DWORD+0x1c satisfies `(frame & 15)==0`.

The refresh occurs after core accepts/increments a frame and completes the all-world message pass, and before the WorldSet's per-world update loop. Each active Region later performs its own independent `time(NULL)` sample for its Player stage. Those two samples can differ, and their widths differ: global+24 stores32 bits while Region preserves/passes the full64-bit value.

The source does not check `time` for failure before the store. A returned signed64 -1 therefore writes `0xffffffff`. It then passes the full saved64-bit sample to `localtime` and further callbacks. A later failure does not undo the already-committed global DWORD write. No monotonicity, fixed wall-clock interval, observed runtime frequency or readiness follows from the16-frame condition.

## Source identity

- Original ELF: `/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf`.
- SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
- `readelf -Wr`: GOT0x1e8e4c8 is `R_X86_64_GLOB_DAT g_GlobalVariable`, symbol address0x1f67ea0. This is not the differently named `g_GlobalValue` at0x2e595a0.
- Field address:0x1f67ec4, width4. Symbol object extent0x1a3010.
- `44b9d8` is the PLT entry jumping through0x1e8eb90, whose relocation is `time@GLIBC_2.2.5`. `44b868` similarly resolves `localtime@GLIBC_2.2.5`. The API identity, null argument and actual result/store instructions establish the time provenance; the label “counter” alone does not.
- Fourteen narrow contiguous ranges,1,559 bytes, were regenerated with objdump and byte-matched against ELF load segments. `ASM_RANGES.json`, `ELF_STORAGE.json` and readelf excerpts retain the evidence. No imported function was called by this study.

## 1. Exact producer order and integer boundary

`source/worldset_refresh.asm`,0x6e8251..0x6e82c5:

| Address | Operation | Consequence |
|---|---|---|
| 6e8251 | Read global-variable GOT | Capture base for the frame read only. |
| 6e8258 | Read DWORD global+1c | This is a fresh current frame observation at the refresh gate. |
| 6e825b..6e8260 | AND15, test, branch nonzero to6e82c5 | Gate is low-four-bits zero. Negative signed frame patterns also participate; e.g. -16 passes. No positive-frame guard. |
| 6e8262 | EDI=0 | `time` receives null, not the address of global+24. |
| 6e8267 | Call44b9d8 (`time`) | Real mandatory external time observation. |
| 6e826c | Store full RAX in local QWORD rbp-58 | Preserve original64-bit sample for later localtime. |
| 6e8270..6e8274 | Reload sample; EDX=EAX | Explicit narrowing to low32; no range check/saturation. |
| 6e8276 | Fresh global-variable GOT read | Destination base is re-read after the time call. |
| 6e827d | Write DWORD[destination+24]=EDX | Confirmed code write. |
| 6e8280..6e8287 | Address saved QWORD; call44b868 (`localtime`) | Uses the full saved time, not sign/zero-extension of the truncated global DWORD. |
| 6e8294,6e829c | Read tm minute/hour fields | No null guard on returned tm at this source point. |
| 6e829f..6e82ac | Getter d5f486; callback d5f93a | Subsequent business boundary; not recovered here. |
| 6e82b1..6e82c0 | Getter d6d65a; callback d6ec8a(tm) | Subsequent event boundary; not recovered here. |

If the gate fails, none of the time/localtime/callback operations in this block execute and the field is not refreshed here. If `time` normally returns any64-bit bit pattern, its low32 is stored without a branch. In particular: -1→ffffffff;2^32→0;2^32+k→low32(k). This is a bit-level source fact, not a suggestion to treat failed/unavailable observations as zero or to repair them.

The imported time API supplies seconds since its epoch. This is not evidence that samples strictly increase: host wall-clock adjustments, repeated seconds, truncation and failures remain possible. The code neither clamps backwards values nor converts them to elapsed milliseconds.

The gate is tied to the *read frame value*, not a new timer. At a constant nominal target18 and ideal progress,16 frames correspond nominally to16/18 second, but the source makes no fixed wall-time guarantee. Pauses, fallback acceptance, changes of frame rate, callback duration or repeated/reached invocation patterns invalidate such a scheduling promise. No new cadence should be introduced from this observation.

## 2. Caller chain and when each time value is observed

The retained direct-call survey found the following named callsites in the existing full static listing; byte-confirmed narrow ranges establish their local order:

1. `KCoreServerShell`-shaped update0x67b442 calls elapsed helperf6299e at67b464, then acceptance gate67b2e5 at67b471. Rejection branches away from the accepted world work.
2. Accepted path reads global+1c, adds1 wrapping32 and writes it at67b4d3. This is separate from global+24; increment is not a `time` sample.
3. Other accepted-frame work occurs, including8d5ce0. The all-world message pass6e8744 is called at67b668.
4. The all-world update pass6e7f4e is called at67b698. This is the sole direct call to that function found by the named-target scan.
5. WorldSet performs earlier player/mission/service work, then reaches the frame gate6e8258 and conditional time-store block. This study does not replace those earlier services or claim the gate is reached despite a failure there.
6. After normal return from the block, the WorldSet world-index loop calls6d9762 at6e8306. Thus the sampled global DWORD is refreshed *before* per-world updates in this reached pass, not once per world or Player.
7. World6d9762 checks its exact -1 validity fields, checks active Regions, and calls Region6ce6a4 at6d97fd.
8. Region's Player phase independently calls `time(NULL)` at6ced9e and saves full RAX at6ceda3. It subsequently passes that same saved64-bit T as RSI at6cedf2 to Player4dc0c2 at6cedf8 for each reached Player node.

The source has intervening callbacks. Therefore retain fresh loads at their actual points; do not pre-capture one “global clock context” and substitute it everywhere. On a gate-failing frame, global+24 may retain an older sample while Region T is newly sampled. Even on a refreshing frame, time may advance between the WorldSet and Region calls, or between different Regions.

| Value | Producer/width | Meaning and limitation |
|---|---|---|
| global+1c | Accepted core path, wrap32 increment at67b4d3 | Accepted-frame count. No seconds conversion. |
| global+24 | Conditional WorldSet `time(NULL)` at6e8267; low32 store6e827d | Cached seconds-valued time sample. No monotonicity or fixed refresh latency. |
| Region T | Independent `time(NULL)` at6ced9e; saved64 and passed to each Player | Same-Region-stage full time sample, not global+24 reload. |
| timer f6299e | Separate gettimeofday-derived elapsed arithmetic | Existing clock study covers it; not the global+24 producer. |

## 3. Initialization evidence and finite write table

### Initial ELF storage

The field belongs to `.bss` NOBITS. Its address lies in the RW LOAD memory extent but after that segment's file-backed end0x1f5af40. Its initial ELF image bytes are therefore zero-filled. This is a process-image initialization fact, **not** an observation of live GS memory or permission for a Host provider to return0 without a lifecycle/source event.

Static initialization callsite4b9ad9 reads the actual global GOT and4b9ae3 calls constructor-shaped4bf23c on that address; its normal call body is pinned through4bf458 and its jumped-to normal epilogue4bf77a..4bf783 is pinned separately. The first subobject argument is global+28 at4bf24f; all normal direct constructor subobject calls in that retained body use+28 or higher. No direct global head/+24 store occurs in that body. This study does not claim exhaustive transitive absence of writes from every constructor callee or arbitrary alias.

The separately inspected startup fragment4b04e7..4b0543 does call `time(&local)` at4b04ee, then uses its result for srand and helperf628b4. The complete18-byte helperf628b4 writes a different global DWORD0x1e9cda0. Startup explicitly writes frame+1c=0 at4b051d and baseline+20=0 at4b052b, but does not assign+24 in this fragment. Do not copy the startup seed sample into+24 in a reconstruction.

| Event/site | Target | Status |
|---|---|---|
| ELF initial image zero-fill | 1f67ec4..1f67ec7 | Proven static initial storage only. |
| 4b9ae3 →4bf23c normal constructor body | global subobjects+28 and higher | No direct +24 store in retained normal body; deeper constructor graph outside scope. |
| 4b04ee startup time seed sequence | local time, srand, separate global1e9cda0 | Not global+24. |
| 4b051d /4b052b startup stores | global+1c /+20 | Adjacent distinct DWORDs, no overlap with+24. |
| 4b13c8 rate-change store /67df81 baseline reset | global+20 | Distinct DWORD, not a +24 reset. |
| **6e827d** | **global+24** | **One confirmed runtime code store in the bounded visible-write survey. Low32 time result, frame&15 gate.** |

It is reasonable to model a fresh initial image's field as0 until a reached write, but not to assert that all early live visits necessarily see0: no complete startup/transitive-alias closure or runtime capture was performed. The study provides the producer and an explicit limited search, not a global “only possible writer” theorem.

## 4. Search scope and rejected matches

The locator was the existing230MiB disassembly `/tmp/jianxia-gs-owner-correction-study-20261014/full-static.asm`, exact hash recorded in `VISIBLE_WRITE_SEARCH.json`. The reproducible lexical scan visited3,973,834 physical lines and found4,952 references with the exact global GOT comment. It is not symbolic execution.

- Search A: destination-memory writes spelled+24 with a global GOT mention in the preceding25 physical lines. Four candidates:6e827d (confirmed global write);70f50e (base reloaded from a different local object);f3ae52 andf3ae7e (base reloaded from a different local input). Only6e827d retains the freshly read global base for that store. Reloading an arbitrary local input is not a proof that it can never alias the global; the other matches are unproven global stores under this bounded analysis.
- Search B: nearby destination stores spelled+20..+27 with a GOT mention in the preceding18 lines, to expose adjacent/wider-write hazards. Nine candidates; three are DWORD global+20 baseline stores, one is6e827d, and five reload local object bases whose relation to the global is unproven. The three proven global+20 DWORD stores end at+23 and do not overlap the+24 field. The local-input bases remain alias-unproven; a+25 BYTE write could overlap the field if such an input aliases the global.
- Search C: +24 address formation by lea/add/sub within the preceding18-line GOT window: zero candidates under that exact spelling/window rule.
- Search D: immediate GOT→`mov rdi,rax`→call pattern: one candidate, actual constructor4b9ae3→4bf23c.
- Search E: RIP comments resolving to absolute1f67ec0..1f67ec7: zero candidates under that exact rule.
- Named direct-call scan: one direct call each for6e7f4e,6d9762,6ce6a4,4dc0c2,4bf23c, listed in the JSON. This does not exclude indirect invocation or arbitrary computed addresses.

Limitations: long-lived aliases, stack spills beyond windows, different instruction spellings/widths, pointer arithmetic distributed across blocks, external/indirect callbacks, arbitrary raw writes and broader initialization/destruction are not exhaustively analyzed. No absence claim is made beyond these search rules and pinned fragments. Narrow positive claims were independently matched to the specified ELF rather than relying only on the locator text.

## 5. Consequences for current components

Do not change the frozen PreCheckerLeaves, LocalQueue or composition-plan arithmetic to “improve” it:

- `4e22ae` still reads raw32 global+24, then P+300, subtracts wrapping32 and stores P+8717c. Knowing the first operand's producer does not independently establish P+300's producer or license a new unit conversion/clamp.
- Queue4e72c0 still compares signed32(wrap32(global24-P+5fc8)) with29 and writes a fresh global24 sample to P+5fc8 after each completed iteration. Its completed-iteration stamp is thus from the cached seconds-valued sample. The threshold is not a hard wall-clock deadline: sample refresh, wrapping, backward clock values and the prior stamp's actual state all matter. Do not turn it into a new29-second timer.
- WorkA's subtype46 notification still uses the fresh DWORD at the original call-argument read point. Do not replace it by Region T or sample another clock.
- Task/date work continues to use full saved Region T, including localtime in the Player date chain. The WorldSet localtime call is a separate source operation.
- Published `ClockReference/Recovered_LegacyClockReference.cs` at fixed main66e79a9 (`cf452b80bd0554cc0d40fc93ba09c97a90ba08b6`) is arithmetic over supplied timer/CPU observations; it does not produce+24. Published `Lifecycle/WorldLoop.cs` (`538ffa7af5963572fd2dafbcc80f7820448f1707`) supplies its NEW Region wall-clock sample but no corresponding raw global+24 store. Neither can be wired as a no-op/automatic substitute for this producer.

A future finite producer adapter would require the actual reached WorldSet program point, current raw frame, a real `time` observation, fresh global destination mapping, and the remaining localtime/business/event boundaries in source order. This report does not implement or register that adapter and does not permit a per-Player `Now` fallback. The current three-segment implementation can retain its mandatory raw-memory provider and describe this newly established upstream provenance in new documentation.

## Verification and stop condition

`extract_static.py` hashes the exact ELF, invokes only objdump/readelf, and checks every emitted instruction byte against ELF file-backed load segments. `scan_visible_writes.py` reproduces the stated lexical search over the existing locator. `PINS.json` binds the output files and already-existing study inputs. No test/Host runtime result is claimed. Scope stops at the positive producer, source ordering, initial-image/visible-constructor evidence, failure/narrowing semantics and bounded write table; no full event or database implementation is pursued.

### Review correction

The world-to-Region excerpt now ends at0x6d982c, after the complete two-byte `jne` at0x6d982a. The earlier0x6d982b cutoff retained only its first byte and is superseded. All14 windows now reject objdump `.byte` or `(bad)` output in addition to byte/contiguity checks. This one-byte evidence-boundary correction changes no producer/control-order conclusion. The replacement report/PINS identities supersede the initially handed-off pair. Candidate classifications also explicitly distinguish an unproven local-input base from proof of non-aliasing.
