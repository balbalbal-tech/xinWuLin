# Explicit NEW quest1203 replacement test

**This does not restore the original escort/uphill/fight story.** The source Guide2 is landmark2 in source map1, not a separate map2 or the NEW travel-guide NPC. This optional profile substitutes a server-validated location confirmation, with a prominent first-screen warning and a separate explicit confirmation button. Merely arriving, opening UI, or sending original opcode363 does not complete it.

## Existing launcher, separate fresh profile

Server, from repository root:

```powershell
.\scripts\Start-ConfiguredWorld.ps1 -Target Server -Guide1203
```

After it listens, start client in a second window:

```powershell
.\scripts\Start-ConfiguredWorld.ps1 -Target Client -Guide1203
```

This switch implies the existing combat1202 and quest1201 prerequisites but selects a separate schema2 save, runtime/saves-new-world-guide1203-v1, and guide1203.access-token. If customized, use identical port/save arguments on both sides. Source map1 only; NativeOnly and other start maps are rejected. No old save is imported, reset or migrated. Default31-map readonly, -Quest1201 and -Combat1202 keep their original separate modes, saves and tokens.

## Temporary sequence and boundaries

Complete actual1201 and1202 first, producing the real same-aggregate270-XP ledger. Accept source1203 from NPC13420. After walking to the original Guide2 point, use the clearly NEW exploration entry. It requests a server prompt only. Confirm the separate10-second one-use capability explicitly; source map/epoch/world/quest ownership and range are rechecked. Cancel, movement, expiry, reconnect and stale tokens do not complete exploration. Finally submit at original NPC13548; the650 reward and completion are committed together, with total experience read-only derived as920.

Original QUEST_NAME/TRACE are shown as source text; missing QUEST_DESC is not invented. Source TRACE's escort/combat wording is not evidence that this replacement performs those events. The original GS363 completion producer remains unrecovered. All fixed combat rules and offline/respawn limitations from the combat1202 profile remain explicit NEW differences.

Background Guide Read/Cancel do not stop movement, persist intermediate world poses, or retire unrelated NPC/1201/1202 capabilities. Only explicit Open/Confirm may stop movement, synchronize the final trusted pose and execute strict store checks. The original unconditional path.Clear and attempted intermediate-pose fix are retained as failed evidence.

## Acceptance

Actual Linux headless normal-input run20261026T201945Z passed6932 fresh +5 restarted checks,151 native-navigation mouse routes, actual1201/1202 prerequisites, explicit NEW Guide2 confirmation,650 submit/920 total, and a real server restart with unchanged public events and no new reward. First-screen warning, confirmation caption and clip visibility were checked as actual controls. See docs/new-world-quest1203-runtime-qa-20261026 and its portable verifier in tools.

Windows execution, Windows GPU pixels and original story recovery are NOT_RUN/not established. The local append-only budget remains4096 commits, shared by world/combat/quest writes; no automatic pruning or migration. Windows uses canonical local fixed NTFS and process-crash semantics only, not a power-loss guarantee.
