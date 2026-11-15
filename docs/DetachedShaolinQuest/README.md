# Detached Shaolin quest rule planner

## What is implemented

This additive candidate implements the finite source rule/planning layer for task283 and tasks293–303. It is deliberately a separate .NET8 library, with no dependency from BusinessHost, no network opcode, no map enablement and no save-schema changes. `ShaolinRulePlanner.RequireProductionAdmission()` always rejects.

The source catalog verifies all ten existing full StarterStory originals plus the newly recovered full `settings/item/quest.txt`, using exact byte counts, SHA256 and Git blob SHA1. The embedded manifest itself is length/hash pinned. Existing originals are reused from the baseline, not regenerated. The additional334,979-byte quest file is included in this overlay. Its duplicated reserved-number header is retained under a one-based column-suffixed key for the second occurrence; neither value nor original byte is dropped. Source commit: `5988037fa7f800370581c30c23d3b12a37655a9c`.

The reusable code produces immutable plans containing:

- Exact source accept predicates, NPC names, three-cell/fifty-weight preflight requirements and active/completed checks.
- A detached task-variable projection: ten active slots, their thirty auxiliary slots, completion word3017,3359 and3360. It preserves unrelated bits and slots.
- Source-ordered reward obligations, retaining all six raw argument cells and source line/ID. No Command string or original Lua is executed.
- Item-consumption obligations before completion/rewards for297 (three窝头) and298 (one腊八粥).
- A canonical full-input fingerprint, request identity and plan digest, with fresh-state and plan-tamper checks.
- NEW detached retry receipts: an identical acknowledged request produces no plan/effects; conflicting request-ID reuse rejects.

`ProposedRules` is a task-only abstract projection. It is NOT a complete player snapshot and must never be persisted as a completed production quest. Neither a SourcePrize entry nor a detached receipt proves reward issuance. Tests advance this projection and separately supply explicit inventory facts; they do not simulate real item ownership or real cold saves.

## Important source semantics preserved

-283 accepts `(rebirth*100+level>=10 OR completed282) AND route not in the finite valid route set AND sex1 AND3359<=20`. Thus source-legal level9 with completed282 and unknown route99 are distinguishable from the narrower ordinary managed profile. This code does not grant either profile admission.
-283 acceptance records statistic969 then prize1098 **sets**3359 to21. It never adds21.
-283 turn-in preserves prize251 (+500EXP) then783 (`SetPlayerFaction(1)`). It grants no route4 or skills.
-293 requires completed283. Condition1 for294–300 is `ExTask`: completed immediately preceding task. It is not the literal Boolean1.
-Eight accepts293–300 increment3360 to8. The301/302/303 choice accepts at8 and increments it to9. Its turn-in does not reapply the accept-at8 predicate.
-297/298 require real matching item identities in the supplied source inventory facts. The capacity preflight occurs before any planned deletion. Consumption precedes completion and rewards.
-299 includes original item obligation `2,96,80,1` (少林派外装包). It is not silently omitted because its production item handler is unavailable.
-302 preserves all seven reward IDs and complete arguments:261,981,761,793,794,782,851. That includes the full eleven-argument flying-fish weapon call, route4, skills33/34, ResetProperty and recommendation105. No extra EXP or fee is invented.
-Completion packing is31 positions per task word. The managed low-bit representation follows the existing StarterStory representation; this is not a native GetBit/SetBit emulation claim.

## Explicit NEW managed projection constraints

The canonical snapshot domain is finite: positive owner/generation/revision, level1–100 with rebirth0–7, sex1/2, route0–100, at most64 projected inventory identities, nonnegative32-bit task-map values (including all thirty auxiliary words), a31-bit completion word, and ten unique active task IDs. The detached journal has at most24 receipts, a contiguous revision sequence, and preserves exact zero-obligation replay at capacity. These are defensive model boundaries, not reconstructed original GS limits.

A source-named NPC comparison is not contact/range authorization. The future host must supply authenticated facts; clients must not supply these projections as authority.

The model rejects dirty auxiliary data in an empty slot, unsupported trigger/auxiliary data for a selected active task, competing active route choices, exhausted revisions/counters and accepted route turn-ins whose managed counter is not9. The last rule is a finite provenance guard for this detached branch, not an original extra finish expression. It never demands8 at turn-in.

Structured denial codes and their early-check priority are NEW; they are not original native API result-code or UI-message equivalence. Atomic full-player staging, canonical request receipts and stale-plan rejection are NEW managed requirements. Original sequential script calls do not prove rollback or persistence semantics.

## Production admission blockers

1. Exact Shaolin `map.json` and `rendering.json.gz` bytes and their texture closure are still absent. No travel/contact or map admission is enabled. WORLDDB remains client presentation only.
2. Actual authenticated selected actor, generation/revision, GS204 contact/range, stale menu, pending2024/timers, inventory revision, unpublished snapshots and durable save owner need to enclose this planner.
3.283 completion must stage existing `OrdinaryProgressionService.StageShaolinProfile`, task changes, actual EXP, receipts and revisions in one private full OnlineState proposal. The existing profile v2 domain stays unchanged, including its level10–12 narrower boundary and prior growth/potential receipts.
4.297/298 need actual singleton inventory ownership, delete/grant conservation, porridge/catalog/icon admission, full-capacity handling and all-or-nothing durability.299 also needs the outfit-bag owner. A symbolic count is not an item instance.
5.301/302/303 completion needs every requested concrete reward owner. For302 this includes weapon10001, recommendation105, route4 provenance, combat skills33/34, passive/resource ownership and actual ResetProperty/potential conservation. Neither the current profile v2 nor this candidate admits them.
6. Real host tests must prove save-failure rollback, lost-response replay, one route choice under competing stale menus, cold restart and downgrade rejection. This candidate has no stored-state importer; detached receipt validation is not a cold-save validator.
7. Original SFX, dialogue/menu integration, managed-world navigation, NPC appearances and actual Windows/client runtime checks remain separate work.

