# StarterStory261–263 validation

Date:2026-10-07 UTC. Candidate:candidate-starter-story-20261006.

The first SDK8.0.425 build passed with0 warnings and0 errors. The first test execution passed99 assertions. There were no failed build/test attempts and no code changes needed during this lease.

Build: dotnet build tests/StarterStory/StarterStory.Tests.csproj -m:1 --disable-build-servers /p:UseSharedCompilation=false

Run: dotnet tests/StarterStory/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll <candidate-root> tests/StarterStory/results/20261007-r1/report.json

The actual tested commit path is StarterStoryService → the fixture's typed callback → BusinessStore.CommitStarterStory → BusinessStore.Write → the supplied no-throw live-field publish. Tests do not bind a private writer with reflection. The isolated fixture seeds its own accounts/player/arrival records; it does not claim real network registration or source NPC callbacks.

Coverage includes original261→262→263 acceptance and reward order, pinned original dialogue and item identity, actual persisted tasks/EXP/copper/bag/equipment, repeat and stale requests, owner/account/generation and contact gates, room/weight limits, current equipment objectives, full-bag transfers, numeric exhaustion, altered source resources, failed writes, partial private staging, cold reload and commit-contract failures. Later legitimate EXP/cash/item consumption is accepted as current-state evolution and does not erase completion history.

The production-helper regression proves that an already resolved arrival for another actor is removed from both persisted and held state on successful commit, remains on both sides after a controlled pre-replacement failure, and does not remove an unresolved arrival. The same test checks full disk/live equality, cold reload, and preservation of held state, Gameplay, actor dictionaries, selected player/actor/economy, unrelated actor/profile, arrival/lifecycle dictionaries and pending receipt references.

results/20261007-r1 contains the original build/run logs and reports. VALIDATION.json and results/20261007-r1/source-binary-hashes.json identify the exact source inputs and loaded assemblies. The source closure independently verifies10 complete original files and21 extracted rows at gs@5988037fa7f800370581c30c23d3b12a37655a9c.

Scope: this is a finite source-rule implementation and explicitly NEW transaction/inventory/EXP host policy. No original GS execution occurred. Original GS native equipment/exception semantics, source birth assignment, broader quests, actual level-up and the MainStory UI/TCP flow are not proven by these module tests.
