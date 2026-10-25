# Four-slot NPC skill selection: conditional explicit-draw leaf v1

## What this adds (and what remains unavailable)

This is an **additive, immutable, pure configuration projection**, not an AI implementation. Existing `SourceMonsterSkillReferences`, raw fields, stored WORD/WORD/BYTE values, source/master joins, source row identities and candidate ordering are unchanged. The new view keeps raw/parsed/stored values and **separately** exposes the signed values written by the native actor assignment loop. No source chance field is renamed to a percentage.

The only selection policy represented is ELF `[0x58b442,0x58b5d1)`, connected to one actual `KActiveAttack2AI` member caller at `0xe09e6f`. The policy creates/seeds/invokes no RNG. The user of the pure API must provide an explicit hypothetical state assumption and any required signed EAX return observations. Default state is unavailable. Results are never live NPC selections, cast eligibility, damage, skill grants or natural AI activation.

Source repository/revision: `balbalbal-tech/gs`, `5988037fa7f800370581c30c23d3b12a37655a9c`. Derived ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Original bytes were only read, hashed and disassembled; never executed. `native-pins.json` records exact selected spans, containing FDE hashes, direct-call bytes, relocations and caller vtable entry. Nearest-symbol disassembly labels were removed; labels are not semantic evidence.

## Concrete producer → assignment → consumer chain

1. Previously published NPC loader evidence (`../source-monster-skill-references/native-evidence.json`) pins four slots in `[0x5f76a8,0x5f77cf)`, inside loader FDE `[0x5f6eec,0x5f7db2)`. For zero-based slot `i=0..3`, it reads columns `26+3i`, `27+3i`, `28+3i`, default zero, and stores ID WORD at template `+0x80+2i`, level WORD at `+0x88+2i`, chance BYTE at `+0x90+i`. The existing bounded integer reader remains the sole lexical projection; unsupported values are not fabricated as zero.
2. Actor function FDE `[0x5ad3f6,0x5ae3ed)` retains actor pointer in `[rbp-0x48]`. At `0x5ad475` it reads `g_NpcTemplate` through GOT `0x1e8cfb0`, calls template lookup `0x5f816a` at `0x5ad47f`, and retains the returned template pointer in `[rbp-0x40]`. This does **not** establish actual template load success, successful lookup or constructor admission.
3. Assignment loop `[0x5adbec,0x5add51)` tests the stored ID WORD (`0x5adc0a`) and level WORD (`0x5adc22`) for **zero**, not signed positivity or master existence. If either is zero, all three actor DWORD fields are zeroed (`0x5adc38`, `0x5adc51`, `0x5adc6a`). Otherwise, after a call to `0x6b2e4c` whose side effects are not recovered here, ID and level are **sign-extended WORDs**, and chance is a **sign-extended BYTE**:

   | View | ID | Level | Chance/weight |
   |---|---|---|---|
   | Template storage | unsigned WORD `+0x80+2i` | unsigned WORD `+0x88+2i` | unsigned BYTE `+0x90+i` |
   | Actor assignment | signed DWORD `+0xf2c+4i` | signed DWORD `+0xf3c+4i` | signed DWORD `+0xf4c+4i` |
   | Selector receiver = actor `+0xef8` | relative `+0x34+4i` | relative `+0x44+4i` | relative `+0x54+4i` |

   Exact extension/store pairs: `0x5adcd5/0x5adce6`, `0x5add00/0x5add11`, `0x5add29/0x5add3a`. Therefore stored byte 244 becomes signed weight -12. IDs/levels with the high WORD bit set also remain negative in the assignment view. They are not repaired or discarded by this selector.
4. Caller entry `[0xe09e1c,0xe09e77)` retains its actor argument and at `0xe09e53–0xe09e6f` passes actor `+0xef8`, local ID output and local level output directly to `0x58b442`; it saves the returned zero-based index at `0xe09e74`.
5. Caller module attribution is independently pinned: dynamic symbol `_ZTV16KActiveAttack2AI` is at `0x1c25ac0`, address point `0x1c25ad0`, vtable offset **0x58** contains `0xe09e1c`. Constructor `[0xdfcec0,0xdfcf1a)` sets this vptr via relocated GOT `0x1e8c8c0` and stores encoded virtual-member pointer **0x59** at **object member +0x30**. Object-member storage offset 0x30 must not be mistaken for the vtable offset. This agrees with the existing `server/GS/ActiveEnemySearch/Recovered_Table5Strategy.cs` descriptor. It proves a class/member context, not common-loop ownership/invocation. No Lua registration or universal natural-AI claim is made.

The projection describes these assignments **conditionally**: source-derived stored values equal the template values at the relevant reads, registration returns normally, and the selector's input arrays equal the projected assignments. It does not assert full constructor completion, absence of other side effects, or actual current actor state. Later writes and the caller's continuation can change the relevant state/result. They are intentionally not folded into this view.

## Exact leaf semantics

Let `w[0..3]` be the four signed DWORD input weights. In the supported assignment domain each is -128..127 (or cleared zero), so their sum `T` is -512..508 and cannot overflow. Arbitrary later-mutated actor DWORD arrays are **not accepted** by this API.

