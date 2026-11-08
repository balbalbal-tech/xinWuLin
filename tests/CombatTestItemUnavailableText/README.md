# Explain known inventory refusals in player-facing language

The item-detail action hint now translates five actual server refusal codes:
actor state, bag full, required level, potion cooldown and full potion resources.
Cooldown text explicitly describes the last check, rounds positive milliseconds
up to seconds and handles long.MaxValue without overflow. If the displayed
snapshot no longer explains a server refusal, the text asks for fresh server
confirmation rather than claiming the action is now allowed. Unknown codes are
preserved exactly.

This adds only a private presentation method and replaces the rejected-reason
assignment in the existing gate. The validation, allowed predicate, request
construction, server flags, item quantities, cooldowns and save data are unchanged.
A source comparison confirmed the original file is identical after removing
the new private method and restoring that one presentation assignment. No new
source-file dependency is imposed on existing linked-gate test projects.

## Targeted validation

    dotnet run --project tests/CombatTestItemUnavailableText/CombatTestItemUnavailableText.csproj -p:UseSharedCompilation=false -m:1

All **82 assertions passed** on 2026-11-08 with the real Shared project and
modified production gate. Tests cover rounded cooldown boundaries and maximum
integer timestamps, stale refusals, HP/MP fullness, exact bag-space and level
instructions, unknown-code preservation, no request on denial, no state mutation
and the unchanged allowed path. Compile/run completed under the unchanged
existing guard: exit 0, no bounded failure, 8.28 seconds, peak group RSS 679428
KiB and peak process RSS 526624 KiB. The limits remained 180 seconds, 2048 MiB
group RSS, 1536 MiB process RSS and the derived 1152 MiB GC heap ceiling.

The optional existing `CombatTestItemGateReview` run compiled successfully and
passed its first **36 tests**, then **failed** at the historical
`actual_pinned_gs_catalog_bytes` assertion before its additional boundary suite.
That test still expects catalog SHA256
`206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649`, while both the
current checked-in catalog and copied runtime fixture hash to
`63492b902dad38ff09a3b216af76b70b7a5c08e60554e15bdebf2469276f355d`.
The catalog was previously changed by 6915b8f2e; this branch edits neither the
catalog nor that historical test. The remainder of that suite is not reported
as passing. Guard result: exit 134, no bounded failure, 3.51 seconds, peak group
RSS 312956 KiB and process RSS 168828 KiB.

No full Client build, scene, pixel, Host transaction, Windows launch or broad
regression suite ran. This slice builds on the separately committed original
armor descriptions, but does not include the unsubmitted bulk-unequip UI change.
No protected operation was retried or guard limit relaxed.
