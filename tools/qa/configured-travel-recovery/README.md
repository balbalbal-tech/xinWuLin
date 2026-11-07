# Committed portal travel with a lost reply

This isolated QA fixture exercises the actual configured-world Main and Host. It is not a product implementation or an original-server protocol claim.

The fixture seeds a new disposable native save on map 25 and uses production NEW guide portals with original map 25/map 8 assets and an empty synthetic population. A loopback proxy reads the first target State for map 8/epoch 12/revision 22, verifies that the exact position is already on disk, then discards that frame and closes both TCP directions. No target State was forwarded beforehand. It does not log join payloads or access tokens.

The first Host shuts down normally. A separate new Host process opens the same save without seeding it again. Native UI input clicks the actual reconnect button; the destination mounts with a new connection owner, without a repeated Travel. An explicit return portal is the second Travel. The expected sequence is25/11/21 → committed8/12/22 with its reply lost → manually reconnected8/13/23 → explicitly returned25/14/24. Old world, actor and portal controls must retire. The map 25 minimap must not survive as a stale image on map 8 when that fixture lacks map 8 minimap art.

## Inputs and use

Use an already built current client with matching complete Debug outputs, the original map 25/map 8 assets, and a complete compatible Host/Shared output directory. Required tools are .NET 8, Godot 4.6.3 Mono and Python 3. This test must run alone under the project's existing resource guard and shared runtime lock. Keep the2 GiB free-disk reserve and the existing scene memory/time limits; do not disable guards to make a failed attempt pass.

Build the controller with dotnet build PointWalkHost.csproj -p:HostBin=/absolute/complete/Host/output. Supply that complete Host directory again at runtime; the controller resolves its dependencies there.

Run python3 run.py --client-project /absolute/client --host-bin /absolute/complete/Host/output --controller /absolute/controller/bin/Debug/net8.0/PointWalkHost.dll --output /absolute/fresh-attempt --godot /absolute/Godot-Mono --dotnet /absolute/dotnet.

The output directory must not exist. Never use a player's existing save as output. All generated saves, tokens, HOME/XDG/temp data and evidence stay inside that fresh directory. Both listeners bind 127.0.0.1 on ephemeral ports. The runner has a 65-second work deadline and bounded cleanup; preserve any failed attempt before a separately justified new attempt.

## Evidence and limits

Success requires MAIN-RECOVERY-RESULT.json and PERSISTED-RECOVERY-RESULT.json. Transport evidence must show exactly one dropped already-committed State, two connections and one explicit Travel on each connection. cold-before.json, host-phase-2-loaded.json and cold-host-ready.json prove the cold save position and distinct Host processes. Executed runner/proxy/driver snapshots are retained.

Exactly one expected connection-loss WARNING is permitted only after the committed-drop evidence exists. Every ERROR, InputRejected, other warning, proxy failure, missing assertion or timeout stops the attempt without client reload. The intentional final proxy termination is cleanup, not a simulated recovery event.

This proves manual recovery from a lost reply followed by a normal Host shutdown and cold new process. It does not prove automatic reconnection, process-crash durability, original historical portal links, all maps, arbitrary late-packet replay or recovery for other account/gameplay domains. No product gate, map-resource Hash/length validation or PDB workflow is added.
