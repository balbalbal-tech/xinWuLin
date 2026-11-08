# Explicit schema18 service restoration

This component compiles the actual Store/Core, Directory, WorldSave, CombatSession,
MapEntry and contact service sources. Other dependencies are the verified formal
Host assemblies. It is not a full Host/Client build or a new network protocol.

The fresh fixture uses actual career3 creation, original1207 and manual upgrades,
native timed navigation and original1267 page acknowledgements. It closes the old
gameplay owner and reopens via Directory selection and a new actual MapJournal.
The service must reject implicit restoration and stale root CAS, then explicitly
append an owner binding without changing business history, XP, level or equipment.
The restored Active task must visit the original landmark and submit at its real
NPC, pay650 once, and preserve the complete history through another cold open.

`Restore` is server-composition-only; no v6 opcode calls it. No default entry,
movement endpoint, automatic resume, schema migration or equipment action is
introduced. Failed persistence remains subject to the existing Store fault rules;
this slice does not add retries or claim network unknown-outcome recovery.

Run under the existing runtime.lock and120s/1024MiB aggregate/768MiB process guard:
`dotnet run --project tests/RebindGuideServiceRestore/Test.csproj -p:HostAssemblyDirectory=<verified DLL directory> -- <repo> <new fresh root>`
