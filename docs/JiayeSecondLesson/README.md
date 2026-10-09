# GS36 second local lesson

This candidate adds a **NEW, free local training lesson**, after genuine task273 completion and the existing GS35L1 lesson. It is not original Shaolin admission or native GS36 acquisition. The latter still requires native level15, skill34 effective level2, EXP2000 and cash1000; this lesson neither grants those prerequisites nor charges those costs.

## Authority and boundaries

- The existing authenticated martial-teacher contact, selected owner, movement session, generation and exact actor/player revisions are required. Learning grants only GS36 base/effective L1.
- GS35 ownership, its first-lesson receipt, original source rows and its 400/900ms clock are unchanged. Missing `LessonSkillId` retains the old GS35 request bytes. Only explicit36 selects the second lesson.
- The new lesson atomically adds its receipt and learned entry, and increments owner/player/actor revisions. It captures the independently validated pre-lesson player, actor and active owner. It does not refill gas, reset RNG, reset targets, remove receipts, change loot, or reset cast sequence/cooldown.
- Existing gas is the sole resource authority: maximum10 and original InitialGas remain unchanged; gas0 may learn but cannot cast. GS35/36 share one pending cast, one cooldown and one cast sequence. Each root costs1; the child is free. Basic rabbit attacks cannot overlap either skill's pending cast.
- Pinned source GS36L1 and logical child179L1 both use damage X75; range160 for the root and96 for the child. The exact retained arithmetic and RNG contracts apply. L1 child substitution probability/factor are zero: the required three byte draws still occur, but180 is not selected.
- GS36 root300ms, child600ms, shared2000ms cooldown and existing2000ms fetter policy are explicitly **NEW**. Raw source timing units are not claimed to be milliseconds. Root36 bridges to client11070; child179 is logical only.
- Native skill/script/table bytes are pinned in `SOURCE_MANIFEST.json`. No original GS executable or stopped parser is run.

## Cold provenance

The second-lesson capture is version2 and replays the pre-lesson graph under its original strict validators, including original practice-only or live-rabbit-v2 provenance. Individual validity alone is insufficient: the current graph must also retain the exact captured cast/events, target-lifecycle receipts and player operation prefixes.

- Death/despawn cannot reverse; target identities are stable and HP cannot increase.
- Completed city/task273 records, growth/crafting/storage records, town and novice receipts, live-rabbit promotion provenance and damage receipts remain immutable prefixes.
- Rabbit drop cards, committed death/EXP and pickup/item identities cannot change. Later growth, crafting, storage, quest progression and legitimate bounded solo-team journal compaction remain possible.
- New operations are fenced after the lesson's player/actor/active revisions and recorded time. A backward clock cannot place learning before existing committed history.
- The existing global snapshot8MiB and active-segment2MiB admission limits remain enforced. Capturing history does not relax capacity or any legacy validator.
- Pre-replace faults preserve the original file and live state. A post-replace uncertainty blocks further publication/shutdown overwrites and recovers from the committed file. Retained impact proposals retry their exact after-image without rerolling.

## Existing saves and migration boundary

An existing ordinary35-only save has no second-lesson record and gains no36 ownership merely by loading it. The optional second-lesson and two-skill wire fields are omitted when absent. The existing35 request/event fingerprints, first-lesson receipt and legacy whole-cast replay remain authoritative; the frozen-wire test compares the original compiled DTOs byte-for-byte for the unchanged shapes.

An authenticated new learning command is the only implemented promotion to the version2 second-lesson capture. Cold reading does not fabricate a receipt, infer ownership from a client presentation ID, supply missing resource values, or repair a malformed graph. A36 entry without its complete receipt/capture, a receipt without36L1, unsupported ownership/levels, missing required capture members, changed historical prefixes and invalid version/policy identities are rejected. This is not an importer or migration for native GS saves, and does not claim that arbitrary unknown or unsupported historical formats can be opened.

The current-source TCP report exercises genuine35-only checkpoints, pre/post live-rabbit promotion, actual cold reload and later two-skill saves. Frozen legacy wire equality and these server journeys are separate evidence; they are not a claim of native server execution or native acquisition equivalence.

## Safe rollout, backup and rollback

Use the matching GS36 client/server release pair. Do not mix the new two-skill client/protocol with an older server or assume an older client can consume the new fields. The new server can read **supported35-only saves** that pass the existing strict validators; loading them does not grant36. Actually learning36 adds the `SecondLesson` receipt/capture and the36 learned entry, and subsequent play can add36 history and nested capture fields.

