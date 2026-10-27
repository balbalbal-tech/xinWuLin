using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinWuLin.NewQuest1201.Persistence;

namespace XinWuLin.NewQuest1201.Authority;

public enum AuthorityStatus { Rejected, PageIssued, Cancelled, Committed, Replayed, CommitOutcomeUnknown }
public enum AuthorityDenial { None, InvalidIntent, WrongPolicyOrQuest, ClientTalkForbidden,
    SessionUnavailable, CharacterMismatch, WorldFenceMismatch, StaleJournal, StaleWorld,
    WrongNpc, WrongPhase, ModelRejected, UnknownDelivery, WrongSession, InvalidNonce,
    ExpiredDelivery, WrongPage, DeliveryAlreadyConsumed, TooManyPending, CommitConflict,
    InvalidStoreSnapshot, CommitNotAcknowledged }
public sealed record TransportHandle(string OpaqueServerConnectionHandle);
public sealed record AuthenticatedSession(string SessionId, string CharacterId,
    long ConnectionGeneration, bool IsAuthenticated, bool IsConnected);
public sealed record TrustedAuthorityContext(AuthenticatedSession Session, QuestWorldPosition Position,
    long EntityGeneration, NpcIdentity Npc);
/// <summary>
/// An actual implementation MUST hold the authenticated-session AND world/epoch/entity fence
/// while body executes, including the store CAS. It must reject disconnected/invalid handles.
/// A client request cannot create this context; two unlocked reads are not an implementation.
/// </summary>
public interface ITrustedAuthorityBoundary
{
    AuthorityReply WithCurrent(TransportHandle handle, long targetEntityId,
        Func<TrustedAuthorityContext, AuthorityReply> body);
}
public sealed record IntentFence
{
    public required string RequestId { get; init; }
    public required int SchemaVersion { get; init; }
    public required string PolicySha256 { get; init; }
    public required uint QuestId { get; init; }
    public required long ExpectedQuestRevision { get; init; }
    public required string ExpectedQuestCheckpoint { get; init; }
    public required int MapId { get; init; }
    public required long MapEpoch { get; init; }
    public required long EntityGeneration { get; init; }
    public required long TargetEntityId { get; init; }
}
public sealed record QuestIntent
{
    public required IntentFence Fence { get; init; }
    public required QuestAction Action { get; init; }
    public required string OperationId { get; init; }
}
public sealed record LastPageAck
{
    public required int SchemaVersion { get; init; }
    public required string DeliveryId { get; init; }
    public required int PageIndex { get; init; }
    public required string CompletionNonce { get; init; }
}
public sealed record CancelDeliveryIntent
{
    public required int SchemaVersion { get; init; }
    public required string DeliveryId { get; init; }
}
public sealed record DeliveryScope(string RequestId, string CharacterId, long ConnectionGeneration,
    int MapId, long MapEpoch, long EntityGeneration, long EntityId, uint SpawnId,
    uint PrototypeId, string SourceRecordSha256, long QuestRevision, string QuestCheckpoint);
// Contains a transient bearer challenge: never log, back up or persist Page.CompletionNonce.
public sealed record DialoguePage(string DeliveryId, DeliveryScope Scope, uint QuestId, string PolicySha256,
    uint SourceGroupId, uint SourceDialogueId, int PageIndex, int PageCount,
    string SourceText, string SourceTextSha256, string PlayerDisplayName,
    string NpcDisplayName, string CompletionNonce, DateTimeOffset ExpiresAtUtc,
    bool EnginePresentationVerified = false);
// This is a server-internal commit summary, NOT a UI capability or authorization token.
public sealed record CommitSummary(string CharacterId, long StoreRevision, string AggregateSha256,
    long QuestRevision, QuestPhase Phase, long Experience, string QuestCheckpoint,
    string CurrentReceiptSha256, string RequestReceiptSha256, bool PersistenceAcknowledged,
    bool ReconciledAfterStoreError);
