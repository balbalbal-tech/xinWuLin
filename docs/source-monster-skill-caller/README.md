# NPC selector caller: local dispatch/configuration evidence v1

## Scope and authority

Additive immutable master-field projection and **independent address-local scalar predicates** only. The published `SourceMonsterSkillSelectionPolicy`, references, selector algorithm and runtime admission are unchanged. These helpers do not chain into an actor/state-machine simulator. They neither read live state nor create actors, clocks, RNG, callbacks, commands or casts. Every result has `RuntimeEnabled=false` and `InvocationOrAdmissionEstablished=false`.

Original source: `balbalbal-tech/gs` at `5988037fa7f800370581c30c23d3b12a37655a9c`; derived ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Only static bytes were read/hash-checked/disassembled. `native-pins.json` records exact bounded windows, containing FDE hashes, literal bytes, vtable entries and dynamic relocations. Nearest-symbol disassembly labels are stripped.

Bounded consumer FDE: **`[0xe09e1c,0xe0a2dd)`**. Selected dispatch context: **`[0xe09319,0xe0955d)`**, inside FDE `[0xe09052,0xe09b42)`. Concrete callees were followed only for the fields/gates used by those windows. No full-AI search, execution or root invocation recovery was performed.

## How the member can be requested — conditional local chain

The previously pinned constructor at `0xdfcec0` installs the `KActiveAttack2AI` vptr (`0x1c25ad0`) and stores encoded member **0x59** at object **+0x30**, adjustment **0** at **+0x38**. The encoded virtual offset is `0x59-1 = 0x58`, whose vtable entry is `0xe09e1c`.

A separate holder callback FDE `[0x58b392,0x58b442)` compares **unsigned wrapped** `clockGetter()-holder[+0] > holder[+0x1c]`. On that path, non-null holder `+0xa8` and `+0xb8` cause virtual `+0x10` on `+0xa8`, passing `+0xb8`. For the pinned class, vtable `+0x10` is `0xe09052`. The helper later refreshes holder `+0` and returns1 even when either pointer was null; this is not proof that a callback ran. `0x4d4a8a` reads `g_GlobalVariable+0x1c`, despite receiving a `g_SubWorldSet` receiver.

**Missing:** what calls this holder helper in the common loop, current holder/AI ownership, pointer identity/lifetime, upstream target validity and actual state. The evidence above is a possible source-defined local call chain under the stated bindings, **not proof that natural AI is currently invoked**. Existing live entry points stay unsupported.

Within `0xe09052`, the local gate at `0xe09319` must already have passed (`[rbp-0x3c] != 0`). The other-object action getter equals5 takes a different optional member path and exits. Otherwise other flags `+0x1448 & 8` clear actor `+0xefc/+0xf00/+0xf5c`, set `+0xf24=1`, and exit. Only the remaining path reaches `0xe0941a`. The upstream derivation of that local validity result and resolved other pointer remains outside this projection.

### Exact interval gate, not a timer implementation

`EvaluateLocalInterval` requires an explicit observation that `0xe0941a` was reached. It does not derive reachability. If member `+0x30` is zero, the gate is false without clock/attribute observations. Otherwise:

```
elapsed   = wrap32(clockGetterEax - actorF1C)
product   = wrap32(secondReadOfActorF18 * attribute2F)
threshold = wrap32(firstReadOfActorF18 + truncTowardZero(product / 100))
request member resolution iff signed elapsed > signed threshold
```

The two `+0xf18` reads are separate (`0xe0944a`, `0xe09454`), and the helper preserves them separately. Equality does not request resolution. This signed comparison differs from the holder's unsigned age comparison. Native `0x51eb851f` multiply/shift implements signed `/100`; widening before the first multiply or replacing strict `>` with `>=` is incorrect.

At `0xe094ab–0xe09503`, source member resolution uses the encoded pointer and adjustment. For a virtual token, it reads `vptr(adjustedThis)[token-1]`; otherwise the token is a direct target. Arguments are adjusted AI `this`, actor and resolved other pointer. The pure helper stops at **MemberResolutionBoundary** and never resolves/invokes either kind.

The outer caller tests **any nonzero** member result at `0xe09505`. Nonzero clears actor `+0xf68`, then separately reloads global `+0x1c` three times for writes to `+0xf20`, `+0xf1c`, `+0xf60`, and exits. Those three reads are not collapsed into one assumed timestamp. Zero branches to `0xe0955d`; its other behavior is not modeled.

## `0xe09e1c` after the published selector

The selector's zero-based return index is saved at `0xe09e74` and **never read again in this FDE**. The caller instead consumes its signed ID and level output locals. A selected index therefore does not independently determine subsequent behavior.

