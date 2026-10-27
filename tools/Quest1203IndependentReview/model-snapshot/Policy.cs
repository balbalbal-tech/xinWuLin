using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace XinWuLin.NewGuide1203;

public enum QuestState { Active, Ready, Completed }
public enum ActionKind { Explore, Submit }
public enum CommitStatus { Committed, Rejected, Unknown }
public sealed record Completed1202(string CharacterId, Guid ReceiptId, int QuestId = 1202);
// Trusted aggregate projection, NEVER a client DTO. Checkpoint covers the full aggregate.
public sealed record Snapshot(string CharacterId, Guid QuestInstance, long Revision, string Checkpoint,
    int Level, int CareerEnum, Completed1202 Prerequisite, QuestState State, long TotalExperience,
    Guid? ExplorationEvent, Guid? SubmissionEvent, string SourceQuestSha256, string PolicyId);
public sealed record Position(uint MapId, uint MapType, long MapEpoch, long WorldRevision,
    long ConnectionGeneration, double X, double Y, double Z, bool Alive);
public sealed record NpcObservation(uint EntityId, uint SpawnId, uint PrototypeId, string Role, string SourceTable,
    string BinarySpawnRowSha256, uint MapId, long MapEpoch, long Generation, bool Alive);
public sealed record Mutation(ActionKind Kind, string PolicyId, Guid EventId, Snapshot Before,
    QuestState AfterState, long AfterExperience, Guid ExplorationEvent, Guid? SubmissionEvent,
    Position Position, NpcObservation? Verifier, long ObservedElapsedMilliseconds, string MutationSha256);
public sealed record CommitResult(CommitStatus Status, string MutationSha256, Snapshot? Committed);
public interface IAggregateJournal { Snapshot Read(); CommitResult Commit(Mutation mutation); }
// Created/owned by authenticated Host; values never come from confirmation request payload.
public interface IAuthenticatedWorld { Position Read(); NpcObservation? ReadVerifier(); }
public sealed class OwnerHandle { internal OwnerHandle() {} }
public sealed record Prompt(Guid Token, ActionKind Action, int QuestId, string Notice, string ButtonText,
    long ExpiresAfterMilliseconds);
public sealed record Result(bool Accepted, string Code, Guid? EventId = null);

public sealed class GuidePolicy : IDisposable
{
    public const string PolicyId = "NEW-quest1203-guide2-explicit-confirm-v1";
    public const string SourceQuestSha256 = "eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0";
    public const string Notice = "临时NEW规则：确认探索此地点即可完成本任务条件；尚未恢复原版剧情或战斗。到达、打开窗口不算完成。";
    public const string SubmitNotice = "临时NEW规则：向武林盟精英护卫交付，获得650经验；奖励仅记入同一服务器存档一次。";
    public const long LifetimeMs = 10_000;
    private readonly object sync = new();
    private readonly IAggregateJournal journal;
    private readonly IAuthenticatedWorld world;
    private readonly TimeProvider time;
    private readonly long origin;
    private readonly string character;
    private OwnerHandle? owner;
    private Capability? pending;
    private bool disposed, faulted, busy;
    private long lastElapsed;
    private sealed record Capability(Guid Token, ActionKind Action, Snapshot Snapshot, Position Position, NpcObservation? Verifier, long IssuedAt);