public sealed record AuthorityReply(AuthorityStatus Status, AuthorityDenial Denial,
    Failure? ModelFailure = null, DialoguePage? Page = null, CommitSummary? Commit = null)
{
    public static AuthorityReply Reject(AuthorityDenial reason, Failure? modelFailure = null) =>
        new(AuthorityStatus.Rejected, reason, modelFailure);
}

/// <summary>Fresh-store scoped, no Host/Main/old-save integration; source group1201200 only.</summary>
public sealed class QuestAuthority
{
    public const int NonceLifetimeSeconds = 30; // Explicit NEW transport policy, not original server semantics.
    public const int MaximumPendingDeliveries = 128;
    public const uint TalkGroupId = 1201200;
    public const string TalkTextSha256 = "9bd866c7a0789892dd5635aba2156b65c4305200498ccab0825627de32042ced";
    private readonly IQuestStateStore store;
    private readonly ITrustedAuthorityBoundary boundary;
    private readonly PinnedPolicy policy;
    private readonly TimeProvider clock;
    private readonly object gate = new();
    private readonly Dictionary<string, Delivery> pending = new(StringComparer.Ordinal);
    private sealed record Delivery(string Id, string RequestId, string NonceSha256, AuthenticatedSession Session,
        long QuestRevision, string QuestCheckpoint, int MapId, long MapEpoch, long EntityGeneration,
        NpcIdentity Npc, uint GroupId, int LastPageIndex, string SourceTextSha256,
        long IssuedTimestamp, DateTimeOffset ExpiresAtUtc);

    public QuestAuthority(PinnedPolicy policy, IQuestStateStore store,
        ITrustedAuthorityBoundary boundary, TimeProvider? clock = null)
    {
        ArgumentNullException.ThrowIfNull(policy); ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(boundary);
        if (policy.TalkDialogue.Length != 1 || Codec.Hash(Encoding.UTF8.GetBytes(policy.TalkDialogue[0])) != TalkTextSha256)
            throw new InvalidDataException("Frozen source dialogue hash mismatch.");
        this.policy = policy; this.store = store; this.boundary = boundary;
        this.clock = clock ?? TimeProvider.System;
    }

    public AuthorityReply ApplyIntent(TransportHandle transport, QuestIntent intent)
    {
        if (intent is null || intent.Fence is null) return AuthorityReply.Reject(AuthorityDenial.InvalidIntent);
        if (intent.Action == QuestAction.Talk) return AuthorityReply.Reject(AuthorityDenial.ClientTalkForbidden);
        if (intent.Action is not QuestAction.Accept and not QuestAction.Submit)
            return AuthorityReply.Reject(AuthorityDenial.InvalidIntent);
        var validation = ValidateFence(intent.Fence);
        if (validation != AuthorityDenial.None) return AuthorityReply.Reject(validation);
        return boundary.WithCurrent(transport, intent.Fence.TargetEntityId, context =>
        {
            var read = ReadAndCheck(context, out var snapshot);
            if (read is not null) return read;
            var check = CheckFence(intent.Fence, snapshot!, context);
            if (check != AuthorityDenial.None) return AuthorityReply.Reject(check);
            var request = BuildRequest(intent.Action, intent.OperationId, intent.Fence.ExpectedQuestRevision, context);
            var proposal = QuestModel.Apply(policy, snapshot!.Quest, request, ModelContext(snapshot, context));
            return Persist(snapshot, proposal);
        });
    }

