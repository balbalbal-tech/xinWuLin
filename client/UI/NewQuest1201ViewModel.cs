namespace Jianxia2.Client.UI;

// Presentation contracts only, NOT wire authorization or the pure model's ApplyResult.
public enum NewQuest1201ViewMode { SourceReadOnly, NewExecutionCandidate }
public enum NewQuest1201ViewPhase { NotAccepted, Active, Ready, Completed }
public enum NewQuest1201ViewAction { Unknown, Accept, Talk, Submit, BeginTalk }
public sealed record NewQuest1201ViewScope(long ConnectionGeneration, int MapId, long MapEpoch,
    long EntityId, uint SpawnId, uint PrototypeId, long EntityGeneration, string SourceNpcRecordSha256,
    long QuestRevision, string CheckpointSha256);
public sealed record NewQuest1201ViewCapability(NewQuest1201ViewAction Action, string OpaqueToken,
    NewQuest1201ViewScope Scope, int ExpiresAfterSeconds, string PolicySha256);
public sealed record NewQuest1201ViewReceipt(bool PersistenceAcknowledged, long QuestRevision,
    string CheckpointSha256, string ReceiptSha256, NewQuest1201ViewAction Action,
    long ExperienceDelta, long ExperienceAfter);
public sealed record NewQuest1201ViewSnapshot(NewQuest1201ViewMode Mode, string PolicySha256,
    string SourceQuestRowSha256, NewQuest1201ViewScope Scope, bool ServerStateConfirmed,
    NewQuest1201ViewPhase Phase, int? ServerConditionProgress, long? ServerExperience,
    bool AcceptAllowed, bool SubmitAllowed, string AcceptDisabledReason, string SubmitDisabledReason,
    NewQuest1201ViewCapability? AcceptCapability = null, NewQuest1201ViewCapability? SubmitCapability = null,
    NewQuest1201ViewReceipt? Receipt = null, bool BeginTalkAllowed = false,
    NewQuest1201ViewCapability? BeginTalkCapability = null);
public sealed record NewQuest1201ViewIntent(uint QuestId, NewQuest1201ViewAction Action,
    string PolicySha256, NewQuest1201ViewScope Scope, string OpaqueCapabilityToken);

public static class NewQuest1201ViewSource
{
    public const uint QuestId = 1201;
    public const string PolicySha256 = "84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7";
    public const string QuestRowSha256 = "b3cb3d9424203b2e4c184c5cd356d90418405e48b0b52c09bde8fe9850f80929";
    public const string Name = "不平静的江湖";
    public const string Trace = "按F4打开背包界面，右键点击少林外装包，穿戴上本流派的武器和外装，然后去找[00fc00]少林俗家首座玄悲[-]。";
    // QUEST_DESC/stringCN is missing. Never substitute gossip, trace text or invented dialogue.
    public const string Description = "原任务描述缺失（QUEST_DESC / stringCN）；未生成替代描述。";
    public const string Publisher = "少林方丈玄慈";
    public const string Verifier = "少林俗家首座玄悲";
    public const string PublisherRecordSha256 = "e4a721ee756ebbbe4444f0d496f7a4e59c93f8d9a99ad733511f894650228a17";
    public const string VerifierRecordSha256 = "4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4";
    public const long RewardExperience = 70;
    public const string NewRuleNotice = "NEW 隔离测试规则：测试职业枚举1/职业位掩码2、正数量物品字典键容量4096（非原槽位/重量）、chance=0概率哨兵按固定70经验处理均非已恢复原规则；不升级、不执行脚本、不增加物品。";
}

/// <summary>Pure display/capability guard. Never computes eligibility, changes quest state, applies receipts or awards XP.</summary>
public sealed class NewQuest1201ViewModel
{
    private sealed record Lease(long FirstSeen, int Seconds, NewQuest1201ViewScope Scope);
    private readonly TimeProvider _clock;
    private readonly Dictionary<string, Lease> _leases = new(StringComparer.Ordinal);
    private readonly HashSet<string> _spent = new(StringComparer.Ordinal);
    private NewQuest1201ViewSnapshot? _snapshot;
    private bool _hasIntentSink;
    public NewQuest1201ViewModel(TimeProvider? clock = null) { _clock = clock ?? TimeProvider.System; }
    public bool IsOpen => _snapshot is not null;
    public bool Pending { get; private set; }
    public long Generation { get; private set; }
    public NewQuest1201ViewSnapshot? Snapshot => _snapshot;
    public bool CanAccept => BlockReason(NewQuest1201ViewAction.Accept) == "";
    public bool CanSubmit => BlockReason(NewQuest1201ViewAction.Submit) == "";
    public bool CanBeginTalk => BlockReason(NewQuest1201ViewAction.BeginTalk) == "";
    public string TargetText { get; private set; } = "";
    public string DescriptionText { get; private set; } = "";
    public string RewardText { get; private set; } = "";

