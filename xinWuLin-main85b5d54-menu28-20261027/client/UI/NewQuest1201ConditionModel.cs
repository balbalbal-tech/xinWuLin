using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Client.UI;

// These are presentation/envelope contracts, NOT authority, and NOT the readonly NPC protocol.
public sealed record NewQuest1201TalkRequest(long RequestId, string CharacterId, NewQuest1201ViewScope Scope,
    NewQuest1201ViewMode Mode, bool ConfirmedActiveState, bool AuthorityExecutionEnabled = false);
public sealed record NewQuest1201TalkPage(string DeliveryId, uint QuestId, string PolicySha256,
    uint SourceGroupId, uint SourceDialogueId, int PageIndex, int PageCount, string SourceText,
    string SourceTextSha256, string CompletionNonce, DateTimeOffset ExpiresAtUtc);
// Future Main must correlate the transport request/connection BEFORE setting AuthorityResponseVerified.
public sealed record NewQuest1201TalkEnvelope(long RequestId, string CharacterId, NewQuest1201ViewScope Scope,
    bool AuthorityResponseVerified, NewQuest1201TalkPage Page);
public sealed record NewQuest1201TalkAckIntent(int SchemaVersion, string DeliveryId, int PageIndex, string CompletionNonce);
public sealed record NewQuest1201TalkCancelIntent(int SchemaVersion, string DeliveryId);
public enum NewQuest1201DialogueDismissal { Close, Back, Escape, FocusLost, ScopeChanged, Timeout, Replaced, Unavailable }

