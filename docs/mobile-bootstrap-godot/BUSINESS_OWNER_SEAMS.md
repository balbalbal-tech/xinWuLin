# Business owner seam audit

Base: xinWuLin 27cd15ba1adeef5496294d77d6510d0cea66aae7.

The immutable world profile is selected before any GameConnection is created. Legacy is the default. The opt-in flag is `--business-world-profile mobile-decompressed-bootstrap-v1`. A duplicate, unknown, malformed or conflicting profile fails before connection.

BusinessMain.cs has early boundaries at Ready, Process, Input, UnhandledInput, Authenticate, OnRequest, Send, RetireConnection, CancelPendingAuthentication, LeaveCharacter, Logout, ConnectionLost, Handle, HandleAction and ExitTree. Mobile initializes no legacy world/gameplay handlers and creates no StationView or legacy GameConnection. Its non-owning `_connection` reference is diagnostic only. The facade is the only socket receiver, writer, correlation authority and keepalive driver. Mobile never invokes raw JSON decoding or legacy packet handlers. UI tokens only cancel display intent; they cannot admit a network response.

Defense-in-depth paths, documented before edits:
- `client/Business/AdventureMovementController.cs`: CanSendAdventureMovement, MoveAdventure, StopAdventureMovement, HandleAdventureMovementPacket and AdventureInput are direct deferred/UI/state entry points. Guard them with LegacyGameplayEnabled, before path movement or old envelope decoding.
- `client/Business/AdventureWorldController.cs`: AdventureActorObserved, CanSendAdventureWorld, ProcessAdventureWorld and HandleAdventureWorld are old state observer, request/poll, and decode entry points. Guard before side effects.

These guards do not change the legacy profile's behavior. Other feature initializers, processors and callbacks are unreachable because mobile never binds them and returns before legacy input/process dispatch.

NEW behavior: a 120-second monotonic UI deadline bounds map loading through Hero rendering. It does not require an NPC. CreationId survives retry/reconnect for identical account/name/policy intent; UI cancellation re-reads the authoritative list and does not delete an accepted character. Leave/logout retire protocol scope before scene release and failed lifecycle replies close the connection. Every geometry completion compares facade UUID, connection generation, scope epoch, full Hero and instance GUIDs, and view epoch before the facade may send empty45.

## Direct legacy transport hardening

Review found 15 `_connection.Send*` sites including the already-guarded central Send. The following private direct send/retry entries are now guarded before any side effect, preserving every legacy branch:

- BusinessMain.StarterStory.cs: CloseStarterStory
- BusinessMain.Quest283.cs: SendQuest283
- BusinessMain.OrdinaryStorage.cs: QueueOrdinaryStorage, ProcessOrdinaryStorage
- BusinessMain.OrdinaryGrowth.cs: SendOrdinaryGrowth, ProcessOrdinaryGrowth
- BusinessMain.OrdinaryCrafting.cs: SendOrdinaryCrafting, ProcessOrdinaryCrafting
- BusinessMain.CombatTestSkillSync.cs: RequestIndependentSkills
- BusinessMain.PathMovement.cs: SendPathMovement
- BusinessMain.FactionTravel.cs: SendFactionTravel, ProcessFactionTravel
- BusinessMain.ConnectionKeepalive.cs: ProcessConnectionKeepalive
- BusinessMain.CombatTest.cs: DispatchCombatTest

Additionally, BeginFactionTravelReconnect and ResumeFactionTravel are guarded before retirement/connection creation, and HandleConnectionKeepalive returns before raw legacy control decoding. These are capability checks only, not additional mobile senders or lifecycle owners. A static assertion script verifies each first statement and the full direct-writer census.
