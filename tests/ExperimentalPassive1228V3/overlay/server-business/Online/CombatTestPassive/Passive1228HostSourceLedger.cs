using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;

namespace Jianxia2.BusinessHost.CombatTestPassive;

// Independent source evidence captured at the actual Host producer boundary.
// There is deliberately no PassiveEntry, Tick, ActualHeal or passive digest here.
// This record alone does not grant trust: the concrete Host replay adapter must
// join commands to the original receipt/resolve/item journals and recompute the
// complete canonical interval before constructing an authority window.
internal sealed record Passive1228NpcSource(
    string OperationId, string RequestSha256, string MenuTokenSha256, string NpcKey,
    PassiveSelection Selection, Vec3 ActualPosition, string ActualMovementSession,
    bool ContactAccepted, bool MovementStopped, bool ActorBusy);
internal sealed record Passive1228CommandSource(
    string OperationId, string Action, long ReceiptIndex,
    string ReceiptSha256, string? ResolutionSha256, string? ItemChangeSha256, CombatTestActionRequest Intent);
internal sealed record Passive1228MoveSegment(Vec3 From, Vec3 To, double BudgetBefore, double DistanceUsed,
    AdventurePosition FromPosition, AdventurePosition ToPosition, Vec3 Waypoint, bool Reached, string Code);
// V2 persists route admission before reporting Saved. The original v1 Move/Stop
// path stays transient. No position/revision increment is invented for admission.
internal sealed record Passive1228MovementAdmissionSource(
    ushort Opcode, AdventureMoveRequest? Move, AdventureStopRequest? Stop,
    string RequestSha256, string NavigationSha256, long RouteGeneration,
    Vec3 ActualStart, Vec3 PlannedDestination, IReadOnlyList<Vec3> PlannedWaypoints, AdventurePosition StartPosition);
internal sealed record Passive1228CapacityStopSource(string Reason,string NavigationSha256,long BeforeRouteGeneration,
    long AfterRouteGeneration,AdventurePosition Position,IReadOnlyList<Vec3> OriginalWaypoints);
internal sealed record Passive1228MovementSource(
    string Session, long Sequence, long RouteGeneration, string NavigationSha256,
    long BeforePlayerRevision, long AfterPlayerRevision,
    long BeforeActorRevision, long AfterActorRevision,
    double ConsumedSeconds, double Speed, IReadOnlyList<Passive1228MoveSegment> Segments);
internal sealed record Passive1228LifecycleSource(
    PassiveBoundaryKind Kind, string PreviousAuthenticationSession,
    string CurrentAuthenticationSession, string PreviousMovementSession,
    string CurrentMovementSession, string Reason);
internal sealed record Passive1228ClockSource(int SavedEpoch, int AcceptedCoreFrame);
internal enum Passive1228HostSourceKind { NpcSelection, CombatCommand, MovementCheckpoint, Lifecycle, AcceptedClock, MovementAdmission, MovementRouteCompletion, CapacityStop }
internal sealed record Passive1228HostSourceRecord(
    long Ordinal, long CommitRevision, long AcceptedFrame, string CommitId, string SourceId,
    Passive1228HostSourceKind Kind, Passive1228HostCanonical Before,
    Passive1228HostCanonical After, Passive1228NpcSource? Npc,
    Passive1228CommandSource? Command, Passive1228MovementSource? Movement,
    Passive1228LifecycleSource? Lifecycle, Passive1228ClockSource? Clock,
    Passive1228MovementAdmissionSource? MovementAdmission, Passive1228CapacityStopSource? CapacityStop = null);
internal sealed record StoredPassive1228HostSourceLedger(
    int SchemaVersion, string WorldPolicyId, string PolicyId, string SkillCatalogSha256,
    string WindowId, long InitialCommitRevision, long InitialAcceptedFrame,
    Passive1228HostCanonical Initial, StoredAdventureInventory InitialInventory, IReadOnlyList<Passive1228HostSourceRecord> Records);