/// <summary>Honest-client sequencing only. Server nonce validation/CAS remains mandatory; no proof a human read pixels.</summary>
public sealed class NewQuest1201ConditionModel
{
    public const string SourceText = "[00fc00]PlayerName[-]：师傅，我已准备妥当了。";
    public const string SourceTextSha256 = "9bd866c7a0789892dd5635aba2156b65c4305200498ccab0825627de32042ced";
    private readonly TimeProvider clock;
    private readonly HashSet<string> retired = new(StringComparer.Ordinal);
    private readonly HashSet<string> retiredNonceHashes = new(StringComparer.Ordinal);
    private NewQuest1201TalkRequest? request;
    private NewQuest1201TalkPage? page;
    private long begunAt, receivedAt, highestRequestId;
    private double pageLifetime;
    private bool hasAckSink, hasCancelSink, visibleFrame;
    public NewQuest1201ConditionModel(TimeProvider? clock = null) { this.clock = clock ?? TimeProvider.System; }
    public long Generation { get; private set; }
    public bool IsOpen => request is not null;
    public bool AwaitingPage => request is not null && page is null;
    public bool Pending { get; private set; }
    public bool AckSent { get; private set; }
    public NewQuest1201TalkPage? Page => page;
    public bool Expired => IsOpen && (Elapsed(begunAt) >= 30 || page is not null && Elapsed(receivedAt) >= pageLifetime);
    public bool MatchesScope(NewQuest1201ViewScope scope) => request?.Scope == scope;
    public void Expect(NewQuest1201TalkRequest value, bool ackSink, bool cancelSink)
    {
        if (IsOpen) throw new InvalidOperationException("Dismiss the previous delivery before expecting another.");
        ValidateScope(value);
        if (value.RequestId <= highestRequestId) throw new InvalidDataException("Request IDs must increase; never reuse a cancelled request.");
        highestRequestId = value.RequestId;
        request = value; page = null; begunAt = clock.GetTimestamp(); hasAckSink = ackSink; hasCancelSink = cancelSink;
        visibleFrame = false; Pending = true; AckSent = false; Generation++;
    }
    public bool Receive(NewQuest1201TalkEnvelope value, NewQuest1201ViewScope current)
    {
        if (value is null || value.Page is null || request is not { } issued || page is not null || value.RequestId != issued.RequestId ||
            value.CharacterId != issued.CharacterId ||
            value.Scope != issued.Scope || current != issued.Scope || Expired || !value.AuthorityResponseVerified) return false;
        var p = value.Page;
        double seconds = (p.ExpiresAtUtc - clock.GetUtcNow()).TotalSeconds;
        if (p.QuestId != 1201 || p.PolicySha256 != NewQuest1201ViewSource.PolicySha256 || p.SourceGroupId != 1201200 ||
            p.SourceDialogueId != 1201200 || p.PageIndex != 0 || p.PageCount != 1 || p.SourceText != SourceText ||
            p.SourceTextSha256 != SourceTextSha256 || Hash(p.SourceText) != p.SourceTextSha256 || !Hex(p.DeliveryId, 32) ||
            !Token(p.CompletionNonce) || seconds <= 0 || seconds > 30 || retired.Contains(p.DeliveryId) || retiredNonceHashes.Contains(Hash(p.CompletionNonce))) return false;
        if (retired.Count >= 256) throw new InvalidDataException("Dialogue history budget reached; new connection required.");
        page = p; pageLifetime = seconds; receivedAt = clock.GetTimestamp(); Pending = false; Generation++;
        return true;
    }
    // Called only by the View after the actual page/control has remained visible across a process frame.
    public void MarkVisibleFrame(long generation) { if (generation == Generation && page is not null && !Expired) visibleFrame = true; }
    public string BlockReason
    {
        get
        {
            if (request is null || page is null) return "等待新的服务器条件对白";
            if (request.Mode != NewQuest1201ViewMode.NewExecutionCandidate) return "只读模式：不能确认条件";
            if (!request.ConfirmedActiveState || !request.AuthorityExecutionEnabled) return "未收到新执行 authority 授权";
            if (!hasAckSink || !hasCancelSink) return "执行/取消接口尚未接入";
            if (Expired) return "条件对白凭证已过期；须重新打开";
            if (AckSent || retired.Contains(page.DeliveryId)) return "本页确认已发送；不重复提交";
            if (Pending) return "等待服务器；不可重复点击";
            if (!visibleFrame) return "原条件对白尚未完成界面挂载";
            return "";
        }
    }
    public bool TryAcknowledge(long generation, out NewQuest1201TalkAckIntent? ack)
    {
        ack = null;
        if (generation != Generation || BlockReason != "" || page is null) return false;
        retired.Add(page.DeliveryId); retiredNonceHashes.Add(Hash(page.CompletionNonce)); AckSent = true; Pending = true;
        ack = new(1, page.DeliveryId, 0, page.CompletionNonce); return true;
    }
    public void SetPending(bool value) { if (IsOpen) Pending = value; } // Never unspends a nonce.
    public NewQuest1201TalkCancelIntent? Dismiss()
    {
        NewQuest1201TalkCancelIntent? cancel = page is null ? null : new(1, page.DeliveryId);
        if (page is not null) { retired.Add(page.DeliveryId); retiredNonceHashes.Add(Hash(page.CompletionNonce)); }
        request = null; page = null; Pending = false; AckSent = false; visibleFrame = false; Generation++;
        return cancel;
    }
    // A new authenticated connection retires all old transport responses in the coordinator.
    public void ResetSession() { Dismiss(); retired.Clear(); retiredNonceHashes.Clear(); highestRequestId = 0; }
    private double Elapsed(long start) { double seconds = clock.GetElapsedTime(start, clock.GetTimestamp()).TotalSeconds; return seconds < 0 ? double.PositiveInfinity : seconds; }
    private static string Hash(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
    private static bool Hex(string? s, int length) => s is not null && s.Length == length && s.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool Token(string? s) => s is { Length: 43 } && s.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
    private static void ValidateScope(NewQuest1201TalkRequest r)
    {
        ArgumentNullException.ThrowIfNull(r);
        var s = r.Scope;
        if (r.RequestId <= 0 || string.IsNullOrWhiteSpace(r.CharacterId) || r.CharacterId.Length > 128 || !Enum.IsDefined(r.Mode) || s is null || s.ConnectionGeneration <= 0 || s.MapId != 1 ||
            s.MapEpoch <= 0 || s.EntityGeneration <= 0 || s.QuestRevision < 0 || !Hex(s.CheckpointSha256, 64) ||
            s.EntityId != 100013420 || s.SpawnId != 13420 || s.PrototypeId != 1002 ||
            s.SourceNpcRecordSha256 != NewQuest1201ViewSource.VerifierRecordSha256)
            throw new InvalidDataException("Quest1201 condition dialogue scope is invalid.");
    }
}
