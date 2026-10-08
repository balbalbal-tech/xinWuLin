# GS1228 teacher math and level getter: finite static witness

Original ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

**Result:** the proposed XP vector is correct. Native `LinearValue` is float32 piecewise interpolation, and `GetSkillLevel` returns the effective learned level. A valid skill ID absent from the learned list returns numeric zero. This closes the two teacher-business-helper gaps for the original valid GS1228 table and effective levels0…7.

No original GS execution, Lua VM implementation inspection, production edit, dotnet/Godot run, or publishing was performed. The paused NPC16/settings and old Lua STDERR/rehash work was not used. New files in this directory are evidence only. Existing admission/passive packages were read first and remain the authority for effect admission and ownership.

## Source and native binding identities

`source-evidence.json` verifies original bytes against the existing inventory manifest:

- `script/global/技能树操作.lua`, blob `f29dd8887093ed360db3112f39abd7e5b8ec1c94`, SHA256 `e00f08664e7e00b68f30326e767edbf6db5038b469599fc05ca36317847db361`.
- `script/西南区/翠烟/npc/胡曼成.lua`, blob `f34ed22a60afca7a8eff64c19e76ad14db8ce1b7`, SHA256 `dade0a4b34c7c095f5888fd2120bf0a4fb9add8a911ed1c5a8f6fe48fd3863e7`.

The original teacher row at lines100–107 is:

```
[1228]={
  levelless={4,2,0,1223,1,1224,1},
  [1]={1,40,90000,700},
  [2]={2,41,24000,700},
  [3]={3,43,0,700},
  [4]={8,53,0,700},
}
```

The exact original pointer pairs are in `binary-evidence.json`:

| Registration VA | Name VA | Original string | Function VA |
|---|---|---|---|
| 0x1e98f20 | 0x154be33 | LinearValue | 0xe5657e |
| 0x1e99cd0 | 0x154ca73 | GetSkillLevel | 0xe63469 |
| 0x1e99ce0 | 0x154ca81 | GetSkillLevelNoExpend | 0xe636e0 |

ELF dynamic symbol lookup did not expose the Lua API names. Therefore the disassembly retains opaque callee addresses instead of falsely using objdump's nearest unrelated exported symbol as a function identity. The role labels below describe call-site ABI/data flow; no Lua API body was followed: stack-count0xf84cf7, type0xf853d9, number-read0xf8569a, number-result0xf85a04, nil-result0xf859b2, indexed-table access0xf85e36, stack-pop/set0xf85237. Their internal implementation is outside this audit.

## Exact LinearValue business semantics

Signature at the source boundary: `LinearValue(x, column, keypointCount, table)`.

The complete native body is `0xe5657e…0xe5699d` inclusive. It requires four arguments and a table as the fourth argument. It reads the first argument at stack index−4, converts its incoming double to float32, and stores that float at0xe56600. Arguments2 and3 at−3/−2 use `cvttsd2si` at0xe56616/0xe5662e, hence signed-int32 truncation toward zero for finite in-range numbers. These are the requested column and number of rows, respectively.

For rows1…count, native code reads `table[row][1]` and `table[row][column]`. The explicit number1 constant is at0x1551048 and is captured. Both x and y values convert from incoming double to float32 at0xe566ef…0xe566f7 and0xe5674f…0xe56757. Rows must be tables. The GS1228 source supplies valid integer rows and count4.

It iterates adjacent points in source order without sorting. Equality with either endpoint returns that endpoint's float32 y, widened to double. A strict interior point uses:

```
dy    = f32(y1 - y0)
dx    = f32(x1 - x0)
slope = f32(dy / dx)
t     = f32(x - x0)
y     = f32(f32(t * slope) + y0)
return f64(y)
```

The exact arithmetic instructions are at0xe568e6 (`subss` dy),0xe56910 (`subss` dx),0xe56917 (`divss`),0xe56934 (`subss` t),0xe56938 (`mulss`),0xe5693c (`addss`), then0xe5694a widens to double. There is no floor, integer interpolation, fused multiply-add, or double-precision interpolation here. No matching segment reaches the nil-result call0xe5697a. In particular, x0 and x9 on the valid1228 table are outside its domain and return nil; the function does not clamp or extrapolate. A single-row table has no adjacent segment and therefore also reaches the no-match exit.

This is a finite valid-table audit. It does not promise safe behavior for negative/huge counts, malformed values, allocation failure, NaN/Inf, duplicate abscissas, or unsorted rows. None is present in the original1228 source.

## Exact GetSkillLevel semantics

The registered wrapper `0xe63469…0xe636df` uses the original player-context resolution path and requires one caller-supplied skill argument (its count check follows the context helper and subtracts one). For numeric input,0xe6357f truncates the incoming double toward zero to signed32. A nonnumeric input takes the name-resolution call0x9e525c; that resolver was not expanded. The wrapper rejects resulting IDs≤0 or>65535 before querying the actor, using its nil-result exit. Invalid/missing player context also takes nil exits; it is distinct from a valid actor with an unlearned skill.

For a valid actor and ID,0xe636b0 selects actor+0x14d8. At0xe636ba it sets **edx=1**, and0xe636c4 calls ID getter0x4f24e6. This true flag selects the effective-level byte:

- getter0x4f251d looks up skillID in the index at list+0x248
-0x4f2527…0x4f2532 returns integer0 when the index≤0
- true branch0x4f2548 reads `u8[list + 8*(index+6) + 9]`
- false branch0x4f2560 reads `u8[list + 8*(index+6) + 8]`
- wrapper0xe636c9 converts the integer to double and0xe636d4 emits it

