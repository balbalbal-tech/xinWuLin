# Current-source equipment return regression

Run from the repository root with .NET 8:

```sh
mkdir -p /tmp/xinwulin-dotnet-runtime
chmod 700 /tmp/xinwulin-dotnet-runtime
DOTNET_CLI_HOME=/tmp/xinwulin-dotnet-cli XDG_RUNTIME_DIR=/tmp/xinwulin-dotnet-runtime DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 dotnet run --project tests/TrainingEquipmentReturnCurrent/TrainingEquipmentReturnCurrent.csproj
```

The explicit `XDG_RUNTIME_DIR` is needed in this cloud container because the installed .NET 8 runtime creates a named mutex during first-run initialization and the default user home is not writable here.

This .NET console harness compiles the current shared protocol project and links the current production equipment client state, inventory read state, inventory entry policy, and root readout sources. It exercises settled and pending states, prepare/confirm gating (including rejection of a second confirm while the first is pending), unknown result behavior, a late commit receipt, normal close, the return-to-inventory composition, and a fresh owner-fenced inventory read/reply. It also checks that an unknown result cannot start that return/refresh path and that only a new authenticated session resets the session lock.

The return composition mirrors the Main callback sequence (`CloseTrainingEquipment(); OpenInventory();`) and runs the actual linked State `Close`, Inventory `Activate`, `Refresh`, and `Receive` methods. The Godot `New_ConfiguredWorldMain` itself is not instantiated here; its guard and routing remain source-reviewed. No Host, database, disk persistence, live transport, or in-game flow is exercised. This is a client component runtime regression, not game acceptance or full Main end-to-end validation.

The prior fixed-assembly test under `tests/TrainingInventoryReturn` remains untouched. This project uses `ProjectReference` to the current shared source project and does not manufacture or pin an absent DLL.
