# NEW map1 combat + quest1202 test profile

Actual Linux headless client/server acceptance passed in run20261026T191550Z: 6,840 checks across fresh and real-restart phases,114 ordinary mouse routes,12 accepted hits,3 deaths,30.013487-second observed server respawn, one200-XP reward and total270 retained after restart. Raw evidence and portable verification are under docs/new-world-combat-runtime-qa-20261026 and tools/new-world-combat-runtime-qa-20261026. Three failed earlier input probes are retained. This is not Windows or GPU-pixel acceptance. Default BAT/menu26 still uses the existing31-map readonly world; -Quest1201 retains its own separate profile. This additional switch never migrates old saves.

## Existing launcher, two windows

Server:

```powershell
.\scripts\Start-ConfiguredWorld.ps1 -Target Server -Combat1202
```

After the server reports listening, client:

```powershell
.\scripts\Start-ConfiguredWorld.ps1 -Target Client -Combat1202
```

Both use runtime/saves-new-world-combat1202-v1 and combat1202.access-token by default. Customize the same Port/SaveDirectory on both commands if needed. Never point at an ordinary/Blade/readonly/quest1201 save. The new combined schema refuses import/reset/migration. Source map1 is enforced; NativeOnly and other StartMap values are rejected. Existing Godot4.6.3 .NET is required, not automatically installed.

## Explicit limits

Only map1 is playable in this isolated combat mode, even though it reuses the31-map catalog/assets. Worldmap/guide must show the other maps as unavailable for this mode; portals are disabled. The ordinary31-map entry remains unchanged.

The bounded source roster is210 genuine map1 monsters of prototype1087. NPC/portal objects sharing the number1087 are not enemies. Models may remain the explicitly NEW Wulai placeholder. HP100, fixed25 damage,1.5 range,750ms cooldown and30-second respawn are NEW temporary rules, not original martial-art formulas, animations or balance.

Only the server commits HP/death/life generation and credits quest progress. Client attack packets identify a target; they do not supply damage, kill count or reward. All HP/death/quest/reward effects are saved together in one aggregate before acknowledgement. A failed or uncertain commit must not yield a success receipt.

Task1201 remains the genuine prerequisite flow within this new fresh aggregate. Task1202 uses source NPC13420, requires three server-confirmed prototype1087 deaths, and needs an explicit NPC-scoped Submit capability. Source Exp200/chance0 is evaluated under a clearly NEW fixed200 policy. Total experience is read-only derived from the same committed reward ledger (70+200=270); there is no second writable XP file. Viewing a source menu or a Ready phase does not grant rewards.

The append-only store has4096 commits maximum, shared by world movement saves, combat, respawn and quests. It refuses further writes at exhaustion; no automatic pruning or migration. Windows adapter permits canonical local fixed NTFS only and claims process-crash semantics, not power-loss durability. Windows and GPU execution remain NOT_RUN until separate actual evidence exists.
