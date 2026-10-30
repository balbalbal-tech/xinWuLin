# Client adapter validation

- Exact two production client adapter/reducer sources: synthetic server reply suite49/49PASS,1.51s,peak197000KiB. Covers disabled/wrong paired gate, original7pages/650/source NPCs, readonly Inspect, wrong action and duplicate suppression, explicit each-page ACK, no automatic Visit/Submit, malformed immediate acceptance, skipped/source-altered/early-commit pages, stale display, pending Close/send failure/timeout, same-owner/null-context Bind uncertainty and deferred authenticated-owner capture, dead/unACKed owner, wrong NPC role,649XP instead of650, root CAS mismatch, transport and NPC generation retirement.
- Exact same production adapter + real loopback Host TCP bridge79/79PASS,87.77s,peak436520KiB. Completes real1204 dialogue and1205 combat (including natural death/revive), then original1206 seven pages via adapter, outside-radius/no-visit, actual committed arrival/one0XP visit, remote NPC rejection, original verifier650 once, local duplicate display suppression, same-listener completed reconnect/no new Submit.
- Both final builds:0 warnings/0 errors. The first synthetic run failed on the fixture's invalid nonhex nonce; fixture corrected to valid hex before final49. No product exception was swallowed.
- These counts are separate suites, not49+79unique gameplay scenarios. The TCP bridge is a non-rendering driver linking actual production client classes; it is **not** Godot/Main/UI or normal launcher evidence. Its Host startup is the explicit foundation factory/map1, not the normal named character directory.
- No Main/default entry was changed by this package. Full paired Main/default/normal fresh directory UI readiness remains a release gate, coordinated separately. Source files/API are frozen for the UI lane; production foundation remains held.

## TCP reproduction

Requires canonical map assets and paired server/Store foundation:

```sh
dotnet build tests/OrdinaryGuide1206ClientTcp/OrdinaryGuide1206ClientTcp.csproj -m:1 -nodeReuse:false -p:UseSharedCompilation=false
dotnet tests/OrdinaryGuide1206ClientTcp/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD" /absolute/path/to/nonexistent-fresh-root "$PWD/client/assets/maps"
```

No local recovery tooling is required by these test projects. Runtime locking/resource limits remain required in the shared recovery executor.
