# Current-source training equipment return and inventory Host/TCP regression

Run from the repository root with .NET 8 and a fresh absolute fixture directory:

```sh
mkdir -p /tmp/xinwulin-dotnet-runtime
chmod 700 /tmp/xinwulin-dotnet-runtime
DOTNET_CLI_HOME=/tmp/xinwulin-dotnet-cli XDG_RUNTIME_DIR=/tmp/xinwulin-dotnet-runtime DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 /workspace/.dotnet/dotnet run --project tests/TrainingEquipmentReturnHostTcpCurrent/TrainingEquipmentReturnHostTcpCurrent.csproj -- /tmp/training-equipment-return-host-tcp-run
```

This isolated current-source fixture joins the schema22 ordinary lobby and configured World Host over loopback TCP, confirms the pinned training weapon Equip action, then issues a fresh inventory-read request over the same socket and owner scope. The read is decoded by the current production client inventory state and must report the same character/connection/map/epoch, Store revision, aggregate digest, and inventory digest as the Host's confirmed equipment receipt. It also sends a deliberately future-world-revision read to verify the Host returns a scoped rejection, then verifies a second client read-state can consume that rejection without presenting a snapshot.

The `CloseTrainingEquipment(); OpenInventory();` UI callback is not instantiated by this console fixture. The ordering is represented by a fresh read after a confirmed action, while the separate `TrainingEquipmentReturnCurrent` component test executes production equipment/read state methods and verifies unknown-result return lock. This fixture does not run Godot, production `New_ConfiguredWorldMain`, Store fault injection, packet loss, or normal-user inventory-read failure. The deliberately rejected future revision is protocol rejection coverage, not a claim that a healthy UI owner normally produces that revision.

Run in a fresh fixture directory. The Host starts with explicit inventory-read negotiation enabled; this does not change normal/default launch settings. Existing Host/TCP and component regression files are untouched.
