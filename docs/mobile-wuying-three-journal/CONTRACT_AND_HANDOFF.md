# Wuying three-impact journal: dedicated batch2 increment

## Delivered scope

`server-business/Online/BusinessStore.MobileWuyingThree.cs` adds only the dedicated records and pure `MobileWuyingThreePolicy` helpers. It does not edit the common Store/Host, the old cast record, or any frozen v1/triple/scheduler delivery. It is not by itself proof of an authoritative Host three-impact cast.

The owner adds a nullable `StoredMobileWuyingThreePlan? WuyingThree` property to `StoredMobileTumoCast`, omitted when null. Every non-v2 definition requires null. Existing `RootImpact`, `FollowupImpact`, frame anchors and skip reason retain their original meaning and must be null for the new v2 journal. Old records are never inferred to be new three-impact records.

## Exact integration API

- `Create()` returns a fresh empty plan with `Version=1`, `PolicyId=NEW-wuying42-three-journal-v2` and zero entries. Invoke only at accepted v2 admission.
- `Validate(cast, plan?, targetUid, health)` validates identity, journal prefix, lease snapshots, chronology and exact per-ordinal arithmetic. Non-v2 with null returns to the historical validator; non-v2 with a journal or v2 without one fails closed.
- `Append(cast, plan?, ordinal, elapsedFromFirstMs, impact, targetUid, health)` returns a new plan/list. It never mutates the input and rejects non-pending, completed, duplicate, skipped, early, wrong-target or malformed outcomes.
- `Complete(plan?)` is false for null, empty or malformed prefix, true only for three committed entries or a final first/second lethal outcome. No fake empty entries are added for skipped hits.
- `SourceFor(1/2/3)` returns `42/188/189`; `DelayFor(1/2/3)` returns `0/300/600`.

Entry fields are `Ordinal`, `SourceSkillId`, `ElapsedFromFirstMs`, and `Impact`. `Impact` is the existing `StoredMobileBladeRootImpact`, retaining `ResolvedMs`, `Frame`, target epoch/UID/creation/revision/health and exact `BladeRootCombatTrace` with both random-stream traces. All schema fields are JSON-required.

The journal has no redundant terminal field: the existing cast `Status`, `EndedMs`, and `Reason` are authoritative. A cancelled prefix may contain zero, one, two or all committed impacts. Resolved requires a complete plan. StageEnd on cancellation/cold reopen keeps the journal unchanged. The helper cannot turn a cold journal into a resumed timer.

## Runtime ownership and boundaries

1. The common owner exclusively admits the current v2 definition, freezes the accepted attack/target snapshots and charges Gas3 once. This helper does not own activation, resources or cooldown.
2. Host uses a monotonic runtime first-impact timestamp, set only after ordinal1 commits. Persist ordinal1 elapsed0 and floor elapsed milliseconds for later ordinals. Second needs >=300, third >=600. A late tick still commits at most one ordinal per transaction.
3. Elapsed, UTC `ResolvedMs`, and source `Frame` are separate monotonic quantities. Never infer elapsed from UTC or equate source frames with milliseconds. Third600 is not truncated by source cast-stage566.
4. Validate current caster/scope/map and exact live target UID/epoch/creation immediately before the whole-save/HP publication transaction. The pure journal only verifies stored target identity; it cannot check a live lease or stop an external timer.
5. Preserve the common owner's single global probability/external RNG chain. The helper replays each trace with its recorded input seeds, but deliberately does not own or validate a separate stream cursor. The common validator must iterate every journal entry in order and enforce the continuous owner chain against all other casts.
6. Do not require prior HpAfter==next HpBefore: legitimate concurrent damage or regeneration may occur. Require target revision non-decreasing and strictly greater after prior positive damage. Any previous lethal outcome prohibits a later entry, even if a new NPC now has the same UID.
7. Append result, existing RNG owner, live HP, target revision, cast revision and outbound publication must be committed atomically by the common bridge. A helper pass is not that transaction.
8. Cold reopen loses the runtime monotonic clock. The common Store must explicitly terminate pending casts via StageEnd and never resume remaining ordinals. Same rule for cancellation, death, scope retirement or map change.

## Source and historical semantics

The unchanged triple source/arithmetic delivery establishes the finite L1 source chain42→188→189, damage X30/X30/X85, Unity effects189/201/202 delays0/300/600, same accepted real glove projection and independent per-impact sampling. These are not three copies of root42. NEW private two-stream ownership is not a claim of original global byte RNG or native GS frame timing. Substitutions190/191 remain disabled and no AOE/native combo prerequisite is added.

Only `gs42-mobile11076-l1-three-impact-v2` receives this journal. Real v1 receipt fixtures remain under `gs42-mobile11076-l1-root-combat-v1` and their old single-primary arithmetic. Definition/history lookup, append-only catalog activation and cross-version cooldown family barriers remain the common bridge's responsibility.

## Verification

Narrow project `unarmed-skills-lane/journal-build/Journal.csproj` compiles the new helper, unchanged triple source/arithmetic, and current batch2 shared contract against frozen v1 Host/Shared reference binaries. It does not run a full Host build. The portable test project is `tests/WuyingThreeJournalContract/WuyingThreeJournalContract.csproj` and can be built after integration.

117 assertions pass, build 0 warnings / 0 errors:

- Three separate entries, copy-on-append, independent exact traces and two-stream draw totals, JSON roundtrip after every ordinal.
- Exact source identity, wrong child/old slot rejection, required JSON fields, unknown version/policy, incomplete resolved rejection.
- Cancellation at0/100/299/300/301/599/600ms fixture points; cold terminal prefixes0/1/2 cannot append.
- First/second lethal termination, duplicate/reordered/skipped/fourth ordinals, early299/599 timing, late tick single append.
- Target death/respawn identity, map/epoch/UID/health/revision rejection, independently monotonic UTC/frame/elapsed, valid regeneration and intervening damage, miss continuing without extra HP revision.
- Actual frozen production v1 owner fixtures cold-deserialized through the old production definition/owner validators, four original42 outcomes replayed through old single-primary arithmetic, old typed serialized values unchanged, and every old non-v2 cast rejects a non-null journal.

Fixture hashes and provenance are in `Fixtures/PROVENANCE.json`. Fixtures are projections of real `MobileTumoCasts` owner data, not synthetic v1 claims. The v1 compatibility checks cover per-owner/definition/trace cold deserialization, not `BusinessStore.Open`, TCP publication or the future mixed-version full save. Separate public bridge/TCP tests must establish those.

Logs: `unarmed-skills-lane/evidence/journal-build.log` and `journal-results.log`. Initial no-restore attempt lacked a new project assets file; ordinary local restore completed and final build is clean. No old GS binary was executed.
