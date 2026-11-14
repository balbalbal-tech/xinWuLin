# NEW ordinary-directory travel-result v1 (default off)

This is a NEW connection-scoped request/result protocol, not reconstructed original GS behavior. It is intended only for the ordinary character-directory manual/all31 profile with real ordinary player-life identity. Field/native/non-manual all31, generic talk, source-contract and default1267 modes are excluded. No deployment is enabled by this change.

## User and wire contract

The explicit C# launch option on both ends is `--new-travel-result NEW-ordinary-travel-result-v1`. Defaults send no new Join fields. Strict old-server JSON means opt-in cannot be probed implicitly or silently downgraded. An exact agreement is necessary; ordinary Join success alone is insufficient.

Request/result use opcodes 63077/63078, absent in the exact 308-source Shared inventory at baseline 59603fbf. Every wire property is JsonRequired, including valid-zero TeleportPointId and nullable Destination. Duplicate property names are rejected. The tuple includes negotiated connection scope, character/connection/catalog/population/registry, source map/runtime/epoch/instance/life/revision and the exact portal/target identity. The server independently verifies actual current data; caller coordinates are not an authorization source.

Client SendUnconfirmed is different from server OutcomeUnknown. Exact NotCommitted or Committed can resolve SendUnconfirmed. Server OutcomeUnknown may only be refined to Committed by exact receipt evidence, never changed to NotCommitted. Conflicting terminal results fail closed while retaining previously known facts. Committed confirms target persistence, not fresh roster, movement permission, NPC identity or the next route segment. Position and new roster retain their original authority.

IDs remain monotonic within one transport across map/life changes. Duplicate requests are checked against the connection ledger before current health/owner gates; same ID/different tuple faults, old/evicted IDs cannot run again. No cross-connection exactly-once promise, retry or post-dispatch cancellation exists. Clearing or retiring UI observation does not cancel a server action.

## Real consumer integration

Server ordinary constructor uses the existing exact journal object. A typed observer captures it before Genesis/Resume and only accepts its first exact EntryCommitReceipt, including owner, complete target stored position, expected initialization kind, runtime map and exact committed ACK digests. Older source-position saves and subsequent normal combat commits do not qualify. Constructor or later entry/response failure does not erase committed evidence.

Before the original possible mutation, the Host marks outcome unknown. An uncertainty final-save guard prevents overwriting target data with speculative old current after failure. In legacy-off mode this guard remains false and old calls remain unchanged. A negotiated unknown result ends Serve before another read, including both main-loop and roster-drain replay paths; a send/entry exception also leaves the connection. The ledger alone does not independently guarantee this policy. The socket-owning Lobby call cannot issue another gameplay Join on the same transport after Serve exits.

The opt-in client retires only the captured local automatic task continuation once it dispatches this travel. It does not cancel the issued travel/walk or erase task records. Legacy narrow automatic navigation remains unchanged when off. A committed result never triggers another navigation action; subsequent actions remain explicit.

## Verification and limits

Server: actual full Online C# type graph, including real Program and Host/session consumers, compiled with `/checked+`; source pins include published Patrol changes. External API references are pinned but are not all rebuilt. WarningsAsErrors was not enabled; the existing unused test-hook CS0649 warning and CS9236 informational binding diagnostic are retained. This is not a full runnable/resource-complete SDK build.

Pure server checks exercise actual codec/ledger input shape, missing valid-zero property rejection, duplicate JSON keys, exact replay/conflict, high-watermark eviction, unknown persistence, result shape and default Join omission. They instantiate no journal and call no Store/Host/Auth path. Source review, not a simulated persistence test, supports the actual receipt/constructor/cleanup wiring.

Client verification is recorded separately in the companion result. No Godot/native UI, actual network, filesystem durability, server entry chain, reconnect or failure-injection acceptance was run. Keep feature default-off pending separately authorized real end-to-end acceptance. Missing resources were not fetched and no launch script was executed.

Final server replay-guard verification: 2026-11-14T08:42:08.677218Z, 896 true source inputs, 10.52 seconds, exit 0; source hashes unchanged and process group empty. This supersedes the earlier final compile for Host coverage. Both replay paths now send one observed result and throw before scheduling/performing the next read if that same result is OutcomeUnknown. Committed and NotCommitted replay behavior is unchanged.

Latest integration: 900 actual Online compilation inputs including published RestB15 and Patrol, final Travel overlay, actual Program, /checked+. At 2026-11-14T08:51:17.879804Z compiler exit 0 in 11.05 seconds, all hashes unchanged and process group empty. Existing warning/info remain, no executable run. Fresh before identities for all 15 production paths match main 999744aa360ba780d5395a7ce742c4777c9b96f5. Client full-type result and limitations are in the client companion. Root launch is opt-in through -TravelResult; static parameter inspection only, no PowerShell execution.
