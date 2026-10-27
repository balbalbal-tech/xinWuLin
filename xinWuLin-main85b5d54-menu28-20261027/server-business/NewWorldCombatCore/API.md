# Restore revision API handoff

Project: `core/WorldCombatCore.csproj`, namespace `XinWuLin.NewWorldCombat`.
The frozen v1 package remains untouched; consumers must select exactly this project OR v1, never both copies of the same assembly.

## Fresh and recovered sessions

- `CreateFresh(registry, authoritativeRoster, mapEpoch, authenticatedCharacterId, journal, geometry, time)` issues Genesis. The journal must reject existing aggregates.
- `RestoreCommitted(registry, authenticatedCharacterId, currentMapEpoch, recoveryJournal, geometry, time)` calls `ICombatJournalRecovery.ReadCurrent()` internally. Its result must be the store's verified latest complete CombatMutation, supplied only under the authenticated Host/store lease. There is no public restore overload accepting arbitrary snapshot bytes.
- Restore performs validation and an exact Resume CAS before returning. Only then may the Host bind a new opaque owner and update accepted world pose. No old owner or DeathReceipt objects are reconstructed.

## Journal Resume transaction

`ICombatJournalRecovery : ICombatJournal` adds `CombatMutation ReadCurrent()`.

Resume:
- Before checkpoint/revision exactly match the recovered current combat.
- After global revision = before +1.
- After map epoch equals the trusted current world epoch, at least the saved epoch.
- All targets, identities, HP, generation, target revision, death timestamps, character, instance and LastAcceptedAttackAt remain unchanged.
- ObservedAt = last committed ObservedAt. Entity/killer/death ID are null; damage0.
- Atomically commit the trusted new world position/epoch AND combat Resume within the aggregate CAS. Do not first mutate World.Position alone while combat remains in the old scope.

Ordinary Damage and Respawn retain the exact immutable proposal/acknowledgement contract. `AfterCheckpoint = NewCombatPolicy.Hash(After)` and `MutationSha256 = NewCombatPolicy.Hash(mutation with { MutationSha256 = "" })`.

The concrete store must validate the full mutation and its own ledger, not merely trust that these hashes match. Return exact Committed acknowledgement only after publication; reject only if publication is known not to have happened. Exception, uncertain outcome or mismatched acknowledgement exposes no restored core and permits no automatic replay.

## Clock and life state

Logical clock = last durable ObservedAt + new monotonic elapsed milliseconds. Wall-clock or client timestamp is never used. Offline/uncommitted idle progress is not credited. Existing HP and death timers are not reset, and a saved corpse cannot issue a second death receipt on reopen. Respawn changes life generation once after the remaining logical interval. The ten-year logical bound is explicit NEW policy.

The restored combat snapshot, not a newly loaded population's default Alive=true/Generation1, controls health/life. Health replication must bind instance/map epoch/combat revision/checkpoint/registry and carry saved generations. Rendered health data never authorizes quest credit.

## Accepted movement versus interpolation

`UpdateOwner` accepts strictly higher movement-command revision.
`RefreshOwnerPose` accepts exactly the established revision, so the Host can update later interpolation poses within one accepted command. Both are trusted server methods and reject null/foreign handles, wrong map/epoch, invalid coordinates and closed/faulted/reentrant states. The wire AttackIntent still supplies no coordinates or alive/damage/kill flag.

## Required remaining acceptance

This component has executable pure and separate-process fake-journal fixture tests. Actual combinedaggregate disk recovery, native geometry, Host session integration, client rendering and Godot combat acceptance belong to their corresponding adapters. Passing these tests does not mean1202 rewards, Windows or full gameplay are complete.