    // Merely emits the pinned source page. It does not advance progress or claim pixels were shown.
    public AuthorityReply BeginTalk(TransportHandle transport, IntentFence intent)
    {
        var validation = ValidateFence(intent);
        if (validation != AuthorityDenial.None) return AuthorityReply.Reject(validation);
        return boundary.WithCurrent(transport, intent.TargetEntityId, context =>
        {
            var read = ReadAndCheck(context, out var snapshot);
            if (read is not null) return read;
            var check = CheckFence(intent, snapshot!, context);
            if (check != AuthorityDenial.None) return AuthorityReply.Reject(check);
            if (snapshot!.Quest.Phase != QuestPhase.Active) return AuthorityReply.Reject(AuthorityDenial.WrongPhase);
            // A disposable dry-run checks exact target/range/eligibility. No proposal is persisted here.
            var dry = QuestModel.Apply(policy, snapshot.Quest,
                BuildRequest(QuestAction.Talk, "check_" + Guid.NewGuid().ToString("N"), snapshot.Quest.Revision, context),
                ModelContext(snapshot, context));
            if (!dry.Success) return AuthorityReply.Reject(AuthorityDenial.ModelRejected, dry.Failure);
            lock (gate)
            {
                PruneExpired();
                foreach (var id in pending.Where(x => SameConnection(x.Value.Session, context.Session)).Select(x => x.Key).ToArray())
                    pending.Remove(id); // Beginning again invalidates that connection's previous delivery.
                if (pending.Count >= MaximumPendingDeliveries) return AuthorityReply.Reject(AuthorityDenial.TooManyPending);
                var idNew = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
                var nonce = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
                var expires = clock.GetUtcNow().AddSeconds(NonceLifetimeSeconds);
                pending.Add(idNew, new(idNew, intent.RequestId, HashNonce(nonce), context.Session, snapshot.Quest.Revision,
                    snapshot.Quest.CheckpointSha256, context.Position.MapId, context.Position.MapEpoch,
                    context.EntityGeneration, context.Npc, TalkGroupId, 0, TalkTextSha256, clock.GetTimestamp(), expires));
                return new(AuthorityStatus.PageIssued, AuthorityDenial.None, Page: new(idNew,
                    new(intent.RequestId, snapshot.CharacterId, context.Session.ConnectionGeneration, context.Position.MapId,
                        context.Position.MapEpoch, context.EntityGeneration, context.Npc.EntityId, context.Npc.SpawnId,
                        context.Npc.PrototypeId, context.Npc.SourceRecordSha256, snapshot.Quest.Revision, snapshot.Quest.CheckpointSha256),
                    1201, policy.Sha256,
                    TalkGroupId, TalkGroupId, 0, 1, policy.TalkDialogue[0], TalkTextSha256,
                    snapshot.Name, "少林俗家首座玄悲", nonce, expires));
            }
        });
    }

