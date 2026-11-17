# Current training equipment Host/TCP regression

Run from the repository root with .NET 8 and a fresh absolute fixture directory:

```sh
dotnet run --project tests/TrainingEquipmentHostTcpCurrent/TrainingEquipmentHostTcpCurrent.csproj -- /tmp/training-equipment-host-tcp-run
```

This isolated fixture creates a new schema22 Career3 directory, joins the current ordinary lobby and configured World Host over loopback TCP, uses the current Map25 navigation and pinned training NPC, and sends the real training equipment protocol requests through the Host. It checks Read, Claim Prepare/Confirm, Equip Prepare/Confirm, and exact duplicate Confirm replays. Duplicate requests must be rejected while the persisted root revision and operation receipt remain unchanged.

This does not exercise the Godot client or UI. The server's existing `IQuestStoreFaultInjector` can fault the real Store in Store-level tests, but the Host's directory/factory composition has no supported fault-injection path; this fixture therefore does not claim to test an `outcome_unknown` response over TCP. Component-level coverage of client unknown-result lock and return/refresh remains in `TrainingEquipmentReturnCurrent`.
