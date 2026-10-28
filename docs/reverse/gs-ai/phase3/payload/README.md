# GS AI static recovery — 2026-10-28

**Actual original-byte recovery, not a gameplay rewrite or a live-AI activation.**
This packet recovers a conditional control-flow chain for `KActiveAttack2AI` and
its transition to `KEscapeAI`. It does **not** establish that this GS build is the
server for the current Unity data, nor replace the project's current NEW AI.

## Continuation

Phase2 now traces the five-entry command queue through consumption, action
execution, skill allocation/activation, and native wire fields; see `PHASE2.md`,
`RECOVERED_COMMAND.pseudo.cpp`, `RECOVERED_SKILL_RUNTIME.pseudo.cpp`, and
`RECOVERED_LOADERS.pseudo.cpp`. It also establishes that the NPC native template
key is a name-byte hash, not the physical row. The Unity identity join is absent.
The independent sibling `gs-ai-static-recovery-20261028-publish-phase1` is frozen
and is deliberately not changed by continuing research.

## Inputs independently reverified

- Source provenance: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, `SO2GameSvrD`.
- Existing local packed bytes: `../cloudlane-task-native-inventory/SO2GameSvrD.data`,
  4,940,324 bytes, SHA256 `882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884`,
  Git blob independently recomputed `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
- Existing derived ELF: `../cloudlane-task-native-inventory/derived.data`,
  26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
  Independently reproduced all five LZMA blocks **in memory**, equal to existing
  derived bytes. No new executable copy, original execution, loader, debugger,
  emulator, network service, software installation, Host or engine run.
- ELF64, little-endian, x86-64, EXEC; entry `0x44c2f0`; GNU build-id
  `89802bf6f9431c8a89b21b19955acd50bf4a07c7`. This identifies the binary, not a
  release date or proven Unity build compatibility.

`evidence/verified-native-map.json` has full function-span hashes, code byte counts,
file offsets, exact direct-call bytes, vtable words, relevant ELF relocations and
AI switch-table bytes. Nearest-symbol disassembly labels were stripped rather
than trusted. `verify_evidence.py` freshly reads ELF FDEs and checks every emitted
assembly byte, not only historical C# module names.

## Recovered construction and ownership

1. At `4b0b22–4b0b30`, initialization calls `554718` with
   `g_GlobalVariable+1308e8`, the strategy registry.
2. Factory allocates `d0` bytes at `55490b`, constructs `dfcec0` at `55491e`
   (`e89d858a00`), stores it in registry slot3 at `55494b`, then virtual18(0,3).
3. Constructor `dfcec0..dfcfac` calls base `e08b78`, sets vptr address point
   `1c25ad0`, and installs member tokens. ELF relocation at GOT `1e8c8c0`
   names `_ZTV16KActiveAttack2AI` at `1c25ac0`.
4. NPC constructor `5a8f9c` installs `_ZTV4KNpc+10`, then calls
   `58b040(actor+ef8,actor)` at `5a90a9`. Initialization `58b1b4→58b22a`
   stores the same actor into holder+b8. Reset path `5a9908` does the same.
5. `5ad3f6` template initialization has a signed-WORD AI value at template+7c.
   The switch table at `13876f0` maps table value5 to `5ade9e`, which looks up
   **registry3** at `5adeb1` and binds with `58b1bc(holder,ptr,1)` at `5adecc`.
   It applies only under upstream initialization gates, including actor kind<=4.
6. `58b1bc` writes holder+a8=current and, when third arg!=0, +b0=baseline.
   Replacing a current strategy invokes its virtual30; for both pinned classes
   this is `55adb6`, a return0 no-op, not a per-actor free/refcount.
   Registry cleanup `5546b6` iterates24 slots, calls `13543c0`, and zeros each.
   Thus the static construction/binding uses a shared registry allocation and
   borrowed per-actor pointers; it is not a proven current live allocation.

| Object member | Token | Active class virtual target | Purpose recovered from body |
|---|---:|---:|---|
| +20 | 49 | e09c58 | writes the other actor's target identity/timestamps |
| +30 | 59 | e09e1c | four-slot selection and skill request gates |
| +50 | 79 | e0a656 | proactive target selection |
| +a0 | c1 | e0b0fa | existing-target UID lookup and rejection gates |
| +80 | c9 | e0b1e8 | try skill; if return0, approach |
| +b0 | a1 | e0aa56 | idle random-gated movement request |
| +c0 | e1 | e0b4d0 | approach or switch current AI to registry9 |

Tokens are C++ encoded member pointers: odd token minus1 is vtable byte offset;
all these constructor adjustors are zero. Object-member offsets and vtable offsets
are different. No arbitrary callback implementation is substituted.

## Original frame driver → per-actor → common AI tick

Verified actual call instructions, with containing FDE hashes in the native map:

```
4538c8 → 67b442
  67b4c6..67b4d3: g_GlobalVariable[1c] = wrap32(old+1)
  67b698 → 6e7f4e(g_SubWorldSet)
    6e8306 → 6d9762(subworld array element, stride c70)
      6d97fd → 6ce6a4(region array element, stride 1f88)
        6ce992 or 6ceaf0 → 5aa094(actor)
      6d9864 → 5aa094(actor from extra list/pool) [second route]
        5aaa5e → 58b392(actor+ef8)
          58b41b → holder.current virtual10(holder.owner)
            KActiveAttack2AI / KEscapeAI: e09052
