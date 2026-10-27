namespace Jianxia2.Client.UI;

// Presentation only. The authenticated coordinator supplies snapshots; this model never grants XP or computes eligibility.
public enum NewQuest1202ViewMode { SourceReadOnly, NewExecutionCandidate }
public enum NewQuest1202ViewPhase { NotAccepted, Active, Ready, Completed }
public enum NewQuest1202ViewAction { Unknown, Accept, Submit }
public sealed record NewQuest1202ViewScope(long ConnectionGeneration, int MapId, long MapEpoch,
    long WorldRevision, uint EntityId, uint SpawnId, uint PrototypeId, long EntityGeneration,
    string SourceNpcRecordSha256, long StoreRevision, string AggregateSha256);
public sealed record NewQuest1202ViewCapability(NewQuest1202ViewAction Action, string OpaqueToken,
    NewQuest1202ViewScope Scope, int ExpiresAfterSeconds);
public sealed record NewQuest1202ViewReceipt(bool PersistenceAcknowledged, long StoreRevision,
    string AggregateSha256, string ReceiptSha256, NewQuest1202ViewAction Action,
    long ExperienceDelta, long TotalExperienceAfter);
public sealed record NewQuest1202ViewSnapshot(NewQuest1202ViewMode Mode, string ModeId, string RegistrySha256,
    string SourceQuestRowSha256, NewQuest1202ViewScope Scope, bool ServerStateConfirmed,
    NewQuest1202ViewPhase Phase, int? ServerConditionProgress, long? ServerExperience,
    bool AcceptAllowed, bool SubmitAllowed, string AcceptDisabledReason, string SubmitDisabledReason,
    NewQuest1202ViewCapability? AcceptCapability = null, NewQuest1202ViewCapability? SubmitCapability = null,
    NewQuest1202ViewReceipt? Receipt = null);
public sealed record NewQuest1202ViewIntent(uint QuestId, NewQuest1202ViewAction Action,
    string ModeId, NewQuest1202ViewScope Scope, string OpaqueCapabilityToken);

public static class NewQuest1202ViewSource
{
    public const uint QuestId = 1202;
    public const string ModeId = "NEW-worlddb-quest1201-combat1202-v1";
    public const string RegistrySha256 = "9cce02369e903265a499a791a8ca6454b3f4058590aa92fea0a758788c1c8073";
    public const string QuestRowSha256 = "3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6";
    public const string NpcRecordSha256 = "4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4";
    public const string Name = "血战天阴教";
    public const string Trace = "学会使用武功，并且到附近杀死3个[00fc00]天阴死卫[-]。";
    public const string Description = "原任务描述缺失（QUEST_DESC / stringCN）；未生成替代描述。";
    public const string Npc = "少林俗家首座玄悲";
    public const long RewardExperience = 200;
    public const string NewRuleNotice = "NEW 隔离测试：怪物HP100、固定伤害25、范围1.5、冷却750ms、复活30秒及chance=0按固定200经验处理均为临时规则，不代表原版武功或数值。仅服务器确认的死亡计数；不从模型倒地、消失或客户端报数推算。";
}

