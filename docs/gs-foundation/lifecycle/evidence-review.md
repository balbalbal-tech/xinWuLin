# GS foundation lifecycle: independent static evidence review

Reviewed 2026-10-03 UTC. Scope: frame acceptance, world/Region order, NPC2 scheduling, queued NPC identity checks, and the Player/NPC relationship. This is an evidence review, not a runtime or implementation test.

## Inputs and method

- Direct byte source: `$GS_ELF`
- Independently computed SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, matching both reports and `lifecycle-facts.json`
- Read `docs/gs-static-recovery/reports/lifecycle.md`, `reports/domains.md`, `evidence/lifecycle-facts.json`, and `evidence/business-rtti.json`
- Rechecked relevant ELF instructions with numeric-address `objdump -d`; RTTI bytes with `objdump -s`; ELF header, dynamic symbols and GOT relocations with `readelf`
- Never executed, loaded, or emulated the original executable. No builds. No reads of `worlddb.bin` or its JSON/CSV/index derivatives
- ELF is little-endian x86-64 `ET_EXEC`, entry `0x44c2f0`. Address labels below are analytical names unless RTTI/symbol naming is explicitly stated. Objdump's nearest exported-symbol labels are not function-name evidence

## Findings affecting a narrow foundation implementation

The requested main lifecycle claims are supported. The following boundaries must remain explicit:

1. **An accepted core gate advances one frame.** A nonzero return from the outer server `Breathe` does not mean a frame advanced; it also returns 1 after the idle sleep. The core returns the current frame and writes a separate no-new-frame flag
2. **Activation is `!= 0`, not `> 0`.** Negative activation values and values above 18 enter the Region update but are not decremented by its tail countdown
3. **NPC2 cap is 100 actual updates per Region call.** The countdown decrements on every non-expired NPC2 visit, including positive countdowns and entries denied by the cap. A successful update resets it to 18 and then decrements it to 17 in that same visit
4. **World queues are a single ordered pass, not a global fixed point.** Each world's queue drains until empty, then the next world is visited. Only after the entire pass does the world update pass start. A later world's handler could enqueue into an already-visited world; this code does not loop back globally
5. **Identity checking is proven for internal command 1001.** It does not establish that all removals are deferred or identity-checked. Region expiry paths directly call NPC removal. The original command-1001 handler also lacks a null check before reading the current identity; adding safe missing/stale-handle rejection is a deliberate safety improvement
6. **Do not silently approximate the timing quirks.** Keep the timer microsecond omission and `clock()` fallback explicitly unimplemented in this standalone foundation unless reproducing those quirks becomes a separately specified requirement

## Verified instruction map

| Concern | Entry / decisive sites | Direct evidence |
|---|---|---|
| Default target rate | `0x4affe1`; write `0x4b000c` | Writes 18 to `g_GlobalVariable+0x12ef08` |
| Outer server Breathe | `0x45318a`; calls `0x4531ff`, `0x45323d` | Calls MsgLoop `0x4536e0` before MainLoop `0x453868` |
| Idle does not mean stopped | `0x453669–0x4536ba` | Calls `usleep(1000)` after no-frame MainLoop result, then returns 1 |
| MainLoop no-frame handling | `0x4538c8–0x4538ed` | Calls core Breathe, stores returned frame; nonzero output flag unlocks and returns 0 |
| Core frame gate | `0x67b2e5`; `0x67b2f8–0x67b338` | Computes 32-bit `(frame-baseline)*1000 - fps*elapsedMs`; signed `jg` rejects the ordinary gate, otherwise returns 1 |
| Exactly one accepted increment | `0x67b442`; `0x67b4b5–0x67b4d3` | Writes output flag 0, then stores `frame+1` once; no catch-up loop around increment |
| No increment on rejected gate | `0x67b47d`, `0x67b815–0x67b832` | Jumps to output flag 1 and returns current frame |
| All-world phase ordering | `0x67b668`, `0x67b698` | Calls SubWorldSet MsgLoop `0x6e8744`, then SubWorldSet MainLoop `0x6e7f4e` |
| World queue traversal | `0x6e8744–0x6e8790` | Ascending index from 0, world pointer `set[0]+index*0xc70`, bound `g_GlobalValue[0]`, calls `0x6dced2` |
| One world's queue drain | `0x6dced2–0x6dcf57` | Dequeue `0x6ef994`, dispatch `0x6dcf58`, repeat until dequeue returns 0 |
| World update traversal | `0x6e82d0–0x6e83a7` | Clears active-Region count, traverses same ascending world array and calls `0x6d9762` |
| World validity | `0x6d976e–0x6d9795` | Either world `+0xc` or `+0x10` equal to -1 returns true without updating Regions |
| Active Region selection | `0x6d97af–0x6d982a`; getter `0x69b9ec` | Region stride `0x1f88`; getter returns `region+0x1f80`; `test/setne` gates call to `0x6ce6a4`, then increments active count |
| Player association | `0x4e3452–0x4e34a5` | Positive player `+0x178` indexes global NPC pool through `0x4bb42e`; failed/nonpositive lookup returns null |

