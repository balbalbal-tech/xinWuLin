# KNpc / KPlayer heartbeat entry contract

## Result and exact implementation limit

This extends, rather than replaces, the existing lifecycle foundation. Read first: `docs/gs-foundation/lifecycle` and `docs/gs-static-recovery/reports/{lifecycle,domains}.md`.

- Region primary NPC and secondary NPC phases both call `0x5aa094`. The actor itself suppresses a second call with the same **32-bit** global frame stamp. It writes the new stamp **before** its kind-11 early return
- Region player phase samples `time(NULL)` once, passes the same **64-bit seconds value** to each `KPlayer` entry `0x4dc0c2`. The player function starts with an exact-second latch and some task processing; only then does a missing associated NPC cause an early return. Moving the association check to the beginning would discard real preceding effects
- Two small, pure C# projections are implemented. The NPC result is either an early-return decision or `UnrestoredNpcBodyRequired`. The player result can describe an **unexecuted** opaque call. Neither is “NPC updated”, a working heartbeat, an actual network send, a created world, or a Lua implementation

Source ELF SHA-256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Original GS is never executed. There are no config, NPC numeric table, servercfg, credential, worlddb or derived-worlddb inputs. Target and earlier freezes are read-only.

## Original names and ownership

Direct dynsym vtables:

| Original type | Vtable | Typeinfo | Direct base |
|---|---:|---:|---|
| KNpc | 0x1c22560 | 0x1c22590 | KCharacter (0x1c20c50) |
| KPlayer | 0x1c20ce0 | 0x1c20e00 | KCoreObject (0x1c20c70) |
| KCharacter | 0x1c227a0 | 0x1c20c50 | KCoreObject |
| KCoreObject | 0x1c20b80 | 0x1c20c70 | none in this RTTI record |

Type names are directly stored as `4KNpc`, `7KPlayer`, `10KCharacter`, `11KCoreObject`. The two heartbeat addresses are **not entries in these 48-byte vtables** and have no recovered original method-name symbol in this slice. We use address plus a semantic “entry” label, not a fictitious `KNpc::Breathe` symbol. Objdump's nearest-symbol offset annotations do not identify the functions.

KPlayer is not a KNpc subclass. `0x4e3452` reads Player+0x178, requires a positive NPC index, then obtains an object from the NPC pool. The player heartbeat at `0x4dc274` directly looks up that field and tests the resulting pointer; it does not call this wrapper and should not inherit extra guards from it without stating an adaptation. No new association or ID scheme is introduced here.

## Region call and clock order

The already proved six stages remain unchanged:

1. Primary NPC: `0x6ce992 -> 0x5aa094`, RDI=NPC object
2. Secondary NPC: `0x6ceaf0 -> 0x5aa094`, same entry, with the previously recovered region budget/countdown outside this function
3. Object: `0x6cec4e -> 0x7aae08`
4. Missle: `0x6ced7c -> 0xe236ae`
5. `0x6ced9e -> time(NULL)`; Player call `0x6cedf8 -> 0x4dc0c2`, RDI=Player object, RSI=the sampled time_t
6. Unnamed sixth category: `0x6cee5b -> 0xdef9fc`

NPC entry reads global `g_GlobalVariable+0x1c` itself; it has no evidenced dt or wall-clock argument. Player uses both supplied wall seconds and global logical frame in different branches. Do not replace one clock with the other. The pure adapter receives an explicit snapshot of required raw fields; concurrent mutation between original loads is outside this projection.

## NPC entry: transferable state block

Exact source sequence `0x5aa0a4..0x5aa0e7`:

1. Load uint32 bits from NPC+0x18e8 and global+0x1c; compare equality
2. Equal: branch `0x5aa0ba -> 0x5aae9f -> return`; no stamp write
3. Different: write global frame's 32 bits to NPC+0x18e8 at `0x5aa0ce`
4. Compare int32 bits at NPC+0x15c to 11
5. Equal: branch `0x5aa0e1 -> 0x5aaea2 -> return`
6. Otherwise continue at `0x5aa0e7`, with the rest of the NPC body still unrestored

