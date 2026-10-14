# Pre-checker notification bodies: native PC layouts and mobile boundary

## Result

Both previously mandatory notification bodies are small enough to recover completely. The exact FDE ranges are `0x64f77a..0x64f7de` (100 bytes) and `0x64926e..0x6492ec` (126 bytes). Each has one conditional indirect send and no direct callee. They construct fully initialized, packed native-PC payloads:

| Body | Bytes passed to sender | Recipient |
|---|---|---|
| `64f77a(this, link, subtype, value)` | 6 bytes: `32`, low8(subtype), little-endian raw32(value) | Captured 32-bit `link` argument |
| `64926e(this, P)` | 13 bytes: `8d`, little-endian raw32(P+6838), raw32(P+683c), raw32(P+6840) | Fresh 32-bit P+2fc, read after capturing the actual sender |

Both probe `Read64(Read64(global GOT)+0x130b20)`. An **observed first pointer of zero is a source-defined normal skip**, after payload preparation. If nonzero, both reload the global GOT and sender pointer independently and invoke that second captured pointer. There is no second null check. An unavailable read is not an observed zero, and a second pointer that became zero must not be silently skipped by a managed adapter.

The supplied `this` is saved to the stack but never read by either body. The caller's fresh `g_GlobalFunction+0x2950` preparation must nevertheless remain in place: it is a reached read/address formation before invocation, even though the callee does not use the value.

These bodies can use existing fixed-main memory and native-sender interfaces. Actual native sender resolution/transport stays mandatory. No source evidence here authorizes emitting these bytes as mobile opcodes. The mobile search finds time-related candidates with different widths and units, but no proved correspondence for subtype22, subtype46, or the three `8d` fields.

## 1. Complete `64f77a` body

`source/notify_64f77a.asm` contains the whole 100-byte function. FDE metadata is retained in `source/function_ranges.txt`; nearest-symbol annotations in objdump are not treated as function names.

1. `64f783..64f78f`: capture this, link DWORD, subtype low BYTE and value DWORD. In particular `mov eax,edx; mov [local],al` discards subtype bits8..31. This is not a signed-range check.
2. `64f792`: packet byte0 is `0x32`.
3. `64f796..64f79a`: packet byte1 is the captured subtype byte.
4. `64f79d..64f7a0`: packet bytes2..5 are the captured value DWORD, packed at an unaligned address. The x86-64 ELF is little-endian. All six transmitted bytes are written; there is no transmitted padding.
5. `64f7a3`: read global GOT `0x1e8e4c8`; `64f7aa`: read that object's QWORD+130b20. `64f7b1..64f7b4` branches to the epilogue if this first pointer is zero.
6. `64f7b6`: freshly read the GOT; `64f7bd`: freshly read QWORD+130b20. This second pointer, not the probed value, is the invocation target.
7. `64f7c4..64f7d3`: prepare `(EDI=captured link raw32, RSI=packet address, EDX=6)`.
8. `64f7d5`: indirect call to the captured second pointer. No recipient validation, second-pointer guard, retry or transport-success check is present.

The body does not read Player, frame, time or the `this` object, does not mutate global/Player storage, and does not convert seconds or subtype values. External sender effects remain observable. Its normal return is ignored at both inspected callers; there is no meaningful new permission bool to introduce. An exception or unavailable mandatory reached call stops the composed execution with its completed prefix intact.

## 2. Complete `64926e` body

`source/status_64926e.asm` contains the whole 126-byte function.

1. `64927f`: packet byte0 is `0x8d`.
2. `649283..64928d`: read P+6838 once, capture its raw32 into packet bytes1..4.
3. `649290..64929a`: read P+683c once, capture into bytes5..8.
4. `64929d..6492a7`: read P+6840 once, capture into bytes9..12.
5. `6492aa..6492bb`: fresh global GOT, QWORD+130b20, first zero guard.
6. If nonzero, `6492bd..6492c4`: fresh GOT and QWORD+130b20 again, capturing the actual target.
7. `6492cb..6492cf`: use original saved P and freshly read P+2fc for the final recipient.
8. `6492d5..6492e3`: invoke target with `(EDI=recipient raw32, RSI=packet address, EDX=13)`.

There is no P-null guard or signed-link guard in this body. The three payload fields are read before the first sender probe, even when that probe will be zero. When the first probe is zero, the final recipient is not read. When nonzero, final recipient reading happens after the second sender capture; sender-provider effects can change P+2fc before that read. Later field mutation does not rebuild already captured packet bytes. A second sender value of zero still reaches invocation after the recipient read; missing recipient storage therefore fails before that attempted call.

The three field business names, complete initialization and all other producers are **not established** by these windows. They are before the task member P+68f8 and are not automatically task-slot aliases. Treat them as raw Player DWORDs, not invented fatigue/energy/online-time values. The inspected actual task table entries with TaskId2597 and TaskId2598 (physical lines2600 and2601, respectively) have blank remarks and do not supply names. TABLE_ROWS.json retains those exact GBK-decoded entries and the fixed originalGS path/blob identity; INPUT_IDENTITIES.json pins the actual table bytes.