## Validation from the repository root

After these additive files are installed in the repository, run from its root:

```sh
python3 scripts/verify-detached-shaolin-source.py .
```

With .NET8 in PATH, the standalone unit build/run is:

```sh
bash scripts/check-detached-shaolin-quests.sh . --lease-granted
```

`--lease-granted` acknowledges that this build has been coordinated with other builds. The wrapper builds only these two small no-package projects, uses one MSBuild node, disables shared compilation/build servers, and never builds BusinessHost, native Lua, client or Godot. If a local toolchain setup script is needed, supply its path through the optional `JIANXIA_TOOLCHAIN_ENV` environment variable. No particular workspace layout is required.

For an isolated additive overlay that has no existing StarterStory originals, replace `.` with the path to the baseline repository. The script locates the additional exact quest file in this module itself.

## Byte preservation and verification evidence

The module-scoped `.gitattributes` sets `-text` for both hash-sensitive resource paths: `Resources/sources.json` and `Resources/original/**`. Root attributes are unchanged. This preserves the exact2639-byte embedded JSON manifest as well as the original334979-byte quest file, including their original line endings.

The actual local Git add/blob/checkout test is reproducible with:

```sh
python3 scripts/check-detached-shaolin-byte-preservation.py
```

It uses disposable local repositories without remotes, tests `core.autocrlf=true`, `input` and `false` at add/commit time and every combination at checkout time, and checks the committed Git blob, byte length and SHA256 of each protected file. The public result is in [BYTE_PRESERVATION.json](BYTE_PRESERVATION.json).

The published repository-root command and closed host-registration guard can also be checked without a build:

```sh
python3 scripts/check-detached-shaolin-published-layout.py .
```

This creates a disposable merged-layout fixture and confirms that an existing Online directory is allowed, while a synthetic BusinessHost project reference to this detached module is rejected. Its public result is [PUBLISHED_LAYOUT.json](PUBLISHED_LAYOUT.json).

The existing standalone unit run passed716 assertions with zero build warnings/errors and all11 originals verified. The public validation summary is in [VALIDATION.json](VALIDATION.json). These are detached source/model checks, not host, cold-save, GUI, Windows-runtime or original-GS acceptance. No production repository or remote is written by the byte-preservation test, and this candidate does not publish itself.

## Task296 source clarification (2026-11-15)

This supplements the detached source analysis, not its historical runtime results or production-admission claims. At fixed GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`, `settings/gtask/gtask_main.txt` blob `e587a098932873da7a7b6b247dd06cf50a1c952c`, line251 defines296 as 玄明 → 拜山香客. It has condition1 (`ExTask`, completed295), no finish condition, accept action257 (increment3360 by1), reward246 (20EXP), and separate accept/finish reserves of3 free cells and50 weight. **296 itself neither grants nor consumes an item.** Incrementing3360 is the original operation; restricting its prior value to one NEW finite-history state would be a separate managed policy.

The confusion comes from the dialogue: `gtask_dialog.txt` blob `9d3f253591eb23f83dbc8fb1a901c6ec5808f3ec`, lines499–500, asks the player to inquire about 腊八粥 and has an empty finish dialogue. The item exchange belongs to297/298: condition823 requires three(1,1,1)窝头; reward704 gives one(2,0,5)腊八粥; condition824 requires that one porridge. These are `gtask_condition.txt` blob `95f0240e72e039491e49ea1ddd7cc66a4c2b286e`, lines773–774, and `gtask_prize.txt` blob `23bd21384101d72f3188f962513c6c18adbe61be`, line597; the same prize file lines177/188 define246/257. This does not prove crafting provenance, original item-operation atomicity or native rollback.

`script/task/global_task/gtask_head.lua` blob `c092a7ea4dfa3eed0f7b7fe5f250aaab392b55ba`, lines1237–1248 and1491–1497, resolves ExTask through the preceding task. Lines936–956 route an empty finish dialogue to `finish_task`, which sets task2956 and sends `Open("TaskFace", taskId, 2)` to the client. Empty dialogue is therefore **not proof of automatic completion or reward issuance**. The TaskFace confirmation/execution path must remain distinct from menu construction and from a future NEW durable receipt.

The fixed `script/中原一区/少林/npc/玄明.lua` (original blob `7651ab27d20e299d17c8c5a5fa69d9c1507c4ea8`,392bytes) and `拜山香客.lua` (`4a9e9da1cef53a084032e3790bef802c27461f68`,394bytes) each contain a simple `main`/`Talk`, not direct task or item operations. Their inspected decoded text is not asserted to be the original encoded bytes. The shared task script's lines660–680,737–817 build task menus by NPC name, but this review does not establish the complete original interaction dispatcher that reaches them. The pilgrim's trusted world identity, position and appearance remain unverified here; no coordinates or model are inferred from the name. These gaps and actual inventory/lifecycle acceptance are prerequisites for a real feature, not reasons to invent item handoff in296.
