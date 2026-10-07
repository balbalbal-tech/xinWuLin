using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunAdventureEnvelopeAcceptance()
    {
        var cases = new List<string>();
        void Check(bool ok, string name) { if (!ok) throw new InvalidOperationException(name); cases.Add(name); GD.Print("PASS ADVENTURE_ENVELOPE " + name); }
        async Task Until(Func<bool> predicate)
        { var until = DateTime.UtcNow.AddSeconds(10); while (!predicate()) { if (DateTime.UtcNow >= until) throw new TimeoutException("adventure_envelope"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); } }
        var player = new AdventurePlayerSummary { CharacterId = 1, CharacterGeneration = 1, Revision = 1, AppearanceId = 1011, Gender = "male", Hp = 100, MaxHp = 100,
            PolicyId = AdventureEnvelope.CreationPolicy, PolicyVersion = 1, PolicySha256 = new string('a', 64) };
        var actor = new BusinessActorState { CharacterId = 1, Generation = 1, Revision = 1, Name = "控制器测试", Level = 1, GsMap = 100, X = 1450, Y = 2805, Adventure = player };
        var state = new AdventureMovementState { CharacterId = 1, CharacterGeneration = 1, PositionRevision = 1, Session = new string('b', 32), PolicyId = AdventureEnvelope.MovementPolicy,
            PolicyVersion = 1, NavigationSha256 = AdventureEnvelope.NavigationHash, GsMap = 100, ClientMap = 10025, XQ16 = 1450 * 65536L, YQ16 = 2805 * 65536L,
            Position = new(75.316f, 0, 78.8006f), Destination = new(75.316f, 0, 78.8006f), Saved = true, Speed = 4 };
        using var peer = new UiScriptedPeer(); _port = peer.Port;
        Authenticate("adventurefixture", "explicit-fixture-only", false); await peer.Accept(); var auth = (await peer.Read(Op.AuthLogin)).Json<AuthRequest>();
        await peer.Send(Op.AuthResult, new AuthResult { RequestId = auth.RequestId, RuntimeMode = "gs-business-lua55-online-v1", Success = true, Username = "adventurefixture", Characters = [new() { Id = 1, Name = actor.Name, Archetype = "adventure", MapId = 100 }] });
        var catalogRequest = (await peer.Read(AdventureOp.CreationCatalogRequest)).Json<EmptyRequest>();
        var catalog = new AdventureCreationCatalog { RequestId = catalogRequest.RequestId, Enabled = true, CanCreate = true, MaximumCharacters = 4, OwnedCharacters = 1,
            PolicyId = player.PolicyId, PolicyVersion = 1, PolicySha256 = player.PolicySha256, Choices = [new(1011, "male", "男体型")] };
        await peer.Send(AdventureOp.CreationCatalog, catalog); await Until(() => _adventureCatalog is not null);
        OnRequest(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }); var select = (await peer.Read(Op.CharacterSelect)).Json<CharacterSelectRequest>();
        await peer.Send(Op.Result, new ActionResult { RequestId = select.RequestId, RequestOpcode = Op.CharacterSelect, Success = true }); await peer.Send(BusinessOp.State, actor);
        var movementRequest = (await peer.Read(AdventureMovementOp.StateRequest)).Json<EmptyRequest>();
        var events = (await peer.Read(BusinessOp.EventsRequest)).Json<BusinessEventsRequest>(); await peer.Send(BusinessOp.EventsPage, new BusinessEventsPage { RequestId = events.RequestId, CharacterId = 1 });
        var first = new AdventureMovementReply { RequestId = movementRequest.RequestId, RequestOpcode = AdventureMovementOp.StateRequest, Accepted = true, State = state };
        void Inject(AdventureMovementReply reply, bool changed = false)
        { _connection.Incoming.Enqueue(new(changed ? AdventureMovementOp.Changed : AdventureMovementOp.Reply, WireJson.Encode(reply))); _Process(0); }
        Inject(first with { RequestId = new string('c', 32) }); Check(!_inAdventure && _pendingAdventureMovement?.Id == first.RequestId, "wrong_request_keeps_pending");
        Inject(first with { State = state with { CharacterGeneration = 2 } }); Check(!_inAdventure, "wrong_character_generation");
        Inject(first); Check(_inAdventure && _adventureMovement?.Session == state.Session, "matched_state_establishes_session");
        var worldRequest = (await peer.Read(AdventureOp.WorldRequest)).Json<EmptyRequest>();
        var storyRequest = (await peer.Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
        await peer.Send(StarterStoryOp.Reply, new StarterStoryReply { RequestId = storyRequest.RequestId, RequestOpcode = StarterStoryOp.StateRequest, Code = "starter_not_enabled", Saved = true });
        await peer.Send(AdventureOp.World, new AdventureWorldState { RequestId = worldRequest.RequestId, CharacterId = 1, CharacterGeneration = 1, Sequence = 1,
            PolicyId = state.PolicyId, PolicyVersion = 1, NavigationSha256 = state.NavigationSha256, GsMap = 100, ClientMap = 10025, MapName = "泉州", Saved = true, Self = player, Movement = state });
        await Until(() => _adventureWorld is not null);
        MoveAdventure(new(state.Position.X + 1, 0, state.Position.Z)); var move = (await peer.Read(AdventureMovementOp.Move)).Json<AdventureMoveRequest>();
        Check(move.CharacterId == 1 && move.CharacterGeneration == 1 && move.Session == state.Session && move.Sequence == 1, "destination_request_uses_server_owner_session_sequence");
        var moving = state with { Moving = true, Destination = new(state.Position.X + 1, 0, state.Position.Z), LastSequence = 1 };
        Inject(new() { RequestId = move.RequestId, RequestOpcode = AdventureMovementOp.Move, Accepted = true, State = moving with { Session = new string('d', 32) } });
        Check(_pendingAdventureMovement?.Id == move.RequestId && _adventureMovement == state, "wrong_session_cannot_unlock_or_move");
        Inject(new() { RequestId = move.RequestId, RequestOpcode = AdventureMovementOp.Move, Accepted = true, State = moving });
        Check(_pendingAdventureMovement is null && _adventureMovement!.Moving, "matched_move_changes_animation_state_only");
        Inject(new() { RequestOpcode = AdventureMovementOp.Changed, Accepted = true, State = state }, true);
        Check(_adventureMovement == moving, "late_sequence_cannot_stop_newer_intent");
        var unsaved = moving with { Moving = false, Destination = moving.Position, Saved = false, Code = "movement_save_failed" };
        Inject(new() { RequestOpcode = AdventureMovementOp.Changed, Accepted = true, State = unsaved }, true);
        Check(_adventureMovement?.Saved == false, "save_failure_freezes_client_intent");
        RequestAdventureWorld(); var recoveryRequest = (await peer.Read(AdventureOp.WorldRequest)).Json<EmptyRequest>();
        var recovered = unsaved with { Saved = true };
        await peer.Send(AdventureOp.World, new AdventureWorldState { RequestId = recoveryRequest.RequestId, CharacterId = 1, CharacterGeneration = 1, Sequence = 2,
            PolicyId = state.PolicyId, PolicyVersion = 1, NavigationSha256 = state.NavigationSha256, GsMap = 100, ClientMap = 10025, MapName = "泉州", Saved = true, Self = player, Movement = recovered });
        await Until(() => _pendingAdventureWorld is null);
        Check(_adventureMovement?.Saved == true && !_adventureMovement.Moving && _adventureMovement.LastSequence == 1, "world_poll_recovers_saved_state_without_new_tick_or_route");
        RetireAdventureMovement(); Inject(new() { RequestOpcode = AdventureMovementOp.Changed, Accepted = true, State = moving }, true);
        Check(!_inAdventure && _adventureMovement is null && _ui.AdventureNotice.Length == 0, "retired_changed_cannot_resurrect_scene");
        ConnectionLost("完成");
        string report = JsonSerializer.Serialize(new { passed = cases, count = cases.Count, limit = "Production controller with scripted TCP boundary fixtures; no original rendering claim." });
        string output = OS.GetEnvironment("ADVENTURE_ENVELOPE_QA_REPORT"); if (output.Length > 0) File.WriteAllText(output, report); GD.Print(report);
    }
}
