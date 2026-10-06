# Owned wanted world checks

Run from repository root with .NET 8:

```
dotnet build tests/WantedWorld/WantedWorld.Tests.csproj --disable-build-servers -m:1
dotnet tests/WantedWorld/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll .
```

The isolated world suite does not load any native GS executable or Lua library. It uses explicit test-only player imports and deterministic test RNG states. Production imports generate independent saved attack and probability streams; no player fixture is selected implicitly.

The checks cover durable positive int32 ID reservation before entity exposure, generation/owner fences, complete source creation provenance, authoritative map/raw-coordinate radius, server cooldown and online NPC cadence, no offline catch-up, real TTL expiry, downed-player persistence, pending death dispatch only once, companion entities and cleanup, actual experience and six explicit spirit counters, source failure versus staged-strike persistence, bounded monotonic source messages, client DTO vocabulary, and malformed-save rejection.

`results/report.json` records the focused passing run: 179 assertions on 2026-10-06. Timestamped build/run logs and provenance record the tested source and assembly hashes. The latest checks also cover shared lifecycle/world capacity reservations, another owner's protected companion ID range, bounded tombstone retirement, durable five-companion creation, a full reconnect grace interval without an intervening empty online-set poll, and actual serialized snapshots near both reserved and absolute 3 MiB section limits. Refused NPC ticks must preserve HP, RNG, schedule, all saved bytes, and previously admitted death capacity. `../WantedWorldSourceHost` separately tests the protected original Lua source against the same real world module, including every death save boundary.

NEW policy boundaries remain explicit: provisional configurable combat attributes, owner-only attack/kill attribution, raw Euclidean radius, server cadence, persistent downed state, and a known next-level threshold that rejects encounters requiring unsupported level advancement. This module never supplies missing player state, mutates quest progress directly, or invents original death penalties, automatic resurrection, an experience curve, native trailing-argument semantics, or original GS parity.
