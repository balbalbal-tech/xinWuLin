# Concrete NPC prefix integration

This test combines the already implemented public block, local-index, actual-root
index setup and heartbeat-entry APIs. It uses no reflection, fake object factory,
in-process network reply, worlddb input or original GS program.

The same actual root survives reservation, source index writes, source frame
gating and local-index reuse. A positive index deliberately stops at `0x5aa8be`;
its earlier stamp write remains. A later same-frame return does **not** certify
that the previous pending body ran. Local release does not reset the actor.
Only final pool disposal owns the backing-resource lifetime.

These are component integration checks, not a world tick, NPC template/spawn,
source identity allocation, authenticated game session or production benchmark.

From the repository root, using the installed .NET 8 SDK:

```sh
dotnet build tests/GsFoundation.NpcEntityPrefixIntegration/GsFoundation.NpcEntityPrefixIntegration.Tests.csproj -c Release -m:1
dotnet run --project tests/GsFoundation.NpcEntityPrefixIntegration/GsFoundation.NpcEntityPrefixIntegration.Tests.csproj -c Release --no-build
```