public sealed class NewQuest1202ViewModel
{
    private sealed record Lease(long FirstSeen, int Seconds, NewQuest1202ViewScope Scope);
    private readonly TimeProvider _clock;
    private readonly Dictionary<string, Lease> _leases = new(StringComparer.Ordinal);
    private readonly HashSet<string> _spent = new(StringComparer.Ordinal);
    private NewQuest1202ViewSnapshot? _snapshot;
    private bool _hasIntentSink;
    public NewQuest1202ViewModel(TimeProvider? clock = null) { _clock = clock ?? TimeProvider.System; }
    public bool IsOpen => _snapshot is not null;
    public bool Pending { get; private set; }
    public long Generation { get; private set; }
    public NewQuest1202ViewSnapshot? Snapshot => _snapshot;
    public bool CanAccept => BlockReason(NewQuest1202ViewAction.Accept) == "";
    public bool CanSubmit => BlockReason(NewQuest1202ViewAction.Submit) == "";
    public string TargetText { get; private set; } = "";
    public string DescriptionText { get; private set; } = "";
    public string RewardText { get; private set; } = "";
    public void Show(NewQuest1202ViewSnapshot value, bool hasIntentSink)
    {
        Validate(value);
        foreach (var cap in new[] { value.AcceptCapability, value.SubmitCapability })
            if (cap is not null && TokenShape(cap.OpaqueToken) && !_leases.ContainsKey(cap.OpaqueToken))
            {
                if (_leases.Count >= 256) throw new InvalidDataException("NEW quest1202 UI capability history budget; reconnect session.");
                _leases.Add(cap.OpaqueToken, new(_clock.GetTimestamp(), cap.ExpiresAfterSeconds, cap.Scope));
            }
        _snapshot = value; _hasIntentSink = hasIntentSink; Pending = false; Generation++;
        string phase = !value.ServerStateConfirmed ? "未收到服务器已提交状态" : value.Phase switch
        {
            NewQuest1202ViewPhase.NotAccepted => "未接取", NewQuest1202ViewPhase.Active => "进行中",
            NewQuest1202ViewPhase.Ready => "击杀条件满足，仍须原NPC授权交任务", _ => "已完成（服务器状态）"
        };
        string progress = value.ServerStateConfirmed && value.ServerConditionProgress is int n ? n + "/3（服务器）" : "未给出；不从阶段或画面推算";
        TargetText = "原目标原文（原武功操作不等于当前NEW固定攻击）：\n" + NewQuest1202ViewSource.Trace +
            "\n原接取/交付NPC：" + NewQuest1202ViewSource.Npc + "（spawn13420 / prototype1002）。\n原前置任务：1201。\n原击杀目标：prototype1087，数量3。\n条件进度：" + progress;
        DescriptionText = NewQuest1202ViewSource.Description + "\nNEW 服务器状态：" + phase + "\n" + NewQuest1202ViewSource.NewRuleNotice +
            "\n阅读来源对白不完成击杀或任务；NpcName / PlayerName 保留原字面。\n仅显式服务器能力允许按钮发送意图；过期、关闭、重连或消费后不能复用。";
        RewardText = "原奖励记录：200 Exp；无奖励物品。\nNEW 固定200经验预览，不代表已到账。";
        if (value.ServerStateConfirmed && value.ServerExperience is long xp) RewardText += $"\n服务器当前总经验：{xp}。";
        if (value.Receipt is { PersistenceAcknowledged: true } receipt)
            RewardText += receipt.Action == NewQuest1202ViewAction.Submit
                ? $"\n服务器已确认持久化：+{receipt.ExperienceDelta} Exp；总经验 {receipt.TotalExperienceAfter}。"
                : "\n服务器已确认持久化接取；本次经验变化0。";
        else RewardText += "\n未收到本次持久化奖励凭证。";
    }
    public string BlockReason(NewQuest1202ViewAction action)
    {
        if (_snapshot is not { } value) return "界面已关闭";
        if (action is not (NewQuest1202ViewAction.Accept or NewQuest1202ViewAction.Submit)) return "不支持此动作";
        if (value.Mode != NewQuest1202ViewMode.NewExecutionCandidate) return "只读：执行禁用";
        if (!value.ServerStateConfirmed || !_hasIntentSink) return "缺少服务器状态或执行接口";
        if (Pending) return "等待服务器确认，不可重复点击";
        bool accept = action == NewQuest1202ViewAction.Accept;
        if (!(accept ? value.AcceptAllowed : value.SubmitAllowed)) { string reason = accept ? value.AcceptDisabledReason : value.SubmitDisabledReason; return string.IsNullOrEmpty(reason) ? "服务器未授权此动作" : reason; }
        if (value.Phase != (accept ? NewQuest1202ViewPhase.NotAccepted : NewQuest1202ViewPhase.Ready)) return "状态与动作不符";
        var cap = accept ? value.AcceptCapability : value.SubmitCapability;
        if (cap is null || cap.Action != action || cap.Scope != value.Scope || !Target(value.Scope) || !TokenShape(cap.OpaqueToken) || cap.ExpiresAfterSeconds is < 1 or > 30) return "服务器能力或目标范围无效";
        if (_spent.Contains(cap.OpaqueToken)) return "能力已消费";
        if (!_leases.TryGetValue(cap.OpaqueToken, out var lease) || lease.Scope != cap.Scope) return "能力范围已变更";
        if (_clock.GetElapsedTime(lease.FirstSeen, _clock.GetTimestamp()).TotalSeconds >= Math.Min(lease.Seconds, cap.ExpiresAfterSeconds)) return "服务器能力已过期";
        return "";
    }
    public bool TryIntent(long generation, NewQuest1202ViewAction action, out NewQuest1202ViewIntent? intent)
    {
        intent = null;
        if (generation != Generation || BlockReason(action) != "" || _snapshot is not { } value) return false;
        var cap = action == NewQuest1202ViewAction.Accept ? value.AcceptCapability! : value.SubmitCapability!;
        _spent.Add(cap.OpaqueToken); Pending = true;
        intent = new(1202, action, value.ModeId, value.Scope, cap.OpaqueToken); return true;
    }
    public void SetPending(bool pending) { if (IsOpen) Pending = pending; }
    public bool Close()
    {
        bool wasOpen = IsOpen;
        if (_snapshot is { } old) foreach (var cap in new[] { old.AcceptCapability, old.SubmitCapability }) if (cap is not null && TokenShape(cap.OpaqueToken)) _spent.Add(cap.OpaqueToken);
        _snapshot = null; Pending = false; Generation++;
        TargetText = DescriptionText = RewardText = ""; return wasOpen;
    }
    // Only call after a new authenticated connection; request correlation remains coordinator-owned.
    public void ResetSession() { Close(); _leases.Clear(); _spent.Clear(); }
    public bool MatchesScope(NewQuest1202ViewScope current) => _snapshot?.Scope == current;
    private static bool TokenShape(string? v) => v is { Length: >= 32 and <= 128 } && v.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
    private static bool Hash(string? v) => v is { Length: 64 } && v.All(char.IsAsciiHexDigit);
    private static bool Target(NewQuest1202ViewScope s) => s.MapId == 1 && s.EntityId == 100013420 && s.SpawnId == 13420 && s.PrototypeId == 1002 && s.SourceNpcRecordSha256 == NewQuest1202ViewSource.NpcRecordSha256;
    private static void Validate(NewQuest1202ViewSnapshot v)
    {
        ArgumentNullException.ThrowIfNull(v);
        if (!Enum.IsDefined(v.Mode) || !Enum.IsDefined(v.Phase) || !((v.ModeId == NewQuest1202ViewSource.ModeId && v.RegistrySha256 == NewQuest1202ViewSource.RegistrySha256) || (v.ModeId == "NEW-all31-source-gated-combat-quest1201-1203-v1" && v.RegistrySha256 == "a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990")) || v.SourceQuestRowSha256 != NewQuest1202ViewSource.QuestRowSha256 ||
            v.Scope is not { } s || s.ConnectionGeneration < 1 || s.MapEpoch < 1 || s.WorldRevision < 0 || s.StoreRevision < 0 || s.EntityGeneration < 1 || !Target(s) || !Hash(s.AggregateSha256) ||
            v.ServerConditionProgress is < 0 or > 3 || v.ServerExperience < 0 || v.AcceptDisabledReason is null || v.SubmitDisabledReason is null || v.AcceptDisabledReason.Length > 2048 || v.SubmitDisabledReason.Length > 2048 || v.AcceptAllowed && v.SubmitAllowed)
            throw new InvalidDataException("NEW quest1202 UI snapshot invalid.");
        if (v.ServerStateConfirmed && v.ServerConditionProgress is int count &&
            (v.Phase == NewQuest1202ViewPhase.NotAccepted && count != 0 || v.Phase == NewQuest1202ViewPhase.Active && count >= 3 || v.Phase is NewQuest1202ViewPhase.Ready or NewQuest1202ViewPhase.Completed && count != 3))
            throw new InvalidDataException("NEW quest1202 phase/progress contradiction.");
        if (v.Receipt is { PersistenceAcknowledged: true } r && (!v.ServerStateConfirmed || !Hash(r.ReceiptSha256) || r.StoreRevision != s.StoreRevision || r.AggregateSha256 != s.AggregateSha256 ||
            r.Action is not (NewQuest1202ViewAction.Accept or NewQuest1202ViewAction.Submit) || v.Phase != (r.Action == NewQuest1202ViewAction.Accept ? NewQuest1202ViewPhase.Active : NewQuest1202ViewPhase.Completed) ||
            r.ExperienceDelta != (r.Action == NewQuest1202ViewAction.Submit ? 200 : 0) || r.TotalExperienceAfter < r.ExperienceDelta || v.ServerExperience != r.TotalExperienceAfter))
            throw new InvalidDataException("NEW quest1202 receipt is not this committed snapshot.");
    }
}
