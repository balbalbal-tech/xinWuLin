# Four NPC movement/action initialization seeds

## Addition and limits

`SourceMonsterMotionSeeds.ReadTemplate(catalog, exactSourceRowId)` adds an immutable source-template descriptor for movement speed and the three authored action-duration fields. It reuses the existing authenticated `ReadBehavior` row path and unchanged `SourceMonsterSkillReferenceReader.ReadInteger(field, 8)` numeric projection. No duplicate production parser, previous seed implementation, unified query, movement planner or shared code is changed.

The descriptor keeps authored text, parsed int32, native template BYTE, signed source-byte interpretation and conditional actor-store bit pattern separate. Movement attribute-call arguments carry an explicit assumption for each separately reloaded actor byte. Actor-kind5 global-source values are **null**, never zero or substituted from the template. The API does not select a branch using the template kind.

These fields are not current actor values, animation bindings, elapsed durations, milliseconds, effective movement speed or effective attributes. No actor, original executable, Lua, RNG, AI, attribute mutation, clock or animation state machine is executed. All runtime/current-value capability flags remain false.

## Provenance and exact field map

Original repository/revision: `balbalbal-tech/gs` at `5988037fa7f800370581c30c23d3b12a37655a9c`.

- Exact `settings/npcs.txt` retained source SHA256: `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`.
- Authenticated derived ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
- Producer FDE `[0x5f6eec,0x5f7db2)`; initialization FDE `[0x5ad3f6,0x5ae3ed)`.
- `native-pins.json` authenticates five bounded windows, their containing FDEs, four exact direct calls to `0x60abe0`, and the `g_GlobalVariable` relocation. The four assembly files have nearest-symbol labels removed; their addresses and bytes, not symbol guesses, are evidence.

Columns below are **one-based**. API `Integer.Field.ColumnIndex` remains zero-based. `ProducerPc` is the BYTE store site, not the preceding indirect numeric getter call. The loader's template base is `rbp-0x5c0`; the four BYTE stores at `rbp-0x572` through `rbp-0x56f` therefore map to `+0x4e` through `+0x51`.

| Column/header | Default | Template BYTE / producer PC | Conditional initial actor store |
|---|---|---|---|
| 6 `移动速度` | 0 | `+0x4e` / `0x5f7218` | BYTE `+0xd5` at `0x5ad603`, only on observed actor-kind !=5 path |
| 7 `受伤动作持续时间(游戏桢数)` | 0 | `+0x4f` / `0x5f7259` | sign-extended WORD bits at `+0x18ba`, `0x5ae22f` |
| 8 `闪避动作持续时间(游戏桢数)` | 0 | `+0x50` / `0x5f729a` | sign-extended WORD bits at `+0x18be`, `0x5ae25d` |
| 9 `防御动作持续时间(游戏桢数)` | 0 | `+0x51` / `0x5f72db` | sign-extended WORD bits at `+0x18bc`, `0x5ae246` |

All four getter call sites load `ecx=0`, column6/7/8/9 in `edx`, and a DWORD temporary as output; only its low BYTE is stored into the template. Existing numeric-getter evidence is reused from `docs/source-monster-skill-references/native-evidence.json`: bounded copied text before `atoi`, not an invented Unicode or overflow policy. Empty cells are default0; unsupported parsing remains null.

### Movement: actor-kind branch and separate byte reads

The native gate at `0x5ad5a6–0x5ad5af` reads **actor** DWORD `+0x15c`, compares with5 and jumps to the global-source branch when equal. Neither source table kind nor placement/type identity proves the observed actor value. On the non-five path, template BYTE `+0x4e` is copied to actor BYTE `+0xd5` at `0x5ad603`.

Subsequent calls do not reread the template. They independently read actor `+0xd5`, sign-extend that byte to int32, then pass it to attribute writer `0x60abe0`:

| Actor byte read | Attribute / mode | Call |
|---|---|---|
| `0x5ad60d` | `0x99` / 0 | `0x5ad631` |
| `0x5ad63a` | `0x9a` / 0 | `0x5ad65e` |

`NonFiveKindMovementArguments` therefore supplies `ValueIfNonFiveKindAndCopiedByteUnchanged`, not an unconditional initialization result. The explicit condition requires reaching the non-five copy and **each actual actor+d5 read still equaling the copied template BYTE**. Effects of the first attribute call, external writes and actual read observations are not established. Attribute IDs, modes and call operands do not establish resulting/effective attributes.

Actor-kind5 instead uses these two independent global reads:

| Global offset | Read | Attribute / mode | Call |
|---|---|---|---|
| `g_GlobalVariable+0x639f0` | `0x5ad66c` | `0x99` / 0 | `0x5ad68c` |
| `g_GlobalVariable+0x639f4` | `0x5ad698` | `0x9a` / 0 | `0x5ad6b8` |

`KindFiveGlobalBoundaries` records only these offsets/sites and null values. Global initializers, current global values and branch reachability are not recovered or guessed by this packet.

