# Phase9 — AI32 source rows, original script boundary and SMAI queued movement

## Result

This closes two real native chains, but **not the missing script between them**:

```
npcs.txt column53 → path hash → template+154
  → reached creation tail → OnCreate(actorIndex) through original script boundary
  → [MISSING ORIGINAL BRAIN SCRIPT BODY]
registered ChangeNpcToFight / AddUnitStates(type7)
  → native registry0..23 → current AI pointer (baseline unchanged)
registered PushAiParam → five-DWORD actor+1008 queue
  → SMAI17/18/19 queued-point idle → command2 request
```

Read `RECOVERED_SCRIPT_AI.pseudo.cpp` first. It is self-written pseudocode with
native call addresses and explicit opaque boundaries, not claimed original source.
`RecoveredScriptAiLeaves.cs` contains only pure hash/branch/arithmetic projections.
Neither is bound to production or the current Unity prototype.

## Source identity and source-table findings

Unchanged original source: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.
Original `SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`,4940324bytes,
SHA256 `882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884`.
Derived ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`:
x86-64 little-endian EXEC, entry44c2f0, build-id89802bf6f9431c8a89b21b19955acd50bf4a07c7.
No DWARF/type layout/debuglink was found in prior phases; original names below are
dynsym/export literals, not guessed field names.

Same-commit `settings/npcs.txt`, blob `5e5d855977571fe3d577b615a24ab88ab1d15c57`,
699994bytes, SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`:

- Literal `AI类型=32`:107 named rows;101 have a nonempty `行为树脚本`,75 distinct paths.
- Six have no behavior script: physical4238–4242 and4265. This is a source-field
  observation, not a claim about effective runtime behavior.
- Physical4396, `蝶衣`, has **AI类型=2** and a nonempty behavior script. Thus this
  script field is not AI32-exclusive even in this exact source table.
- Exact script tree `5319ec7381b0392c9d400caf8fd8d064961db646`, recursive GitHub
  response9864entries, `truncated=false`: all75 normalized AI32 paths are absent,
  both exact and case-insensitive matching; no `ai/` subtree is present.
- That negative result applies only to this committed script subtree. It does
  **not** rule out deployment archives, generated/loaded runtime scripts, separate
  branches, or missing source files. No missing-script contents were fabricated.

`evidence/phase9-config-map.json` retains only selected fields and row hashes,
not the full table. `phase9-script-tree.json` records the fixed API/tree query and
the75 tested relative paths. The API query is read-only; the local config verifier
checks the saved observation, not a new online fetch.

## Creation and callback boundary: proven

`5f7c93` reads one-based column53; empty text stores0, nonempty text is passed to
`f5680b` and stored in template+154. This hash normalizes ASCII A–Z and `/`, uses
signed input bytes, wrap32 arithmetic, unsigned modulus0x8000000b and XOR0x12345678.
It is a path identifier, **not** a content hash or Unity AI-script identifier.

