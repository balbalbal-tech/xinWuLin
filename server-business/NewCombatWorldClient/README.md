# NEW world client and durable intent outbox

This is a separately launched client for the explicit NEW local world service. It does not change actual All31/Host/Main gameplay, existing25/27 damage, account permissions or old saves. Its dependencies are the exact separately tested world/journal/process candidates; consult publication records before treating them as deployed. No network listener or external account integration is added.

## Intent survives the client

Every mutable action first publishes an immutable WorldRequest to a per-world outbox under an explicitly owned parent. The request keeps its ID and exact expected world, movement, target life/pose and combat versions. A local observed snapshot is stored alongside it for response correlation, but that snapshot's HP, coordinates and attributes are not transmitted to the service. Only the existing11 request is sent.

The manifest binds the outbox to NEW policy/profile, world/map/epoch, owner/target identity and levels. The path is new-world-client-outbox-v1-GUID, not the old arena/process outbox or any actual game directory. An exclusive cooperative lease and local gate serialize its one client. Completed IDs cannot be reused; another request cannot be prepared while one is pending. Header/request/ack records are canonical, hash-linked, create-new files. Pending files are never automatically promoted, discarded or repaired.

A matching Committed/Replay or verified rejection is acknowledged in a separate create-new record. For accepted replies the client checks the full stored command against the original observation, its before-state hash and the request's typed direction/attack. Historical receipt and current snapshot remain distinct. No HP subtraction is performed by the client, including on Replay. These are local correlation/consistency checks, not cryptographic authentication or proof against an arbitrary malicious service.

Pending/unavailable, broken pipes, invalid/uncorrelated replies, failed local recovery or uncertain acknowledgment publication keep the identity and block new actions. A successful current-state read or reconnection can refresh the display but cannot abandon the pending request. Retry uses the same ID. A failure after publishing an intent or ack may require rereading the whole outbox; it must not be interpreted as proof that no file or world commit exists.

## Explicit console entry

Build the client App with .NET8. Supply absolute paths to the trusted dotnet executable, the NEW world service App DLL, an already-created NEW world directory and an existing owned client parent:

    dotnet server-business/NewCombatWorldClient/app/bin/Debug/net8.0/NewCombatWorldClientApp.dll interactive /absolute/dotnet /absolute/world-service/App.dll /owned/new-world-journal-v1-GUID /owned/client-parent /owned/new-client-witness.json /owned/new-service-witness.json

The two witness files are create-new diagnostic outputs selected by the launcher. The service witness must be beneath the world's owned parent. The first output line is ready state. Commands are attack, left, right, forward, back, respawn, retry, read, reconnect and quit. The client and service use inherited pipes, and the service owns movement computation and time. This console is not the existing game UI.

The explicit test-exit-before-ack entry uses the same real client/service but exits97 after observing a real Committed response and before writing its ack. It is a fault-test mode, not ordinary operation. The test source then launches a second real client against the same files, requires the original pending ID, verifies writer-lock failure/read do not abandon it, obtains Replay without a second HP change, and admits a new attack only after ack and cooldown. Test source is not a pass result; use the actual attempt logs and intermediate disk copies.

## Boundaries

Storage has1024 requests,32 pending staging files and65536 bytes per record; these source guards are not full-capacity throughput verification. A damaged prefix fails closed, potentially blocking the client until externally diagnosed. There is no automatic deletion, cleanup, migration, forced pending cancellation or recovery to a fresh character. Source snapshots from the local service are not original attribute producers or account-authenticated character records.

Trusted local filesystem/cooperative ownership remains required. Directory/ReparsePoint checks are not all-special-file, hard-link or hostile replacement protection. Data flush plus no-overwrite rename is not directory fsync, power-loss reliability, distributed transactions or a trusted tail anchor. A valid-tail rollback is not detected. Pipe read bounds rely on the trusted service's bounded output, and caller-provided executable paths are an explicit trusted-launcher prerequisite. The client does not grant permission to run arbitrary downloaded executables.

No real-game Host, original skills, equipment, learned ranks, charge/cooldown domains, rewards, original movement/LOS, GUI/GPU/device or Windows acceptance follows from this isolated client. Test exit97 does not by itself prove an OS/power failure or clean teardown of every descendant service. Runtime SHA/MVID witnesses identify corresponding disk output and modules, not live-memory hashes or signatures.