The indexed layout and effective/base meaning independently match the prior `passive-activation1228` setter/update evidence. This is the **ID getter**, whereas the prior0x52c61e helper is the getter by entry index. Do not confuse the two.

The index accessor0x4f3770…0x4f3856 contains its zero-valued insertion/default path at0x4f3807 and returns the integer mapped value at0x4f384c. Thus an absent ID yields a zero index and numeric0, not nil. This lookup may insert a zero-valued index-map slot internally; it does not allocate a learned-skill entry. Existing native removal likewise clears the mapped index to0 (`passive-activation1228/remove_learned_complete`).

The adjacent, separately registered `GetSkillLevelNoExpend` wrapper confirms the distinction:0xe6385d passes **edx=0** to the same ID getter at0xe63867. It selects the base byte. The original teacher uses `GetSkillLevel`, not this base-only API.

Consequences for the host:

- Missing learned1228 under a valid actor must produce numeric0; Lua zero is truthy. The source's `if not skillLevel` is a nil/error guard, not an unlearned guard.
- Teacher prerequisite checks, cost, next target and menu max check all see **effective**, not base, level. Base1/effective2 uses current2 cost114000, target3, player threshold43. Do not silently substitute base level in the teacher helper.
- Base7/effective8 makes the `learnskill` menu return at its max check, even though the base byte is7.
- Original `LevelUpSkill` still advances base level through the separately proven relative setter; this audit does not redefine its behavior or prove the modifier computation beneath it.

## Arithmetic vectors and source call order

`get_learn_need_exp` at helper lines26–35 reads current **effective** level through `GetSkillLevel`, initializes `needExp=SKILLS[id][1][3]`, and uses `floor(needExp+(current-1)*current*SKILLS[id][2][3]/2)` when row2 exists. This is source arithmetic independent of native `LinearValue`.

| Current effective | Target | Character level | XP | Cash |
|---:|---:|---:|---:|---:|
| 0 | 1 | 40 | 90000 | 45000 |
| 1 | 2 | 41 | 90000 | 45000 |
| 2 | 3 | 43 | 114000 | 57000 |
| 3 | 4 | 45 | 162000 | 81000 |
| 4 | 5 | 47 | 234000 | 117000 |
| 5 | 6 | 49 | 330000 | 165000 |
| 6 | 7 | 51 | 450000 | 225000 |
| 7 | 8 | 53 | 594000 | 297000 |

All displayed reputation thresholds are700. The actual reputation admission condition is commented out; there is no reputation debit in `yeslearn`.

The native LinearValue integer values and intermediate operations are exact in float32 for this original table. The XP double operations and floor results are exact for current0…7; the largest pre-division product is1008000, largest XP594000 and cash297000. No integer overflow or fractional XP/cash rounding ambiguity occurs in this bounded domain. Cash admission compares against `needExp/2`, while debit is `Pay(floor(needExp/2))`; do not merge those into one generic rule for unrelated odd-cost tables.

The original source sequence is:

1. `learnskill(id)` gets effective level; nil returns; effective≥final keypoint's x (8) returns. It computes XP and displayed reputation, invokes `beforelearnskill`, then presents the yeslearn/no choice.
2. `yeslearn()` obtains `GetLearningSkill`; nil returns. It calls `canlearnskill(id)`.
3. `canlearnskill` gets effective level; nil returns0. It compares player level to `LinearValue(effective+1,2,4,table)`; computes XP through another level read; checks XP; calls `Calfroskill`; checks cash against XP/2. Return codes are1success,2level,3XP,5prerequisite,6cash.
4. `Calfroskill` immediately accepts `HaveLearnedSkill(id)==1`. Otherwise1228 requires either1223≥1 or1224≥1, each using effective getter. Its raw relationship is0 (OR), count2.
5. If admission returns0, yeslearn exits. If it returns1, yeslearn reads effective level again; nil exits; computes XP again; calls **ModifyExp(-XP), then Pay(floor(XP/2)), then LearnSkill(id) if HaveLearnedSkill(id)==0, else LevelUpSkill(id), then afterlearnskill(id)**.
6. After handling the admission result, `showlimit(n)` supplies feedback. Native action failures are not checked by this Lua sequence, so source order alone does not prove transaction atomicity.

`yeslearn` itself does not repeat the menu's explicit max check. A direct call with effective8 requests LinearValue9, which takes the no-match/nil exit before resource debit. Do not invent a threshold for target9 or claim this source cleanly returns a max-level status on that direct path. A modern host can reject an out-of-domain request at its boundary, recording the compatibility decision separately.

## Reproduce and limits

The original historical capture verified the full original ELF before retaining these bounded helper/index witnesses. This public package does not include that ELF or promise a fresh capture. Run `python3 scripts/verify_source.py` from the package root to rehash the retained witnesses and reconstruct the finite Shaolin quote vectors. `artifact-hashes.json` identifies the public witness bytes, including the filename-only disassembly header sanitization. Reconstructed arithmetic vectors are **not original GS executions**.

Effect admission, real player modifiers, maximum-level modifier resolution, player-context resolution internals, original resource-debit native failure behavior/atomicity, and broader teacher workflows are outside this package. No conclusion here removes the boundaries already recorded in the admission and passive-lifecycle packages.

Public projection note: private input filenames were removed from companion disassembly/metadata. Machine-code `.bin` bytes are unchanged. This historical finite1228 analysis supplies helper semantics, while the package source verifier independently covers the new Shaolin tables.