```

This establishes a source call chain, **not unconditional reachability for every
NPC**. Region/list membership and several earlier actor maintenance/death/kind
branches remain native-state preconditions. `5aa094` first suppresses duplicate
same-frame processing via actor+18e8, and at the immediate AI call gate requires
`actor.flags138 & 2 == 0` (`5d6ebe`). Schedule uses unsigned wrapped age **strictly
>** holder+1c; its second frame read occurs after callback and stamps even when a
null current/owner skipped callback. A table interval18 therefore does not justify
rewriting this predicate as `>=18` or assuming wall-clock milliseconds.

`e09052` first calls **actor** virtual10, not AI virtual10 again. KNpc address
point `1c22570` slot10 contains `5d74e8`, whose complete body returns1. Subclass
or later vptr changes remain separate observations.

## Targeting, approach, escape and restore

Readable recovered source is `RECOVERED_AI.pseudo.cpp`, with native/unknown
callees explicit; it covers the core decision routines plus an explicitly partial command boundary, rather than inventing
pathfinding or attack effects.

- Proactive path: `e0a656→641c32→641ab4→6422fe`. Search own region+8 list and
  eight nonnegative neighboring-region indices, in source order. Relation mask8;
  relation and attribute callees remain explicit. The candidate predicate5d0b00 was
  additionally recovered: flags1448&8 rejects; nonnull current AI whose virtual20(0)
  returns0 also rejects (two current-AI pointer reads are retained). Each list starts
  bestDistance=65535. Distance is **wrapped Manhattan**, candidate must be strictly
  inside vision and strictly nearer. Equal-distance ties retain first traversal.
- `e0a656` rejects the chosen winner's flags1448&80000 **after** nearest selection;
  it does **not** search again for the next candidate. `e09052` relooks up the
  selected index and applies distance/visibility postfilters. A nonzero candidate
  rejected there does not fall through to idle. Acquisition writes target fields
  and returns; there is no same-tick attack in that acquisition branch.
- Existing target: `e0b0fa` looks the UID up in own/neighbor region lists, then
  rejects action5, action6, flags80000, and recursive predicate `5d0c1a`. Caller
  requires index>0, relooks up, performs its own fresh checks and retention timeout.
  Getter reads across these calls must not be collapsed into one snapshot.
- `e0b4d0` either requests approach or switches to registry9. Stand-off is
  `max(40,trunc(wrap32(currentEffectiveRange*2)/3))`; approach request only when
  either absolute axis delta exceeds stand-off+16. Native INT_MIN absolute-value
  wrapping is preserved. Command2 return is ignored; return1 can mean no command.
- Registry9 is **KEscapeAI**, proved by factory `554bac→566a70`, registry store
  at `554bd9` and ELF `_ZTV9KEscapeAI` relocation. It retains common tick e09052
  but member30 is token69→`e0a4c2`, member80 d1→`e0b27a`; memberc0 is zero.
  The escape request uses `2*self-other`, then independently adds200 if that axis
  result>self, otherwise subtracts200 (including equality), all wrapping32.
  **This is not a return-to-spawn/home algorithm.**
- After escape timer f64 exceeds config126f94*18, common tick restores holder+b0
  through `58b2a4`, clears f64/target UID/index/state and sets f24=1. The concrete
  global config values and successful movement are not inferred.

## Skill selection and actual level boundary

`58b442` is ordered repeated rand-remainder trials with earliest-largest fallback,
not conventional single-draw roulette. Original skill ID/level/weight source
narrowing and actor assignment were independently rechecked in `5ad3f6`; detailed
prior projection lives under `docs/source-monster-skill-selection` in the existing
build-src input, but it was not treated as substitute original evidence.

`e09e1c` uses selected output ID/level, not its saved index. It may enter unknown
boss override, attempt a current-skill setter whose return is ignored, then check
**current-pair effective range**, and only then load the **selected pair**.
Null selected lookup, type3/type25, or type0+actor action7 still returns1, causing
common-tick stamp resets; return1 is neither cast success nor proof of a command.
ValidObject effective bit2 chooses self/other UID. Command3 implementation and
skill effective state/level scripts remain explicit unresolved boundaries.

`SOURCE_BRIDGE.json` records four **same-name/same-actor-level candidates**, not an
identity join:

| GS physical row/name | GS actor level | GS AI type / interval | Raw skill1 | Candidate Unity prototype / aiScript |
|---|---:|---|---|---|
| 3601 辽国探子 | 92 | 5 / 18 | 701 / level2 / weight100 | 2009 / 570 |
| 3602 海东青 | 95 | 5 / 18 | 701 / level2 / weight50 | 2007 / 568 |
| 3603 巴图鲁 | 92 | 5 / 18 | 701 / **blank level and weight** | 2006 / 567 |
| 3605 辽国捕鹰使者 | 97 | 5 / 18 | 701 / level2 / weight100 | 2008 / 569 |

All four have no other populated skill slots. Under the initial-source-assignment
assumption, the three level2 rows' positive single slot is selected (weight50 is
not a 50% skip); 巴图鲁's blank level clears its entire actor slot before selection.
This does not rule out later writes or boss override. GS skill701/level2 is **not**
authenticated as Unity displaySpell11971/spellLevelID11989. Names and matching
actor levels do not establish same build, prototype IDs, aiScript mappings or
skill levels. Current NEW AI remains NEW; no production files were changed.

### Further recovered: final distance and command producer

The candidate search metric is **not** the final range metric. `4ca0a4` resolves
both pool indices; given nonnull actors, unequal subworld indices return-1.
Same-region axes use `wrap32((cellA-cellB)<<5) + (wrap32(fracA-fracB)>>10)`;
different regions use the converted positions. It wraps each square and their
sum, converts int32 to **float32**, promotes to double, calls ELF-verified
`sqrt@GLIBC_2.2.5` via PLT44b538, then `cvttsd2si`. Null lookup does not have a
safe early-return in the original; actual pool invariants remain required.

`6d99d0` supplies position as region origin + cell*32 + arithmetic(frac>>10).
Thus same-region **difference-first** can differ from converted-position-first:
fractions0 and1 at equal cells produce distance axis-1 versus0. This is covered
by the pure tests and cannot be silently replaced by Unity floating positions.

`5aca52` is a gated command-slot producer, not direct damage/movement completion.
It can stop for flags1448&100000, unknown checker5acce2, a second-pool flag gate,
or a null slot from5daa0c. On the write path it stores six DWORDs at returned
slot+0/+4/+8/+c/+10/+14, may clear actor flag80000, calls5cdf62, then stamps18e4.
The special command2/action7/current-skill branch can replace parameter4. The
checker, slot ownership and5cdf62 execution remain explicit unknown callees;
no acceptance, navigation or damage claim follows from the AI's return1.

## Verification

- `verify_evidence.py`: PASS; **66** bounded FDEs, **40,600** emitted assembly bytes
  compared directly; **23** direct call instructions; **3** vtables; fresh FDE
  readback and independent in-memory unpack match.
- Pure `RecoveredAiScalarLeaves.cs` isolated build: **0 warnings / 0 errors**.
- `tests/Program.cs`: **120,019 assertions**, 12,000 deterministic arithmetic
  vectors, independent magic-multiply signed-div3 oracle, unsigned/signed wrap,
  equality, INT_MIN, rectangle, escape-axis and fixed-point difference/coordinate cases. No native code executed.
- No Host/engine/full project build, network process, RNG from original program,
  production integration, Git action or server/client mutation.

Reproduce only safe analyses:

```
python3 gs-ai-static-recovery-20261028/verify_evidence.py
recovery-20261024/sdk/dotnet build gs-ai-static-recovery-20261028/tests/ScalarCheck.csproj --configfile gs-ai-static-recovery-20261028/tests/NuGet.Config -c Release -m:1 -p:UseSharedCompilation=false
recovery-20261024/sdk/dotnet gs-ai-static-recovery-20261028/tests/bin/Release/net8.0/ScalarCheck.dll
```

## Remaining boundary / next useful original-only work

The source chain is now recovered substantially past the previous e0941a local
caller gate. Still unresolved: exact original GS/Unity build/data join; actual
live actor/pool/list ownership and mutation; global AI config values; relation
and special attributes' gameplay semantics; full boss override; level-script
initialization; command2/3 acceptance, pathfinding, effects and damage. In
particular, original escape is not the current project's NEW return-home rule.
These boundaries must remain explicit; none licenses guessing gameplay or wiring
this packet into production as a restored original server.


## Phase8: registry/category index and key behavior differences

See `PHASE8.md`, `RECOVERED_AI_CATEGORIES.pseudo.cpp`, `RecoveredAiCategoryLeaves.cs`, and `verify_phase8.py`. The24 slots,23 constructor/vtable identities and conditional template-AI mapping are now indexed. Registry1/3/5 differ; registry10 has a real anchor request returning0 (so chase fallback may follow), while registry9 escape/baseline restore is not guaranteed return-home. Current Unity joins remain unknown. Historical cuts/frozen packages are unchanged.