### Gate equality and elapsed zero

For ordinary nonoverflowing values the gate is exactly:

`(frame - baseline) * 1000 <= targetFps * elapsedMs`

Equality is accepted. With `frame == baseline` and supplied `elapsedMs == 0`, the first call advances one frame immediately. At 18 FPS, another call at elapsed zero is rejected; after that immediate first frame, 55 ms is insufficient and 56 ms is sufficient for the next ordinary acceptance. A large elapsed value still advances only one frame per accepted call; repeated outer iterations may catch up.

This is a property of the supplied elapsed value and gate. It does **not** prove that the original timer reads zero when freshly started. Its omitted microsecond baseline means it commonly does not. Arithmetic is 32-bit in the original (`imul`, `sub`, signed comparison of the wrapped result); wider, overflow-checked arithmetic is a declared improvement, not a claim of identical overflow behavior.

## Exact Region stage order

`0x6ce6a4–0x6ceffa` visits these six lists sequentially before its activation-tail logic:

| Stage | Region list | Lookup / storage | Update call site and target |
|---|---:|---|---|
| Primary NPC | `+0x08` | Global pool `+0x12a9e8`, lookup `0x4bb42e` | `0x6ce992 -> 0x5aa094` |
| Secondary NPC | `+0x38` | Same NPC pool | `0x6ceaf0 -> 0x5aa094`, subject to countdown/cap |
| Object | `+0x68` | `g_ObjSet`, stride `0xf4` | `0x6cec4e -> 0x7aae08` |
| Missle | `+0x98` | `g_MissleSet`, stride `0x120` | `0x6ced7c -> 0xe236ae` |
| Player | `+0xc8` | Global pool `+0x12a9e0`, lookup `0x4d4f3c` | `0x6cedf8 -> 0x4dc0c2`, with `time(NULL)` sampled at `0x6ced9e` |
| Unknown category | `+0xf8` | Global pool `+0x1307a8`, lookup `0x4d53e0` | `0x6cee5b -> 0xdef9fc` |

`Missle` preserves the sample's symbol spelling. Primary/secondary are descriptive labels; their full original category names are not proven. Each of these six loops caches the next linked-list node before entity logic. Node `+0x18` holds the index. Expiry/removal and rotating synchronization branches occur inside stages; this table is not a claim that every entity necessarily receives the listed update call every visit.

### NPC2 countdown and cap

- Counter initializes to zero at `0x6cea04`
- Expired NPC path (`+0x1840 != -1` and expiry less than current frame) cleans/removes and skips the countdown block (`0x6cea5d–0x6ceaaa`)
- `0x6cead5–0x6ceae7`: update is eligible only when local update count <=99 and signed NPC `+0x1340 <=0`
- `0x6ceaf0–0x6ceb03`: invoke update, reset countdown to 18, increment actual-update count
- `0x6ceb07–0x6ceb18`: unconditional countdown decrement on the non-expired path, even after budget denial
- Consequently the 101st initially due entry is not updated and its countdown becomes -1. An entry just updated ends at 17. Countdown 1 becomes 0 without updating; it is eligible on a later Region visit
- Separate rotating synchronization uses Region `+0x1f74` and precedes the budget test. It does not enlarge the update budget

### Activation tail

After all six stages, `0x6cee74–0x6ceebc` decrements activation only when signed value is 1..18. If the new value is zero, `0x6ceec2–0x6cefee` walks the Missle list and queues internal command 4001 for a filtered subset. It does not synchronously delete all missiles. The filters include valid missile index, template id 1..65535, and template `+0x20 !=1`. The enqueue call is `0x6cefcf -> 0x6d85f4`. Full AOI activation/neighbor rules remain unproven.

## Queued NPC deletion and identity

- Enqueue `0x6d85f4` allocates `0x28` bytes and writes command, arg1, arg2, arg3 at `+0x18`, `+0x1c`, `+0x20`, `+0x24` respectively, then links the node
- Dequeue `0x6ef994` copies command and 12 argument bytes, unlinks the node and invokes its deleting virtual function before returning success
- Dispatcher `0x6dcf58`: command 1001 (`0x3e9`) selects `0x6dcfa9`
- Arg1 is looked up through `g_GlobalVariable+0x12a9e8` and `0x4bb42e`
- `0x6dcfe7 -> 0x4b9eca` returns the current object's 32-bit `+0x8` identity. `0x6dcfec` compares it to arg2
- Equality alone enters `0x6dcff6–0x6dd00b` and calls `0x4ca324(index, true)` on the global function subobject. Mismatch enters the diagnostic path and skips removal
- Pool lookup `0x4bb42e` checks signed index >=0 and index <pool capacity at `+0x8`, returning `pool[0][index]` or null. The dispatcher does not check that null before the identity getter

