# Fresh schema17 read session factory

Trusted server composition only, not account authentication. This independent factory requires explicit source-sex creation policy and provides Create/Open/Describe/Query/Dispose. It deliberately does not implement the existing playable character factory interface (no explicit Sex input and exposes runnable WorldSave). No lobby/default route, opcode, MapJoin, runtime owner, task admission or reward is registered.

Inputs use actual pinned policy, registry, reviewed deployments and original261–265 table bytes. Table bytes are copied and validated before creating a directory; later caller mutation cannot change the factory. Open never creates missing directories, Create never replaces existing roots, and all paths must be absolute. The actual Store supplies exclusive lease, strict schema/identity checks and durable cold reopen. Session callers cannot access the Store or acquire an AggregateLease. A single gate serializes reads with disposal; closed sessions cannot return a descriptor or read reply. Root descriptors are identity facts, not bearer authorization.

Tests compile actual Store/Core and all changed Online sources against previously verified remaining Host DLL dependencies. They create male/female roots, verify source-sex reads, exclusive sessions, fresh-only creation, absent-directory noncreation, real close/cold-open identical results, rejected wrong creation identity, foreign-root requests and close revocation. No old save is imported or modified. Fixed base3f340908e includes17 and NPC e70; later NPC1267/1268 fixes are not silently introduced during validation.

Run under unchanged shared runtime lock and120s/1024MiB group/768MiB process guard:
`dotnet run --project tests/GsFreshReadSession/Test.csproj -p:HostAssemblyDirectory=<verified-host-output> -p:UseSharedCompilation=false -p:BuildInParallel=false -- <repo> <fresh-test-dir> <maps>`

Full Host/Client tests are not run. Original GS hook remains unproved; the exposed query still reports all task capabilities disabled. The future authenticated directory/selection protocol must bind explicit Sex creation and ownership separately; this local session is not that protocol.

Recorded result:27 checks passed;11.54s, group peak440620KiB/process250636KiB, exit0, no guard trigger. All changed source compiled in the actual component run. This is a local durable Store composition and cold-open lifecycle test, not authenticated network acceptance.
