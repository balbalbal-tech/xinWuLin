# Original attack cue boundaries: conditional action, target operands, script phases

Static original ELF only. Author narrow semantic reading; independent exhaustive branch review is not claimed. No runtime, new skill implementation, client opcode equivalence or production AI change. The original byte spans and unknown boundaries are recorded below. Existing attack/chase and damage/death docs are dependencies, not duplicated here.


---

# Original attack cue: accepted command, action phase, and effects are distinct

Static original ELF only. Reuses the already published full5B880C body and command3/25→outbound0x26 chain; no duplicate command executor, no runtime project and no new AI/animation implementation.

## Identity and message inputs

5B880C reads current command+12FC: low16 skillId, bits16..23 level. These are not a generic client animation ID. Current+12F4/+12F8 initially encode targeting mode/operand (for one AI queue path -1/targetUID), but **6A0776 is passed pointers to both current fields at5B9246**. The successful consumer later sends the then-current fields, not an untouched copy of the incoming AI queue. A cue must not assume those always remain a target UID pair. The callee's full transformation remains required.

The late executor branch resolves target position for -1, missile-related handling for -2, otherwise coordinates. Only unequal positions pass the heading helper/setter. On the final successful path it installs action7 at5B9F55, calls SkillManager6C124A with phase argument0, then returns1. The consumer can then send command3/25. **Earlier return1 branches exist** (for example5B8892); success alone is not proof that every invocation installed action7 or emitted a damage effect.

## Action state is not command opcode

5AAEC6 writes actor+140 and reads the16-byte member pair from1C225C0 + action*16. Actual action7 pair at1C22630 is `(5BEA98,0)`, independently extracted in evidence.json. This is not command7, and later action8 is not the death command8.

5BEA98 first resolves current skill through5D74F8. Missing skill clears+1388/+138A and calls5B6276. With a skill, it reads selector4 and duration predicate5B55B6 (signed counter+18B0 >= duration+18AC):

* Duration reached follows its completion/skill/type/owner branches and includes a call6C124A with phase3. These branches are not fully recovered by this note.
* Duration not reached goes to5BEEEF: invokes69C818 with actual skill, actor index+0C, signed level byte+138A, current command operands+12F4/+12F8, current counter+18B0, and address actor+13C4. This callee is a required effect-processing boundary, **not an assertion that damage occurred on every invocation**.
* Later, virtual skill+20 selector16 produces a timing value. If actor+1398>0, native wrapped DWORD multiply100 then signed division determines a counter; otherwise timing0. Only exact equality to actor+18B0 calls5B9FB8. Do not replace this with wall-clock milliseconds or >=.

5B9FB8 resolves skill again, invokes6B421E with current skill/level, conditionally clears attributeC2 bit0, installs **action8**, and calls6C124A phase2. It contains no direct64935A call. No claim that its unknown callees send no packets is made.

## Narrow consequence for reconstructed cues

Source confirms at least separate current-command notification, active action/timing, and required skill effect boundaries. An authenticated NEW attack-start cue should be tied to the server's actual admitted action/target rather than client HP change; hit/death receipt remains a separate event. This is a design constraint, not a drop-in original implementation or proof of original animation resource selection. Native0x26 is not Unity SpellSyncCast195 and does not establish its packet shape. FP heading, complete6A0776/69C818/6B421E behavior, skill table data and dispatch lifecycle remain required. No new tests were run.

---

# Original current-target normalization: a concrete self rewrite

Static partial6A0776 only, no execution or complete skill admission restoration. Its full original FDE is6A0776..6A2803; only the relevant prefix and one type branch are included here.

The already published caller5B9246 passes actual addresses of current command+12F4/+12F8. Prefix resolves caster index via current global NPC pool, requires level>0 and within5D71B8 result, then branches on currentP1. For P1=-1 it resolves P2 through64140A using caster world+74 and region+7C, checks positive index below current global limit, obtains actual NPC and checks subsequent native predicates. This is not a bare global UID assumption. Missile mode-2 uses another resolution path. Full relationship/range/native later gates remain required.

At6A0AFA the original receiver pointer is aliased locally; its DWORD+18 drives the27-entry relative jump table13B400C (types5..31). Actual table entry for **type11** lands6A0B42. If currentP1 is not-1, this branch writes P1=-1, P2=4B9ECA(caster) UID, and sets internal target pointer/index to caster. If P1 already equals-1, the branch skips these self-default writes; it does not universally override an explicit target.

This establishes actual operand mutation, not just a speculative writable pointer. No original user-facing name is assigned to type11. Other type branches, final success and their effects have not been recovered here; the new target may still be rejected later. Do not use these partial gates to grant attack capability, or treat original command3/25 operands as an unchanging target UID on every skill. No C# tests or protocol registration added.

---

# Original skill phase is a script callback boundary, not a network opcode

Static original GS evidence only. No original program execution/emulation, replacement algorithm, runtime test, or production integration. Addresses refer to ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

## Direct observations

`6C124A..6C1886` receives actor, skill ID, level, counter, floating ratio and integer phase. Actor null returns. Its actor virtual predicates and owner helpers remain real dependencies; no synthetic owner is assumed.

At `6C1328..6C1347`, the function obtains the original `g_LuaScript` object and looks up `\script\global\skill_process_callback_s.lua`; a null result exits. The path, relocation and original symbol-backed tables are captured in evidence.json/relocations.txt. These are not Unity files or messages.

The optional first block checks signed counter >= 0 and `UCOMISS`/`SETA` ratio > 0. It traverses manager+1C8 entries for the skill; a selected entry passes through float conversion/division/truncation and must equal the counter before script virtual+38 receives the literal `on_skill` and format `ddd` (call at `6C1521`). We do not implement FP/MXCSR, interpret units, or claim that every invocation fires this callback.

At `6C1557..6C156E`, phases outside signed 0..3 exit the remaining dispatch. For permitted phases, a per-skill flag at manager+1F8 and a related lookup via 5D7250/manager+228 separately determine callback eligibility. At `6C1656` and `6C1824`, phase is multiplied by 32 and added to the relocated original function-name table. The actual four 32-byte names are:

| phase | original function name |
|---|---|
| 0 | do_skill_burst |
| 1 | do_skill_effect |
| 2 | do_skill_ankylose |
| 3 | do_skill_finish |

The associated original 16-byte label table is `burst/effect/ankylose/finish`. The callbacks at `6C1695` and `6C1860` use the same script virtual+38, bracketed by F6794E/F6798E; the arguments distinguish skill versus related lookup ID using -1. We preserve original names rather than translating them into guaranteed animation, damage or network semantics. Script implementation and callback side effects are not recovered here.

## Consequence for the previously captured attack/action evidence

The observed 5B880C final branch installs action7 then calls this function with phase0; action8 entry 5B9FB8 uses phase2; action7 completion has phase3. They therefore identify conditional script process boundaries, not standalone network messages. Native command synchronization through 64935A is a separate previously evidenced caller path. Do not merge action numbers, command numbers, Lua phase indices or Unity opcodes.

The 69C818 observed call with phase4 is outside the four-name branch; it can still exercise the preceding counter/ratio block. This is not a fifth table entry. No claim that phase4 always calls `on_skill`, or that unknown script callbacks send no packets, is made.

## Remaining boundaries

This is a focused static reading, not exhaustive semantics of the script engine, both owner branches, configuration maps, floating point, skill effects, network delivery or animation resources. No default NEW retaliation behaviour is changed. Current committed damage remains a result, not proof of an original action7 start.