This supports stale queued-deletion protection when an index has been reused with a different identity. It does not recover identity generation, uniqueness lifetime, wrap policy, or prove an exact generation-handle algorithm. Direct Region expiry removal remains separately visible at `0x6ce881` and `0x6ceaa5`.

## KPlayer is associated with KNpc, not derived from it

RTTI bytes independently match the relevant records in `business-rtti.json`:

| Typeinfo | Name-string pointer | Direct base pointer |
|---|---|---|
| `0x1c20c70` KCoreObject | `0x135fcc3` (`11KCoreObject`) | None; class-typeinfo vptr `0x1f5af70` |
| `0x1c20c50` KCharacter | `0x135fcb6` (`10KCharacter`) | `0x1c20c70` KCoreObject |
| `0x1c22590` KNpc | `0x13939e4` (`4KNpc`) | `0x1c20c50` KCharacter |
| `0x1c20e00` KPlayer | `0x1365b50` (`7KPlayer`) | `0x1c20c70` KCoreObject |

The three single-inheritance records use vptr `0x1f5b030`, which is the exported `__si_class_type_info` vtable at `0x1f5b020` plus its 16-byte address-point offset. The root uses exported `__class_type_info` at `0x1f5af60` plus 16. Player `+0x178` association lookup is separately established by `0x4e3452`; no ownership/destruction or cardinality rule beyond this association is implied.

## Timing anomalies: explicit exclusions recommended

**Timer baseline omission is directly evidenced**, not a missing deduction. Start `0xf6295a` stores a full `gettimeofday` result at timer `+0`. Read `0xf6299e–0xf62a07` obtains another timeval, subtracts only starting seconds, and computes `1000*(now.sec-start.sec) + now.usec/1000`. It never reads/subtracts start `+8` microseconds. Reset `0x67df64` stores the current frame as baseline and restarts the timer, but that does not correct the read formula.

**Forced advancement is CPU-clock-specific.** Only on rejection of the ordinary gate, `0x67b33d` calls `clock()`, truncates to EAX, subtracts saved 32-bit clock value at `0x26aaaf0`, and uses unsigned `delta >999999` (`0x67b369–0x67b370`) plus previous clock !=0 (`0x67b376–0x67b37e`) to return 1 after logging. Saved clock and elapsed values are updated on this fallback path at `0x67b425–0x67b431`; the ordinary accepted path bypasses them. Thus this is not proven equivalent to a one-second wall-clock watchdog or a generic fixed-step accumulator.

For the standalone module, retain a caller-supplied elapsed value and the normal gate contract. Explicitly document omission of both historical quirks; do not invent a wall-clock/CPU-clock emulation or call a monotonic replacement byte-for-byte faithful.

## Evidence packaging caveat and reproduction

The recovered reports mention individual `lifecycle-function-*.asm` files and a `tools/lifecycle_extract.py` path. Those paths are absent in this checkout; archived disassembly is consolidated in `evidence/lifecycle-selected.asm` and indexed by `evidence/assembly-index.json`. This did not block review: the verified ELF was independently disassembled at the addresses above. No evidence files or reports under `target/` were changed.

Example static reproduction commands, run from the repository root with `GS_ELF` set:

```sh
sha256sum "$GS_ELF"
readelf -h "$GS_ELF"
readelf -rW "$GS_ELF"
objdump -d --no-show-raw-insn --start-address=0x67b2e5 --stop-address=0x67b833 "$GS_ELF"
objdump -d --no-show-raw-insn --start-address=0x6ce6a4 --stop-address=0x6ceffc "$GS_ELF"
objdump -d --no-show-raw-insn --start-address=0x6dced2 --stop-address=0x6dd0de "$GS_ELF"
objdump -s --start-address=0x1c20e00 --stop-address=0x1c20e18 "$GS_ELF"
```

Remaining limits: no original-runtime validation, no broad thread/locking proof, no complete AOI or entity business semantics, and no present-client compatibility claim. This review made no implementation changes.

## Subsequent cleanup correction

Direct recheck confirms `0x452feb -> 0x4862f2` reaches only prologue/ret (bytes `55 48 89 e5 48 89 7d f8 c9 c3`). It must be called a no-op boundary, not StopClientProcessing. Actual client cleanup is `0x453042 -> 0x4862fc`; it calls `0x49b640` and releases auxiliary storage. Final implementation uses `NoOpBoundaryAt4862F2` and a separate `ClientCleanupAt4862FC`.