    // The transport/UI contract must restrict this event to completion of the actual final displayed page.
    // A valid nonce proves server issuance + acknowledgement ordering, NOT actual rendering or reading.
    public AuthorityReply AcknowledgeLastPage(TransportHandle transport, LastPageAck ack)
    {
        if (ack is null || ack.SchemaVersion != 1 || !IsHexId(ack.DeliveryId)
            || string.IsNullOrEmpty(ack.CompletionNonce) || ack.CompletionNonce.Length != 43
            || ack.CompletionNonce.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not '-' and not '_'))
            return AuthorityReply.Reject(AuthorityDenial.InvalidIntent);
        Delivery delivery;
        lock (gate)
        {
            if (!pending.TryGetValue(ack.DeliveryId, out delivery!))
                return AuthorityReply.Reject(AuthorityDenial.UnknownDelivery);
        }
        return boundary.WithCurrent(transport, delivery.Npc.EntityId, context =>
        {
            var read = ReadAndCheck(context, out var snapshot);
            if (read is not null) return read;
            lock (gate)
            {
                if (!pending.TryGetValue(ack.DeliveryId, out var live) || live != delivery)
                    return AuthorityReply.Reject(AuthorityDenial.DeliveryAlreadyConsumed);
                if (!SameConnection(delivery.Session, context.Session))
                    return AuthorityReply.Reject(AuthorityDenial.WrongSession);
                if (!CryptographicOperations.FixedTimeEquals(Convert.FromHexString(delivery.NonceSha256), Convert.FromHexString(HashNonce(ack.CompletionNonce))))
                    return AuthorityReply.Reject(AuthorityDenial.InvalidNonce);
                // A correctly bound nonce is one-use even when subsequent validation/CAS fails.
                pending.Remove(ack.DeliveryId);
                if (IsExpired(delivery)) return AuthorityReply.Reject(AuthorityDenial.ExpiredDelivery);
                if (ack.PageIndex != delivery.LastPageIndex || delivery.GroupId != TalkGroupId
                    || delivery.SourceTextSha256 != TalkTextSha256)
                    return AuthorityReply.Reject(AuthorityDenial.WrongPage);
            }
            if (context.Position.MapId != delivery.MapId || context.Position.MapEpoch != delivery.MapEpoch
                || context.EntityGeneration != delivery.EntityGeneration || context.Npc != delivery.Npc)
                return AuthorityReply.Reject(AuthorityDenial.StaleWorld);
            if (snapshot!.Quest.Revision != delivery.QuestRevision || snapshot.Quest.CheckpointSha256 != delivery.QuestCheckpoint)
                return AuthorityReply.Reject(AuthorityDenial.StaleJournal);
            if (snapshot.Quest.Phase != QuestPhase.Active) return AuthorityReply.Reject(AuthorityDenial.WrongPhase);
            var proposal = QuestModel.Apply(policy, snapshot.Quest,
                BuildRequest(QuestAction.Talk, "talk_" + delivery.Id, delivery.QuestRevision, context),
                ModelContext(snapshot, context));
            return Persist(snapshot, proposal);
        });
    }

    public AuthorityReply CancelDelivery(TransportHandle transport, CancelDeliveryIntent intent)
    {
        if (intent is null || intent.SchemaVersion != 1 || !IsHexId(intent.DeliveryId))
            return AuthorityReply.Reject(AuthorityDenial.InvalidIntent);
        Delivery delivery;
        lock (gate)
            if (!pending.TryGetValue(intent.DeliveryId, out delivery!))
                return AuthorityReply.Reject(AuthorityDenial.UnknownDelivery);
        return boundary.WithCurrent(transport, delivery.Npc.EntityId, context =>
        {
            if (context?.Session is null || !context.Session.IsAuthenticated || !context.Session.IsConnected)
                return AuthorityReply.Reject(AuthorityDenial.SessionUnavailable);
            lock (gate)
            {
                if (!pending.TryGetValue(intent.DeliveryId, out var live) || live != delivery)
                    return AuthorityReply.Reject(AuthorityDenial.UnknownDelivery);
                if (!SameConnection(delivery.Session, context.Session))
                    return AuthorityReply.Reject(AuthorityDenial.WrongSession);
                pending.Remove(intent.DeliveryId);
                return new(AuthorityStatus.Cancelled, AuthorityDenial.None);
            }
        });
    }
    // Trusted map/epoch/entity-unload lifecycle hook: do not wait for a client cancel packet.
    public void OnWorldInvalidated(string trustedSessionId, long connectionGeneration) =>
        OnDisconnected(trustedSessionId, connectionGeneration);

    // Trusted auth lifecycle hook only. The boundary must also reject a disconnected handle independently.
    public void OnDisconnected(string trustedSessionId, long connectionGeneration)
    {
        lock (gate)
            foreach (var id in pending.Where(x => x.Value.Session.SessionId == trustedSessionId
                && x.Value.Session.ConnectionGeneration == connectionGeneration).Select(x => x.Key).ToArray())
                pending.Remove(id);
    }

    private AuthorityReply? ReadAndCheck(TrustedAuthorityContext context, out QuestStoreSnapshot? snapshot)
    {
        snapshot = null;
        if (context is null || context.Session is null || !context.Session.IsAuthenticated || !context.Session.IsConnected
            || string.IsNullOrWhiteSpace(context.Session.SessionId) || context.Session.SessionId.Length > 128
            || string.IsNullOrWhiteSpace(context.Session.CharacterId) || context.Session.CharacterId.Length > 128
            || context.Session.ConnectionGeneration <= 0)
            return AuthorityReply.Reject(AuthorityDenial.SessionUnavailable);
        try { snapshot = store.Read(); }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
        { return new(AuthorityStatus.CommitOutcomeUnknown, AuthorityDenial.CommitNotAcknowledged); }
        if (snapshot is null || snapshot.Quest is null || snapshot.Inventory is null || snapshot.Position is null
            || snapshot.Quest.PolicySha256 != policy.Sha256 || snapshot.Name != snapshot.Quest.Genesis.Name
            || snapshot.InventorySha256 != QuestModel.InventorySha256(snapshot.Inventory))
            return AuthorityReply.Reject(AuthorityDenial.InvalidStoreSnapshot);
        if (snapshot.CharacterId != context.Session.CharacterId)
            return AuthorityReply.Reject(AuthorityDenial.CharacterMismatch);
        if (context.Position is null || context.Npc is null || snapshot.Position != context.Position
            || context.Position.MapId != 1 || context.Position.MapEpoch <= 0 || context.Position.Revision < 0
            || context.EntityGeneration <= 0)
            return AuthorityReply.Reject(AuthorityDenial.WorldFenceMismatch);
        return null;
    }
    private static AuthorityDenial ValidateFence(IntentFence f)
    {
        if (f is null || string.IsNullOrEmpty(f.RequestId) || f.RequestId.Length > 96
            || f.RequestId.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not '-' and not '_')
            || f.SchemaVersion != 1 || f.ExpectedQuestRevision < 0 || !IsHash(f.ExpectedQuestCheckpoint)
            || f.MapId != 1 || f.MapEpoch <= 0 || f.EntityGeneration <= 0 || f.TargetEntityId <= 0)
            return AuthorityDenial.InvalidIntent;
        return f.QuestId != 1201 || f.PolicySha256 != PinnedPolicy.RequiredSha256
            ? AuthorityDenial.WrongPolicyOrQuest : AuthorityDenial.None;
    }
    private static AuthorityDenial CheckFence(IntentFence f, QuestStoreSnapshot s, TrustedAuthorityContext w)
    {
        if (f.ExpectedQuestRevision != s.Quest.Revision || f.ExpectedQuestCheckpoint != s.Quest.CheckpointSha256)
            return AuthorityDenial.StaleJournal;
        if (f.MapId != w.Position.MapId || f.MapEpoch != w.Position.MapEpoch || f.EntityGeneration != w.EntityGeneration)
            return AuthorityDenial.StaleWorld;
        if (f.TargetEntityId != w.Npc.EntityId) return AuthorityDenial.WrongNpc;
        return AuthorityDenial.None;
    }
    private static Request BuildRequest(QuestAction action, string operationId, long revision, TrustedAuthorityContext c) => new()
    {
        SchemaVersion = 1, QuestId = 1201, Action = action, OperationId = operationId, ExpectedRevision = revision,
        MapId = c.Position.MapId, Epoch = c.Position.MapEpoch, Generation = c.EntityGeneration,
        EntityId = c.Npc.EntityId, SpawnId = c.Npc.SpawnId, PrototypeId = c.Npc.PrototypeId,
        SourceRecordSha256 = c.Npc.SourceRecordSha256, ConditionIndex = action == QuestAction.Talk ? 0 : -1,
        DialogueGroupId = action == QuestAction.Talk ? TalkGroupId : 0
    };
    private static TrustedWorldContext ModelContext(QuestStoreSnapshot s, TrustedAuthorityContext c) =>
        new(c.Position.MapId, c.Position.MapEpoch, c.EntityGeneration, c.Position.Point, c.Npc, s.Inventory);
    private AuthorityReply Persist(QuestStoreSnapshot before, ApplyResult proposal)
    {
        if (!proposal.Success) return AuthorityReply.Reject(AuthorityDenial.ModelRejected, proposal.Failure);
        if (proposal.WasReplay) return new(AuthorityStatus.Replayed, AuthorityDenial.None,
            Commit: Summary(before, proposal.Receipt!.Sha256, false));
        try
        {
            var after = store.CommitQuest(before, proposal);
            if (!MatchesCommitted(before, after, proposal))
                return new(AuthorityStatus.CommitOutcomeUnknown, AuthorityDenial.CommitNotAcknowledged);
            return new(AuthorityStatus.Committed, AuthorityDenial.None, Commit: Summary(after, proposal.Receipt!.Sha256, false));
        }
        catch (QuestStoreConflictException) { return AuthorityReply.Reject(AuthorityDenial.CommitConflict); }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            // Never equate an exception to a rollback: a crash point may follow durable publication.
            try
            {
                var recovered = store.Read();
                if (MatchesCommitted(before, recovered, proposal))
                    return new(AuthorityStatus.Committed, AuthorityDenial.None,
                        Commit: Summary(recovered, proposal.Receipt!.Sha256, true));
            }
            catch (Exception readError) when (readError is IOException or InvalidDataException or UnauthorizedAccessException) { }
            return new(AuthorityStatus.CommitOutcomeUnknown, AuthorityDenial.CommitNotAcknowledged);
        }
    }
    private static bool MatchesCommitted(QuestStoreSnapshot before, QuestStoreSnapshot after, ApplyResult p) =>
        after.CharacterId == before.CharacterId && after.Name == before.Name && after.Position == before.Position
        && after.StoreRevision == before.StoreRevision + 1 && IsHash(after.AggregateSha256)
        && after.InventorySha256 == before.InventorySha256
        && QuestModel.InventorySha256(after.Inventory) == p.ExpectedInventorySha256
        && after.Quest.CheckpointSha256 == p.State.CheckpointSha256;
    private static CommitSummary Summary(QuestStoreSnapshot s, string requestReceipt, bool reconciled) =>
        new(s.CharacterId, s.StoreRevision, s.AggregateSha256, s.Quest.Revision, s.Quest.Phase, s.Quest.Experience,
            s.Quest.CheckpointSha256, s.Quest.Receipts.IsEmpty ? new string('0', 64) : s.Quest.Receipts[^1].Sha256,
            requestReceipt, true, reconciled);
    private bool IsExpired(Delivery d)
    {
        var elapsed = clock.GetElapsedTime(d.IssuedTimestamp, clock.GetTimestamp());
        return elapsed < TimeSpan.Zero || elapsed >= TimeSpan.FromSeconds(NonceLifetimeSeconds);
    }
    private void PruneExpired()
    {
        foreach (var id in pending.Where(x => IsExpired(x.Value)).Select(x => x.Key).ToArray()) pending.Remove(id);
    }
    private static bool SameConnection(AuthenticatedSession a, AuthenticatedSession b) =>
        a.SessionId == b.SessionId && a.CharacterId == b.CharacterId && a.ConnectionGeneration == b.ConnectionGeneration;
    private static string HashNonce(string text) => Codec.Hash(Encoding.ASCII.GetBytes(text));
    private static bool IsHexId(string s) => s is not null && s.Length == 32 && s.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool IsHash(string s) => s is not null && s.Length == 64 && s.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
}

