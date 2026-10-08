using System.Buffers.Binary;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly Dictionary<long, StarterTrainingSession> _starterTrainingSessions = [];
    private sealed record StarterTrainingSession(string Token, uint CharacterId, int Generation, long Revision,
        AdventurePosition Position, string MovementSession, long Started, long ExpiresUnixMs);
    private static bool StarterTrainingOpcode(ushort op) => op is StarterTrainingOp.StateRequest or StarterTrainingOp.Attack;
    private bool StarterTrainingEnabled => _starterStoryEnabled && _starterStory?.StarterTrainingEnabled == true;
    private string? StarterTrainingAdmission(StarterStoryCaller caller)
    {
        if (!StarterTrainingEnabled) return "starter_training_not_enabled";
        string? code = StarterStoryAdmission(caller);
        if (code is not null) return code;
        return _adventureMovement?.IsFullyStopped(caller.CharacterId, caller.OwnerToken) == true ? null : "starter_movement_active";
    }
    private void HandleStarterTraining(Peer peer, Packet packet, string requestId)
    {
        object request = packet.Opcode == StarterTrainingOp.StateRequest ? Read<EmptyRequest>(packet) : Read<StarterTrainingAttackRequest>(packet);
        var caller = StarterCaller(peer);
        string? code = caller is null ? "adventure_character_required" : StarterTrainingAdmission(caller);
        if (code is not null)
        {
            _starterTrainingSessions.Remove(peer.Id);
            SendStarterTrainingReply(peer, packet.Opcode, requestId, false, code, caller); return;
        }
        if (request is EmptyRequest)
        {
            SendStarterTrainingReply(peer, packet.Opcode, requestId, true, "", caller); return;
        }
        var command = (StarterTrainingAttackRequest)request;
        code = StarterTrainingSessionCode(peer, caller!, command.Session, command.ExpectedRevision);
        if (code is not null) { SendStarterTrainingReply(peer, packet.Opcode, requestId, false, code, caller); return; }
        var player = _store.State.AdventurePlayers[caller!.CharacterId];
        long beforeRevision = player.Revision; var position = player.Position;
        var result = _starterStory!.AttackTraining(caller, command.TargetId, command.TargetGeneration, command.ExpectedRevision);
        if (result.Accepted)
        {
            InvalidateStarterSessions(peer);
            // The command required an actually stopped movement session. Updating
            // this observed revision preserves no route or movement budget.
            _adventureMovement!.ObserveStoppedRevision(caller.CharacterId, peer.Id, caller.Generation, beforeRevision, player.Revision, position);
        }
        SendStarterTrainingReply(peer, packet.Opcode, requestId, result.Accepted, result.Code, caller, result.Saved);
        if (result.Accepted)
        {
            var capture = peer.Capture; peer.Capture = null;
            try { PublishStarterStoryChanged(peer); PublishStarterTrainingChanged(peer); State(peer, ""); PublishAdventureWorlds(); }
            finally { peer.Capture = capture; }
        }
    }
    private string? StarterTrainingSessionCode(Peer peer, StarterStoryCaller caller, string token, long revision)
    {
        if (!_starterTrainingSessions.TryGetValue(peer.Id, out var held) || token != held.Token) return "starter_training_session_stale";
        double elapsed = _time.GetElapsedTime(held.Started, _time.GetTimestamp()).TotalSeconds;
        if (!double.IsFinite(elapsed) || elapsed < 0 || elapsed >= StarterMenuLifetimeSeconds)
        { _starterTrainingSessions.Remove(peer.Id); return "starter_training_session_expired"; }
        var movement = _adventureMovement?.State(caller.CharacterId, peer.Id);
        if (held.CharacterId != caller.CharacterId || held.Generation != caller.Generation ||
            !_store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) || player.CharacterGeneration != held.Generation ||
            player.Revision != held.Revision || player.Position != held.Position || movement is null || movement.Session != held.MovementSession ||
            !movement.Saved || !_adventureMovement!.IsFullyStopped(caller.CharacterId, peer.Id))
        { _starterTrainingSessions.Remove(peer.Id); return "starter_training_session_stale"; }
        return revision == held.Revision ? null : "starter_revision_stale";
    }
    private StarterTrainingState? CurrentStarterTraining(Peer peer, StarterStoryCaller? caller)
    {
        if (caller is null || StarterTrainingAdmission(caller) is not null) return null;
        var view = _starterStory!.TrainingView(caller); if (view is null) return null;
        var player = _store.State.AdventurePlayers[caller.CharacterId];
        var movement = _adventureMovement!.State(caller.CharacterId, peer.Id)!;
        // Before adoption/after turn-in the state is readable but has no mutation token.
        if (!view.QuestAccepted) return view with { MovementSession = movement.Session };
        if (!_starterTrainingSessions.TryGetValue(peer.Id, out var held) ||
            StarterTrainingSessionCode(peer, caller, held.Token, held.Revision) is not null)
        {
            held = new(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), caller.CharacterId, caller.Generation, player.Revision,
                player.Position, movement.Session, _time.GetTimestamp(), checked(Now + StarterMenuLifetimeSeconds * 1000));
            _starterTrainingSessions[peer.Id] = held;
        }
        return view with { Session = held.Token, SessionExpiresUnixMs = held.ExpiresUnixMs, MovementSession = movement.Session };
    }
    private void SendStarterTrainingReply(Peer peer, ushort opcode, string requestId, bool accepted, string code,
        StarterStoryCaller? caller, bool saved = true)
    {
        var view = CurrentStarterTraining(peer, caller);
        Send(peer, StarterTrainingOp.Reply, new StarterTrainingReply
        {
            RequestId = requestId, RequestOpcode = opcode, Enabled = StarterTrainingEnabled, Accepted = accepted && view is not null, Saved = saved && AllBusinessSaved,
            Code = accepted && view is null ? "starter_actor_unavailable" : code, State = view
        });
    }
    private void PublishStarterTrainingChanged(Peer peer)
    {
        if (!StarterTrainingEnabled || !HasLiveIdentity(peer)) return;
        var view = CurrentStarterTraining(peer, StarterCaller(peer));
        var capture = peer.Capture; peer.Capture = null;
        try { Send(peer, StarterTrainingOp.Changed, new StarterTrainingReply { RequestOpcode = StarterTrainingOp.Changed,
            Enabled = true, Accepted = view is not null, Saved = AllBusinessSaved, State = view }); }
        finally { peer.Capture = capture; }
    }
    private bool ReplayStarterTraining(Peer peer, Cached cached)
    {
        if (!StarterTrainingOpcode(cached.Op)) return false;
        foreach (byte[] frame in cached.Frames)
        {
            if (BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2)) != StarterTrainingOp.Reply) { peer.Enqueue(frame); continue; }
            var reply = WireJson.Decode<StarterTrainingReply>(frame.AsSpan(4));
            var view = CurrentStarterTraining(peer, StarterCaller(peer));
            Send(peer, StarterTrainingOp.Reply, reply with { WasReplay = true, Saved = AllBusinessSaved,
                Accepted = reply.Accepted && view is not null, Code = reply.Accepted && view is null ? "starter_actor_unavailable" : reply.Code, State = view });
        }
        return true;
    }
    private void ExpireStarterTrainingSessions()
    {
        foreach (long owner in _starterTrainingSessions.Keys.ToArray())
        {
            if (!_peers.TryGetValue(owner, out var peer)) { _starterTrainingSessions.Remove(owner); continue; }
            var caller = StarterCaller(peer); var held = _starterTrainingSessions[owner];
            if (caller is null || StarterTrainingAdmission(caller) is not null || StarterTrainingSessionCode(peer, caller, held.Token, held.Revision) is not null)
            { _starterTrainingSessions.Remove(owner); PublishStarterTrainingChanged(peer); }
        }
    }
}