- Sum all four weights without filtering (`0x58b475–0x58b497`).
- If signed `T <= 0` (`0x58b499`), write ID=0 and level=0 to non-null output pointers, return **-1**, make **no RNG call**.
- Otherwise initialize largest=0 and fallbackIndex=0; visit slots **0,1,2,3 in source order**.
- Update largest/fallbackIndex only when the current weight is **strictly greater** (`0x58b4e9–0x58b506`). Equal maxima retain the earliest slot.
- For **every attempted slot**, including zero or negative weight, call the RNG import freshly at `0x58b51b`. There is no skip based on weight, ID, level, master existence or runtime validity.
- The exact PLT target is `0x44bee8`, GOT `0x1e8ee18`, relocation `rand@GLIBC_2.2.5`. Seed, current state, ownership, correlation and return distribution are not recovered or assumed.
- Sign-extend EAX into EDX and perform **signed division by the same T** (`0x58b520–0x58b528`). Use its signed remainder `r`.
- If **`w[i] > r`**, write that slot's signed ID and level and return `i`. Equality fails. No cumulative subtraction or changing denominator occurs.
- If all four attempts fail, write the earliest strict-largest slot's signed ID/level and return its index (`0x58b589–0x58b5c7`). With T positive in this domain at least one weight is positive.

This is **ordered repeated trials with an earliest-largest fallback**, not a percent field, uniform slot choice, or conventional single-draw weighted roulette. No probability is asserted. Supplied signed EAX values model the machine arithmetic; negative values are useful counterfactual boundary vectors, **not a claim that standard `rand` returns negative values**.

## API and immutability

`SourceMonsterSkillSelectionProjection.ReadTemplate(configuration, sourceRowId)` uses the existing imported-row ownership check. `ReadLexical(behavior)` checks the existing headers/revision/parser but explicitly does not certify imported ownership. Constructors for the complete projection are private; arbitrary actor arrays or caller-forged stored integers cannot be passed to the selector. Source field records contain only immutable scalars, and slot/trace lists are detached read-only snapshots.

`SourceMonsterSkillSelectionPolicy.Evaluate(projection)` returns `ActorStateUnavailable` by default. Only explicit `AssumeInitialTemplateAssignmentsUnchanged` permits a conditional leaf evaluation. It is an input assumption, never an observed native state. A source slot with unsupported required integers remains `UnsupportedSourceInteger`; the complete leaf then reports `UnsupportedSourceProjection`. A known zero ID or level proves the source clearing branch even if another operand is unsupported; the original unsupported raw field is still retained.

Draw inputs are at most four nullable signed EAX observations. Missing the next required observation returns `RandReturnUnavailable`, its zero-based index and the completed immutable trace. An unknown later observation does not block an earlier successful return. Unavailable-state, unsupported-source and nonpositive-total branches do not even inspect draw inputs; positive branches inspect only attempted indexed values. No caller list enumeration occurs.

Results use native **zero-based** index, -1 for the no-positive-total return, null for unavailable results. Source slots remain **one-based**. Output ID/level represent native non-null out pointers, including signed negative or zero outputs when the machine leaf so chooses; no pointer writes occur. All views/results have `RuntimeEnabled=false`.

## Pinned corpus and pure verification

Exact original NPC table SHA256: `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47` (`server-business/Online/CombatTestMap/Resources/npcs.original.txt`). The 4,952 imported-width rows include the retained description row; these counts do not certify native row eligibility.

- 19,808 source slots: **6,100 copied**, **13,708 cleared** by zero ID or level.
- The **6,104 positive raw-ID references** (6,085 unique + 19 missing) and **6,100 copied assignments** are distinct stages. Exactly four positive-ID references are cleared because their **level is empty → stored WORD zero**, not because of ID narrowing: physical line 3603 `巴图鲁`, slot 1, raw `[701, empty, empty]`; lines 3633 `落霞仙子凌婉秋`, 3634 `司马鸣风`, 3635 `拓拔弘`, slot 3, raw `[2, empty, empty]`. All four positive ID references still resolve uniquely in the existing view. The pinned corpus has **zero ID narrowing changes**. Both tests/audits enumerate these exact cells rather than infer the cause from aggregate subtraction.
- 12 cleared slots retain nonzero stored chance in the separate source view; their actor assignment weight is correctly zero.
- Three raw chance **500 → stored BYTE 244 → signed actor weight -12**: physical lines 3942 `战场女真巡逻`, 3943 `战场辽军巡逻`, 3950 `战车`; all slot 3, skill 2002, level 5.
- Initial signed totals: 3,126 positive, 1,826 nonpositive.
- Existing source/master reference results unchanged: 6,085 unique, 13,704 nonpositive, 19 missing master IDs; candidate and field content/order serialization unchanged for all rows.
- Independent Python and C# full-slot projection digest: `7aa8b19882aa98046214e6112b16f18a77144e98573505fcba20c33c4080bcb3`.
- Actual isolated Host and checker builds: **0 warnings / 0 errors**; no stubs. **262,516 pure assertions**, including 15,552 generated signed-weight/EAX vectors, strict-equality ties, zero/negative draw consumption, signed ID/level outputs, missing input boundaries, unsupported values, and mutable-alias resistance. No imported-bundle Load, native binary, RNG, AI or gameplay was executed.

Reproduce after compiling the Host in an independent copy:

```sh
dotnet build tools/source-monster-skill-selection-check/SourceMonsterSkillSelectionCheck.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-monster-skill-selection-check/bin/Release/net8.0/SourceMonsterSkillSelectionCheck.dll server-business/Online/CombatTestMap/Resources/npcs.original.txt
python3 tools/source-monster-skill-selection-check/audit_source.py server-business/Online/CombatTestMap/Resources/npcs.original.txt [checker-result.json]
python3 tools/source-monster-skill-selection-check/pin_native.py /path/to/hash-verified-derived-ELF /independent/evidence/output
```

## Explicit boundaries

Not recovered here: actual actor/RNG state; source-load success; constructor and skill-registration side effects; later actor-array mutations; sibling filtered selector `0x58b5d2`; flags, boss overrides and cast gates in caller `0xe09e77` onward; command3 construction/execution; AI callback installation/ownership/common-loop invocation; full natural AI; live attacks/admission/grants/save/drop activation. Existing unsupported live entry points remain unsupported. No parent source or Git state was edited by this overlay.
