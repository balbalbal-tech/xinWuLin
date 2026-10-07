# Production city tutorial TCP suite

Passed995 assertions with857 real production movement ticks and16 movement
requests on2026-10-07. Uses actual loopback framing, random private credentials,
ordinary AdventureOp.Create, production host sessions, canonical server movement,
actual durable faults, disconnect/login and cold host reopen. It never imports or
teleports a rewarded actor. The one malformed cold-save case is an explicitly
negative-only copy of a normally produced private snapshot.

The suite covers the original three quests and male264→266→268→269→270→271→272,
exact ordered rewards, source item identity/quantity, explicit adoption and reward
receipts, saved-state replay rejection, unsupported follow-ups, and old default
five-NPC/three-task behavior. This is server/transport acceptance, not Godot.

Reproduce with the verified SDK/native environment and compiler lease:

```
DOTNET build tests/CityTourHost/CityTourHost.Tests.csproj -m:1 --disable-build-servers -p:UseSharedCompilation=false
DOTNET tests/CityTourHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll REPOSITORY_ROOT VERIFIED_MAPS FRESH_REPORT_DIRECTORY
```

The report directory must not exist. `tests/CityTour/run_checkpoint.py` wraps one
command with source/binary/exit evidence and loads the existing verified tools
configuration. Credentials and worlds stay in private temporary files, which the
suite removes; they are not packaged with results.