## 3. Four pre-checker call sites and effect order

The retained windows include original guards and argument preparation, not just the call instructions. The earlier sealed prefix/composition studies remain unchanged.

### `4dc158 → 64f77a`: subtype0x22, value0

`source/prefix_call_and_following_effects.asm` preserves the wrapped signed source remainder condition `(T-46800)%86400 == 0`, the nonzero P+bc byte and the first signed P+2fc>=0 check. A second P+2fc read supplies the argument, then fresh g_GlobalFunction GOT+2950 prepares this. The second link may differ, including becoming negative; the body does not revalidate it. Payload is exactly `32 22 00 00 00 00`.

After a normal body return, including the first-sender-zero skip, the caller clears P+bc and separately reads/increments/writes global+172ce0 with the source fresh global observations. A sender exception stops before those subsequent effects. At non-boundary times the caller sets P+bc to1. Do not infer that the date/phase predicate proves a mobile “new day” event or UI action.

### `4dc2eb → 64f77a`: subtype0x46, captured global24

`source/periodic_time_call.asm` preserves fresh signed frame%1080==0, then **raw global+24 read before Player link read**, followed by fresh g_GlobalFunction+2950. No negative-link guard exists here. Payload is `32 46 vv vv vv vv`, where `v` is the exact captured raw32. A different time, frame or global value observed inside a transport adapter must not replace it.

The newly confirmed global24 producer samples `time(NULL)` on the WorldSet frame&15 gate and stores low32; `source/raw24_source_sample.asm` retains that 47-byte producer prefix. Global24 can be stale or contain low32(-1), can wrap, and does not retain the original high32 epoch. The 1080-frame gate is not a proven fixed60-second real-time schedule.

### `4dc57d → 64926e`: date advancement path

`source/daily_status_call.asm` preserves flags8000-clear eligibility, getter task2598, the same incoming T passed to localtime, day→month→year reads, snprintf/atoi and the signed date comparison. If the new date is greater: setter2598(date, needSync1, access0), then setter2597(0, needSync1, access0), then fresh g_GlobalFunction+2950 and `64926e(original P)`.

Both setter normal results are ignored. Their already recovered callbacks may change Player fields before this builder reads them. This caller does not directly zero P+6838/683c/6840, so do not synthesize a zero `8d` packet from the task reset. The builder captures actual then-current fields. An earlier setter exception prevents the later builder call.

### `4dc63b → 64926e`: periodic task increment path

`source/periodic_status_call.asm` preserves fresh signed frame%90==0 and flags8000-clear. It reads task2597, wraps captured value+5, calls setter2597(new value, needSync1, access0), ignores normal result, directly writes the captured new value to P+683c, then prepares this and invokes `64926e(original P)`.

The direct P+683c write is not a re-read of the task slot and is not conditional on setter success0/1. The builder then reads all three actual fields in order. At most this window establishes a relationship between this one field and this captured increment; it does not name the other two fields or prove seconds, fatigue or an anti-addiction model. The date and periodic branches can both execute in one visit, producing two separately sampled `8d` packets; they must not be merged/deduplicated. Genuine setter native0x50 sends, when reached, occur inside the earlier setters, before these builder calls.

## 4. Existing main interfaces that can be reused

`MAIN_REUSE.json` pins two unchanged source blobs from `balbalbal-tech/xinWuLin@66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4`, using the existing official readback receipt and recomputed Git blob hashes:

- `server/GS/PlayerPreCheckerCallbacks/Recovered_PlayerPreCheckerCallbacks.cs`, blob `3a13f1dd099177cb3854aff169ef72621b8ce368`: `IExternal_PlayerCallbackMemory.Read32/Read64` and `GlobalVariableGot`. These builders need no new live-memory abstraction and no persistent storage of their own.
- `server/GS/PlayerTaskSetter/Recovered_PlayerTaskSetter.cs`, blob `2406f5d8135f907579b040f6e5531e539f0797e3`: `IExternal_PlayerTaskNativeSender.Invoke(ulong capturedSender, int recipient, ReadOnlySpan<byte> nativePacket)`. This is already a mandatory synchronous PC-native function-pointer boundary with explicit captured identity, raw recipient and bytes. It is suitable for the second captured sender. The interface's name does not limit the payload to task0x50.

The finite builders must retain their own **first** pointer guard and fresh second read; TaskSetter's different guard sequence must not be copied over. A sender implementation must fail on an unavailable second target, including zero, rather than add another skip. A stack/local span must be consumed synchronously; an implementation that queues work must own a copy and separately establish the real transport semantics. This study supplies no such transport implementation.

Only these inspected modules are claimed reusable. No repository-wide absence claim is made. The existing three-segment runner can retain its four source call sites and route those mandatory boundaries through future finite builders, but this does not close the actual sender, live memory, session/recipient lifetime or Host scheduling requirements.

## 5. Fixed mobile source comparison, without opcode translation

