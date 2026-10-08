# Detached Shaolin teacher quotes

This is a new reusable, side-effect-free component for the original 玄苦 teacher's skill prerequisites and costs. It closes source-backed quote math for skills 33–43. It does not activate an ordinary skill, move a player to Route4, debit balances, change saves, create learned entries, or render an effect. No production project references it.

## Results and important distinctions

- Four original GS files are byte-verified against commit `5988037fa7f800370581c30c23d3b12a37655a9c`. The teacher contains twelve roots, 33–44. Eleven agree with `settings/skill/skills.txt`; skill44 disagrees: teacher maximum5, configured maximum1. The component preserves both and rejects44, without deciding which source overrides the other.
- For33, target threshold levels1–10 require player levels `10,11,13,15,17,19,21,23,25,27`; XP costs are `300,300,350,450,600,800,1050,1350,1700,2100`. First learning and upgrading base/effective1 both cost300 because the formula reads current effective level.
- For34, first learning needs known effective33≥1 unless34 is already owned. For35, first learning needs known effective34≥1. These are teacher predicates, not proof that the passive or active skill can run.
- Original reputation values remain display data. Its actual reputation condition is commented out; the component does not enforce or charge reputation.
- This teacher pathway is separate from quest302's `LearnSkill(33)` and `LearnSkill(34)` gifts. Never charge these teacher XP/cash costs to the quest gift sequence.
- Existing rational33, signed32 numeric33, original GS35 runtime/QA, ordinary profile schemas and life-skill journal remain byte-unchanged. This component neither supersedes them nor uses their detached inputs as player authority.

## Source-backed behavior

`source/teacher.lua` is original `script/中原一区/少林/npc/玄苦.lua`. Its main method requires faction1/route4. `source/faction_head.lua` again requires the chosen route before `AllowLearnSkill`. This does not establish an authenticated NPC contact or unlock the missing Shaolin scene.

`source/skill_tree.lua` is original `script/global/技能树操作.lua`. Its `GetSkillLevel` calls use effective levels. Retained native getter witnesses show the true flag selects effective byte+9, while false selects base byte+8; absence from a valid learned list returns numeric0, not nil. Lua0 is truthy. `HaveLearnedSkill` is separately modeled as ownership: a learned entry with effective0 still skips prerequisite checks and uses the `LevelUpSkill` branch. A base1/effective2 observation for33 quotes player level13 and350XP; it does not promise what the post-upgrade effective level will be.

The helper evaluates failures in order: player level (code2), EXP (3), prerequisite (5), cash (6), success (1). Already-owned target skills skip prerequisites. EXP is `floor(base + (currentEffective−1)×currentEffective×increment/2)`. Cash admission uses EXP/2, while its source debit uses floor(EXP/2); the API keeps these separate even though all87 admitted finite vectors are even. Reputation is shown but unchecked.

`LinearValue` follows original scalar float32 endpoint/interpolation operations from the retained complete function witness. It does not floor player thresholds, sort points, clamp out-of-range inputs, or extrapolate. All admitted source points and finite integer queries produce exact integer float32 thresholds. No generic malformed-table or arbitrary floating-point emulation is claimed.

The menu's source maximum check returns before presenting a quote. The direct `yeslearn` path does not repeat that explicit check; at the maximum it would request an out-of-range interpolation. The new boundary reports `teacher_menu_maximum_boundary` and never invents a threshold or debit. This named refusal is compatibility policy, not an original `canlearnskill` return code. Similarly, cross-file44 disagreement and unknown observations have no fabricated source return code.

## Explicit analysis-only inputs

`GsCombatSkillId` has a source-pinned combat namespace. There is no implicit conversion from an integer, a Unity presentation ID, or the existing reduced `BusinessSkill` life-skill record.175/176 have no row in this teacher and are rejected, as are3 and11069. A namespaced analysis observation still is not authenticated gameplay evidence.

`DetachedCombatObservations` copies immutable observations and rejects duplicates. Missing or explicitly unknown entries stay unknown. A caller must explicitly supply `Unlearned` before zero can stand for known absence; a partial or life-only snapshot cannot silently prove absence. Learned base/effective inputs are constrained to their witnessed byte domain, without inventing modifier, stat or persistence semantics. Player level1–120 and nonnegative known balances are a bounded NEW input contract. Unknown cash is preserved.

Output `ThresholdQueryLevel` is current effective+1 used to query the teacher curve. It is not a promised resulting base level or effective level. `SourceMutationBranch` describes which original Lua branch would be selected; it does not execute it. Repeated quotes cannot spend money or award skills. `ProductionAdmitted` is always false and `RequireProductionAdmission` always throws.

The original success sequence is ModifyExp, Pay, LearnSkill/LevelUpSkill, afterlearnskill. That script does not check native mutation failures, so its ordering does not prove atomicity. A later real integration must own/revalidate actor generation, contact/session, EXP and cash, source302/Route4/reset history, explicit combat learned state, base/effective recomputation, resulting consumers and resources, durable receipts, rollback/replay/cold-load. Present profile-v2 rules remain strict.

## Provenance and validation

`source-manifest.json` retains original paths, Git blobs, SHA256 values and pinned URLs. `scripts/verify_source.py` re-extracts all teacher rows without executing Lua, compares the complete generated catalog, independently reconstructs87 scalar-float vectors, checks source gate order and rehashes retained native witnesses. The complete original ELF was not available for a fresh verification here; `evidence/README.md` is a path-sanitized historical1228 report and its finite-table scope is not silently expanded. This candidate explicitly revalidates the new Shaolin finite values against those same retained general helper instructions.

The catalog loader deserializes the same byte array it hashes, with no second file read between validation and use. A loaded catalog and copied observations remain immutable if caller collections or source files later change.

Run `python3 scripts/verify_source.py` for lightweight offline checks. With Python3 and the .NET8 SDK on PATH, run `bash scripts/verify.sh` from this package or `bash research/ShaolinTeacherQuotes/scripts/verify.sh` from the repository root. The test project has no package, server, Godot or Lua dependency. C# tests cover all finite vectors, all1,392 gate combinations, effective/base distinctions, known-zero versus unknown ownership, source44 rejection, namespace rejection, immutable inputs/outputs, repeated quote stability and all five bound-source tamper cases.

Actual outcomes are recorded under `validation/`. No ordinary relog, runtime grant, rendering, original-GS execution, native Lua execution, new skill VFX, or full-game acceptance is claimed. The unresolved active skill34 mesh remains unresolved; no sentinel substitution or omission is introduced.

2026-10-08 final verification: offline source/witness checks3,262 PASS; standalone .NET8 build0 warnings/errors; C# assertions4,825 PASS, including87 finite vectors and1,392 gate combinations. No server or Godot was started. The catalog is verified and deserialized from the same byte array.

## Public source package

Everything is scoped beneath `research/ShaolinTeacherQuotes/`; repository-root README and Git attributes are untouched. Runtime code, tests, original GS bytes, parsed catalog and finite vectors are identical to the tested candidate. Raw execution logs, actor/account state and local workspace paths are excluded. Native `.bin` witnesses are unchanged. Disassembly filename headers and the binary-evidence ELF filename were reduced to `SO2GameSvrD.unpacked`; the retained helper report has a portable reproduction note, and witness hashes were refreshed for these documented text-only changes. This package does not contain the full ELF.