Equality is not a signed time-order comparison. Negative frames, wrap from 0x7fffffff to 0x80000000, and decreasing frames are not rejected by this source block. No constructor value, default -1 stamp, positive-frame assumption, or automatic reset is invented. All three raw fields are mandatory method arguments. The int parameters preserve all 32-bit patterns.

The C# result is a value-only projection; no original entity field is mutated by the library. If callers later apply its indicated stamp, they must preserve the original write-before-kind-test order. Changing kind after a kind-11 early return does not allow a second same-frame body execution.

### First-level body boundaries, deliberately not implemented

The complete original NPC function is only 3,633 bytes (`0x5aa094..0x5aaec5`). Its first-layer static inventory has 52 call instructions, including one indirect member-function dispatch. `evidence/first-layer-calls.json` lists call sites in **lexical address order**, not an assertion that all run along every control path.

- Kind 4: NPC link at +0x1348 is looked up, identity is compared with +0x1344, and world field +0x74 is compared. Failed linkage writes +0x1840=0, then returns. Attribute selector 2 <=0 does the same. Negative +0x7c, zero +0x1354 and several region queries can also return. Their business names are unresolved
- Kind 14: similar linkage checks, then an indexed Missle reference and attribute selector 2; failed conditions can write +0x1840=0 and return. Index bounds and associated object semantics are not restored
- General branch at `0x5aa8af`: +0x0c<=0 or (+0x1448 & 0x200)!=0 returns. If bit0x10000000 is set, +0x140==5 returns; otherwise it calls `0x5aaec6(this,5)`, clears five dwords +0x12f4..+0x1304 and returns. We do not substitute a local state write for that unknown function
- Normal remaining branch increments +0x18b0 at `0x5aa968`; then checks an attribute, may call `0x5aca52`, handles further state, calls `0x5af3cc`, dispatches optional member-function pointer +0x148/+0x150, then conditionally calls `0x5afb1a`
- A later player-associated branch can look up a KPlayer and return on its bit0x40000, before `0x6b4afe`. Subsequent masks, attribute writes, time comparisons and kind-7 counters remain in the static inventory, not fake callbacks

Offsets +0x18e8 and +0x18b0 have observed frame-stamp/counter roles here. The other field/flag labels above are raw offsets and masks; faction, death, AI, movement, HP, cooldown or pet meanings are not assigned without separate proof.

## Player exact-second latch and side-effect boundary

`0x4dc0d3..0x4dc192` implements:

- 64-bit wrapping `delta = suppliedSeconds - 46800`
- Signed multiply-high by `0x1845c8a0ce512957`, arithmetic shift13 and sign correction implement signed quotient by 86400, truncating toward zero
- The branch tests `delta - quotient*86400 == 0`, equivalently C# signed `delta % 86400 == 0` after the wrapping subtraction
- Remainder nonzero: write Player byte+0xbc=1, continue at `0x4dc192`
- Remainder zero: if latch+0xbc is zero, or int32 field+0x2fc is negative, preserve latch and continue
- Otherwise `0x4dc158` calls `0x64f77a` with RDI=`g_GlobalFunction+0x2950`, ESI=field+0x2fc, EDX=0x22, ECX=0
- **Only after that call returns**, write latch=0, read the then-current global dword+0x172ce0, add1 with 32-bit wrap and write it back

This is an exact-second condition, not a tested local-midnight rule, calendar reset or catch-up timer. A missed target second does not cause catch-up on the next second. Negative time_t and subtract-overflow cases are included in the arithmetic verification. Nonzero latch values other than1 also enable the boundary.

The API's pending call retains the current latch/counter. It describes a post-return increment operation, not a predicted counter based on the pre-call snapshot: the opaque function could alter that counter. `ProjectPlayerWritesAfterObservedReturn` requires the **counter observed after an actual external return** and projects just the known latch-clear/increment instructions. The module never invokes, acknowledges or treats the opaque call as completed. It does not classify 0x22 as a client packet opcode or recover the callee's business method name.

## Player early-return and update ordering

