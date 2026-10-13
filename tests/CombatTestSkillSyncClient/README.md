# NEW independent skill client acceptance

This overlay uses the NEW 2705/2706/2707 compact dynamic skill stream. Static catalogue definitions do not grant learned or execution authority. No SDK was run by this worker; the coordinator owns builds and recorded execution outcomes.

## Pure checks

Run the project with `-p:SourceRoot=<absolute merged tree>`. The shared project, generated static catalogue, production buffer, strict independent envelope and actual SkillBook are linked from that tree. Assertions cover snapshot/local join, all 1245 definitions, unchanged collection identity, upgrade/deletion deltas, atomic hash/base/owner rejection, resynchronization, identity clearing, shortcut retention during suspension, new gate sequence at the same skill revision, late snapshot without a cast gate, and malformed/oversized strict JSON envelopes.

## Real Host + Godot integration

Scene: `res://QA/CombatTestSkillSyncLiveProbe.tscn`
Environment: `COMBAT_TEST_SKILL_SYNC_LIVE_OUTPUT=<fresh output directory>`
Godot user arguments: `--business-port <test Host port>`
Host: the existing combat-test-enabled test Host configuration, with normal registration and unseeded adventure creation enabled. Assets/native readiness requirements are unchanged.

The scene authenticates/creates/selects through production controller callbacks, approaches the real NPC, sends level-60 / learn-all-skills / travel-out / travel-return, binds the real UI-owned skill book, and verifies the stream session plus shortcut survives both maps. It records initial query/snapshot count, one learn-all Changed, zero nonzero page requests, both old-world gate closures, new-world UI gate sampling, and owner retirement after leaving. The result explicitly identifies this as controller/UI integration, not physical pointer evidence. It does not assert that a cast succeeds without selecting a valid target.

## Retirement audit

- `RetireAdventureMovement` defaults `preserveCombatSkills=false`; its call sites for invalid/null adventure, changed generation and general `RetireAdventure` destroy cache/shortcuts.
- `RetireAdventure` is called by connection retirement, authentication selection changes, leave, logout and tree exit. Connection/auth generations are included in the independent pending owner and cache owner.
- Only an authenticated matched Saved `travel-out`/`travel-return` command reply calls `RetireAdventureMovement(preserveCombatSkills:true)`. That first discards world/targets/visuals and accepted movement session, then retains matching independent owner data and local bindings while suspending gates.
- World policy disable calls `RetireCombatTest()` without preserve and destroys state.
- Independent packets are admitted before map geometry suppression but still require current connection/auth/selected character generation and matching request or accepted stream session. Late snapshot data cannot assign an accepted movement session or provide cast gates.
- `FindCombatTestLearnedSkill` still requires the current accepted movement session. `CanCastCombatTestSkill` retains existing map epoch, view epoch, world/native readiness, position/save, target and resource checks.

## Compatibility and bounds

Default production client negotiates the independent stream before any 2700/2701/2702 dispatch. World polls remain 500 ms; page > 0 is disallowed in the independent mode. The explicit `CombatTestLegacySkillSync` fixture mode retains the original 50 ms bounded page assembly. Existing synthetic Npc/SkillBridge/Recovery/Items fixtures share `ProbeOwner`, which explicitly selects legacy; direct SkillBook/OriginalSkillForm tests are unchanged.

Query pending is separate from command pending. Catalogue/protocol mismatch fails closed and never silently enters legacy. Explicit transient save-pending replies preserve the buffer, suspend casting, and permit at most three retries with 1-second delays. A stream gap permits one full resync per recovery episode; successful recovery resets that allowance with a 1-second cooldown. Unchanged does not rebuild the learned collection or 1245 UI rows. World gate sequence is independent of skill revision.
