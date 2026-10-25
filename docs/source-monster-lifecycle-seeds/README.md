# NPC respawn/recovery source initialization seeds

## Addition

`SourceMonsterLifecycleSeeds.ReadTemplate(catalog, exactSourceRowId)` exposes the retained respawn-duration and HP-regeneration-setting fields as authenticated, immutable source descriptors. It fills the all-template configuration gap without changing the narrower `SourceBoundTemplate` stationary-planning restrictions or any NEW lifecycle policy.

The important distinction is **blank respawn → default0**, but **blank regeneration → default1**. A nonempty whitespace or nonnumeric ASCII cell reaches the source `atoi` path and projects to0, **not default1**. The existing default0 numeric reader is unchanged. Regeneration integers are not normalized into Booleans: actual source values58 and90 remain58 and90.

The descriptor separates:

- Exact field key/header/raw text.
- `ParsedNonemptyInteger` (null for an empty cell, because `atoi` was not used).
- `EmptyCellDefault`, `DefaultApplied`, and the source getter's `GetterInteger`.
- Full template DWORD bits.
- Conditional actor DWORD-store bits and exact source sites.

There are no attribute-call arguments in these two bounded constructor windows: both consumers are **direct stores**. The store descriptors do not observe an actor, establish constructor reachability, create a respawn schedule, calculate regeneration or convert time units. Every runtime/current-value capability remains false.

## Source proof before implementation

Original repository/revision: `balbalbal-tech/gs`, `5988037fa7f800370581c30c23d3b12a37655a9c`.

- Exact retained `settings/npcs.txt` SHA256: `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`.
- Authenticated derived ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
- Producer FDE `[0x5f6eec,0x5f7db2)`; initialization FDE `[0x5ad3f6,0x5ae3ed)`.

| One-based column/header | Producer and default | Native template | Conditional initial consumer |
|---|---|---|---|
| 10 `重生时间(游戏桢数)` | getter call `0x5f7318`, default0 (`ecx=0`) | getter writes directly to DWORD `+0x54` | read `0x5adb1b`, DWORD actor `+0x18c0` store `0x5adb22` |
| 46 `是否回血(0:否;1:是;默认:是)` | getter call `0x5f7a60`, default1 (`ecx=1`) | temporary DWORD copied at `0x5f7a68` to `+0xf0` | read `0x5ad592`, DWORD actor `+0x14d0` store `0x5ad59c` |

The regeneration loader's stack destination `rbp-0x4d0` is `+0xf0` from template base `rbp-0x5c0`. Neither field is a BYTE, WORD, checked-positive range, Boolean or floating-point value. Negative lexical int32 values preserve their DWORD two's-complement bit patterns; values outside the existing int32 parsing subset remain unknown.

The regeneration copy precedes the actor-kind5 comparison at `0x5ad5a6–0x5ad5af`; this packet does not borrow the separate motion/level kind gate. Both stores still require reaching their native windows and the actual template reads observing the retained source-derived DWORD. No actual actor-kind observation, initial-value persistence or later modification order is inferred.

### Why blank1 is not whitespace1

The shared vtable address point `0x1c269b0`, slot `+0x50`, resolves to numeric getter `0xf5afd8`. Its cell-copy helper is `0xf5b6f0`:

1. Zero stored cell length returns−1 (`0xf5b786`) after writing a NUL byte.
2. A successful nonempty copy returns1 (`0xf5b7ec`), retaining at most31 characters before the terminating NUL in the getter's32-byte buffer.
3. Getter return1 calls `atoi` at `0xf5b032` and writes that int32 result.
4. Other copy return codes take the supplied-default store at `0xf5b046`.

The bounded source catalog supplies full54-cell rows, so this API applies the supplied default only to **exact empty raw text**. It does not fabricate a row/cell for a missing template key or model native cache/index failures. Nonempty ASCII whitespace, `abc`, or a sign with no digits parse as0 through the unchanged reader. Non-ASCII/NUL/oversize/out-of-int32 text remains unsupported rather than being reclassified as an empty/default cell.

`native-pins.json` and three reproducible assembly files pin six bounded windows, containing-FDE hashes, eight exact instruction checks and the getter pointer. This new default1 distinction was reviewed before implementation; no original executable or Lua was run.

## API and unchanged dependencies

`ReadTemplate` delegates to the existing strict `SourceMonsterConfiguration.ReadBehavior` path and sets `ImportedRowOwnershipChecked=true`. `ReadLexical` is explicitly unauthenticated and sets false; it recomputes from raw text, ignoring caller-supplied integer annotations. Both enforce exact width, field index and header.

