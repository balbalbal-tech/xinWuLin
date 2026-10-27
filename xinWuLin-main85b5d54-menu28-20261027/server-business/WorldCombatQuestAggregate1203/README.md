# NEW quest1203 one-aggregate persistence

This separate fresh-only schema2 extends the frozen 1202 aggregate without editing it. Profile: `NEW-worlddb-quest1201-combat1202-guide1203-fresh-store-v2`. Old saves are not migrated or imported. This namespaced revision uses assembly CombatQuestAggregate1203 and namespace XinWuLin.NewWorldGuide1203.Aggregate, allowing the old1202 assembly and explicit1203 fresh profile to coexist in one Host. Frozen b083 and d916 packages are unchanged. No schema or gameplay semantics changed.

## Actual storage authority

One append-only aggregate CAS owns frozen1201 state, inventory/world, combat snapshot and logical clock, unique deaths,1202 progress/200XP receipt, and1203 progression/650XP receipt. TotalExperience has no setter and is derived from the committed1201 experience plus committed1202/1203 receipts:70+200+650=920. The immutable complete1202 receipt is validated by the existing aggregate decoder;1203 stores its exact SHA256. A GUID projection or client-reported quest completion never satisfies prerequisites.

All three actions use store-owned opaque authorization, tied to exact current store revision/hash, authenticated owner lease, connection generation, alive/world position and NPC observation. Prepare/open/arrival does not change persistent quest state. Confirm consumes the reference once, verifies a monotonic lifetime strictly less than10000ms and exact live fences, then commits one state transition. Cancel, replacement, movement, combat commits and owner rebind invalidate old capabilities. Host maps a separate random wire token to the opaque object; no constructor is public. Capability secrets are volatile and never persisted, so restart cannot replay them. Successful consumption is represented by the unique accepted quest instance, exploration event, or submission receipt in the same durable aggregate commit.

1. Accept: actual completed1202 receipt, original publisher13420/prototype1002/source binary-row SHA, map1 and3D distance<=1.5.
2. Explore: Active; Guide2 at(-34.79999923706055,0,-10.699999809265137),3D distance<=1.5. Explicit confirmation marks Ready. This is a NEW temporary rule, not recovered original剧情/战斗/Guide semantics.
3. Submit: Ready; original verifier13548/prototype1067/source binary-row SHA,3D distance<=1.5; immutable receipt650XP, Completed and derived920 all committed together.

Source row/config are retained intact and `audit_source.py` checks full canonical SHA, previous1202, level1/career mask2, Guide2, all hooks and exact sole Exp650 reward. Source chance0 is explicitly interpreted as a fixed reward only in this NEW policy. The original source cancelCost10/condition flags remain evidence; no repeat or cancellation gameplay was recovered. Existing fixed fresh1201 character genesis carries the eligible level/career; arbitrary character import is disallowed.4096 inventory key admission is NEW structural capacity, not recovered original bag capacity.

## Failures and boundaries

The inherited4096-commit/24MiB append-only budget and Linux file+directory fsync implementation remain. Unknown write outcomes fault the whole store; no new successful state/XP is acknowledged. Dispose/reopen determines whether old or new aggregate was durably published. No retry of consumed capability or second reward after recovery. Windows local fixedNTFS backend is process-crash-only; native Windows execution is NOT_RUN. No original GS/APK/Lua was executed.

Tests include inherited1202/core regressions and actual-disk1203 flows,expiry/movement/cancel/rebind/foreign owner/source generation/dead/3D range/replay and all7 fault points for each of Accept/Explore/Submit. Fixtures reach1201 through checked model transitions (not source page authority),1202 through real combat core-generated kills; geometry admits test hits. Independent reviewer separately owns actual source-page/session proof. Component build/fixture success is not production Host,engine or native Windows acceptance.

## API

`FreshCombatQuestStore : IGuideQuestAggregate` in `XinWuLin.NewWorldGuide1203.Aggregate`.

- `PrepareQuest1203Action(lease, expected, GuideAction.Accept|Explore|Submit, GuideWorldFence, TrustedGuideNpc?)`
- `ConfirmQuest1203(lease, expected, opaqueAuthorization, currentWorld, currentNpc?)`
- `CancelQuest1203(lease)`
- `Read().GuideQuest`, `Read().TotalExperience`

Host must serialize all calls under its authenticated session gate; currentWorld/NPC values are trusted server context, not RPC arguments. GuideWorldFence wraps actual store QuestWorldPosition including XYZ, connection generation and alive state. No caller-supplied after-state/reward/progress API exists.

## Namespaced revision verification

All seven .cs store files are byte-equal to b083 after only replacing namespace XinWuLin.NewWorldCombat.Persistence with XinWuLin.NewWorldGuide1203.Aggregate. `results/namespace-only-proof.json` records both sets of hashes. The project has a unique filename and explicit AssemblyName CombatQuestAggregate1203/RootNamespace; tests reference that project and use the new namespace.126 inherited and1203 tests reran PASS, build zero warnings/errors.

`results/production-coexist-build.log` and `results/coexist-run.log` prove both old1202 CombatQuestAggregate and new1203 CombatQuestAggregate1203 referenced and loaded in one executable with distinct public types and fresh profiles. `results/production-references.json` contains actual MSBuild evaluation of all seven transitive projects; all resolve inside the sparse production-layout directory, no development fallback selected. Smoke source is in coexist-proof (relative references intended for its position at layout/coexist). The first attempted run used a conventional bin path, then the actual inherited Directory.Build.props output path was located and executed successfully; this is not a second unverified build. Full production Host/Godot/Windows remain NOT_RUN in this component lane.
