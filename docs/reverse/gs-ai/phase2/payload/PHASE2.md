# GS original AI: command consumption, action members, and wire boundary

This continues `README.md` / `RECOVERED_AI.pseudo.cpp`; it does not replace
their original evidence. Same packed input, independently reproduced derived
ELF `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
No original executable/Lua/APK was run; no production, Host, engine, or Git work.

## 1. Debug/type verdict

ELF section headers were read directly and checked against `readelf -SW`.
There are 39 sections. **No `.debug_info`, `.debug_str`, `.debug_types`,
`.zdebug_*`, `.stab`, `.gdb_index`, `.gnu_debuglink`, `.gnu_debugdata`, or
`.symtab`** exists in this derived input. `.dynsym`, `.dynstr`, vtables and
`.eh_frame` remain. Unwind FDEs establish function boundaries, not source types.
The filename suffix `D` does not establish a debug build or DWARF availability.
No external debug file was provided/pinned in this input; no original C++ field
or enumeration declarations were invented. Later loader recovery links45
original column labels to precise destination expressions; these are not DWARF
members. Original exported names are used only where
the dynamic symbol's exact address/size is verified.

Useful real names newly recovered: `KSpecialAttribute::SkillConvertFrom1..4`
and `SkillConvertTo1..4`, addresses `726aa0..726c44`, each 60 bytes.
Their immediates establish attribute IDs `145..148` and `149..14c`, respectively.
These are runtime skill-conversion attributes, **not** Unity-ID conversion data.

## 2. Queue and consumer are now connected

| Address | Verified operation | Completeness |
|---|---|---|
| `5daa0c` | Allocate slot `(signed head + signed count) % 5`, stride24; count>4 returns null | Complete leaf |
| `5daa8e` | Peek head if signed count>0 | Complete leaf |
| `5daacc` / `5dab44` | Clear only head's command DWORD; advance BYTE head modulo5; decrement count | Complete leaves |
| `5dab2a` | Set count/head=0; stale slot payloads remain | Complete leaf |
| `5cdf62` | actor+18d8 = global frame | Complete leaf; not execution |
| `5af3cc` | Peek, consumption gate, snapshot, pop, dispatch, normalize outgoing parameters, send | Control flow recovered; some normalization helpers opaque |
| `5ae9ee` | Consumption gating: keep / pop / event / resend paths | Complete local control flow; native callees explicit |
| `5ae43e` | command dispatcher, including exact jump table | Move/skill branches recovered, other commands explicit native boundaries |

Queue origin is `actor+144c`, five six-DWORD slots; signed BYTE count at+78,
head at+79. The native code has no extra validity sanitization for corrupted
negative metadata. Pure tests check its signed arithmetic without dereferencing
invalid native pointers. It is not a one-slot mailbox and does not drain in a
loop. Full queue causes allocation to return null; producer returns without
overwriting an old slot. Clear and pop have different memory effects.

New exact chain:

```
5aa094 actor frame branch
  5aa95b..5aa968 increment actor+18b0 (before new commands)
  5aaa5e optional AI holder tick (58b392)
  5aaa6a -> 5af3cc
    5af3e6 -> 5daa8e peek
    5af404 -> 5ae9ee gate
    accepted: copy24 to actor+12f0
    5af456 -> 5daacc pop BEFORE dispatch
    copy24 to actor+1308
    5af494 -> 5ae43e
      table1387714[2,18,24] -> 5b63e0
      table1387714[3,25]    -> 5b880c
  5aaad8 invokes actor member token+148 / adjustor+150