On reaching `5ad3f6`'s tail, template+154 alone gates `7edc15(hash,"OnCreate","d",
actorIndex,0)` at5ae3d8. The earlier conditional template AI switch0..8 is not this
gate. Caller4cab1a is a decoded creation-path reference. Earlier failures can still
prevent reaching the tail; this does not prove every creation executes a callback.

`7edc15` resolves a script through6f641c/f68302, sets literal contexts PlayerIndex0,
PlayerId0, SubWorld−1 through address-labelled helpers, and callsf668a8. Its result
is ignored by the creation tail, which returns1. Null lookup / unavailable object /
wrong original VM type code / callback failure therefore cannot be conflated with
successful AI initialization. f668a8's `d` format consumes one signed int and calls
the VM invocation boundaryf89468. Deeper loader/cache/VM and callback contents are
explicitly unrecovered; no original Lua was executed.

## Original native script APIs: proven installation routes

`4b0a58 →4aff4f →9918a8 →f680ee` passes both original named export tables to a
loop which forwards each function pointer then its name to VM helpers:

| Original dynsym table | Virtual address | Entries | Relevant original exports |
|---|---:|---:|---|
| GameScriptFuns |1e98900|996|ChangeNpcToFight=e3889b; AddUnitStates=e44dc0|
| g_NpcScriptFuncs |1e97920|19|PushAiParam=9ddf2c; ClearAiParam=9de081|

Relocations bind the GOT references to these tables. The evidence is not merely
a string/name match. Actual initialization in a running GS remains unobserved.

`ChangeNpcToFight` accepts1–3 arguments; registry defaults1 and accepts0..23;
kind defaults1 and accepts0..15. It requires an actor index strictly between0 and
the original limit, nonnull pool result, and actor+15c !=5. It sets actor+15c,
looks up the registry and calls58b1bc with third argument0. `AddUnitStates` type7
also accepts0..23 then takes this current-only installation route.

**Baseline stays unchanged.** Registry16 is accepted numerically but Phase8 proved
that factory slot was unpopulated; do not repair this to a valid class or assume
an installed SMAI becomes the baseline. These APIs provide real routes to17–20/23,
but absent brain bodies do not establish which AI32 row invokes which route.

## Recovered SMAI queued-point branch

PushAiParam writes5DWORD records to the container at actor+1008, distinct from the
5×24-byte actor+144c command queue. It admits a push when unsigned size<=9. The
wrapper has only an argument-count>0 guard, reads numeric arguments2..6, preserves
the original surprising actor-index test, and pushes success1.0 even if a full
queue silently drops the record. ClearAiParam repeatedly removes front entries.
Deque allocation/exception paths remain opaque.

For registry17/18/19, the constructor memberB0=f9 selects vF8=566c42. This branch:

1. Reads the front record's second/thirdDWORD as a point; empty queue returns0.
2. Compares signed wrap32 `abs(dx)+abs(dy)<=96`.
3. If near, registry19 requeues all5DWORD **before** popping;17/18 only pop.
4. Re-reads the front; if present, samples a96-wide square and requests command2.
5. Returns0 even after requesting movement. Command acceptance/execution/arrival
   remain separate from this decision, as recovered in the earlier command phase.

Consequences under normal successful deque operations: a one-record patrol keeps
its point; a full ten-record patrol drops its attempted requeue before popping,
leaving nine records. These are pure static/model consequences, not native runs.
It is not a universal return-home branch. Other SMAI members/owners remain as
bounded in Phase8; no new behavior is inferred from class names.

## Verification and boundaries

- `verify_phase9.py`:39 new whole FDEs/8644 native bytes,2 bounded caller slices,
  34 checked direct edges,4 selected exports,6 rechecked prior dependency FDEs.
  It compares decoded asm and pinned bytes/hashes against the original ELF.
- `verify_phase9_config.py --npcs <authorized-original-file>`: original Git blob,
  bytes, headers,107/101/6/75 counts, and selected source fields PASS.
- Isolated .NET8 build:0 warnings/errors. Entire pure harness **713639 assertions
  PASS**, of which28899 were added here. This is NOT original GS execution.
- No original binaries, whole tables, credentials, runtime state, generated bin/
  obj/cache or production compilation globs are included in a publication package.

Run verifiers only in a writable materialized copy; they write evidence maps.
Set `GS_AI_INPUT_DIR` to the separately authorized original-input directory as
documented in earlier phases. Frozen Phase1/2/3 packages are unchanged.

**Still unknown:** the75 missing original brain files and their OnCreate bodies;
which AI32 row installs which AI, timer or graph; script-load/deployment equivalence;
original graph registration; Unity ScriptType.AIGraphml/567–570, skills11971 and
NPC2006–2009 identity joins. This phase disproves the overbroad inference “AI32 is
outside one switch, therefore the whole GS has no AI32 behavior”; it does not
replace that inference with a fabricated complete AI32 restoration.