The existing `SourceMonsterSkillReferenceReader.ReadInteger(field,16)` provides only its **pre-narrowing int32 parsing result and copied text**. Its temporary WORD projection is discarded. For exact empty text, this adapter reports `EmptyCellUsesFieldDefault` and the field-specific default instead of leaking the older `EmptyCellDefaultZero` status. No old enum, reader, parser acceptance domain, skill projection, combat seed or motion seed is modified.

This API does not collapse regeneration58/90 to1, reject negative lexical respawn metadata using the stationary planner's policy, import that planner's eligibility checks, or replace the current NEW respawn policy. A source header mentioning game frames is not a scheduler frequency or a conversion to seconds/milliseconds.

Exact template identity remains `npcs:<table SHA>:<physical line>:<raw row SHA>`. It is not a placement origin, actor ID, enemy/faction type or runtime admission token. All retained rows, including descriptive/empty-name rows, are inspectable without claiming successful native insertion or lookup.

Unavailable: native template loading/selection, initialization reachability and actual reads, current HP/lifecycle state, regeneration calculation or enabled/disabled behavior, death/respawn ordering, script/modifier changes, scheduler/clock units and live admission. No query wiring or shared/Git edits are included.

## Bounded verification and component-build scope

**Component-only compile, not a new full Host integration build:** the standalone checker compiles the one additive production file against the current real prebuilt Host. It uses the actual Host-owned catalog and existing numeric reader, with no copied parser or reader stubs. Final actual Host-graph integration compilation remains the integrating lane's responsibility. No large source-tree copy was made.

- Component/checker compile: **0 warnings / 0 errors**, checked arithmetic enabled.
- Actual Host and component DLL/PDB identities verified, including six selected source checksums and an exact referenced Host DLL copy. A concurrent parent Host rebuild was detected by the identity check; the component was rebuilt against the refreshed real Host and the final proof passed.
- **109,387** focused assertions; **4,952** authenticated rows / **9,904** new field projections.
- Blank/default cells: **1,277 respawn default0**, **4,794 regeneration default1**.
- Respawn nonempty:3,675 rows,55 distinct values,0..5,000,000. Regeneration nonempty:158 rows,156 zeroes and the two values below.
- Physical line4870 `剑魂_同伴`: raw58 → getter58 → template/conditional actor DWORD58.
- Physical line4871 `邪仙人_同伴`: raw90 → getter90 → template/conditional actor DWORD90.
- **29** synthetic cases cover exact empty versus six whitespace characters, nonnumeric/sign-only text, prefix parsing,65536 (no WORD truncation), signed-int32 extrema, unsupported overflow/Unicode/NUL/oversize, and partial unknown/default independence.
- No unsupported actual-corpus field. Independent Python/C# projection digest: `66abd1eb5e5e5ddf5344e11f258f331c26fc46ba60a7a7a02037019cb99fca0e`.
- Four generated native-evidence files reproduced byte-identically in a separate directory.

Before the production file is integrated into Host:

```sh
dotnet build tools/source-monster-lifecycle-seed-check/SourceMonsterLifecycleSeedCheck.csproj -c Release -m:1 -p:UseSharedCompilation=false -p:CompileLifecycleComponent=true -p:HostAssembly=/absolute/current/Jianxia2.BusinessHost.dll
```

After actual Host integration, omit `CompileLifecycleComponent` (or set false) so the checker references the integrated class instead of compiling a duplicate. `componentOnly` in its output is determined from actual assembly ownership.

```sh
dotnet tools/source-monster-lifecycle-seed-check/bin/Release/net8.0/SourceMonsterLifecycleSeedCheck.dll /absolute/npcs.original.txt /absolute/authenticated-config-root
python3 tools/source-monster-lifecycle-seed-check/audit_source.py /absolute/npcs.original.txt checker-result.json
python3 tools/source-monster-lifecycle-seed-check/pin_native.py /path/to/authenticated-derived-ELF /separate/evidence-output
```

Not run: broad regressions, unchanged prior cohort audits, new full Host build/startup, original GS/Lua, live HP/actor operations, timers/scheduling, gameplay or GPU. Earlier source/evidence packets remain untouched. Suggested future separate query view: `npc/lifecycle-seeds`, forwarding this exact authenticated-template API without converting its descriptors into current lifecycle state.