    public void Show(NewQuest1201ViewSnapshot value, bool hasIntentSink)
    {
        Validate(value);
        foreach (var cap in new[] { value.AcceptCapability, value.SubmitCapability, value.BeginTalkCapability })
            if (cap is not null && TokenShape(cap.OpaqueToken) && !_leases.ContainsKey(cap.OpaqueToken))
            {
                if (_leases.Count >= 256) throw new InvalidDataException("NEW quest UI capability history budget reached; reopen session.");
                _leases.Add(cap.OpaqueToken, new(_clock.GetTimestamp(), cap.ExpiresAfterSeconds, cap.Scope));
            }
        _snapshot = value; _hasIntentSink = hasIntentSink; Pending = false; Generation++;
        string phase = !value.ServerStateConfirmed ? "未收到服务器已提交任务状态" : value.Phase switch
        {
            NewQuest1201ViewPhase.NotAccepted => "未接取", NewQuest1201ViewPhase.Active => "进行中",
            NewQuest1201ViewPhase.Ready => "条件完成（仍须服务端授权提交）", _ => "已完成（服务端状态）"
        };
        string progress = value.ServerStateConfirmed && value.ServerConditionProgress is int count ? count + "/1（服务端）" : "未给出；不从阶段推算";
        TargetText = "原目标原文（旧F4/装备指引未接入当前UI）：\n" + NewQuest1201ViewSource.Trace +
            "\n原接取NPC：" + NewQuest1201ViewSource.Publisher + "（spawn13154）\n原核验NPC：" + NewQuest1201ViewSource.Verifier +
            "（spawn13420）\n原条件：TalkNPC，prototype1002，数量1，dialogue1201200。\n条件进度：" + progress;
        DescriptionText = NewQuest1201ViewSource.Description + "\nNEW 服务器状态：" + phase +
            "\n模式：" + (value.Mode == NewQuest1201ViewMode.SourceReadOnly ? "只读；接取/提交始终禁用。" : "执行候选；仅显式服务端能力可发出意图。") +
            "\n" + NewQuest1201ViewSource.NewRuleNotice +
            "\n阅读此页不完成对白或任务；NpcName / PlayerName 保留原字面。\n按钮禁用原因见提示；过期/消费后不能复用能力。";
        RewardText = "原奖励记录：70 Exp；无奖励物品。\nNEW 固定70经验预览，不代表已到账。";
        if (value.Receipt is { PersistenceAcknowledged: true } receipt)
            RewardText += receipt.Action == NewQuest1201ViewAction.Submit
                ? $"\n服务器已确认持久化：+{receipt.ExperienceDelta} Exp；该凭证记载经验 {receipt.ExperienceAfter}。"
                : $"\n服务器已确认持久化：{receipt.Action}；本次经验变化 {receipt.ExperienceDelta}。";
        else if (value.Receipt is not null) RewardText += "\n仅有未提交提案/凭证；未视为经验到账。";
        else RewardText += "\n未收到持久化奖励凭证。";
    }

    public string BlockReason(NewQuest1201ViewAction action)
    {
        if (_snapshot is not { } value) return "界面已关闭";
        if (action is not (NewQuest1201ViewAction.Accept or NewQuest1201ViewAction.Submit or NewQuest1201ViewAction.BeginTalk)) return "此界面不支持该动作";
        if (value.Mode != NewQuest1201ViewMode.NewExecutionCandidate) return "只读模式：执行始终禁用";
        if (!value.ServerStateConfirmed) return "未收到服务器已提交状态；提案不授权";
        if (!_hasIntentSink) return "执行接口未接入";
        if (Pending) return "等待服务器确认；不可重复点击";
        bool allowed = action == NewQuest1201ViewAction.Accept ? value.AcceptAllowed :
            action == NewQuest1201ViewAction.BeginTalk ? value.BeginTalkAllowed : value.SubmitAllowed;
        string reason = action == NewQuest1201ViewAction.Accept ? value.AcceptDisabledReason :
            action == NewQuest1201ViewAction.BeginTalk ? "服务器未授予条件对白能力" : value.SubmitDisabledReason;
        if (!allowed) return string.IsNullOrEmpty(reason) ? "服务器未授权此动作" : reason;
        if (action == NewQuest1201ViewAction.BeginTalk && value.Phase != NewQuest1201ViewPhase.Active) return "当前服务器阶段不能开始条件对白";
        var cap = Capability(value, action);
        if (cap is null) return "缺少显式服务器能力";
        if (cap.Action != action || cap.PolicySha256 != value.PolicySha256 || cap.Scope != value.Scope || !TokenShape(cap.OpaqueToken) ||
            cap.ExpiresAfterSeconds is < 1 or > 30 || !Hash(value.Scope.CheckpointSha256) || !TargetScope(action, value.Scope))
            return "服务器能力的模式/来源/目标范围无效";
        if (_spent.Contains(cap.OpaqueToken)) return "此能力已消费；请获取新服务器快照";
        if (!_leases.TryGetValue(cap.OpaqueToken, out var lease) || lease.Scope != cap.Scope) return "能力范围已变化";
        if (_clock.GetElapsedTime(lease.FirstSeen, _clock.GetTimestamp()).TotalSeconds >= Math.Min(lease.Seconds, cap.ExpiresAfterSeconds))
            return "服务器能力已过期；请重新获取";
        return "";
    }

