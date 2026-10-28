# Original GS AI categories and bounded behavior differences

Phase8 continues the frozen Phase2–7 cut without changing either frozen package. It is static recovery, not a replacement AI engine. Read `RECOVERED_AI_CATEGORIES.pseudo.cpp`, `RecoveredAiCategoryLeaves.cs`, and `evidence/phase8-registry-map.json`.

## Exact 24-slot registry

Original ELF identity remains SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`, x86-64 EXEC / build ID `89802bf6f9431c8a89b21b19955acd50bf4a07c7`; no DWARF/type-layout recovery. Class names below come from exported `_ZTV...` symbols and constructor GOT relocations, not guesses from the executable filename.

`4bf2b0 → 554678` clears 192 bytes at parent+1308e8. `4b0b30 → 554718` initializes the registry at GlobalVariable+1308e8. Its complete bounded body has exactly23 object-pointer stores, omitting slot16. This is the initialized factory image; later runtime mutation is not observed. Slots are zero-based; configuration values are a different namespace.

| Slot | Exact original class | Constructor | Vtable address point | Tick v+10 |
|---:|---|---|---|---|
| 0 | `KDialogAI` | `560c84` | `1c20fb0` | `e09052` |
| 1 | `KActiveAttackAI` | `e02d1c` | `1c25c10` | `e09052` |
| 2 | `KClientAI` | `55ade2` | `1c20f30` | `55aed8` |
| 3 | `KActiveAttack2AI` | `dfcec0` | `1c25ad0` | `e09052` |
| 4 | `KPickCorpseAI` | `5850a4` | `1c21eb0` | `e09052` |
| 5 | `KPassivityAttackAI` | `57f260` | `1c21d70` | `e09052` |
| 6 | `KGroupAttackAI` | `5735c0` | `1c21af0` | `e09052` |
| 7 | `KHostility` | `579404` | `1c21c30` | `e09052` |
| 8 | `KFollowerPassivitAI` | `56d804` | `1c219b0` | `e09052` |
| 9 | `KEscapeAI` | `566a70` | `1c217b0` | `e09052` |
| 10 | `KAreaActiveAttackAI` | `822904` | `1c22f90` | `e09052` |
| 11 | `KAIClientAutoFightEmei` | `85a438` | `1c231d0` | `e09052` |
| 12 | `KClientNpcAI` | `55ae0e` | `1c23410` | `8cfd8c` |
| 13 | `KDeludeAI` | `55ae3a` | `1c21ff0` | `594f70` |
| 14 | `KCorpseRevivalPassiveAI` | `59b498` | `1c22190` | `59b2f8` |
| 15 | `KCorpseRevivalBerserkAI` | `59b6d6` | `1c22070` | `59b2f8` |
| 16 | **Not assigned by factory (initially null)** | — | — | — |
| 17 | `KSMAiAttack` | `566e06` | `1c21690` | `e09052` |
| 18 | `KSMAiMove` | `566e32` | `1c21570` | `e09052` |
| 19 | `KSMAiPatrol` | `566eac` | `1c21450` | `e09052` |
| 20 | `KSMAiProtect` | `566ed8` | `1c21330` | `e09052` |
| 21 | `KPetAttackAI` | `55ae66` | `1c23e70` | `b094f4` |
| 22 | `KPathPatrolAI` | `5a1d64` | `1c22430` | `5a1e60` |
| 23 | `KSMAiAttackTarget` | `566f22` | `1c210f0` | `e09052` |

All23 constructor bodies, allocation sizes, inheritance links, constant member-pointer stores in order, full bounded vtable byte ranges (5600 bytes total), sizes and hashes are retained. These are **not23 fully restored gameplay implementations**. In particular Client/ClientNpc tick leaves return1 without behavior; Delude, corpse, pet, KSM subclasses and client-autofight internals mostly remain unknown. The KSM acronym is not expanded by guess. The registry index is not uniformly stored at object+8: client setters are no-ops, registry11 setter85aa20 writes its own block at+D0, and some factory branches omit the setter. Registry23 overwrites member80 twice during construction; the final token is c9, not its earlier e1.

## Configuration column → registry pointer

`5f764f` passes one-based column24 to the table virtual getter, and `5f765f` truncates its value to WORD at template+7c (stack template base-5c0 → -544). Column25 writes WORD+7e. The exact same-commit `settings/npcs.txt` blob `5e5d855977571fe3d577b615a24ab88ab1d15c57` names these columns `AI类型` and `AI处理时间间隔(游戏祯数)`. The native loader uses column numbers, not these labels.

| Signed template AI | Registry | Class |
|---:|---:|---|
| 0 | null pointer | no registry object |
| 1 | 1 | `KActiveAttackAI` |
| 2 | 5 | `KPassivityAttackAI` |
| 3 | 6 | `KGroupAttackAI` |
| 4 | 4 | `KPickCorpseAI` |
| 5 | 3 | `KActiveAttack2AI` |
| 6 | 7 | `KHostility` |
| 7 | 10 | `KAreaActiveAttackAI` |
| 8 | 22 | `KPathPatrolAI` |

`5add51..5ae045` only performs this assignment if actor+1840 is negative. It uses the table switch only for signed actor-kind+15c in0..4. Kind6 instead gets registry0; other kinds get null. Negative or >8 template AI gets null in this block. AI6 additionally sets actor+18f2=1. AI8 allocates0x88 bytes through constructor5d7716 before installing registry22. `58b1bc(...,1)` updates current **and** baseline; null is not registry0.

Re-reading the exact source table gives4945 nonempty-name rows: AI5=3030, blank=1507, AI2=183, AI32=107, AI0=37, AI1=24, AI6=22, AI3=18, AI4=17. This table has no literal AI7/8 rows. These are source-string counts, not a native table-loading trace. AI32 is outside the recovered conditional switch; that does **not** prove an actor has no behavior through other paths. See `verify_phase8_config.py` for exact input/hash and small field excerpts only.

## Active1, Active2, passive: differences backed by constructors and callers

| Member purpose in common path | Registry1 ActiveAttack | Registry3 ActiveAttack2 | Registry5 PassivityAttack |
|---|---|---|---|
| Event0 member20 | 41 → e09bd4: only install source if EFC is zero | 49 → e09c58: prior3-entry ledger selection | same as3 |
| Proactive member50 | 79 → e0a656 | same | **zero** |
| Attack member30 | 59 → e09e1c | same | same |
| Idle memberB0 | a1 → e0aa56 | same | same |
| Chase memberC0 | e1 → e0b4d0 | same | same |

With these unchanged member-pointer images, e092da..e09302 exempts registry1 from one target-inactivity expiry, and e0b5bc..e0b5f2 exempts it from the stuck→registry9 branch. Earlier target checks still apply. It is not exempt from the separate F64 temporary-AI restoration timer. The common event wrapper refreshes ownerF20 before event dispatch, even when e09bd4 refuses to replace an existing target. Passive still wanders, attacks and chases once a target arrives; it lacks this proactive search, not all behavior.

## Wander and return-anchor evidence

- **Current-location wander**, e0aa56 (registry1/3/5/6/7/9 among others): one libc `rand() & 15` gate; on zero, position5ffc8a →6412b4 with width512 →command2. The point helper uses two calls to the separately recovered unsigned-bound LCGf628c6. For ordinary coordinates each axis is current−256 through current+255; this is a square width512, not a circular radius512. No path validation in the helper; command acceptance is ignored.
- **Anchor-centered wander**, e0ab1a (registry0/10): same libc gate plus signed F10>0; center is actor98/9c, width is a fresh F10 read. Width0 in6412b4 returns the input point without LCG calls. Negative width passed by other callers would be converted to unsigned bounds; the helper does not sanitize it.
- **Creation-associated anchor**:407-byte4ca85e has original diagnostic `AddNpc`. It passes createRecord40/44 into native4cb242 and then writes returned actor98/9c from the same fields. A later partial5bf1e6 branch can replace them from6dc642 results; these fields are not proven immutable original spawn coordinates.
- **Actual anchor move request**, registry10 action member30→e0a2de: if wrapped float-quantized actor-to-target distance is **greater** than actorF10, queue command2(anchor98,anchor9c) and **return0**. The tested distance is not actor-to-anchor. No target clear in this branch.
- **Important fallback**: common tick sees the zero at e0950c and calls memberC0→e0b4d0. It can then request approach movement or switch toEscape. Thus anchor request followed by chase request in the same tick is possible. Do not “fix” return0 to1 in recovered code or describe this as guaranteed arrival/home leash. Queues may reject either request.
- When the area branch instead attacks, negative selected skill IDs are rejected but zero is not; it sets current skill if changed, requires strict distance<range, packs ID+level<<16 using wrapping addition, requests command3 and returns1 without checking acceptance.

## Escape restoration is not a move-home operation

Registry9 remains the Phase1 recovered away-from-target rule, with equality choosing−200. Temporary switch58b248 retains baseline. Restore58b2a4 delegates to58b1bc with updateBaseline0; it invokes old virtual+30 and swaps pointers. Neither wrapper reads a coordinate. Common timeout clears F64/EFC/F00, sets F24=1/F5C=0, and returns. There is no inferred arrival-at-home condition.

A newly bounded actor-postprocess slice5b0931..5b0bb0 consumes F24: stage1 incrementsF5C until **exactly** config126F84×2, checks attributes5/6, resets the3-entry ledger then sets stage2. Stage2 adds a native attribute2 recovery value based on attribute1 and config126F80; only strictly exceeding max clamps and clearsF24 (equality does not clear). The arithmetic has a max>200000 divide-first branch. This local block emits no movement; earlier outer gates/period are unknown. It must not be relabeled “return-home mode” merely because the AI writes it on disengagement.

## PathPatrol remains a bounded partial

Registry22 overrides tick with5a1e60. The verified prefix uses actor1A28 as per-actor object, writes current-position floats to78/7C, initializes50/54 and58/5C from current location when50/54 is the ordered pair(0,0), and may replace58/5C from an opaque container-front pointer. Idle leaf5a295e compares float-to-int points, requesting command2 toward58/5C only when distance>20. The input route source/container progression and the rest of this tick are explicit unknowns; this is not proof of spawn return.

## Reproduction and limits

Use a writable materialized copy, never the frozen package. `GS_AI_INPUT_DIR` and the four original input requirements are unchanged. Run `python3 verify_phase8.py` and `python3 verify_phase8_config.py --npcs <authorized-original-file>`, then the existing .NET8 isolated harness. No download, service, original executable/interpreter, emulator or debugger is invoked. The phase8 verifier writes its evidence map and calls the existing independent unpack/byte verifier. All FDE counts denote byte coverage, not full semantic recovery.

Final isolated harness: **684740 pure assertions PASS**, zero build warnings/errors. An initial new test oracle used a checked negative→uint cast and threw; it was corrected to explicit unchecked conversion and the full harness passed. This was a self-written test failure, not an original GS run. Phase8 adds49 bounded complete FDE spans totaling12325 native code bytes and4 small slices; cumulative247 FDE spans/169626 code bytes plus17 slices including earlier cuts. Current gameplay is still new/self-written; Unity567–570/11971/2006–2009 identities and live loading remain unverified. No production wiring was made.

Stop boundary for this requested small stage: exact category index plus key active/passive/wander/escape/anchor decisions are recovered; specialized unknown class algorithms and the full patrol/container/respawn engine are not expanded merely to claim completeness.