internal static class Passive1228HostSourceLedger
{
    internal const int SchemaVersion = 1, MaximumRecords = 512, MaximumBytes = 768 * 1024;
    internal const int TerminalReserve = 8;
    internal static readonly JsonSerializerOptions Json = new()
    { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, PropertyNameCaseInsensitive = false };
    internal static string Digest<T>(T value) => Convert.ToHexString(
        SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value, Json))).ToLowerInvariant();

    internal static byte[] Encode(StoredPassive1228HostSourceLedger ledger)
    {
        Validate(ledger);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(ledger,Json);
        Need(bytes.Length<=MaximumBytes,"byte_budget");return bytes;
    }
    internal static StoredPassive1228HostSourceLedger ReadBounded(ReadOnlySpan<byte> bytes)
    {
        Need(bytes.Length is >0 and <=MaximumBytes,"byte_budget");byte[] owned=bytes.ToArray();
        try
        {
            _=new UTF8Encoding(false,true).GetString(owned);
            using var doc=JsonDocument.Parse(owned,new JsonDocumentOptions{MaxDepth=64,AllowTrailingCommas=false,CommentHandling=JsonCommentHandling.Disallow});
            Unique(doc.RootElement);
            var ledger=JsonSerializer.Deserialize<StoredPassive1228HostSourceLedger>(owned,Json)??throw new InvalidDataException("passive1228_host_source_null");
            Validate(ledger);using var canonical=JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(ledger,Json));
            Shape(doc.RootElement,canonical.RootElement);return ledger;
        }
        catch(JsonException e){throw new InvalidDataException("passive1228_host_source_json",e);}
        catch(DecoderFallbackException e){throw new InvalidDataException("passive1228_host_source_utf8",e);}
    }
    private static void Unique(JsonElement node)
    {
        if(node.ValueKind==JsonValueKind.Object)
        {HashSet<string> keys=new(StringComparer.Ordinal);foreach(var p in node.EnumerateObject()){Need(keys.Add(p.Name),"duplicate_key");Unique(p.Value);}}
        else if(node.ValueKind==JsonValueKind.Array)foreach(var item in node.EnumerateArray())Unique(item);
    }
    private static void Shape(JsonElement actual,JsonElement canonical)
    {
        Need(actual.ValueKind==canonical.ValueKind,"field_kind");
        if(canonical.ValueKind==JsonValueKind.Object)
        {
            Need(actual.EnumerateObject().Count()==canonical.EnumerateObject().Count(),"missing_field");
            foreach(var p in canonical.EnumerateObject()){Need(actual.TryGetProperty(p.Name,out var v),"missing_field");Shape(v,p.Value);}
        }
        else if(canonical.ValueKind==JsonValueKind.Array)
        {Need(actual.GetArrayLength()==canonical.GetArrayLength(),"array_shape");for(int i=0;i<actual.GetArrayLength();i++)Shape(actual[i],canonical[i]);}
    }

    // Inputs are records produced inside the single Host gate, not wire DTOs.
    // A single physical snapshot may contain several adjacent source records.
    internal static StoredPassive1228HostSourceLedger Append(StoredPassive1228HostSourceLedger prior,
        IReadOnlyList<Passive1228HostSourceRecord> batch)
    {
        Validate(prior); Need(batch is { Count: > 0 and <= MaximumRecords }, "batch");
        long oldCommit = prior.Records.Count == 0 ? prior.InitialCommitRevision : prior.Records[^1].CommitRevision;
        // Ordinals are owner-local. Physical snapshot revisions are global and
        // may skip values when another owner was the only actor in a commit.
        Need(batch[0] is not null && batch[0].CommitRevision > oldCommit &&
            batch.All(r => r is not null && r.CommitRevision == batch[0].CommitRevision &&
                r.CommitId == batch[0].CommitId), "one_commit");
        bool terminal = batch.All(r => r.Kind == Passive1228HostSourceKind.Lifecycle ||
            r.Command?.Action == "travel-return");
        Need(prior.Records.Count + batch.Count <= (terminal ? MaximumRecords : MaximumRecords - TerminalReserve), "terminal_reserve");
        var candidate = prior with { Records = [.. prior.Records, .. batch] };
        Validate(candidate); Need(JsonSerializer.SerializeToUtf8Bytes(candidate, Json).Length <= MaximumBytes, "byte_budget");
        return candidate;
    }
    internal static void Validate(StoredPassive1228HostSourceLedger ledger)
    {
        Need(ledger is not null && ledger.SchemaVersion == SchemaVersion &&
            ledger.WorldPolicyId == CombatTestPassive1228Journal.WorldPolicy &&
            ledger.PolicyId == SelectedPassive1228.PolicyId &&
            ledger.SkillCatalogSha256 == CombatTestPassive1228Journal.CatalogSha256 &&
            Hex(ledger.WindowId, 32), "header");
        Need(ledger.InitialCommitRevision > 0 && ledger.InitialAcceptedFrame >= 0 &&
            ledger.InitialAcceptedFrame < int.MaxValue - SelectedPassive1228.PeriodFrames &&
            ledger.Records is not null && ledger.Records.Count <= MaximumRecords && ledger.Initial is not null && ledger.InitialInventory is not null, "shape");
        Canonical(ledger.Initial);
        _ = SelectedPassive1228.Begin(ledger.Initial.Context, ledger.InitialAcceptedFrame);
        long ordinal = 0, commit = ledger.InitialCommitRevision, frame = ledger.InitialAcceptedFrame;
        string commitId = ""; HashSet<string> committedIds = new(StringComparer.Ordinal);
        HashSet<string> sourceIds = new(StringComparer.Ordinal);
        Passive1228HostCanonical prior = ledger.Initial;
        foreach (var r in ledger.Records)
        {
            Need(r is not null && r.Ordinal == checked(++ordinal) && r.AcceptedFrame >= frame &&
                r.AcceptedFrame < int.MaxValue - SelectedPassive1228.PeriodFrames &&
                r.CommitRevision >= commit &&
                Hex(r.CommitId, 32) && Hex(r.SourceId, 32) && sourceIds.Add(r.SourceId) &&
                Enum.IsDefined(r.Kind), "order");
            if (r.CommitRevision != commit)
            { Need(committedIds.Add(r.CommitId), "reused_commit"); commitId = r.CommitId; }
            else Need(commitId.Length != 0 && r.CommitId == commitId, "commit_identity");
            commit = r.CommitRevision; frame = r.AcceptedFrame;
            Canonical(r.Before); Canonical(r.After);
            Need(r.Before is not null && r.After is not null &&
                r.Before.Context.Owner == ledger.Initial.Context.Owner && r.After.Context.Owner == ledger.Initial.Context.Owner,
                "owner");
            Need(r.Before == prior, "canonical_source_chain");
            prior = r.After;
            Need((r.Npc is null ? 0 : 1) + (r.Command is null ? 0 : 1) +
                (r.Movement is null ? 0 : 1) + (r.Lifecycle is null ? 0 : 1) + (r.Clock is null ? 0 : 1) +
                (r.MovementAdmission is null ? 0 : 1) + (r.CapacityStop is null ? 0 : 1) == 1, "payload_count");
            switch (r.Kind)
            {
                case Passive1228HostSourceKind.NpcSelection:
                    Need(r.Npc is not null && r.Command is null && r.Movement is null && r.Lifecycle is null && r.Clock is null,
                        "npc_payload");
                    Need(Hex(r.Npc!.OperationId,32) && Hex(r.Npc.RequestSha256,64) && Hex(r.Npc.MenuTokenSha256,64) &&
                        r.Npc.NpcKey == CombatTestContract.NpcKey && r.Npc.Selection is not null &&
                        r.SourceId == r.Npc.OperationId && r.Npc.OperationId == r.Npc.Selection.OperationId && r.Npc.ActualPosition.IsFinite &&
                        r.Npc.ActualPosition.Y == 0 && Text(r.Npc.ActualMovementSession) &&
                        r.Npc.ContactAccepted && r.Npc.MovementStopped && !r.Npc.ActorBusy &&
                        r.Before.Context.WeaponType == CombatTestPassive1228Contract.WeaponType, "npc_proof_shape");
                    break;
                case Passive1228HostSourceKind.CapacityStop:
                    var stop=r.CapacityStop;Need(stop is not null&&stop.Reason=="server-passive-journal-capacity"&&
                        Hex(stop.NavigationSha256,64)&&stop.BeforeRouteGeneration>0&&stop.AfterRouteGeneration==checked(stop.BeforeRouteGeneration+1)&&
                        stop.OriginalWaypoints is{Count:>0 and <=256}&&stop.OriginalWaypoints.All(p=>p.IsFinite&&p.Y==0)&&
                        r.Before.Context==r.After.Context&&r.Before.AuthenticationSession==r.After.AuthenticationSession&&
                        r.Before.Movement.Moving&&!r.After.Movement.Moving&&
                        r.Before.Movement.Session==r.After.Movement.Session&&r.Before.Movement.Sequence==r.After.Movement.Sequence&&
                        r.Before.Movement.X==r.After.Movement.X&&r.Before.Movement.Z==r.After.Movement.Z&&
                        r.After.Movement.DestinationX==r.After.Movement.X&&r.After.Movement.DestinationZ==r.After.Movement.Z,
                        "capacity_stop_actual_shape");
                    break;
                case Passive1228HostSourceKind.MovementAdmission:
                    Need(r.MovementAdmission is not null,"movement_admission_payload");
                    var admission=r.MovementAdmission!;
                    Need(admission.Opcode is AdventureMovementOp.Move or AdventureMovementOp.Stop &&
                        Hex(admission.RequestSha256,64) && Hex(admission.NavigationSha256,64) &&
                        admission.RouteGeneration>0 && admission.ActualStart.IsFinite && admission.ActualStart.Y==0 &&
                        admission.PlannedDestination.IsFinite && admission.PlannedDestination.Y==0 &&
                        admission.PlannedWaypoints is {Count:<=256} &&
                        admission.PlannedWaypoints.All(p=>p.IsFinite&&p.Y==0),"movement_admission_shape");
                    AdventureMovementCommand request;
                    if(admission.Opcode==AdventureMovementOp.Move)
                    {
                        Need(admission.Move is not null && admission.Stop is null &&
                            double.IsFinite(admission.Move.TargetX) && double.IsFinite(admission.Move.TargetZ),"move_admission_request");
                        request=admission.Move!;
                        Need(Digest(admission.Move)==admission.RequestSha256,"move_request_digest");
                    }
                    else
                    {
                        Need(admission.Stop is not null && admission.Move is null &&
                            admission.PlannedWaypoints.Count==0 && admission.PlannedDestination==admission.ActualStart,
                            "stop_admission_request");
                        request=admission.Stop!;
                        Need(Digest(admission.Stop)==admission.RequestSha256,"stop_request_digest");
                    }
                    Need(request.CharacterId==r.Before.Context.Owner.CharacterId &&
                        request.CharacterGeneration==r.Before.Context.Owner.Generation &&
                        Text(request.RequestId) && Text(request.Session) && request.Sequence>0 &&
                        r.Before.Context==r.After.Context && r.Before.AuthenticationSession==r.After.AuthenticationSession &&
                        r.Before.Movement.X==r.After.Movement.X && r.Before.Movement.Z==r.After.Movement.Z &&
                        request.Session==r.Before.Movement.Session && request.Session==r.After.Movement.Session &&
                        request.Sequence>r.Before.Movement.Sequence && request.Sequence==r.After.Movement.Sequence,
                        "movement_admission_owner_or_revision");
                    // The concrete provider must independently rerun the original
                    // nav plan and rate/ownership admission; the payload is not proof.
                    break;
                case Passive1228HostSourceKind.CombatCommand:
                    Need(r.Command is not null && Hex(r.Command.OperationId,32) &&
                        r.SourceId == r.Command.OperationId && r.Command.ReceiptIndex > 0 &&
                        Hex(r.Command.ReceiptSha256,64) &&
                        r.Command.Action is "cast-skill" or "equip" or "unequip" or "use-potion" or "travel-out" or "travel-return" &&
                        (r.Command.ResolutionSha256 is null || Hex(r.Command.ResolutionSha256,64)) &&
                        (r.Command.ItemChangeSha256 is null || Hex(r.Command.ItemChangeSha256,64)) && r.Command.Intent is not null &&
                        r.Command.Intent.RequestId==""&&r.Command.Intent.MenuToken==""&&r.Command.Intent.MovementSession=="", "command_shape");
                    break;
                case Passive1228HostSourceKind.MovementCheckpoint:
                case Passive1228HostSourceKind.MovementRouteCompletion:
                    bool completion=r.Kind==Passive1228HostSourceKind.MovementRouteCompletion;
                    Need(r.Movement is not null, "movement_payload"); var m = r.Movement!;
                    Need(Text(m.Session) && m.Sequence > 0 && m.RouteGeneration > 0 && Hex(m.NavigationSha256,64) &&
                        m.BeforePlayerRevision > 0 && m.BeforePlayerRevision < long.MaxValue-1 && m.AfterPlayerRevision == checked(m.BeforePlayerRevision+(completion?0:1)) &&
                        m.BeforeActorRevision > 0 && m.BeforeActorRevision < long.MaxValue-1 && m.AfterActorRevision == checked(m.BeforeActorRevision+(completion?0:1)) &&
                        double.IsFinite(m.ConsumedSeconds) && m.ConsumedSeconds is > 0 and <= .100000001 &&
                        m.Speed == 4 && m.Segments is {Count: > 0 and <= 16} &&
                        m.Segments.All(s=>s is not null), "movement_shape");
                    Need(m.BeforePlayerRevision == r.Before.Context.PlayerRevision &&
                        m.AfterPlayerRevision == r.After.Context.PlayerRevision &&
                        m.BeforeActorRevision == r.Before.Context.ActorRevision &&
                        m.AfterActorRevision == r.After.Context.ActorRevision &&
                        r.After.Context == (r.Before.Context with {ActorRevision=m.AfterActorRevision,PlayerRevision=m.AfterPlayerRevision}) &&
                        m.Session == r.Before.Movement.Session && m.Session == r.After.Movement.Session &&
                        m.Sequence == r.Before.Movement.Sequence && m.Sequence == r.After.Movement.Sequence &&
                        r.Before.AuthenticationSession == r.After.AuthenticationSession &&
                        m.Segments[0].From.X == r.Before.Movement.X && m.Segments[0].From.Z == r.Before.Movement.Z &&
                        m.Segments[^1].To.X == r.After.Movement.X && m.Segments[^1].To.Z == r.After.Movement.Z &&
                        (completion?r.Before.Movement.Moving&&!r.After.Movement.Moving&&m.Segments.All(s=>
                            s.FromPosition==s.ToPosition&&s.Reached&&s.Code==""):
                            r.Before.Movement.X != r.After.Movement.X || r.Before.Movement.Z != r.After.Movement.Z),
                        "movement_canonical_correspondence");
                    double remaining = m.ConsumedSeconds * m.Speed;
                    Vec3? previousSegmentEnd = null;
                    foreach (var s in m.Segments)
                    {
                        Need(s is not null && s.From.IsFinite && s.To.IsFinite && s.From.Y == 0 && s.To.Y == 0 &&
                            double.IsFinite(s.BudgetBefore) && double.IsFinite(s.DistanceUsed) && s.DistanceUsed >= 0 &&
                            Math.Abs(s.BudgetBefore-remaining) <= 1e-8 && s.DistanceUsed <= remaining+.00001 &&
                            (previousSegmentEnd is null || s.From == previousSegmentEnd.Value), "movement_segment");
                        double dx=(double)s.To.X-s.From.X,dz=(double)s.To.Z-s.From.Z;
                        Need(Math.Abs(Math.Sqrt(dx*dx+dz*dz)-s.DistanceUsed)<=.00001,"movement_distance");
                        remaining=Math.Max(0,remaining-s.DistanceUsed);previousSegmentEnd=s.To;
                    }
                    break;
                case Passive1228HostSourceKind.Lifecycle:
                    Need(r.Lifecycle is not null && r.Lifecycle.Kind is PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire &&
                        Text(r.Lifecycle.PreviousAuthenticationSession) && Text(r.Lifecycle.CurrentAuthenticationSession) &&
                        Text(r.Lifecycle.PreviousMovementSession) && Text(r.Lifecycle.CurrentMovementSession) &&
                        r.Lifecycle.Reason is "disconnect" or "logout" or "session-replaced" or "reconnect" or "shutdown" or "restart" or "capacity", "lifecycle_shape");
                    break;
                case Passive1228HostSourceKind.AcceptedClock:
                    Need(r.Clock is not null && r.Clock.SavedEpoch >= 0 && r.Clock.AcceptedCoreFrame > 0 &&
                        r.AcceptedFrame == checked((long)r.Clock.SavedEpoch+r.Clock.AcceptedCoreFrame), "clock_shape");
                    // HP may differ across the clock checkpoint only when the
                    // independent projector recomputes an actual source tick.
                    break;
            }
        }
    }
    private static void Canonical(Passive1228HostCanonical? value)
    {
        Need(value is not null && value.Context is not null && value.Movement is not null &&
            Text(value.AuthenticationSession), "canonical_shape");
        var c=value.Context; var m=value.Movement;
        Need(c.Owner.CharacterId>0 && c.Owner.Generation>0 && c.Map is 100 or 105 &&
            Text(c.MapEpoch) && c.MapEpoch.Length<=64 && c.Level==60 && c.Sect==0 && c.Route==0 &&
            c.Learned1228 is 0 or 1 && c.WeaponType is >=-1 and <=14 && c.MaxHp==3000 &&
            c.Hp>=0 && c.Hp<=c.MaxHp && c.ActorRevision>0 && c.ActorRevision<long.MaxValue-1 &&
            c.PlayerRevision>0 && c.PlayerRevision<long.MaxValue-1 && c.CombatReceiptCount>=0,
            "canonical_context");
        Need(Text(m.Session) && m.Sequence>=0 && m.SpeedEpoch>0 && m.Speed==4 &&
            double.IsFinite(m.X) && double.IsFinite(m.Z) &&
            double.IsFinite(m.DestinationX) && double.IsFinite(m.DestinationZ), "canonical_movement");
    }
    private static bool Hex(string? value,int length) => value is not null && value.Length==length &&
        value.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    private static bool Text(string? value) => !string.IsNullOrWhiteSpace(value)&&value.Length<=128;
    private static void Need([DoesNotReturnIf(false)] bool condition,string code)
    { if(!condition)throw new InvalidDataException("passive1228_host_source_"+code); }
}
