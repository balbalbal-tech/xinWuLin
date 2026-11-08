# Guide1267 independent pre-activation save envelope

Dependency: `task-guide1267-host-source-binding-20261108`, `fd6418e5dcc35c4efaa6218962417d0f5db3f9ec`.

## Implemented slice

`NewGuide1267PreparedStore` is a new, separate profile with a new nonexistent root directory requirement. It durably publishes a source-binding envelope through the existing production `QuestStoreDurability` primitives: exclusive lease, CreateNew pending record, file flush, no-replace rename and directory synchronization. Cold open validates the exact file layout, profile/version, durability contract, deployment, original NPC artifact, binding identity and full record hash. Unknown properties and duplicate keys are refused. It never silently creates a missing save, overwrites an existing root, repairs an incomplete publication or imports a legacy save.

This is a pre-activation envelope, not a quest journal. Its only phase is `AwaitingAuthoritativeWorld`. It has no character, level, task progress, reward or player-position fields, exposes no commit method, and implements no trusted-world/journal/proof interface. It cannot grant execution authority. The original NPC positions retained by the source binding remain NPC data only.

## Why the gameplay transaction is still pending

The prior admission and Host binding are closed, but the old `GuideRootRecovery` validation projects away Guides and calls `KillRootRecoveryRules.Snapshot`; that requires at least one Talk/Kill definition. The new independent three-Guide chain therefore cannot simply reuse that legacy composite recovery path. The real All31 Store is also still pinned to its six-task profile and creation rules. Neither old contract was changed here.

A later independent Guide-only recovery implementation and authenticated authoritative-world attachment must precede real Accept/GuideVisit/Submit transactions. It must enforce the level3 gate from real player authority, preserve actual source prerequisites, and validate direct-prior-root position evidence. Creating a synthetic level3 player, positioning it at a landmark, or treating this envelope as a completed task save would not establish those properties. This change makes no such claim.

## Validation command

With the normal cloud toolchain sourced, existing guard unchanged:

```
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-prepared-store/build.log -- dotnet build tests/Guide1267PreparedStoreReview -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false --nologo
python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log docs/qa/task-guide1267-prepared-store/run.log -- dotnet tests/Guide1267PreparedStoreReview/bin/Release/net8.0/Guide1267PreparedStoreReview.dll "$PWD" /workspace/scratch/82170c2f696a/npc-guide1267-prepared-store-20261108
```

The project compiles the actual new Online source files, complete GenericQuestCore and actual QuestStoreDurability project. The test performs real filesystem publication/lease/cold-open operations in a new synthetic fixture directory, not an in-memory substitute. Changed profile/phase/source identities are rehashed before rejection checks. No Host, TCP, Godot, legacy save, real quest transaction or protected timeout flow is started. Fixtures are not committed; only source and sanitized PASS logs are shared.

## Recorded results

Actual source and dependencies built with0 warnings and0 errors in6.77s.19 real-filesystem checks passed in0.50s, including duplicate creator refusal, exclusive owner, repeated cold open without rewriting, missing/foreign roots left untouched, rehashed profile/phase/binding/deployment/NPC substitutions rejected, and incomplete publication rejected. Original guard reported no bounded failure; runtime observed92,148KiB peak RSS. This verifies pre-activation persistence only, not Accept/GuideVisit/Submit durability or authenticated world attachment.