```

Thus a rejected *dispatcher* command has already been popped. A rejected
*consumption gate* may either remain or be popped. For action values
2/8/9/10/11/14/15/16, the ordinary gate returns0 and retains the head. Action21
pops commands 3/14/2/19/20/17/15/4/27. A type20 skill plus attributeA8 bit2 also
pops. These are numeric, instruction-backed cases, not guessed action names.
Action7 is now reduced in readable pseudocode, retaining explicit native callees.
Its keep/pop/event/resend branches are not interchangeable. Repeating the
current skill when FollowingSkillID>0 and FollowingSkillBurstMode==1 calls
5CE32C, pops, then directly resends queued p1..p5 at5AF04E, bypassing normal
actual-ID normalization. Movement requests during current type0/10 stay queued;
current type13 has another pop/resend route.

## 3. Move and skill execution are distinct from decision/enqueue

### Move

`5b63e0` can reject even after queue pop: ordinary command2 is skipped when
remaining queue count>1 (not command18/24); current action27 can fail helper
`5cf304`; current action7 has special skill-type/flag checks; movement-attribute
gates exist. These are not converted into guessed crowd-control names.
The movement-preparation path calls `5e9ea4(actor+118, ..., targetX, targetY,
10, &direction)` at `5b698e`; the caller ignores its return and installs action1
through `5aaec6` (or sets the command-preservation byte if already action1).
`5e9ea4` is a direction/barrier routine, not a recovered Unity path-list API.

Actual action member table `1c225c0 + 1*16 = {5bcb1e,0}`.
`5bcb1e` picks positive high16 command parameter3 as speed, otherwise
attribute99/9A selected by flag2000000, then calls `5bbd96`.
`5bbd96` divides distance into chunks of31 and a remainder, repeatedly calling
`5ffd94`; step failure can transition through `5b6276`, with a special action7 /
skill-type23 exception. The cap is unusual and must not be rounded:
if attr177==0 and requested speed>32, set speed=31; speed32 is not capped here.

`5ffd94` is a real position-writing entry: requires speed>0 and region>=0,
caps an individual step at31; calls `5e9ea4`; only result==1 proceeds.
It writes fractional coordinates +8c/+90 at `5fff3d` / `5fff56`, normalizes
cell coordinates+80/+84, resolves region crossing, and can restore saved
region/cell/fraction coordinates at `60035a..60038e`. Region list/barrier and
callback helpers remain unknown, so this is **not a fully restored pathfinder**.

### Skill

`5b880c` is 6060 bytes and `5bfcb6` is 4869 bytes. Both are byte-pinned, but their
entire semantics are not claimed. Positively recovered checkpoints:

- Decode queued low16 skill ID / bits16..23 level, then call `5bfcb6`.
- Resolver failure returns0; successful resolver can change actual ID/level
  at actor+1388 WORD / +138A signed BYTE, and replacement fields1394/1396.
- Reread actual pair, resolve skill and target again, run more type, resource,
  timing and target checks. Null lookup / failed target UID lookup / positive
  native cooldown helper can reject the already-popped command.
- `5b993d` sets action-duration field18AC; `5b994a` resets progress18B0=0.
- `5b9f55` requests action7; `5aaec6` copies member table
  `1c225c0 + 7*16 = {5bea98,0}` to148/150.
- **The same outer tick can now invoke skill action at progress0** because
  progress increment precedes queue handling and the skill resets it.
- `5bea98` compares signed progress18B0 >= duration18AC via complete leaf
  `5b55b6`. Incomplete action reaches `5bef40 -> 69c818` with skill object,
  actor index, actual level, p1, p2, progress and pointer to13C4.
- `69c818` first revalidates actor and level (positive, <=manager maximum),
  then has native timing/target/effect branches. We do **not** equate reaching
  this entry with damage or an emitted missile. Completion has follow-skill,
  callback, clear and state-transition branches, not a universal idle reset.

`6c124a` at the end of skill preparation is NOT the damage entry: it references
`\\script\\global\\skill_process_callback_s.lua` and `PlayerIndex`. Lua effect
semantics remain unknown; the script was not run.

## 4. Network/data bridge: concrete positive and negative evidence

### Skill wire path

On the ordinary successful-dispatch route, `5af4fa..5af538` packs actual WORD1388 into low16,
BYTE138A into bits16..23, BYTE13C0 into bits24..31. It does not use a Unity
prototype or a hardcoded `701 -> 11971` lookup. `64935a` emits opcode0x26:

| Packet offset | Write |
|---|---|
| 0 | opcode26 |
| 1 | DWORD length-minus-one:30 for command3/25, otherwise22 |
| 5 | actor UID |
| 9 | BYTE command |
| A/E/12 | p1 / p2 / p3 DWORD |
| 16 | **No write in this FDE**; do not manufacture a zero |
| 17/1B | p4/p5 only for command3/25 |

Action7's repeat-skill route5AF04E resends queued parameters without actual-ID
normalization. The encoder itself does not remap either route.
This native format is 31 or23 bytes, passed to native send helper64844A.
No delivery or Unity receiver compatibility was exercised. The discovered
writer only proves a native wire boundary; an external gateway could transform
it, and no such gateway is established here.

### Real runtime conversion exists, but it is not a cross-product bridge

`5c005b..5c0129` reads four pairs of attributes: From145+i / To149+i. First
nonzero pair where either16-bit half of From equals requested ID wins; To high16
is replacement ID and To low16 level. Both must later be positive for the
replacement path at5C0217. Special type0 branch and other resolver branches
can take precedence or produce different actual pairs. We have **no observed
runtime From/To values**, so the mechanism cannot prove701->11971.

Existing GS resource `CombatSkills/Resources/native/skills.txt`, physical row663,
contains explicit ID701, name NPC近外功攻击, Type0, MaxLevel20, MissleID199,
UseRange96, and `\\script\\skill\\普通攻击\\npc普通攻击.lua`. This is an
associated existing resource, not proof it was loaded by this build. The raw
row and file hash are recorded in phase2-source-bridge.json. It must not be
silently equated to Unity11971 or used as damage proof.

### NPC template wire path

Initializer `5ad3f6` stores its signed32 template key argument unchanged into
actor+1380 at `5ad46a` and uses that same key for5F816A template lookup.
`4d48ce` is a complete20-byte getter of actor+1380. Full native NPC encoder
`6495a0` writes opcode0x24 and calls this getter at649724, storing the result
at packet+13 at649729. The observed wire field is the GS template key, with no
Unity2006..2009 remapping in these specific instructions. The rest of this
encoder includes other actor/presentation fields and is not asserted a full
protocol schema. New loader recovery distinguishes the key from the row:
5F6EEC reads column1 name bytes and calls4B306A(name,0), stores that hash as map
key, while the row number goes in value+0. Comparator45D3A8 is unsigned32.
Raw names in the associated file conditionally produce these keys, NOT observed IDs:

| Associated row | Name | Computed key |
|---|---|---|
|3601|辽国探子|0x0caf9eb1|
|3602|海东青|0x89274685|
|3603|巴图鲁|0x97d2b6ad|
|3605|辽国捕鹰使者|0x68898235|

Only those rows have their respective hash in the associated file. Hashing uses
ASCII-byte lowercasing and signed bytes with wrapped32 arithmetic. Unicode or
UTF-8 re-encoding is not equivalent. See phase2-template-keys.json and
RecoveredTemplateKey.cs. These keys do not authenticate Unity identity.

**Result: Unity11971, prototype2006–2009 and aiScript567–570 remain UNJOINED.**
Same names/actor levels remain candidates, not authenticated identity.
The GS build and Unity data compatibility is still UNESTABLISHED. This bounded
negative evidence excludes a conversion in the inspected packing/getter region,
not all unseen gateway, loader, runtime attribute, or client transformation.

## 5. Original AI differences retained, not applied to current prototypes

- Registry9 / KEscapeAI moves away from the other actor; not spawn/home return.
- Proactive search selects a winner first. Winner flag80000 rejection does not
  retry the next-best candidate. Common postfilters likewise do not rerank.
- Weighted skill choice draws fresh random for each slot; not roulette.
- A nonzero attack decision result can precede failed enqueue/failed dispatch;
  it is not actual cast success.
- Queue retention/drop and same-tick action execution now have distinct evidence.

## 6. Reproduction and scope

`python3 verify_phase2.py` reruns original source/unpack/FDE/byte verification,
then verifies61 new direct edges, four jump tables, two action-member records,
exact .dynsym names and section absence. Selected disassemblies stay bounded
to FDEs. `RecoveredCommandLeaves.cs` compiles only in the isolated test project.
Current byte verification covers156 bounded functions /119,580 code bytes.
Tests cover65,536 signed-byte queue cases, all256 command encodings, hash/form/
delay arithmetic, attribute selection and prior leaves: **354,182 pure checks pass**.
These are translation tests, not original-program or actual-game observations.

The new hash test oracle initially used a checked uint cast on random negative
integers; that isolated harness was corrected to explicit unchecked conversion
and rerun successfully. No original executable was involved.

Remaining substantive work: full69C818 alternative-skill/timing branches,
5B880C resource/action setup branches, missile active collision/damage, path/
barrier/list helper semantics, and an authenticated GS↔Unity build/data/protocol
adapter. No guessed mapping or production integration follows from this result.

## 7. Skill object generation and delayed activation are connected

`RECOVERED_SKILL_RUNTIME.pseudo.cpp` follows the conditional69C818→6A2804
type0 arm→6A3714 form1→6A40FA→6A4A92 route. It does not claim all69C818
branches or damage. Ten scheduler entries trigger only at progress==time;
overdue entries are dropped.6A3714 returns1 without spawning if MissleNum<=0
or MissleClientOnly==1, and ignores form-helper returns.6A40FA breaks on a
nonpositive spawn return, not retries the next index.

Allocation6B1606→6954A6→6CF16C inserts the object node into region+98.
The existing frame6CE6A4 iterates that exact list, optionally calls64AE3E,
thenE236AE. The object stores skill pointer+30, level byte+38, actor index/UID
+4c/+50, template key+28, delay+68 and age+88. State+8c is cleared byE23B26.
The immediately following64AE3E accepts only state1/2/3, so this particular
post-spawn call cannot emit its0x2b packet. State0 callbackE23B3E waits for
age>=delay, performsE23CF4 validation, thenE24486's successful tail sets state1.
The normal object tick increments age after its state callback. The region's
network check precedes that tick; packet emission is not synonymous with spawn.

64AE3E builds21 bytes: opcode2b, state byte+1, level byte+2, skill ID WORD+3,
position DWORD+5/+9, native object wire identity DWORD+13, owner UID DWORD+17.
Skill ID is virtual10(0) on the referenced skill; KSkill getter6B13E4 reads+8.
No11971 remap exists in these field assignments. Recipient UID/state/perception/
distance gates remain; no delivery was observed.

## 8. Original loader labels and skill object ownership

`RECOVERED_LOADERS.pseudo.cpp` and phase2-loader-fields.json expose45 verified
column-label/destination links.6C0140 normal-mode lookup resolves requested ID
through manager+108, checks positive record index and requested level against
metadata+30, reuses or allocates0x18110 bytes, and calls69C01C. That constructor
writes the exact KSkill vtable. Virtual28=6AA77E invokes6A59B6 static fields on
first creation and6A6200 for an unloaded level, then marks loaded and returns1
regardless of those helper returns. Neither true nor loaded proves valid effect.
The level loader has a native Lua boundary; no script ran.

Original labels justify ID+8, Type+18, NextSkillID+50, FollowingSkillID+54,
FollowingSkillBurstMode+58, MissleID+74, MisslesForm+78, MissleClientOnly+84,
per-level UseRange+a4, MissleNum+194 and MissleWaitTime+19c (stride160).
They do not establish all original member types/enums. Static KSkill loading
changes Type=-1 to0 before quotient/remainder100; manager getter5D7250 uses
metadata Type%100 without that conversion. Those queries must stay distinct.
Native skill IDs come from an explicit ID column, unlike name-hashed NPC
template keys. Still no Unity join.
