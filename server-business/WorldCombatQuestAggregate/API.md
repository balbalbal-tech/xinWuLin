# Server-only API

Namespace `XinWuLin.NewWorldCombat.Persistence`.

`FreshCombatQuestStore.Create(absoluteDirectory, pinned1201Policy, initialTrustedWorld, verifiedRegistry, optionalTimeProvider)` is fresh-only. `Open(directory, policy, registry, optionalFaultInjector, optionalTimeProvider)` verifies the explicit profile/hash chain and recovers only canonical published commits. Never feed a client path or policy.

`BindAuthenticatedOwner(characterId)` returns an opaque owner lease and retires the previous one. All combined-combat methods use that lease; the Host must additionally bind actual connection/generation and serialize access under its gate.

- `Read()` returns `CombatQuestSnapshot`: store revision/aggregate hash, character/world/inventory,1201 QuestState, optional CombatSnapshot, KillQuest ledger, latest full combat mutation and read-only TotalExperience.
- `Quest1201View(lease)` implements existing `IQuestStateStore` over this same aggregate. The existing source-page/capability authority is still required; do not expose raw model operations on the wire.
- `UpdateWorld(lease, expected, trustedPosition)` CAS-publishes accepted server movement. Entering a new combat epoch uses CommitResume instead.
- `ActivateQuest1202(lease, expected, TrustedQuest1202Activation)` validates source hash, actual1201Completed, source NPC13420 generation/contact/world and NEW seed rules. Host must validate its authentic current NPC/session capability first; the DTO is not a client request.
- `CommitCombat(lease, expected, CombatMutation)` independently validates hashes, exact before state, source/damage/clock/death/respawn deltas and atomically records HP + unique consumption + up to three kills. It returns `CombatCommitResult` with exact journal acknowledgement only after durable publication.
- `CommitResume(lease, expected, trustedNewWorld, mutation)` permits only Resume with unchanged lives/HP/instance/clock, advancing world/combat epoch and global revision in one CAS. The core restore factory reads `LastCombatMutation` through a trusted journal reader and then commits this transition.
- `PrepareQuest1202Submit(lease, expected, sourceContact)` returns an opaque `Quest1202SubmitAuthorization`. Host stores it behind a separate random single-use network capability. It is not a JSON wire object.
- `SubmitQuest1202(lease, expected, authorization)` rechecks/consumes authorization, contact/Ready/three kills and publishes Completed + the one200XP reward receipt together.
- `CancelQuest1202Submit(lease)` retires pending submission authorization. Host invokes it on Close/Cancel/scope loss as well as retiring its wire token.

`KillQuest.RewardReceipt` contains operation/source/acceptance IDs, committed store revision, prior aggregate hash, predecessor checkpoint, credited death-ledger hash, original verifier/generation/world, count3, experience delta200 and receipt hash. Use the returned snapshot's current AggregateSha256/StoreRevision and TotalExperience when constructing a successful wire response. A snapshot is not itself a client-authorized transition.

Rejected operations throw before changing durable state. A `QuestStoreFaultedException` means outcome may already be durable; never send success or retry blindly. Dispose/reopen and read the actual state. A new capability cannot repeat a completed reward. No public setter exists for TotalExperience; it derives from committed1201 and1202 receipt contributions.

Recovery does not restore old owner/death/authorization object identities. Backend contracts differ: Linux file+directory fsync and Windows NTFS process-crash-only; no automatic cross-backend migration.
