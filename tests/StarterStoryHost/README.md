# Starter story production host acceptance

This suite exercises the real authenticated production loopback TCP server. Accounts and passwords are randomly generated in private temporary state and removed after the run. Every normal actor is created through AdventureOp.Create. Every happy-path NPC contact is reached using AdventureMovementOp.Move and the production background scheduler; no actor import, teleport, direct movement tick or synthetic server reply is used.

Coverage includes explicit NEW enable versus Unknown default; constructor dependencies; selected ownership; exact NPC source identity and source dialogue including empty arrays; explicit 261→262→263 acceptance/completion; exact persisted EXP30/cash50/one item with level1 and potential0 retained; equipment at source slot2 and current condition7000; inventory equipment away from NPC; purpose-separated opaque tokens; expiry/close/movement/leave/logout/replacement; strict authority-injection rejection; request payload conflict and current-state cache replay; real pre-replacement save failures before acceptance/equipment and each of the three rewards; dirty shared NPC/movement save gates; and cold host reopen with real login.

The small negative-only HP/combat gate controls are applied under the production host gate through BeforeHandle(Ping), restored before any success, and never used to create a rewarded actor. Save failures use the existing real BusinessStore.BeforeReplace and Npc.BeforeSave hooks. The bounded TimeProvider advances monotonic time, but only the actual production scheduler changes position.

Build only while holding the shared compiler lease:

```sh
DOTNET build tests/StarterStoryHost/StarterStoryHost.Tests.csproj -m:1 --disable-build-servers /p:UseSharedCompilation=false
```

Run with the existing verified modern-business Lua shared library on LD_LIBRARY_PATH:

```sh
DOTNET tests/StarterStoryHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll REPOSITORY_ROOT VERIFIED_MAPS FRESH_REPORT_DIRECTORY
```

No original GS executable or old Lua parser is executed. The report records actual assertion and production-movement counts. Test credentials and private store files are not part of the report.