    public bool TryIntent(long generation, NewQuest1201ViewAction action, out NewQuest1201ViewIntent? intent)
    {
        intent = null;
        if (generation != Generation || BlockReason(action) != "" || _snapshot is not { } value) return false;
        var cap = Capability(value, action)!;
        _spent.Add(cap.OpaqueToken); Pending = true;
        intent = new(1201, action, value.PolicySha256, value.Scope, cap.OpaqueToken); return true;
    }
    public void SetPending(bool pending) { if (IsOpen) Pending = pending; }
    public bool Close()
    {
        bool wasOpen = IsOpen; _snapshot = null; Pending = false; Generation++;
        TargetText = DescriptionText = RewardText = ""; return wasOpen;
    }
    // Only the coordinator may call this after a newly authenticated connection.
    public void ResetSession() { Close(); _leases.Clear(); _spent.Clear(); }
    public bool MatchesScope(NewQuest1201ViewScope scope) => _snapshot is { } value && value.Scope == scope;
    private static NewQuest1201ViewCapability? Capability(NewQuest1201ViewSnapshot value, NewQuest1201ViewAction action) => action switch
    {
        NewQuest1201ViewAction.Accept => value.AcceptCapability,
        NewQuest1201ViewAction.Submit => value.SubmitCapability,
        NewQuest1201ViewAction.BeginTalk => value.BeginTalkCapability,
        _ => null
    };
    private static bool TokenShape(string? token) => token is { Length: >= 32 and <= 128 } && token.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
    private static bool Hash(string? text) => text is { Length: 64 } && text.All(char.IsAsciiHexDigit);
    private static bool TargetScope(NewQuest1201ViewAction action, NewQuest1201ViewScope scope) => scope.MapId == 1 &&
        (action == NewQuest1201ViewAction.Accept
            ? scope.EntityId == 100013154 && scope.SpawnId == 13154 && scope.PrototypeId == 1001 && scope.SourceNpcRecordSha256 == NewQuest1201ViewSource.PublisherRecordSha256
            : scope.EntityId == 100013420 && scope.SpawnId == 13420 && scope.PrototypeId == 1002 && scope.SourceNpcRecordSha256 == NewQuest1201ViewSource.VerifierRecordSha256);
    private static void Validate(NewQuest1201ViewSnapshot value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!Enum.IsDefined(value.Mode) || !Enum.IsDefined(value.Phase) || value.PolicySha256 != NewQuest1201ViewSource.PolicySha256 ||
            value.SourceQuestRowSha256 != NewQuest1201ViewSource.QuestRowSha256 || value.Scope is not { } scope ||
            scope.ConnectionGeneration < 1 || scope.MapEpoch < 1 || scope.EntityGeneration < 1 || scope.MapId < 1 || scope.QuestRevision < 0 ||
            scope.EntityId < 1 || scope.SpawnId == 0 || scope.PrototypeId == 0 || !Hash(scope.SourceNpcRecordSha256) ||
            value.ServerStateConfirmed && !Hash(scope.CheckpointSha256) || value.ServerConditionProgress is < 0 or > 1 || value.ServerExperience < 0 ||
            value.AcceptDisabledReason is null || value.SubmitDisabledReason is null || value.AcceptDisabledReason.Length > 2048 || value.SubmitDisabledReason.Length > 2048 ||
            (value.AcceptAllowed ? 1 : 0) + (value.SubmitAllowed ? 1 : 0) + (value.BeginTalkAllowed ? 1 : 0) > 1)
            throw new InvalidDataException("NEW quest1201 presentation snapshot is invalid.");
        if (value.Receipt is { PersistenceAcknowledged: true } receipt && (!value.ServerStateConfirmed ||
            !Hash(receipt.ReceiptSha256) || receipt.QuestRevision != scope.QuestRevision || receipt.CheckpointSha256 != scope.CheckpointSha256 ||
            receipt.Action is not (NewQuest1201ViewAction.Accept or NewQuest1201ViewAction.Talk or NewQuest1201ViewAction.Submit) ||
            value.Phase != (receipt.Action == NewQuest1201ViewAction.Accept ? NewQuest1201ViewPhase.Active :
                receipt.Action == NewQuest1201ViewAction.Talk ? NewQuest1201ViewPhase.Ready : NewQuest1201ViewPhase.Completed) ||
            receipt.ExperienceDelta != (receipt.Action == NewQuest1201ViewAction.Submit ? 70 : 0) || receipt.ExperienceAfter < receipt.ExperienceDelta ||
            value.ServerExperience != receipt.ExperienceAfter))
            throw new InvalidDataException("NEW quest1201 receipt is not a matching persistence acknowledgement.");
    }
}