Authority: `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`. Eleven existing retained files are copied byte-for-byte and each recomputes to its earlier official source-index Git blob and SHA256; identities are in `MOBILE_IDENTITIES.json`. `MOBILE_SEARCH.json` records exact case-insensitive locator patterns/hits and the finite file scope. No mobile runtime is executed.

### Time-related candidates are structurally different

- `mobile/GameSessionHandler.cs:348..355`, dispatch at4389: mobile opcode4 `HandlePong` reads **signed64** and assigns `AppTime.RealServerTime`, then refreshes latency. `GameSession.cs:322..327` separately sends empty application packet opcode3 for ping.
- `AppTime.cs:47..57`: getter returns `(UnixTimeMillisecondsNow + OffsetServerTime)/1000`, but setter stores `value - UnixTimeMillisecondsNow`. Thus the setter's incoming value is used as **milliseconds**, whereas the getter presents seconds. This is a code-derived interpretation, not a name-based assumption. Raw GS low32 seconds cannot be passed unchanged as this signed64 PONG value; multiplying low32 also cannot reconstruct the lost high bits or define the right call/response timing.
- `GameSessionHandler.cs:357..364`, dispatch4390: mobile opcode5 `HandleSyncTime` reads **int32 timezone, then signed64 startServerTime**. `AppTime.cs:68..78` stores timezone and derives start-server day. This is not the native `32 subtype LE32` format and does not prove that a current-time subtype maps to a startup-time message.
- `GameSessionHandler.cs:366..371`, dispatch4391: opcode6 reads an **unsigned64** into `MoveProver.SetServerSysTime`. It belongs to the separately recovered movement-time contract; this study does not substitute it for wall-clock notification.
- `NetBuffer.cs:235..253` confirms the 4-/8-byte primitive reads. The parser uses BitConverter/native layout; little-endian is the established supported target profile, not a portable endianness guarantee from these methods alone.

### No proven day-notice or three-counter mapping in the inspected files

`Hero.cs:600..608` has a suggestive `UpdateNewDayCheck` name, but its actual retained body only copies changed `(uint)AppTime.RealServerTime` to a cached field; it does not parse a day notification or dispatch a reset event. `AppTime.CalcServerDayTime` derives a timezone-adjusted day locally. Neither proves the meaning or recipient action of PC subtype0x22/value0.

The bounded patterns for fatigue, addiction, online time, stamina, energy, play time and the transliterated TILI do not establish a reader for three raw32 values corresponding to P+6838/683c/6840. In particular, ObjectDef.cs:196..197 contains UNIT64_FIELD_SPELL_TILI_POINT=11 and its MAX=12; the existence of these resource-like names is not evidence that these GS offsets map to them. This is not an absence claim about mobile stamina/energy features. `GameSessionHandler.HandleEnterGameWorld` at2046..2050 sets a client realtime-since-startup field without reading those counters. The generic value-update handlers at978..1010 start with an ObjGUID and distinct property-update formats; there is no proved field-ID mapping to these GS offsets. `HandleSyncClientData` at2023..2044 reads a byte count and typed strings. `HandleSendNotice` at2119..2125 reads a uint and delegates the remainder to public-notice managers; that label alone supplies no correspondence. Those delegated managers are outside this bounded investigation.

`NetPacket.cs:60..93` proves ordinary mobile framing is uint16 total length plus uint16 opcode, separate from the native PC packet's leading byte. The actual mobile GAME_OPCODE enum assigns numeric0x32 to CMSG_MOVE_FLY (line53) and numeric0x8d to CMSG_QUERY_TELEPORT_PATH_NPCPT (line144), different client-to-server operations. Consequently PC0x32, PC0x8d and PC subtype0x22/0x46 must not be treated as mobile dispatch numbers. No automatic mobile adapter, additional opcode or guessed enum is proposed.

## 6. Remaining frontier and implementation checklist

The two builders' own control flow and wire-byte layout are closed by complete function windows. Their mandatory frontier is the actual second captured function-pointer invocation, with session recipient identity and transport lifetime unresolved here. The complete business names/initialization of the three Player fields, PC client interpretation of the subtypes, and any mobile semantic equivalents remain unproved. The source-defined first-zero skip must be distinguished from unknown storage, default providers and swallowed failures.

A future isolated builder test should exercise subtype truncation, all raw32 patterns, exact six/thirteen bytes, payload reads before first-zero skip, no final link read on a skip, two different global/sender observations, second-zero invocation failure, fresh final recipient including negative values, unchanged captured payload during later mutations, ignored this without removing caller preparation, two status calls per visit, and committed caller prefixes when sends fail. No new Host or full task/network subsystem is necessary to test those finite rules.

## Evidence boundaries

Seven complete windows total **1,054 bytes**; two correspond to full FDE functions. `extract_static.py` uses readelf/objdump and byte comparison only. `verify.py` rechecks all retained pins, instruction continuity, ELF bytes, source identities and recorded bounded mobile searches. The original ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No GS execution, SDK, Git write, Host edit or mobile runtime test occurred. Existing sealed studies/candidates were not modified.
