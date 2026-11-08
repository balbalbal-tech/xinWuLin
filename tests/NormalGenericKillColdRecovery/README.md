# Actual normal Kill cold recovery

Run after `NormalGenericKillWireSmoke` has completed successfully and exited.
This console regression uses real Store APIs to open the resulting **existing
isolated career2 fixture**, twice, verifying source1204/1205 completion, three
unique post-accept deaths, unique70/200 reward receipts and total270 experience.
The second open must preserve root/revision/character/receipt identities.

It does not create a missing root, start Host, manually read authentication tokens,
repair/migrate data or issue task mutations. Never point it at a user's save.
No crash-injection or full Godot Main acceptance is claimed.

The project deliberately requires `VerifiedHostAssemblyDirectory` and does not
rebuild Host. Verify that DLL output matches the source/config under test first.
Example with the existing bounded runner:

    python3 tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768 --log <build.log> -- dotnet build tests/NormalGenericKillColdRecovery -c Release -m:1 -nodeReuse:false /p:UseSharedCompilation=false /p:VerifiedHostAssemblyDirectory=<matching-host-output>
    python3 tests/qa/active-click-current/run_bounded.py --timeout 180 --total-mib 1024 --process-mib 768 --log <run.log> -- dotnet tests/NormalGenericKillColdRecovery/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll <repository> <completed-TCP-fixture>/career2 <repository>/client/assets/maps

Stop on a guard failure. The21 checks supplement the existing TCP suite; they do
not substitute invented progress, HP, deaths, capabilities or receipts.
