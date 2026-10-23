# Shared source defense for six existing Type1 primary handlers

Scope: existing L1 GS35/36/38/39/41/46 only. No new source entry becomes executable. The previous GS41 source-defense-v2 work already verified the complete original GS table and immutable target instance. This batch reuses that same descriptor, actual source adapter and signed low-16-bit initial-write projection for all six admitted primary plans.

The original source row's four values remain 4/3/0/4, producing slots 0x1b=4, 0x9e=3, 0x1a=0 and 0x9d=4. All six now consume fixed slot 0x1a=0 and internal percent slot 0x9d=4 instead of the five families' former NEW 4/3. Only GS41 additionally consumes external slot 0x9e for its already implemented amplifier. No other monster or skill family is covered.

## Common interface and actual consumers

SourceTargetDefensePolicy owns common validation, identity matching, stored-cast validation and replay matching. It requires the complete existing source descriptor/row pins and actual adapter values, plus the target map, UID, session epoch, creation generation and revision. It never derives defense from a visual placeholder alone. The old internal DaxumiTargetDefenseSnapshot carrier name remains to limit unrelated interface churn; its new v3 policy is explicitly shared, not a claim that other skills execute Daxumi's mechanism.

The real BusinessServer.MobileTumoDemo path captures a witness for all six plans and rechecks the live target proof before committing. The impact callback rechecks all six before damage and in its transaction guard. StageAccept validates the witness before its prior-operation early return. Stored-cast validation, common ResolvePlan and replay all use the same policy. The old four named wrapper APIs forward the supplied witness; calls without it now reject rather than silently defaulting to constants.

Replay handling is a distinct correctness change. Existing request hash, definition, resource and target identity checks remain. A repeated accepted operation requires the same immutable witness and source/instance identity; only the target revision may increase. Missing witness, decreasing revision, changed creation, session, UID, row or values reject. This does not produce a second cast, resource debit or damage event.

Only the six execution-definition digests receive the new type1-source-defense-v3 domain. All other registered definitions are unchanged. Snapshot version is 3 and save versions are 61/62/63; the previous only-GS41 snapshot/domain and earlier save markers reject. There is no migration or access to an old user save.

## Preserved behavior

Skill/cost/weapon admission and full source validators remain. GS41 retains the same extra RNG draw before the factor draw; the other five do not gain it. GS46 retains its staff owner, source item reconstruction and original integer X calculation followed by source Z. All attack sampling, hit/factor/critical scheduling, child/Next, timing and ordinary resource permissions stay unchanged. Damage equality with the old five-family NEW defense constants is intentionally not asserted.

The current source domain still contains other explicit test/NEW policies, including attack and accuracy assumptions and artificial layouts. This batch does not claim full original combat restoration or prove the retained GS-to-display adapter as a historical world.bin foreign key.

## Bounded evidence

The actual Release Host and new test project build with zero warnings/errors. The test runs 8211 checks: original source/row and four slots; 29 real canonical target constructions; all six accepted-target witness validators; actual ApplyCombatDamage followed by a newer capture and legal replay; exact-revision rejection; old domain, missing proof, source tampering and cross-creation rejection; all 52 standard/endurance definition identities; six resolvers across 256 seeds each; original RNG counts, integer X-then-Z and percent-defense formula; direct stored-cast defense validation; and three new isolated Store save/reopen identities.

The stored-cast helper checks are not a complete authenticated Store cast transaction. No listener, game, old save, original GS executable or original native defense getter is run. A first author build exposed two nullable SourceSkillId signature errors; both were corrected before the final build, and that failure log remains local.

A bounded production caller scan covered the available verified Host/server/runtime/shared source closure. No other production call to the changed no-witness Resolve wrappers was found; the active Store route is the common plan. Independent scanning of 1098 client production files found no references to the six Host arithmetic classes. Existing Capture calls used by 42/51, Indra and Mingjing were not changed. This is not a claim that all historical test projects ran; older tests relying on omitted target witnesses must now supply proven inputs or expect rejection.

## Client integration

The full client and three shared wildcard consumers compile with zero warnings/errors. The three older network fixtures were build-only, not executed. A separate pure Shared test passed all 52 definition/observer identities. PEReader verified six Shared, seven client and each consumer's three embedded resources against actual source bytes; prior resource content is unchanged. The integration used 2843 verified inputs from the previously documented exact snapshot/approved overlays plus this frozen candidate, not a new complete-main checkout.
