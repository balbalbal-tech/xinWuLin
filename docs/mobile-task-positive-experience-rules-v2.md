# Configured task EXP capability, rules version 2

This candidate is based on the frozen validated 261 integration, not a published 261 commit. Formal main is still 260. It does not modify the original GS files, the original seven-value `StarterStoryPolicy`, the TaskFlow wire version (2), the global save version (1), or the ordinary level 1→2 cost (10).

## Explicit selection and archive boundary

Server option `TaskExperienceRulesVersion` defaults to 1. The CLI equivalent is `--mobile-task-experience-rules-version 2`, alongside the existing TaskFlow2/starter/manual options and a deliberately fresh world. Unknown versions and rule2 without TaskFlow2 are rejected. Existing v1 and rule1 worlds are not migrated. This version does not implement catalog-history migration.

Rule1 preserves its exact existing canonical catalog hash and whitelist/clamping behavior. Rule2 inserts `ExperienceRulesVersion` into a new canonical envelope, so even unchanged source actions produce a distinct catalog identity. That identity is already bound by world marker, role task history, authenticated client domain and task replies. The trusted catalog is supplied by the server, never reconstructed from save metadata. Rule2 rejects a rule1 archive; default rule1 rejects a rule2 archive. No receipt is invented or reinterpreted.

## Supported numeric subset

Original GS `gtask_head.lua` gives EXP by substituting a level expression and calling `gf_Modify`. This implementation supports only the existing parsed positive integer constant action, not arbitrary Lua/`Lv` expressions or native GS reward modifiers.

Rule2 admits any positive integer amount within the NEW transport/persistence capability ceiling 2,000,000,000. The original GS `script/lib/globalfunctions.lua`, lines333–341, rejects a single EXP delta outside ±2,000,000,000 before calling `ModifyExp`; this is not a seven-value whitelist. The rule2 positive-constant subset, nonnegative accumulated balance and whole-catalog one-time budget remain NEW restrictions, not proof of the native GS ceiling or restored negative EXP semantics. Verified original git blob `ad7881bad03bc7b8a2d4af627899b694ca70f7f6`, 123837 raw GB18030 bytes, SHA256 `2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae`. Checked accumulation and the total one-time catalog reward budget must remain within that ceiling. Overflow rejects rather than clamps. Quantum is derived by GCD of admitted awards and the unchanged level-up cost; the total budget is derived from admitted awards. Preflight, exact application and cold receipt replay use the same selected rule. All proposal/commit/rollback and duplicate-finish protections remain.

The full GS repository at commit 5988037fa7f800370581c30c23d3b12a37655a9c remains source authority. Production remains the original verified 261–263 slice and presently only original261 is executable in this task profile, still awarding10. A separately named NEW trusted fixture makes task262 award37; it is not an edit to, or opening of, original GS262.

## Evidence and compatibility

The test uses the actual frozen261 full Client DLL and its actual Shared DLL, not newly linked client source. It prints and checks loaded binary SHA256, including the candidate Host. No new client/shared production code is required: the existing negotiated quantum/budget and reply interpretation can represent37.

NEW fixture: source award10 + configured37 =47, wire85 client balance47, ordinary level-up spends10, server and wire85 balance37; cold receipt replay and cold client hero creation preserve37. Original production constructor continues source261 award10 and level-up balance0.

Negative cases cover zero/negative/over-limit amounts, checked overflow, total-budget overflow, invalid/omitted rule selection, mismatched catalog/forged receipts, altered trusted reward budget with forged identity markers, prerequisite failure, duplicate finish, injected durable-write failure and retry. Frozen261 task-v2 Host rejects intact rule2 zero-role/empty-role/rewarded saves without changing bytes. The new Host rule1 still reads an actual frozen261 rewarded archive, while rule2 refuses to reinterpret it. Existing v1/legacy-v2 and ordinary task suites are rerun.

The existing task profile is still exclusive of basic combat, medicine and combat equipment variants. Other action/condition capability limits remain. No extra levels, task inventory actions, archive migration or general Lua interpreter are introduced.

## Test delivery correction (Library version1)

The previous test output had the correct frozen261 Shared DLL but a stale rebuilt262 Shared PDB. Runtime results were valid; that adjacent symbol pair was not. The original pair, its hashes and expected mismatch failure are retained as investigation evidence. Test builds now require frozen261 Client and Shared DLL/PDB pairs and copy each complete pair after Build. Test startup verifies loaded DLL CodeView GUID/stamp against its portable PDB before any scenario. Build with `-p:BuildProjectReferences=false -p:Frozen261ClientBin=<frozen261 Client output>`; do not rebuild the frozen Client or Host. Fresh corrected-symbol runs pass NEW119 and public103. All nine production paths and runtime Client/Shared/Host DLLs are unchanged. The previous final version0 is superseded, not the latest delivery.