public static class AuthorityWire
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 8, Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, false) }
    };
    public static QuestIntent ParseIntent(ReadOnlySpan<byte> bytes) => Parse<QuestIntent>(bytes);
    public static IntentFence ParseBeginTalk(ReadOnlySpan<byte> bytes) => Parse<IntentFence>(bytes);
    public static LastPageAck ParseLastPageAck(ReadOnlySpan<byte> bytes) => Parse<LastPageAck>(bytes);
    public static CancelDeliveryIntent ParseCancelDelivery(ReadOnlySpan<byte> bytes) => Parse<CancelDeliveryIntent>(bytes);
    public static byte[] EncodeForTests<T>(T value) => JsonSerializer.SerializeToUtf8Bytes(value, Options);
    private static T Parse<T>(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length > 16 * 1024) throw new InvalidDataException("Authority request too large.");
        using var doc = JsonDocument.Parse(bytes.ToArray(), new JsonDocumentOptions { MaxDepth = 8 });
        RejectDuplicates(doc.RootElement);
        return JsonSerializer.Deserialize<T>(bytes, Options) ?? throw new InvalidDataException("Null intent.");
    }
    private static void RejectDuplicates(JsonElement e)
    {
        if (e.ValueKind == JsonValueKind.Object)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in e.EnumerateObject())
            {
                if (!keys.Add(p.Name)) throw new InvalidDataException("Duplicate request field.");
                RejectDuplicates(p.Value);
            }
        }
        else if (e.ValueKind == JsonValueKind.Array) foreach (var v in e.EnumerateArray()) RejectDuplicates(v);
    }
}
