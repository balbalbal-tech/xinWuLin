# NPC authored script field: conditional initial hash and call descriptor

## Scope and API

`SourceMonsterScriptInitialHash.ReadTemplate(authenticatedCatalog, exactSourceRowId)`
forwards the existing authenticated `ReadBehavior` ownership/row lookup. The new
source-only view retains column53 (`Fields[52]`) text and exact encoded bytes,
models the bounded getter's payload and conditional initial template DWORD, and
reports the constructor tail's static call operands. It does **not** resolve a
script, register or run Lua, select natural AI, map a model, or observe an actor.

`ReadLexical(behavior)` is explicitly unauthenticated and ignores caller numeric
annotations. Exact cell/name headers and indices are required. The bounded cell
domain rejects NUL/tab/CR/LF, unencodable CP936 text and values over4096 encoded
bytes. This is not a replacement KTabFile parser. All retained source values are
inside the domain; synthetic malformed input fails rather than being normalized.

Immutable hexadecimal strings preserve raw bytes and copy payload. Do not decode
a truncated payload: byte79 can split a GBK character. No full80-byte memory
snapshot is implied by the payload and first-NUL projection.

## Byte identity and producer proof

Pinned table `settings/npcs.txt`, source revision
`5988037fa7f800370581c30c23d3b12a37655a9c`, SHA256
`914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`.
The existing importer encodes every complete tab-joined row using exception-
fallback CP936 and verifies `RawRowSha256`; it separately verifies raw name
bytes and exact template identity. The new checker independently round-trips the
entire original byte table and compares every projected field. It does not borrow
the item lane's GB18030 encoding/row ownership merely because the hash is shared.

Native KTabFile address point `0x1c269b0`, slot`+0x38`, points to complete getter
`[0xf5add4,0xf5ae5b)`. It subtracts1 from both native column and row before calling
zero-based cell-copy helper `[0xf5b6f0,0xf5b7f3)`. Thus native53 is managed52,
exact header `行为树脚本`.

At `0x5f7c9b`, native column53 is read with capacity80 and empty default. On a
present empty cell the cell copier writes initial NUL and returns-1; the getter
uses its empty default and forces byte79 to NUL. A nonempty cell returns1: fewer
than80 bytes are copied followed by NUL, or80 bytes are copied and byte79 is
forced to NUL. Therefore at most79 bytes form the hash input. Nonempty whitespace
is not an empty/default field. Getter failure/missing-cell behavior is not
invented for the authenticated54-cell rows.

- Empty copied text explicitly writes DWORD0 at `0x5f7cbf`.
- Nonempty copied text calls `0xf5680b` at `0x5f7cb2`, then stores its32-bit result
  at `0x5f7cb7`. Local base is `rbp-0x5c0`, destination `rbp-0x46c`: offset`+0x154`.