The current finite movement consumer (`server/GS/WalkStep/FiniteWalkStep.cs`) selects the high WORD of its observed command operand first and reads actual attribute `0x99` only when that is zero. A template seed is not that observed command or attribute. This packet does not wire its seed into the planner, choose units, apply speed clamps, or admit movement.

### Action durations: signed BYTE to WORD, non-column destination order

The constructor executes hurt, **defense**, then dodge copies. Each uses `movsx dx, al`, not a zero-extension. This API keeps source-field order hurt/dodge/defense but correctly maps destinations **18ba/18be/18bc**.

For example, a lexical source value128 would store template BYTE128, have signed source-byte−128, and conditionally store WORD bits65408 (`0xff80`). A lexical−1 would store BYTE255 and WORD65535. These illustrate native bit transformations only, not negative gameplay duration semantics. Actual retained fields are all nonnegative and ≤100.

Each descriptor requires reaching its native store with the corresponding source-derived template BYTE unchanged. The Chinese authored header mentions game frames, but no scheduler frequency, clock, animation clip, state-machine countdown, current duration or conversion to seconds/milliseconds is inferred.

## Identity, parser and unresolved boundaries

`ReadTemplate` delegates to the strict authenticated source catalog and marks `ImportedRowOwnershipChecked=true`. The exact key remains `npcs:<table SHA>:<physical line>:<raw row SHA>`, never a placement key, actor ID, model ID, faction/enemy classification or admission token. All 4,952 retained rows, including descriptive/empty-name rows, can be inspected without claiming native template insertion or selection.

`ReadLexical` is explicitly unauthenticated and marks ownership false. It recomputes numeric projection from each raw field and ignores caller-supplied integer annotations. The unchanged reader retains its ASCII/no-NUL, raw length≤4096, first31-character signed-int32 prefix domain. Unknown values remain null through signed conversion, actor-store descriptors and non-five call arguments. Collections are read-only snapshots.

Still unavailable: template-loading success/identity lookup, actual constructor reachability, observed actor kind and repeated byte reads, global-source values, attribute writer effects, current movement command/state, movement units, action/animation mapping and clock conversion. No live AI or natural-AI restoration is claimed.

### BodyRadius header48 caution (not a new field mapping)

The exact table's one-based column48 is named `BodyRadius`, but the pinned loader window reads it as an **80-byte string**, copies it into template `+0xf4`, and terminates the buffer. The later nonempty/template-kind6-or0 paths call helper `0xf5680b`, copy text to actor `+0x1058`, and use the helper return at `+0x10f8` or `+0x10fc`.

These bounded windows establish text handling, **not radius geometry, hitboxes or model/animation mapping**. Helper semantics and any separate radius consumer remain unknown. No `BodyRadius` numeric/radius property or client model binding is added. The caution is retained precisely to prevent promoting a column header into a false native geometry claim.

## Bounded verification

- Actual isolated `Jianxia2.BusinessHost.csproj` compile against real existing project-reference outputs, no stubs: **0 warnings / 0 errors**. This is not a fresh all-project build.
- Dedicated checked-arithmetic configuration checker: **0 warnings / 0 errors**.
- **189,841 assertions**, **4,952 authenticated rows**, **19,808 field projections**, plus **277 synthetic cases** (all256 BYTE values and21 parser/width boundaries).
- **5,024** blank/default-zero cells, by source-column order: **647 / 1461 / 1458 / 1458**.
- No unsupported, narrowed or signed-negative field in the retained cohort. The synthetic cases preserve signedness, narrowing, unsupported overflow/text, source-kind5 nonselection and null global boundaries.
- Independent C#/Python source-projection digest: `87cc9c71faae19cfb1b67f313269912586a62f5060b47017b1087eb26ab90b7d`.
- All five generated static-evidence files reproduced byte-identically in a separate directory.

```sh
dotnet build tools/source-monster-motion-seed-check/SourceMonsterMotionSeedCheck.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet tools/source-monster-motion-seed-check/bin/Release/net8.0/SourceMonsterMotionSeedCheck.dll /absolute/npcs.original.txt /absolute/authenticated-config-root
python3 tools/source-monster-motion-seed-check/audit_source.py /absolute/npcs.original.txt checker-result.json
python3 tools/source-monster-motion-seed-check/pin_native.py /path/to/authenticated-derived-ELF /separate/evidence-output
```

Not run: broad regressions, unchanged prior seed/selector/caller audits, Host startup, original GS/Lua, actor/attribute/global operations, gameplay or GPU tests. Prior NPC packets remain frozen. No shared mirror or Git writes.

Recommended later query exposure: separate `npc/motion-seeds`, calling `SourceMonsterMotionSeeds.ReadTemplate` with the exact template key and authenticated catalog. Keep placement identity, global unknowns and conditional read assumptions visible. Query wiring/pins remain owned by the integration lane, not this packet.