1. Actor flags `+0x1448 & 0x4000` (`0xe09e86`) enter the **g_SuperBoss override branch first**, even if the selector ID is nonpositive. `InspectPostSelector` stops at this boundary; no boss logic is executed.
2. In that branch the source reads actor attribute2 and attribute1. If attribute1<=0, it immediately returns0. Otherwise its exact ratio is `attribute2 / trunc(attribute1/100)` when attribute1>10000, or `wrap32(attribute2*100) / attribute1` otherwise. `ComputeBossAttributeRatio` is only that arithmetic leaf; it does not infer health units or run boss logic.
3. `0x935066` is called through `g_SuperBoss`, receiving actor template ID `+0x1380`, the ratio, actor `+0x1840`, actor `+0xf6c`, pointers to **both ID/level outputs**, and a local 64-byte buffer. Its outcome/output mutation remains unavailable. A nonempty output buffer leads to `0x5ab1b0`; that effect is not modeled.
4. If the override result is nonzero and outputs ID>0 and level>0, native code checks actor-owned skill state; missing ownership or an unequal owned level leads to `0x6b2e4c`. Neither registration nor ownership mutation is executed. It then stores the low BYTE of the ratio at actor `+0xf82`.
5. The ordinary continuation at `0xe0a0a2` requires **ID>0** or returns0. There is no equivalent unconditional positive-level gate at this point.

### Current pair and selected pair must remain distinct

Current getters read **signed WORD ID at +0x1390** (`0x56d63c`) and **signed BYTE level at +0x1392** (`0x56d652`). The caller compares them with the selected output pair. An ID mismatch short-circuits the current-level read; a matching ID requires the current-level comparison.

On mismatch, it calls `0x5c115e`. That setter writes WORD/BYTE only if the owned-skill check is nonzero, requested level>0, and the owned unsigned-byte level is >= requested level. Otherwise it returns0 without those writes. **The caller ignores this return.** `InspectCurrentSkillComparison` stops at the setter boundary, never performs a write or assumes it succeeded.

The range helper subsequently looks up the **current signed pair**, whereas the later selected-skill lookup uses the **selected output pair**. A failed setter can leave those pairs different. Substituting selected `UseRange`, selected level or master existence for the current-pair range is unsupported.

## Effective range is not the master `UseRange` cell

`0x56d66a` first invokes `g_SkillManager` lookup `0x6c0140` with the current signed WORD/BYTE pair, mode0 and final argument-1. Null lookup, actor `+0xf00<=0`, or actor `+0xefc==0` each returns0. These pointer/state observations are explicit inputs; no pointer dereference is made by the pure API.

For a non-null skill and passing actor fields, it reads attribute0x16e:

- If the **first read is zero**, it returns the skill virtual `+0x20(selector3,currentLevel,actor)` result **unchanged, even if negative**.
- If the first read is nonzero, it obtains that virtual result, then reads attribute0x16e **two more times**: unsigned high16 from the second read, unsigned low16 from the third. High zero or high equal to the **signed current WORD ID**, together with low>0, applies `trunc(wrap32(result*(low+100))/100)`. The resulting value is then clamped to zero if negative, **only on this nonzero-first-read branch**.

The concrete KSkill virtual `+0x20` is `0x6ab57e`. It reads level selector3 through virtual `+0x18`, then, when the actor argument is non-null, calls **`0xcc214e` on actor+0x1928** before returning. The actor-ledger transformation is intentionally an unavailable scalar observation. No seed/effective-range equality is claimed. `EvaluateRangeReturn` preserves all three attribute reads and signed/unsigned distinctions without simulating state.

The caller obtains distance through `0x4ca0a4` using actor/other `+0x0c` indices, then compares **signed distance < signed returned range** at `0xe0a145`. Equality fails and returns0. Distance geometry/helper internals are not recovered here; `InspectDistance` takes its result as an explicit observation.

## Selected lookup, types, ValidObject and failure returns

After the distance gate, the caller invokes `0x6c0140(selectedId,selectedLevel,mode0,-1)`. Its concrete mode0 branch:

- queries a manager map via `0x5d7476`, requiring returned index>0;
- requires requested level>0 and manager row field `+0x30` >= requested level;
- uses cached manager `+0xd0[index]`, or allocates/initializes a KSkill and may cache it;
- invokes virtual `+0x28` initialization; failure returns null.

This is **not a pure master-table existence lookup**. Manager map/row/cache contents, concrete cached object ownership and initialization success are unavailable. The source master `MaxLevel` is retained as declaration metadata; this overlay does not establish the native manager row-field population or replace its gate with that declaration. Blank MaxLevel remains null, not zero-filled.

For the concrete KSkill class, the following virtual entries are source-pinned:

