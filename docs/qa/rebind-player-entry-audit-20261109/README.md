# Player entry and owner boundary audit

This is a read-only source audit, not an additional execution or an end-to-end pass. The pinned files are listed in `source-pins.json`. No production entry, credential policy, port, save or protocol is changed.

## Actual ordinary entry

`client.bat` invokes `scripts/Start-ConfiguredWorld.ps1` with All31Combat, All31SourceMotion, ManualLevel and CharacterDirectory. The script explicitly launches `res://Business/Business.tscn` with `--configured-world-profile new-configured-world-v1`. BusinessMain routes this profile to NewConfiguredWorldMain. The project.godot Main.tscn default alone is therefore not evidence of the BAT entry.

New_ConfiguredWorldMain.Lobby.cs owns the existing GameConnection, local generation, receive generation and lobby lease. BeginLobby authenticates the directory. BeginLobbyGameplay consumes the exact named-lobby handoff into a NewConfiguredWorldJoinRequest. CompleteLobbyJoin accepts the character only after normal Join validators and world admission. RetireLobby disconnects the lease and clears the admitted character. The task journal is already reachable through SourceHud and requires the negotiated journal mode, admitted live character, connection and life generations, map epoch and receive lease. Its existing view renders the server row Reason; the reward-reason production change uses this route without granting a new capability.

## Separate supported server mode

BusinessEntry dispatches `--rebind-unified-host-config ABS_JSON` to NewRebindUnifiedHostLaunch. This is an explicit single-connection loopback TLS listener using supplied certificate files and an existing directory. It validates runtime identities and delegates to NewRebindUnifiedHostEntry. Roles-v2 is selected only by the matching roles identity. This mode neither replaces the BAT default nor creates accounts, certificates or saves.

The historical listener test covered actual RunAsync and a queued read-only root, but not execution of the complete BusinessEntry executable. Its 43 assertions do not prove a player-facing roles client.

## Missing player-facing roles entry

Current production client/scripts contain no caller that mounts SelectRolesAsync beyond its coordinator forwarding implementation. NewRebindQueuedSessionRoot is an explicit composition API; its selector defaults off. The old separate TaskClientScene candidate is outside main, uses v1 SelectAsync, and lacks roles identity, camera, movement input and Actor mounting. Its stopped native target remains frozen and is not executed or renamed by this work.

NewRebindTaskTlsLobbyClient requires an already authenticated client SslStream, a separate intent handshake, exact factory identity and an independently verified listing. It transfers that stream once to its queued receiver. It cannot adopt a normal configured-world character merely by matching its ID, nor attach a second reader to the existing ordinary GameConnection. There is no safe one-line hook in CompleteLobbyJoin.

## VisitUI candidate and next implementation boundary

The historical six-file VisitUI candidate is disjoint from the four-file Publisher candidate. Both depend on the same roles-v2 Root/Coordinator/GuideSession. Ready completion occurs during Pump; selector mounting follows on the root frame, not necessarily the instant SelectionReady completes. Root exit retires the session, actors, dialogue, menu and selector. The visit transition shares the lifetime semaphore with dialogue and completion; cancellation of display feedback does not cancel or retry an already issued transaction.

The selector top-left bars (24,8 and 24,48; Z=2000) overlap the role menu at (32,32), so combining them requires explicit UI arbitration and physical input testing. Hiding the selector solely in a test is not a valid ordinary interaction fix.

For a real roles player entry, the smallest honest scope is a separately specified opt-in client owner with strict public configuration, real TLS authentication and listing, one-way roles selection, Ready-mounted camera/actors, authoritative movement, coordinated selector/menu presentation, and retirement on exit or stale scope. That crosses the previously frozen client-scene boundary; it is not authorized as an automatic rerun or a default-mode replacement. Existing 74 VisitUI, 85 Publisher and 93 Actor-Publisher results remain separate scopes and must not be summed into a full player chain.

Within the ordinary BAT route, future small player-facing task changes should extend the current SourceHud/TaskJournal or configured-world NPC path with its existing authority, rather than manufacture a queued Root owner. The reward reason candidate is the first such narrow change. Its 198 checks prove projection/codec/client state using pinned real dependencies, not Main UI or full Host replay.