- Complete no-callee hash helper SHA256
  `83133aebd124986af9543a6f5900bd562ccb7e6072056c2ea3bf1f5036b3d8bf`
  matches the independently pinned item-lane proof. Each byte folds ASCII A–Z to
  a–z, otherwise `/` to `\`, with all other bytes unchanged. The hash uses signed
  bytes, one-based positions, wrapping32-bit addition, one unsigned-threshold
  subtraction at`0x8000000b`, multiplication by-17 and final XOR`0x12345678`.
  This is byte folding, not filesystem, Unicode or semantic path normalization.
- The helper itself XORs even empty input, but this producer bypasses it for an
  empty cell. Empty direct-zero and a hypothetical nonempty hash of zero must
  not be conflated; constructor gating is on stored hash bits, not producer text.

The API contains a small private implementation of this independently pinned
algorithm. It has no dependency on item-owned rows, branches, field names,
lookup behavior or item output offsets; frozen item files are untouched.

## Name prelude and conditional constructor tail

The source loader reads name column1 with capacity128, skips empty name at
`0x5f7025`, and skips copied name lengths above63 bytes after `0x5f7043`.
`NamePreludeStatus` represents only this bounded gate, not source registry loading,
duplicate winner or runtime selection. Retained rows are never silently dropped.
`InitialTemplateBitsIfNamePreludePasses` is null for excluded rows; the underlying
field remains queryable as a hypothetical producer projection, not a loaded seed.

The constructor tail `[0x5ae395,0x5ae3ed)` reads template DWORD`+0x154` at
`0x5ae399`, branches past the call if zero, and **separately rereads** that DWORD at
`0x5ae3b5` for the call argument. There is no tableAI==32 gate in this tail.
`OnCreateCall` keeps gate and argument operands separately conditional on unchanged
actual reads. It does not claim either read occurred, even when the row passed
the name prelude.

At call`0x5ae3d8` to wrapper`0x7edc15`:

| Operand | Source evidence | Descriptor meaning |
|---|---|---|
| edi | second template DWORD`+0x154` read | retained hash only if read unchanged |
| rsi | literal at`0x13876e6` | `OnCreate` |
| rdx | literal at`0x13876e4` | `d` |
| ecx | helper`0x4b9edc` reads actual actor DWORD`+0x0c` | **unknown/null**; never source/template/row ID |
| r8d | immediate0 | literal0, no extra meaning inferred |

The complete wrapper `[0x7edc15,0x7ede4b)` performs hash lookup via`0x6f641c`
through a global object; null returns0, nonnull proceeds through other state and
variadic call boundaries including`0xf668a8`. Registry/cache ownership, actual
lookup, Lua state, callback existence/registration/execution and outcome remain
unknown. The constructor ignores its return and returns1 itself. This does not
prove script success. Neither placement identity nor current actor state is
manufactured from the template key.

## Exact coverage and index/schema warning

4,952 authenticated rows remain addressable. Column53 has103 nonempty cells,
including one descriptive empty-name row2 excluded by the name prelude. The102
named nonempty rows contain76 exact references, max54 GBK bytes, no current
truncations, zero projected hash-zero results and no distinct-text hash collision
in this bounded cohort. 101 author AI32; physical line4396 `蝶衣` authors AI2 and
`\script\ai\brain\tongxin\dieyi_brain.lua`. The descriptive row's
`AI类型为32的时候才会生效` is not promoted into an executable eligibility rule.
The existing content-reference catalog separately reports0 verified behavior
files /76 unavailable paths /102edges; this packet does not download or fabricate
script content and does not repeat that content audit.

The verified neighboring index map is:

| Native column | Managed index | Exact header |
|---|---|---|
| 44 | 43 | 是否boss |
| 45 | 44 | 是否对话时转动(0:否;1:是;默认:是) |
| 46 | 45 | 是否回血(0:否;1:是;默认:是) |
| 47 | 46 | BossAISetting |
| **48** | **47** | **BodyRadius** |
| 49 | 48 | 天命值 |
| 50 | 49 | 五行攻击 |
| 51 | 50 | 五行防御 |
| 52 | 51 | 经脉免疫值 |
| 53 | 52 | 行为树脚本 |
| 54 | 53 | empty |

BodyRadius is **not an off-by-one fix**: native column48 really targets index47.
Its9 nonempty cells are seven`3`s (lines3619,3621,3623,3624,3625,3628,3630),
`463` at4870 `剑魂_同伴`, and`25600` at4871 `邪仙人_同伴`. All9 author kind0.
The loader copies column48 text into template`+0xf4`; conditional constructor
kind6/kind0 branches hash it into actor`+0x10f8/+0x10fc` and copy text to`+0x1058`.
No radius parse, geometry or client resource identity is proved. Later field uses
are unknown. This evidence is documentation only; no BodyRadius API is added.

Rows4870/4871 additionally contain drop-path strings in column44, numeric
BossAISetting463/25600 and regeneration58/90. These raw facts warn against
schema/version assumptions; they do **not** prove which historical source version
is correct. Do not shift or repair cells, reinterpret hash values as radii or
assume runtime ELF/table schema compatibility from repository co-location.
`SourceNpcPresentationConfiguration` already retains raw NpcResType/weapon/name
but requires an unknown global model mapping. This packet changes none of it.

## Verification and reproduction

- `configuration-check-result.json`:69,586 focused assertions, all4,952 rows,
  13 synthetic byte cases,6 name cases and10 negative cases. Truncated multibyte
  data remains bytes; ASCII/slash hash aliases do not deduplicate row identity.
- `source-audit.json`: independent Python original-byte arithmetic and row digest,
  exact neighbor headers and all9 suspicious BodyRadius values.
- Matching projection SHA256:
  `65bd3d13f69b241a7d8991f20d5fcf9b5a6f1f25ba98f68b7af3645ddbb9303c`.
- `component-build-proof.json`: component-only against a stable current real Host
  snapshot; zero warnings/errors; selected Host and component PDB source checks.
  Root must still perform the final actual71-project Host integration build.
- `native-pins.json` and five `.asm` outputs:11 bounded spans,13 exact instructions,
  two complete containing producer/constructor hashes, exact vtable/literals.
  Whole-ELF identity is inherited from earlier authenticated packets; this pass
  independently verified every consumed span but did not reread/hash the full ELF.
  No original code, GS or Lua was executed.

From a checkout, after building its real Host:

```sh
dotnet build tools/source-monster-script-initial-hash-check/SourceMonsterScriptInitialHashCheck.csproj -c Release
dotnet tools/source-monster-script-initial-hash-check/bin/Release/net8.0/SourceMonsterScriptInitialHashCheck.dll \
  server-business/Online/CombatTestMap/Resources/npcs.original.txt /path/to/authenticated/config
python3 tools/source-monster-script-initial-hash-check/audit_source.py \
  server-business/Online/CombatTestMap/Resources/npcs.original.txt /tmp/script-source-audit.json
python3 tools/source-monster-script-initial-hash-check/pin_native.py \
  /path/to/already-authenticated/derived.data /tmp/script-native-proof
```

Before integration, the checker supports `CompileScriptHashComponent=true` and
`HostAssembly=/absolute/stable/current/Jianxia2.BusinessHost.dll`; that run is
explicitly component-only. No full source copy, shared edit, old reader change,
query wiring, Git write or runtime admission is part of this packet.
