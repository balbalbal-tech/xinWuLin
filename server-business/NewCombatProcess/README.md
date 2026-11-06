# NEW local client and service process

This independently runnable .NET application separates the client from its child combat service using inherited stdin/stdout. The service creates no network listener, credential, account or persistent permission grant. It is a trusted local launcher with synthetic NEW actors, not the existing game's authentication or Host protocol. The original 25/27 gameplay and old saves are unchanged.

## Run

Use an existing directory that you own and reserve for this NEW experiment. Do not choose an existing game's data directory.

```
dotnet build server-business/NewCombatProcess/app/App.csproj
dotnet server-business/NewCombatProcess/app/bin/Debug/net8.0/App.dll client /absolute/path/to/new-owned-parent
```

Launch through dotnet, not the generated apphost executable. The client starts the same compiled application in service mode with redirected pipes. Commands:

```
new 1 1 0
a
read
b
open SCENARIO_GUID
retry
quit
```

New takes level A, level B (1..20) and an explicit uint probability seed. It creates a distinct synthetic scenario. Initial L1/L1 seed0 damage is20; seed23 is30 critical; seed12 is0 miss. The client never supplies HP, damage, hit chance or a logical timestamp. The service derives the explicitly NEW inputs and computes current-HP settlement through the published calculator/arena/journal chain. Repeating an identical creation identity observes its existing matching NEW scenario; it never resets damaged HP.

The service accepts attacks according to its own elapsed-time clock and the NEW750ms cooldown. Reopening conservatively starts elapsed time at the last accepted logical time, which can add another cooldown wait. It is not a production time service, a wall-clock persistence scheme or the original game's attack-speed system. The two actor buttons/commands are both deliberately available in this local two-character laboratory, not proof of a real account's control of both actors.

## Identity and restart behavior

The fixed parent scopes all service journal access. Requests use an explicit scenario GUID and expected arena/actor/target revisions; arbitrary file paths are not protocol fields. Strict canonical JSON lines have exact version/shape and byte bounds. The server alone mutates NEW combat state, and replies contain either a verified receipt/current snapshot or an explicit rejection/unavailable/unknown result.

The client first publishes its intent to an append-only NEW outbox, then sends that same identity. Unknown and unavailable outcomes retain the request and block unrelated work. A terminal matching response is separately acknowledged on disk. Both histories are retained. Closing the client without an acknowledgment does not generate a fresh request on restart: retry sends the original intent.

The NEW journal's read-only ReadReceipt API validates the whole committed prefix under its existing lock, captures the requested recomputed historical receipt, and returns current state from that same prefix. A service operation can make separate ReadReceipt, Attack and ReadReceipt calls; they are not covered by one shared lock across all three. The new service's cross-process interleavings have not been exhaustively tested, and the existing journal race tests do not prove that broader service behavior. The service can resolve a retry after its own restart without regenerating the original logical timestamp or advancing RNG again. The eight-input fingerprint, arithmetic and persisted combat-log format are unchanged by this query API. A lookup is not permission to act or import an original actor.

## Failure model and limits

This requires exclusively owned trusted local files and cooperative processes. GUIDs, checksums, source fingerprints and inherited pipes are not real-account authentication, an ACL, a signature or a distributed owner registry. Directory/ReparsePoint checks do not prove resistance to all special files, hard links or adversarial replacement. There is no network endpoint.

Files use CreateNew, data Flush(true), a same-directory no-overwrite move and readback. Directory-entry fsync, power-loss guarantees and external trusted head anchors are absent. Process exits/restarts can be tested; malicious deletion of a valid suffix or storage-controller loss is not covered. Corrupt, incompatible or incomplete data rejects rather than silently becoming a fresh character/outbox. No cleanup, record deletion, migration or automatic repair runs. A permanently damaged or interrupted setup may require a separate new parent or human diagnosis; the application never silently abandons an unresolved request.

One client outbox lease is held for the session. It retains at most1024 requests/acks, including read/open operations; each file is capped at40,000 bytes, with at most32 ignored pending staging files. Requests are limited to4096 bytes and replies to32768. The journal retains its existing1024-attack limit. No maximum-history throughput, production quota system or concurrent multi-machine filesystem behavior is claimed. A client request times out after5 seconds, terminates only its own child service, and retains the unresolved intent.

Reply correlation and outbox acknowledgment checks assume this trusted local child. They are structural/identity checks, not semantic authentication of arbitrary forged terminal replies.

The app includes explicit test-only process-exit modes used by the regression suite. They are never selected by the ordinary interactive mode or read from stored/received commands. Tests only use fresh fixture directories. The actual client-exit92 test is followed by the test-controller process reopening the same outbox and launching another service. It is not an end-to-end test of a second interactive CLI process typing retry. A separate inherited-pipe service is a real process boundary, but is not the screenshot's original client/server connection.

## Actual-game gates still unmet

All31 target identity/generation/revision, owner admission, pose and distance gates must be preserved in a future real adapter. They do not produce effective weapon/skill/monster stats. Unknown original values cannot be made zero, category enums cannot be cast across unrelated equipment domains, and the NEW factory is not a recovered original actor producer. Real integration still needs an authenticated owner/scene context, target lifecycle mapping and one authoritative HP/RNG/cost/reward transaction in the actual service. This tool changes none of those existing paths.