Before trying the second lesson, stop the server cleanly and back up the **entire independent save directory**, not just one JSON field or file. Keep that pre-lesson backup untouched, and preferably test on a separate copied save directory. Do not copy a save while its server is writing it or point two servers at the same directory.

A second-lesson save is **not a supported downgrade input** for the frozen pre-GS36 server. Source review confirms its JSON loader rejects unknown members and its ordinary combat validator accepts exactly the35L1 learned entry; the old owner model has no `SecondLesson` member. These findings are tied to the frozen pre-GS36 source hashes in `ROLLOUT_SOURCE_CHECK.json`. No old server binary was executed to establish this downgrade limit.

To roll back, stop the test client/server and restore the complete pre-lesson backup before using the matching older release pair. Preserve the newer directory separately if it is needed for diagnosis. Do not try to downgrade by deleting `SecondLesson`, removing36, editing receipts, resetting gas/RNG or rewriting nested history. Those records are linked; restoring the whole known pre-lesson directory is the rollback boundary, and progress after that backup will not be present in the restored copy.

## Reproduction

Use a verified original `maps_s.pak`, the reconstructed business-Lua native library directory, and a fresh output directory. From the repository root with .NET8 on PATH:

```sh
bash scripts/check-jiaye-second-lesson.sh "$MAPS_PAK" "$BUSINESS_LUA_NATIVE_DIR" "$FRESH_REPORT_DIR"
```

Run serially, without competing builds or native host suites. The script checks the maps package SHA256, compiles frozen legacy DTO sources under a separate assembly alias, compares exact legacy request/event/state bytes and fingerprints, and runs real authenticated loopback TCP journeys against the reconstructed host.

The test suite covers old35 and old live-v2 profiles, new lesson before/after rabbit promotion, mixed35/36 practice and rabbits, real basic/skill exclusion, source arithmetic/RNG, zero-gas learning, precise deadlines, replay, clock regression, leave/replacement/disconnect/cold behavior, second-lesson and impact pre/post-replace faults, immutable history and rehashed-valid-prefix negatives. Mature history earns real279 consumption, growth, crafting and storage before and after learning. Positive journeys do not inject owned skills, provenance, rewards or RNG seeds.

Run results belong in the fresh report directory. Source review is not a runtime pass; final validation status must cite the actual generated report.

## Final server verification

`SERVER_VALIDATION.json` is the portable server result index. The final same-host matrix passed17 runs across14 zero-warning/error project builds. It includes3705 new-lesson TCP assertions,1062 unchanged ordinary-combat host assertions,4095 unchanged live-rabbit host assertions, the old35 seven-level suite, atomic/lifecycle suites, source policies, legacy wire equality and client-envelope/cooldown checks.

The final820-input source/resource/driver closure is paired with explicit before/after test assembly, copied host and dependency snapshots for every result. The native-library hash is captured before each run and recomputed afterward; the recorded unchanged-input flag requires equality. The frozen source manifest is checked before execution and after each subprocess. The canonical host remains SHA256 `98453b28097ce014564a3c53763b031e7279fb044dc67a66c0891b19eec68502`. Earlier successful runs are retained separately as superseded evidence. One new evidence-runner assumption about runtimeconfig files failed before any test executed; its bounded failure record and resolution are preserved without changing production code.

Run the read-only integrity check with:

```sh
python3 docs/JiayeSecondLesson/verify_release.py --root "$REPOSITORY"
```

`HIGH_STACK_FIXTURE_PROOF.json` documents the existing whole-mode QA snapshot for the optional client parser compatibility case. It came from real authenticated host casts; only identity projections were normalized. It is not literal raw wire or ordinary/native skill acquisition. The fixture itself stays private. Client/native/rendered acceptance is documented separately; no video, image/frame dump, Library identity, login profile or actual environment configuration is part of this server evidence allowlist.


## Portable public packet qualification

This public document is prepared after the historical tests. Only explicit allowlisted source/resource/test/docs files are included. Any validation or Deliverables path above identifies private retained history, not an included file or a portable verifier dependency. The public SERVER_VALIDATION and CLIENT_VALIDATION are normalized historical summaries; native toolchain-instance values, actual launch configuration, caches, private fixtures and media are omitted. Use PORTABLE_REPRODUCTION.md for the caller-supplied launch contract. The original helper and gameplay source bytes are unchanged; retaining the queued portable live-rabbit helper does not change a GS36 caller.
