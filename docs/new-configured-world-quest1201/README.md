# NEW worlddb quest 1201 execution profile

This is an explicitly NEW, isolated implementation of one source-bound quest, not recovered GS task execution or completion of every NPC task. The normal existing BAT/menu 26 remains the 31-map source-NPC-readonly world. Existing ordinary, Blade, and configured-world saves are not migrated or rewritten.

## Windows opt-in using the existing launcher

From the repository root, start the server in one PowerShell window:

```powershell
.\scripts\Start-ConfiguredWorld.ps1 -Target Server -Quest1201 -StartMap 1
```

After it reports listening on 127.0.0.1:9007, start the client in a second PowerShell window:

```powershell
.\scripts\Start-ConfiguredWorld.ps1 -Target Client -Quest1201
```

If the existing Godot .NET executable is not found automatically, the client launcher asks for its path. Both commands must use the same port/save directory overrides if customized.

The launcher uses a different fresh save and `quest1201.access-token`, and passes the same quest mode/policy to both sides. `-NativeOnly` and `-Quest1201` cannot be combined. Do not point this mode at an old save. If a profile or durability identity mismatch is reported, keep that directory unchanged and choose a new separate path; there is no automatic reset/import/migration.

Only local fixed NTFS paths are supported on Windows. UNC, mapped network paths and reparse points are refused. The Windows adapter is a process-crash contract, not a power-loss guarantee. Actual Windows execution remains NOT_RUN in cloud acceptance. Use a trusted existing parent directory; no new ACL/privacy guarantee is implied.

## Interaction

In source map 1, walk within 1.5 world units of 少林方丈玄慈 (spawn 13154). Select source quest 1201, 不平静的江湖, then accept in the separate TaskForm when the server enables the action. Walk to 少林俗家首座玄悲 (spawn 13420, prototype 1002), request condition dialogue 1201200 and confirm its actual page. Close, Escape, expiry, movement or navigation is not dialogue completion. Submit at the verifier only when the server enables Submit.

The one successful receipt grants 70 XP once. Restart reads the same aggregate; duplicated/replayed requests do not grant again. Other tasks and NPC functions remain source-readonly, not executable. Source placeholders and unavailable QUEST_DESC text are not invented or silently replaced. No level-up, repeat/cancel workflow, item reward, battle or other condition type is claimed.

## Explicit temporary limits

- New actor seed: level 1, career enum 1, sect 0, zero XP and empty inventory.
- Source eligibility sentinels, career bitmask and fixed reward interpretation are documented NEW choices, not proof of original GS rules.
- The append-only save has a maximum of 4096 commits. World-position saves consume that same budget. At the limit, further writes are refused. No automatic pruning or migration is implemented; this is not an unlimited normal-play save.
- A reported unknown commit outcome may already be durable. Do not automatically retry a grant; reopen/read the authoritative state first.
- Source/menu visibility is not task eligibility or completion authority. Only the authenticated, scoped server capability permits mutation.

## Verification boundaries

Component tests cover source identity, scope, nonce retirement, cancellation, CAS, once-only XP, Unicode-ordinal inventory keys and process-crash boundaries. Actual client/host runtime acceptance is recorded separately with exact final binary/source pins. Headless scene/control execution is not Windows GPU visual acceptance. The final actual run `20261026T180909Z` passed fresh and real-restart phases: 4,815 checks, 88 normal pointer movement routes, three durable task transitions, one 70-XP reward write and no re-award after restart. See `../new-world-quest1201-interaction-qa-20261026/` and the portable verifier under `tools/new-world-quest1201-interaction-qa-20261026`. Five preceding failed attempts are preserved with their causes rather than relabeled as passing.
