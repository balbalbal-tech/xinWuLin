# Ordinary attack tooltip correction

The production ordinary-attack button said it had no original formula. That was too broad: `NewTrainingDamagePolicy.Capture` already calls `NewOrdinarySourceDamagePolicy.Resolve`, which uses recovered formula logic while explicitly retaining NEW actor inputs, probability seed and other bounded assumptions.

Only the existing `TooltipText` literal in `client/Business/New_ConfiguredWorldMain.BasicAttack.cs` changes:

> NEW普通攻击：先点击怪物选择并攻击。伤害采用已接入的部分来源公式，部分输入仍为NEW。此入口不提供技能学习或装备技能。

The button still dispatches `AttackAll31Monster(entity)`. All visibility, focus, modal, target-generation, pose and request gates, protocol and damage behavior are unchanged. The attack wire has no SkillId/SkillLevel; configuration availability is not a learned/equipped-skill entry. This change neither implements such an entry nor claims complete original attack math.

## Verification scope

`tests/ConfiguredBasicAttackTooltip/check.py` verifies that the production file differs from baseline 5f3100d4671c51baf77ef8ddb5b7acac71a180d7 by precisely this one literal and checks seven text/production-source contracts: button binding, unchanged dispatch, actual formula invocation, NEW input boundary and absence of skill identity on the wire. Published-snapshot comparison checks this exact file across the provided 314 non-quarantined heads, reading each unique blob once. Snapshot boundaries exclude later or unpublished changes.

Both static checks use the existing shared runtime lock and unchanged 120s/1024MiB group/768MiB process guard; their result receipts record the exact commands and outcomes. These are static checks, not C# compilation or UI execution. The existing SourceHudEntry13 and MapEntry6 tests require the actual compiled Client/Shared/protocol bundle. They were not run, no substitute was passed off as that bundle, and no UI, Client or Host acceptance test is claimed. The patch is intentionally limited to a factual tooltip correction plus its verification evidence.
