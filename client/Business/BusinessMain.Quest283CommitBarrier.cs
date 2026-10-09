using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // One actually sent Commit may advance the source transaction's actor/player
    // revisions exactly once without moving. Keep only that original RPC owner,
    // never a new request/deadline, while its independent authority arrives.
    private sealed record Quest283CommitFlight(Quest283Pending Pending, Quest283State Before,
        Vec3 Position, long Sequence, int ActorX, int ActorY, long ExperienceAfter, int SectAfter, Packet? Reply = null);
    private Quest283CommitFlight? _quest283CommitFlight;

    private void TrackQuest283CommitFlight(Quest283Pending pending)
    {
        _quest283CommitFlight = null;
        if (pending.Opcode != Quest283Op.Commit || pending.Request is not Quest283CommitRequest command ||
            _quest283State is not { Enabled: true, Saved: true } before ||
            _cachedBusinessState is not { Saved: true } actor ||
            _adventureMovement is not { Saved: true, Moving: false } movement ||
            command.Generation != pending.Generation || command.MovementSession != pending.MovementSession || command.MapEpoch != pending.MapEpoch ||
            command.ExpectedActorRevision != pending.ActorRevision || command.ExpectedPlayerRevision != pending.PlayerRevision ||
            command.ExpectedPositionRevision != pending.PositionRevision ||
            before.ActorRevision != pending.ActorRevision || before.PlayerRevision != pending.PlayerRevision ||
            before.PositionRevision != pending.PositionRevision || pending.PositionRevision != pending.PlayerRevision ||
            pending.ActorRevision == long.MaxValue || pending.PlayerRevision == 1_000_000_000 ||
            !Quest283ChangedAuthorityProves(before) ||
            pending.NpcKey != (command.Action == Quest283Contract.Accept ? Quest283Contract.Yesou : Quest283Contract.XuanCi) ||
            !(command.Action == Quest283Contract.Accept && before.Phase == "unaccepted" ||
              command.Action == Quest283Contract.Finish && before.Phase == "accepted")) return;
        // Quest283Transactions/Transaction.cs: one +1 to both revisions;
        // accept leaves EXP/Sect unchanged; finish awards capped500 then Sect1.
        long experience = command.Action == Quest283Contract.Finish ? Math.Min(2_000_000_000L, before.Experience + 500) : before.Experience;
        _quest283CommitFlight = new(pending, before, movement.Position, movement.LastSequence,
            actor.X, actor.Y, experience, command.Action == Quest283Contract.Finish ? 1 : before.Sect);
    }

    private bool Quest283CommitFlightCurrent(Quest283CommitFlight flight)
    {
        var p = flight.Pending;
        if (!ReferenceEquals(_pendingQuest283, p) || !Quest283SafetyOwnerCurrent(p) || !Quest283Owner ||
            p.Epoch != _quest283Epoch || Quest283OwnerDeadlineExpired(Time.GetTicksMsec()) ||
            Quest283DeadlineExpired(p.Sent, Time.GetTicksMsec()) ||
            !_quest283SentCommits.TryGetValue(p.Request.RequestId, out var sent) || !ReferenceEquals(sent, p) ||
            _adventureMovement is not { Saved: true, Moving: false } movement ||
            _adventureWorld is not { Saved: true, Self.Hp: > 0, Movement: { Saved: true, Moving: false } } world ||
            _cachedBusinessState is not { Saved: true, Adventure.Hp: > 0 } actor ||
            actor.GsMap != flight.Before.GsMap || actor.X != flight.ActorX || actor.Y != flight.ActorY ||
            !Quest283Envelope.Matches(flight.Before, movement, _travelState!.MapEpoch) ||
            !Quest283Envelope.Matches(flight.Before, world.Movement, _travelState.MapEpoch) ||
            movement.Position != flight.Position || movement.LastSequence != flight.Sequence ||
            world.Movement.Position != flight.Position || world.Movement.LastSequence != flight.Sequence ||
            !Quest283Envelope.NpcContact(world, world.Movement, p.NpcKey)) return false;
        long nextActor = p.ActorRevision + 1, nextPlayer = p.PlayerRevision + 1;
        bool Core(long revision, long experience, int sect) =>
            revision == p.PlayerRevision ? experience == flight.Before.Experience && sect == flight.Before.Sect :
            revision == nextPlayer && experience == flight.ExperienceAfter && sect == flight.SectAfter;
        return (movement.PositionRevision == p.PositionRevision || movement.PositionRevision == nextPlayer) &&
            world.Movement.PositionRevision == world.Self.Revision &&
            Core(world.Self.Revision, world.Self.Experience, world.Self.Sect) &&
            (actor.Revision == p.ActorRevision && actor.Adventure!.Revision == p.PlayerRevision ||
             actor.Revision == nextActor && actor.Adventure!.Revision == nextPlayer) &&
            Core(actor.Adventure!.Revision, actor.Adventure.Experience, actor.Adventure.Sect);
    }

    private bool Quest283CommitReplyMatches(Quest283CommitFlight flight, Quest283Reply reply)
    {
        var p = flight.Pending;
        if (!Quest283CommitFlightCurrent(flight) || p.Request is not Quest283CommitRequest command ||
            reply.RequestId != p.Request.RequestId || reply.RequestOpcode != Quest283Op.Commit ||
            reply.OperationId != command.OperationId || !reply.Accepted || !reply.Saved || reply.WasReplay ||
            reply.State is not { Enabled: true, Saved: true, Menu: null } state ||
            !Quest283Monotonic(flight.Before, state) ||
            state.ActorRevision != p.ActorRevision + 1 || state.PlayerRevision != p.PlayerRevision + 1 ||
            state.PositionRevision != p.PlayerRevision + 1 || state.Experience != flight.ExperienceAfter ||
            state.Sect != flight.SectAfter) return false;
        return command.Action == Quest283Contract.Accept
            ? state.Phase == "accepted" && state.AcceptanceOperationId == command.OperationId
            : state.Phase == "completed" && state.CompletionOperationId == command.OperationId &&
              state.CompletionExperience == flight.ExperienceAfter - flight.Before.Experience;
    }

    private void HoldQuest283CommitReply(Quest283CommitFlight flight, Packet packet, Quest283Reply reply)
    {
        // An exact duplicate cannot replace the first reply or extend its owner.
        if (flight.Reply is { } previous)
        {
            ObserveQuest283Flow(previous.Payload.SequenceEqual(packet.Payload) ? "duplicate_held_commit" : "rejected_held_commit_conflict", flight.Pending, reply);
            return;
        }
        _quest283CommitFlight = flight with { Reply = packet };
        ObserveQuest283Flow("held_commit_for_exact_authority", flight.Pending, reply);
    }

    private bool ReconcileQuest283Commit()
    {
        if (_quest283CommitFlight is not { } flight) return false;
        if (!Quest283CommitFlightCurrent(flight))
        { ObserveQuest283Flow("retired_commit_authority_owner",flight.Pending,null); CloseQuest283(); return true; }
        if (flight.Reply is not { } packet) return true;
        if (!Quest283Envelope.TryReply(packet, out var reply) || !Quest283CommitReplyMatches(flight, reply))
        { CloseQuest283(); return true; }
        if (!Quest283ChangedAuthorityProves(reply.State!)) return true;
        // Re-enter the existing strict admission with original wire bytes. This
        // is not a second receive, new RPC, State workaround, or local award.
        HandleQuest283(packet);
        return true;
    }
}
