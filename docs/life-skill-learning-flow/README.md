# Fresh ordinary family1 learning and original-list acceptance

## Scope and source boundary

This test-only delta closes the previously synthetic-only life-list acceptance
for the existing ordinary family1 producer. It does not add a production rule,
NPC contact grant, source mapping, skill namespace, imported actor or test seed.
The production baseline is published commit
`e921b5756b3ece7de53b45396c004fe12f86dbda`.

The existing admitted route is:

1. Actual registration and ordinary character creation through `BusinessMain`.
   `BusinessStore.Adventure.CreateAdventurePlayer` starts with no life skill and
   no `AuthorizedBusinessNpcs` grant.
2. Ordinary F5 recipe preview is available, but the retained original life tab
   must show `未学习`. Reading/previewing does not learn family1.
3. Actual recipe1 Start causes `OrdinaryCraftingService.Start` to atomically save
   `LifeSkill(1,1,1,0)`, crafting adoption, two reserved stamina and a pending
   receipt. This is the existing authorized **NEW** ordinary adoption rule; the
   original compose/recipe tables establish the names and relationship, not the
   adoption method.
4. Production saved actor and crafting snapshots reach `BusinessMain` without
   fixture synthesis. Its existing fresh/saved crafting-adoption gate admits
   exactly row `LifeSkillJournal_1`, level1/maximum1, in the retained source UI.
5. The production timer makes one actual product; selecting family1 returns to
   recipe controls. Repeated tabs, close/reopen, character retirement and logout
   exercise the ordinary controller and source list.
6. Both the host and Godot process exit. The runner reads the actual disk save,
   starts a new host and a new client, logs in by password and confirms the same
   list, skill, adoption receipt, stamina, item identity, inventory and tasks.

Skill3 is deliberately not counted. Its existing source script requires level20;
`BusinessServer.NpcOpen` additionally requires the explicit LiFengShou contact
capability and exact GS100/1607/2970. The existing BusinessHost source-learning
scenario uses an explicitly imported isolated level20 actor. New ordinary actors
have no such capability. This suite neither imports that fixture nor extends its
meaning to ordinary gameplay. No original GS executable, stopped NPC16 or Lua4
branch is used.

## Runnable acceptance

After the shared heavy/display lease is granted, use the existing authorized
native cloud terminal (it already owns the display environment):

```
bash scripts/check-life-skill-learning-live.sh /absolute/new/report/directory --lease-granted
```

The script uses the already verified workspace .NET/Godot/Lua toolchain, builds
only BusinessHost and the client, checks original CRLF/blob/category/resource
closure, then tests fresh male and female accounts. Each gender uses two new
host/client process pairs: learn and cold relog. No `DISPLAY` or Xauthority is
injected and no display server is created.

The individual runner supports `--tools`, `--output`, `--female` and
`--lease-granted`; it refuses missing display/lease, a reused output path or an
unexpected native-library hash. It preserves first failures in report/log files.
Random local QA passwords only enter child process environments and the real
login UI; the private temporary account/save directory is removed afterward.
Reports exclude passwords and account authentication records.

## Deliverables and evidence

- `client/QA/BusinessMain.LifeSkillLearningLive.cs`: assertions against the real
  controller's observed state and actual mouse/keyboard UI path; no authority
  setter, reply injection, direct service call or player-save mutation.
- `client/QA/LifeSkillLearningLiveAcceptance.cs` and `.tscn`: opt-in QA scene.
- `client/QA/run_life_skill_learning_live.py`: host process lifecycle, read-only
  disk audit, same-binary checks, strict log gate, fresh isolated credentials.
- `scripts/check-life-skill-learning-live.sh`: bounded builds and male/female
  acceptance entry.
- Per-run `learn-report.json`, `cold-report.json`, `harness-report.json`, rendered
  screenshots and strict host/client logs. These are current results only;
  inherited historical verification directories are not rerun or recounted.

The cold check is a clean full process restart after an acknowledged durable
completed craft and logout. It is not a power-loss, crash-consistency, unknown
skill, mastery, forgetting or ordinary skill3 learning test. Historical fixture
checks remain separately described in their existing reports.

## Final validation (2026-10-08)

Passed on the final code and identical binaries across both genders. Each fresh
male/female journey passed 50 learning/UI checks, 37 cold-relog/UI checks and 32
runner/disk/identity checks. All four clients and all four hosts exited0. The
client and host builds passed with zero warnings/errors. The normal llvmpipe
V-Sync warning remains; the strict engine/test error gate was clean.

Detailed scope, final source/binary identities and preserved attempt outcomes
are recorded in the accompanying `VALIDATION.json`. Raw account saves and logs
are excluded from this public test/docs delta. Both saved state and rendered list were inspected. Production
and all original source/resource bytes remain unchanged. Source-only review fixed
two test waits before the first build: wait for the corresponding actor revision
following crafting Changed, and for all normal Start input preconditions.

The earlier r1 passed before the explicit no-stale-title assertion was added. A
visual concern was resolved by reopening the exact individual screenshot: no
stale empty title existed. The extra assertion remains regression coverage. r2's
client ended early before scene loading without an engine error; its older runner
did not preserve numeric exit. That unsuccessful attempt is retained, its cause
is unproven, and final r3 uses the same client binary with recorded zero exits.
The reusable build entry disables shared compilation to avoid leaving compiler
servers; test child cleanup is bounded and precedes temporary-save deletion.
The final wrapper was syntax-checked after this build-process-only change; the
underlying builds and final Python runner were exercised separately.

Python syntax, shell syntax, missing-lease refusal and original exact-source /
resource-closure checks also pass. No additional host/model historical suites were
rerun or counted.