| Virtual slot | Target | Native field read |
|---|---|---|
| +0x10 | 0x6b13e4 | selector4 → base DWORD +0x18 |
| +0x18 | 0x6b1400 | level parameter `+0x98 + level*0x160 + selector*4` |
| +0x20 | 0x6ab57e | level parameter plus actor-ledger modification |
| +0x28 | 0x6aa77e | base/level initialization path, not executed |

The caller rejects effective selector4 values **3 or25**. For selector4==0, actor action `+0x140==7` also rejects. Other values proceed. It then reads **effective level selector1** and tests **bit2**: set uses actor `+0x08` UID, clear uses other `+0x08` UID. Source builds `(level<<16)+id` with 32-bit operations and calls `0x5aca52` command3. The pure API stops at SelfCommandBoundary/OtherCommandBoundary; it builds and issues no command.

Crucially, `0xe0a2c9` returns **1** after **null selected lookup**, **type/action rejection**, or the command call. Command callee return values are ignored. Thus source return1 is **not a cast/attack success**, nor even proof a command was issued. `InspectSelectedSkill` returns `NativeReturnOneWithoutCommand` for the first two cases; command boundaries have no claimed native completion result.

## Immutable source declarations/seeds

`SourceMonsterSkillCallerConfiguration.Read(id)` snapshots existing authenticated `SourceSkillConfiguration` rows, source identity, physical row, raw-row hash, raw level-script reference and four exact fields. No existing query is changed. Missing IDs remain absent.

- **Type**, column index7: producer `[0x6a5ac0,0x6a5b5d)` reads named header at literal `0x13b4170`, default0. Raw parsed -1 is changed to0; native base selector4 gets signed remainder by100, with the quotient separately at base+0x1c. Raw values remain unchanged in the source view.
- **ValidObject**, index38: producer `0x6a6235–0x6a629b` seeds level selector1 (`+0x9c+level*0x160`), named literal `0x13b4330`, default0. **This is not the separate TargetType field.**
- **UseRange**, index39: producer `0x6a629b–0x6a6301` seeds level selector3 (`+0xa4+level*0x160`), named literal `0x13b433c`, default0.
- **MaxLevel**, index2: existing nullable declaration retained; its mapping to manager row+0x30 is not asserted here.

KTabFile virtual +0x48 resolves to `0xf5ae5c`: exact named-column getter, 32-byte copy, atoi only on copier status1, otherwise writes the supplied default. The new source projection deliberately accepts only blank/default-zero or canonical signed int32 decimal for these three proven seeds. Noncanonical/overflow values stay unknown. This subset does not replace native parsing. It does not equate seed values with post-initialization/level-script/actor-modified values; effective selector1, selector3 and range remain unavailable unless separately supplied.

Pinned catalog SHA256 `500bf4019dc2dc8783d72b8ea2cbe0d3cf8c72684e020284eda6ebdd942353be`; original table declared SHA256 `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`, Git blob `965d2b04a914b5aa486dfa7ddb920beb4487b56d`.

All **2,895** rows verified. There are **20 Type normalization changes**: 18 raw -1→0, and IDs **30172/30174** raw301→selector4 **1**, quotient3. ValidObject has77 blank/default-zero seeds; UseRange has265. Five blank MaxLevel declarations remain null. Independent Python/C# seed projection SHA256: `7161a7e758b71d6ed7449780df5f1f31738110009c6db122a2afcc37d522e751`.

## Verification and reproduction

Actual isolated Host, new checker and unchanged selector checker compilation: **0 warnings / 0 errors**, with existing compiled project dependencies and no stubs. The new checker passes **40,749 assertions**. The unchanged selector checker passes **262,516 assertions**, with its entire result JSON identical to the published baseline. The new checker tests every catalog row, immutable fields, strict/unsigned/signed edge behavior, 4,096 wrapped interval vectors, 2,000 range vectors, getter-read order and unknown-input short circuits. Arithmetic oracle independently uses the native signed magic-multiply division. The unchanged published selector checker is rebuilt against the same Host and rerun separately; its complete result is preserved.

```sh
dotnet build tools/source-monster-skill-caller-check/SourceMonsterSkillCallerCheck.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-monster-skill-caller-check/bin/Release/net8.0/SourceMonsterSkillCallerCheck.dll server-business/Online/ActiveSkills/Resources/source-skill-catalog-v1.json
python3 tools/source-monster-skill-caller-check/audit_source.py server-business/Online/ActiveSkills/Resources/source-skill-catalog-v1.json [checker-result.json]
python3 tools/source-monster-skill-caller-check/pin_native.py /path/to/hash-verified-derived-ELF /independent/evidence/output
```

See `configuration-check-result.json`, `source-inspection.json` and `legacy-selector-check-result.json`. No source binary, Lua, actor, callback/listener, clock, RNG, cast, gameplay, save or runtime admission was executed. No parent source/Git edits. Remaining unknowns are explicit boundaries rather than silently supplied state or proof of natural-loop restoration.