The complete player entry is 3,557 bytes (`0x4dc0c2..0x4dcea7`) with 71 first-level direct calls. Relevant order, with source conditions preserved:

1. Exact-second latch and conditional opaque call described above
2. Test player flag +0x8720c mask0x8000 through `0x4d49b8`. When absent, read task slot0x339; if nonzero and global frame %18==0, request decrement through `0x7e6212`. If the local value is zero, request setting slot0x33a to0. These task operations are not implemented here
3. Read NPC index+0x178, lookup at `0x4dc274`; null pointer branches `0x4dc282 -> 0x4dce93`, after those earlier effects
4. A %1080 frame branch calls `0x64f77a` with parameter0x46; then `0x4e72c0`, `0x4ba3c7 -> 0x9e6a6a`; byte+0x144 can additionally allow `0x4e6e18/0x4e6ea8`
5. +0x8720c bit0x10 branches `0x4dc362 -> 0x4dce96`. This is not the bit0x8000 used for preceding task logic
6. Further state/attribute/calendar work precedes `0x4dc640`. The %10800 and %90 frame paths are recorded, but their game meanings are not guessed
7. With bit0x40000 set: signed globalFrame>Player+0x87208 and absent bit0x80000 cause a flag-setting helper and `0x4e7024`; a negative field+0x2fc returns, otherwise an opaque parameter0x20 call then returns. Other paths join later at `0x4dc7a0`
8. With bit0x40000 clear and field+0x2fc==-1: absent bit0x8000 returns; otherwise helper `0x51ec10`, then `0x93c3bc(..., suppliedSeconds)`. A nonzero result returns; zero triggers more state calls then returns. The precise helper semantics stay unknown
9. At `0x4dc7a0`, positive Player+0x8731c decrements; reaching zero sets +0x2fc=-1 and returns. Otherwise later updates begin, including `0x52f74e`, `0xdb903e`, ten calls to `0x7e677e`, then more functions and conditional frame-based branches
10. Later positive dwords +0x87164 and +0x90be0 decrement, and changed +0x8717c can update +0x92e58 and invoke event-related boundaries. These are observed counters/fields, not named original gameplay properties

This finite first-layer map does not expand AI, combat, networking, tasks or events into empty-success stubs. Neither original return value is promoted into a proven boolean update success. The function has many opaque effects; the library stops long before them.

## Verification and integration layout

Module: `server/GS/Actors/Recovered.GsActors.csproj`, namespace `Jianxia2.Server.GS.Actors`. NEW API and enums use `Recovered_`; neither a fabricated KNpc/KPlayer class nor a parallel lifecycle scheduler is introduced. No dependencies other than .NET8 BCL, and no integration with any current tick.

From repo root, after selecting the existing official SDK:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
bash tests/GsFoundation.Actors/run-tests.sh
sha256sum -c docs/gs-foundation/actor-heartbeat/SHA256SUMS
```

Build and test outputs go only under `runtime/gs-foundation/actors`, with obj/bin paths set before importing SDK props. The runner writes sanitized build logs and compact test/static reports to `runtime/gs-foundation/actors/acceptance`; it never rewrites frozen docs/evidence. With no GS_ELF it explicitly reports original-byte checks unrun.

Validation: 26 synthetic categories / 52,080 assertions, Release build zero warnings/errors; 300 static byte/branch/call/RTTI/dynsym checks. Includes frame equality and ordering, explicit initial values, kind changes, 32-bit wrap, missing exact second, negative seconds, arbitrary nonzero latch, signed field check, deferred-call ordering, post-call counter observation, and 10,000 independent signed multiply-high arithmetic cases checking both quotient and remainder, plus 2,001 exact-second progression points. A further 10,000 frame-gate cases compare raw patterns. Source coverage is 17 bounded code/data ranges and4 RTTI names, two finite first-layer inventories. The original executable, its libraries and scripts are not run.

Whitelist is SHA256SUMS plus its listed files. Exclude staging research/, runtime/ and any bytecode cache. Evidence file headers replace temporary absolute input paths with `<input>`; build logs use `<repo>`.