    public GuidePolicy(string authenticatedCharacter, IAggregateJournal journal, IAuthenticatedWorld world, TimeProvider? time = null)
    {
        if (!ValidIdentity(authenticatedCharacter)) throw new ArgumentException("identity");
        this.journal = journal ?? throw new ArgumentNullException(nameof(journal));
        this.world = world ?? throw new ArgumentNullException(nameof(world));
        this.time = time ?? TimeProvider.System;
        character = authenticatedCharacter; origin = this.time.GetTimestamp();
        var s = journal.Read(); if (!Valid(s)) throw new InvalidDataException("aggregate_projection");
    }
    // Host-only ownership binding. Not an RPC, cannot deserialize or accept a caller-made handle.
    public OwnerHandle BindAuthenticatedOwner(string id)
    { lock(sync) { if (disposed || faulted || busy || id != character) throw new InvalidOperationException("owner"); pending=null; return owner=new OwnerHandle(); } }
    private bool Owned(OwnerHandle? handle) => handle is not null && ReferenceEquals(handle, owner) && !disposed && !faulted && !busy;
    private long Now()
    {
        var d = time.GetElapsedTime(origin, time.GetTimestamp()).TotalMilliseconds;
        if (!double.IsFinite(d) || d < lastElapsed || d > 315_360_000_000) throw new InvalidOperationException("clock");
        return lastElapsed = (long)d;
    }
    public Prompt? Issue(OwnerHandle? handle, ActionKind action) { lock(sync) return IssueCore(handle,action); }
    private Prompt? IssueCore(OwnerHandle? handle, ActionKind action)
    {
        if (!Owned(handle) || !Enum.IsDefined(action)) return null;
        busy = true; pending = null;
        try
        {
            var s = journal.Read(); var p = world.Read(); var now = Now();
            var npc = action == ActionKind.Submit ? world.ReadVerifier() : null;
            if (!Eligible(s, p, action) || action == ActionKind.Submit && !ValidVerifier(npc,p)) return null;
            var token = Guid.NewGuid(); pending = new(token, action, s, p, npc, now);
            return new(token, action, 1203, action == ActionKind.Explore ? Notice : SubmitNotice,
                action == ActionKind.Explore ? "确认探索（临时NEW规则）" : "确认交付（650经验）", LifetimeMs);
        }
        catch { faulted = true; return null; }
        finally { busy = false; }
    }
    // Host maps Close/Back/world-map switch to cancellation; no UI-dismiss callback may confirm.
    public bool Cancel(OwnerHandle? handle)
    { lock(sync) { if (!Owned(handle)) return false; pending=null; return true; } }
    // Separate explicit confirmation operation. No old363 wire mapping or ambient UI/arrival callback.
    public Result Confirm(OwnerHandle? handle, Guid token) { lock(sync) return ConfirmCore(handle,token); }
    private Result ConfirmCore(OwnerHandle? handle, Guid token)
    {
        if (!Owned(handle)) return new(false, "owner_or_fault");
        busy = true;
        try
        {
            var cap = pending;
            if (cap is null || token == Guid.Empty || cap.Token != token) return new(false, "capability");
            pending = null; // consume on any matching-token attempt, including rejection/uncertainty
            var now = Now(); var s = journal.Read(); var p = world.Read();
            if (now - cap.IssuedAt >= LifetimeMs) return new(false, "expired");
            var npc = cap.Action == ActionKind.Submit ? world.ReadVerifier() : null;
            if (s != cap.Snapshot || !SameFence(p, cap.Position) || !Eligible(s,p,cap.Action) || npc != cap.Verifier || cap.Action == ActionKind.Submit && !ValidVerifier(npc,p)) return new(false, "stale_or_ineligible");
            var eventId = Guid.NewGuid(); var exploration = cap.Action == ActionKind.Explore ? eventId : s.ExplorationEvent!.Value;
            var afterXp = cap.Action == ActionKind.Submit ? checked(s.TotalExperience + 650) : s.TotalExperience;
            var afterState = cap.Action == ActionKind.Explore ? QuestState.Ready : QuestState.Completed;
            var submission = cap.Action == ActionKind.Submit ? (Guid?)eventId : null;
            var m = new Mutation(cap.Action, PolicyId, eventId, s, afterState, afterXp, exploration, submission, p, npc, now, "");
            m = m with { MutationSha256 = Hash(m) };
            var ack = journal.Commit(m);
            if (ack.Status == CommitStatus.Rejected) return new(false, "commit_rejected");
            if (ack.Status != CommitStatus.Committed || ack.MutationSha256 != m.MutationSha256 || !ValidAck(m,ack.Committed))
            { faulted = true; return new(false,"commit_uncertain"); }
            return new(true,"committed",eventId);
        }
        catch { faulted = true; pending = null; return new(false,"faulted"); }
        finally { busy = false; }
    }
    private bool ValidAck(Mutation m, Snapshot? a)
    {
        if (a is null || !Valid(a) || a.Revision != m.Before.Revision+1 || a.Checkpoint==m.Before.Checkpoint) return false;
        return a == (m.Before with {Revision=a.Revision,Checkpoint=a.Checkpoint,State=m.AfterState,
            TotalExperience=m.AfterExperience,ExplorationEvent=m.ExplorationEvent,SubmissionEvent=m.SubmissionEvent});
    }
    private bool Valid(Snapshot? s)
    {
        if (s is null || s.SourceQuestSha256 != SourceQuestSha256 || s.PolicyId != PolicyId || s.CharacterId != character || s.QuestInstance == Guid.Empty || s.Revision < 0 || s.Revision >= long.MaxValue ||
            !ValidHash(s.Checkpoint) || s.Level < 1 || s.CareerEnum != 1 || s.TotalExperience < 0 ||
            s.Prerequisite is null || s.Prerequisite.CharacterId != character || s.Prerequisite.QuestId != 1202 || s.Prerequisite.ReceiptId==Guid.Empty) return false;
        return s.State switch {
            QuestState.Active => s.ExplorationEvent is null && s.SubmissionEvent is null,
            QuestState.Ready => s.ExplorationEvent is { } e && e != Guid.Empty && s.SubmissionEvent is null,
            QuestState.Completed => s.ExplorationEvent is { } e && e != Guid.Empty && s.SubmissionEvent is { } u && u != Guid.Empty && e != u,
            _ => false };
    }
    private bool Eligible(Snapshot s, Position p, ActionKind a)
    {
        if (!Valid(s) || s.Revision >= long.MaxValue-1 || p is null || !p.Alive || p.MapId != 1 || p.MapType != 1 || p.MapEpoch < 1 || p.WorldRevision < 1 || p.ConnectionGeneration < 1 ||
            !double.IsFinite(p.X) || !double.IsFinite(p.Y) || !double.IsFinite(p.Z)) return false;
        if (a == ActionKind.Explore && s.State != QuestState.Active || a == ActionKind.Submit && (s.State != QuestState.Ready || s.TotalExperience > long.MaxValue-650)) return false;
        var (x,y,z) = a == ActionKind.Explore ? (-34.79999923706055,0.0,-10.699999809265137) : (-27.14739990234375,0.0,0.3445959985256195);
        var d = (p.X-x)*(p.X-x)+(p.Y-y)*(p.Y-y)+(p.Z-z)*(p.Z-z);
        return d <= 2.25;
    }
    private static bool ValidVerifier(NpcObservation? n, Position p) => n is not null && n.EntityId==100013548 && n.SpawnId==13548 && n.PrototypeId==1067 && n.Role=="Npc" && n.SourceTable=="creature_spawn" && n.BinarySpawnRowSha256=="67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94" && n.MapId==1 && n.MapEpoch==p.MapEpoch && n.Generation>0 && n.Alive;
    private static bool SameFence(Position a, Position b) => a.MapId==b.MapId && a.MapType==b.MapType && a.MapEpoch==b.MapEpoch && a.WorldRevision==b.WorldRevision && a.ConnectionGeneration==b.ConnectionGeneration;
    private static bool ValidHash(string? s) => s is {Length:64} && s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool ValidIdentity(string? s)
    {
        if (string.IsNullOrWhiteSpace(s) || s.Length>128 || s.Any(char.IsControl)) return false;
        for (int i=0;i<s.Length;i++) if (char.IsSurrogate(s[i])) { if(!char.IsHighSurrogate(s[i]) || ++i>=s.Length || !char.IsLowSurrogate(s[i])) return false; }
        return true;
    }
    public static string Hash(Mutation m) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(m with {MutationSha256=""}))).ToLowerInvariant();
    public void Dispose() { lock(sync) { if (busy) throw new InvalidOperationException("reentrant"); disposed=true;pending=null; } }
}
