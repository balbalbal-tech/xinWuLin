namespace Jianxia2.Client.UI;

// Presentation only: the authenticated coordinator supplies scope/state/capabilities. No quest eligibility or progress inference.
public enum NewQuest1203ViewMode { SourceReadOnly, NewExecutionCandidate }
public enum NewQuest1203ViewPhase { NotAccepted, Active, Ready, Completed }
public enum NewQuest1203ViewAction { Unknown, Accept, Explore, Submit }
public enum NewQuest1203TargetKind { PublisherNpc, GuideLandmark, VerifierNpc }
public sealed record NewQuest1203ViewScope(long ConnectionGeneration, uint MapId, uint MapType, long MapEpoch,
    long WorldRevision, long StoreRevision, string AggregateSha256, NewQuest1203TargetKind TargetKind,
    uint EntityId, uint SpawnId, uint PrototypeId, long EntityGeneration, uint GuideId, string SourceTargetSha256);
public sealed record NewQuest1203ViewCapability(NewQuest1203ViewAction Action, string OpaqueToken,
    NewQuest1203ViewScope Scope, int ExpiresAfterSeconds);
public sealed record NewQuest1203ViewReceipt(bool PersistenceAcknowledged, long StoreRevision,
    string AggregateSha256, Guid EventId, NewQuest1203ViewAction Action, long ExperienceDelta, long TotalExperienceAfter);
public sealed record NewQuest1203ViewSnapshot(NewQuest1203ViewMode Mode, string PolicyId, string SourceQuestRowSha256,
    NewQuest1203ViewScope Scope, bool ServerStateConfirmed, NewQuest1203ViewPhase Phase, int? ServerConditionProgress,
    long? ServerTotalExperience, bool ActionAllowed, string DisabledReason,
    NewQuest1203ViewCapability? Capability = null, NewQuest1203ViewReceipt? Receipt = null);
public sealed record NewQuest1203ViewIntent(uint QuestId, NewQuest1203ViewAction Action, string PolicyId,
    NewQuest1203ViewScope Scope, string OpaqueCapabilityToken);

public static class NewQuest1203ViewSource
{
    public const uint QuestId = 1203;
    public const string PolicyId = "NEW-quest1203-guide2-explicit-confirm-v1";
    public const string QuestRowSha256 = "eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0";
    public const string PublisherSha256 = "4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4";
    public const string VerifierSha256 = "67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94";
    public const string GuideRowSha256 = "8f7197ba348f5c177b03ab9de23fe63352c2b8759747f6368c93d24462313682";
    public const string Name = "大破辽援";
    public const string Trace = "陪同门派首座上山，观看门派首座击败前来阻拦的[00fc00]辽国援手[-]。";
    public const string Description = "原任务描述缺失（QUEST_DESC / stringCN）；未生成替代描述。";
    public const string Notice = "临时NEW规则：确认探索此地点即可完成本任务条件；尚未恢复原版剧情或战斗。到达、打开窗口不算完成。";
    public const string ExplicitHeading = "NEW地点探索确认，未恢复原剧情";
    public const string ReplacementNotice = "NEW测试替代：暂不执行原陪同/战斗剧情，仅确认Guide2地点";
    public const string ExploreButton = "NEW测试替代\n暂不执行原陪同/战斗剧情\n仅确认Guide2地点";
    public const long RewardExperience = 650;
}

public sealed class NewQuest1203ViewModel
{
    private sealed record Lease(long FirstSeen, int Seconds, NewQuest1203ViewScope Scope);
    private readonly TimeProvider clock;
    private readonly Dictionary<string,Lease> leases=new(StringComparer.Ordinal);
    private readonly HashSet<string> spent=new(StringComparer.Ordinal);
    private NewQuest1203ViewSnapshot? snapshot;
    private bool hasSink;
    public NewQuest1203ViewModel(TimeProvider? time=null){clock=time??TimeProvider.System;}
    public bool IsOpen=>snapshot is not null;
    public bool Pending{get;private set;}
    public long Generation{get;private set;}
    public NewQuest1203ViewSnapshot? Snapshot=>snapshot;
    public string TargetText{get;private set;}="";
    public string DescriptionText{get;private set;}="";
    public string RewardText{get;private set;}="";
    public NewQuest1203ViewAction PrimaryAction=>snapshot is null?NewQuest1203ViewAction.Unknown:ActionFor(snapshot.Scope.TargetKind);
    public bool CanAct=>BlockReason(PrimaryAction)=="";
    public static NewQuest1203ViewAction ActionFor(NewQuest1203TargetKind kind)=>kind switch{NewQuest1203TargetKind.PublisherNpc=>NewQuest1203ViewAction.Accept,NewQuest1203TargetKind.GuideLandmark=>NewQuest1203ViewAction.Explore,NewQuest1203TargetKind.VerifierNpc=>NewQuest1203ViewAction.Submit,_=>NewQuest1203ViewAction.Unknown};
    public void Show(NewQuest1203ViewSnapshot value,bool hasIntentSink)
    {
        Validate(value);
        if(snapshot is{} old && (old.Scope!=value.Scope||old.Capability?.OpaqueToken!=value.Capability?.OpaqueToken)) Retire(old.Capability);
        if(value.Capability is{} cap&&Token(cap.OpaqueToken)&&!leases.ContainsKey(cap.OpaqueToken))
        {if(leases.Count>=256)throw new InvalidDataException("quest1203_ui_capability_history_budget");leases.Add(cap.OpaqueToken,new(clock.GetTimestamp(),cap.ExpiresAfterSeconds,cap.Scope));}
        snapshot=value;hasSink=hasIntentSink;Pending=false;Generation++;
        string progress=value.ServerStateConfirmed&&value.ServerConditionProgress is int n?$"{n}/1（服务器）":"未给出；不从到达或窗口推算";
        TargetText="原目标原文（不表示当前已恢复该剧情）：\n"+NewQuest1203ViewSource.Trace+
            "\n原接取NPC：少林俗家首座玄悲（spawn13420 / prototype1002）。\n原交付NPC：武林盟精英护卫（spawn13548 / prototype1067）。\n原前置任务：1202。\n原条件：PlayExplorer，Guide2（原地标耶律飞鸿，地图1/type1），次数1；不是NEW旅行传送使。\n服务器条件进度："+progress;
        DescriptionText=NewQuest1203ViewSource.ReplacementNotice+"\n"+NewQuest1203ViewSource.ExplicitHeading+"\n"+NewQuest1203ViewSource.Notice+"\n"+NewQuest1203ViewSource.Description+
            "\n只有服务器核实真实Guide2三维范围1.5并授予10秒一次能力后，显式点击确认才发送意图；开窗、到达、关窗均不完成。\nNEW服务器状态："+(value.ServerStateConfirmed?value.Phase.ToString():"未确认")+
            "\n原剧情、首座战斗和过场均未恢复；此NEW替代规则不冒充原版事件。";
        RewardText="原奖励记录：650 Exp；无奖励物品。\nNEW固定650经验预览（chance=0临时解释），不代表已到账。";
        if(value.ServerStateConfirmed&&value.ServerTotalExperience is long xp)RewardText+=$"\n服务器当前总经验：{xp}。";
        if(value.Receipt is{PersistenceAcknowledged:true} receipt)
            RewardText+=receipt.Action==NewQuest1203ViewAction.Submit?$"\n本次服务器已确认持久化：+{receipt.ExperienceDelta} Exp；总经验 {receipt.TotalExperienceAfter}。":$"\n本次服务器已确认持久化：{receipt.Action}；经验变化0。";
        else RewardText+="\n未收到本次持久化奖励凭证；不自行计算总经验。";
    }
    public string BlockReason(NewQuest1203ViewAction action)
    {
        if(snapshot is not{} value)return "界面已关闭";
        if(action==NewQuest1203ViewAction.Unknown||action!=ActionFor(value.Scope.TargetKind))return "动作与原目标类型不符";
        if(value.Mode!=NewQuest1203ViewMode.NewExecutionCandidate)return "只读：执行禁用";
        if(!value.ServerStateConfirmed||!hasSink)return "缺少服务器确认或执行接口";
        if(Pending)return "等待服务器确认，不可重复点击";
        if(!value.ActionAllowed)return value.DisabledReason.Length==0?"服务器未授权此动作":value.DisabledReason;
        var phase=action switch{NewQuest1203ViewAction.Accept=>NewQuest1203ViewPhase.NotAccepted,NewQuest1203ViewAction.Explore=>NewQuest1203ViewPhase.Active,_=>NewQuest1203ViewPhase.Ready};
        if(value.Phase!=phase)return "状态与动作不符";
        if(value.Capability is not{} cap||cap.Action!=action||cap.Scope!=value.Scope||!Token(cap.OpaqueToken)||cap.ExpiresAfterSeconds is <1 or >10)return "缺少有效的10秒一次服务器能力";
        if(spent.Contains(cap.OpaqueToken))return "能力已消费或取消";
        if(!leases.TryGetValue(cap.OpaqueToken,out var lease)||lease.Scope!=cap.Scope)return "能力范围已变化";
        double elapsed=clock.TimestampFrequency<=0?double.NaN:clock.GetElapsedTime(lease.FirstSeen,clock.GetTimestamp()).TotalSeconds;
        if(!double.IsFinite(elapsed)||elapsed<0||elapsed>=Math.Min(lease.Seconds,cap.ExpiresAfterSeconds))return "服务器能力已过期";
        return "";
    }
    public bool TryIntent(long generation,NewQuest1203ViewAction action,out NewQuest1203ViewIntent? intent)
    {
        intent=null;if(generation!=Generation||BlockReason(action)!=""||snapshot is not{} value)return false;
        var cap=value.Capability!;spent.Add(cap.OpaqueToken);Pending=true;
        intent=new(1203,action,value.PolicyId,value.Scope,cap.OpaqueToken);return true;
    }
    public void SetPending(bool pending){if(IsOpen)Pending=pending;}
    private void Retire(NewQuest1203ViewCapability? cap){if(cap is not null&&Token(cap.OpaqueToken))spent.Add(cap.OpaqueToken);}
    public bool Close(){bool open=IsOpen;Retire(snapshot?.Capability);snapshot=null;Pending=false;Generation++;TargetText=DescriptionText=RewardText="";return open;}
    public void ResetSession(){Close();leases.Clear();spent.Clear();}
    public bool MatchesScope(NewQuest1203ViewScope current)=>snapshot?.Scope==current;
    private static bool Token(string? s)=>s is{Length:>=32 and <=128}&&s.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '_');
    private static bool Hash(string? s)=>s is{Length:64}&&s.All(char.IsAsciiHexDigit);
    private static bool Target(NewQuest1203ViewScope s)=>s.MapId==1&&s.MapType==1&&(s.TargetKind switch
    {
        NewQuest1203TargetKind.PublisherNpc=>s.EntityId==100013420&&s.SpawnId==13420&&s.PrototypeId==1002&&s.EntityGeneration>0&&s.GuideId==0&&s.SourceTargetSha256==NewQuest1203ViewSource.PublisherSha256,
        NewQuest1203TargetKind.VerifierNpc=>s.EntityId==100013548&&s.SpawnId==13548&&s.PrototypeId==1067&&s.EntityGeneration>0&&s.GuideId==0&&s.SourceTargetSha256==NewQuest1203ViewSource.VerifierSha256,
        NewQuest1203TargetKind.GuideLandmark=>s.EntityId==0&&s.SpawnId==0&&s.PrototypeId==0&&s.EntityGeneration==0&&s.GuideId==2&&s.SourceTargetSha256==NewQuest1203ViewSource.GuideRowSha256,
        _=>false
    });
    private static void Validate(NewQuest1203ViewSnapshot v)
    {
        ArgumentNullException.ThrowIfNull(v);
        if(!Enum.IsDefined(v.Mode)||!Enum.IsDefined(v.Phase)||v.PolicyId!=NewQuest1203ViewSource.PolicyId||v.SourceQuestRowSha256!=NewQuest1203ViewSource.QuestRowSha256||v.Scope is not{} s||s.ConnectionGeneration<1||s.MapEpoch<1||s.WorldRevision<0||s.StoreRevision<0||!Hash(s.AggregateSha256)||!Target(s)||v.ServerConditionProgress is <0 or >1||v.ServerTotalExperience<0||v.DisabledReason is null||v.DisabledReason.Length>2048)throw new InvalidDataException("quest1203_ui_snapshot_invalid");
        if(v.ServerStateConfirmed&&v.ServerConditionProgress is int n&&(v.Phase is NewQuest1203ViewPhase.NotAccepted or NewQuest1203ViewPhase.Active?n!=0:n!=1))throw new InvalidDataException("quest1203_ui_phase_progress_contradiction");
        if(v.Receipt is{PersistenceAcknowledged:true} r&&(!v.ServerStateConfirmed||r.EventId==Guid.Empty||r.StoreRevision!=s.StoreRevision||r.AggregateSha256!=s.AggregateSha256||r.Action==NewQuest1203ViewAction.Unknown||r.Action!=ActionFor(s.TargetKind)||v.Phase!=(r.Action switch{NewQuest1203ViewAction.Accept=>NewQuest1203ViewPhase.Active,NewQuest1203ViewAction.Explore=>NewQuest1203ViewPhase.Ready,_=>NewQuest1203ViewPhase.Completed})||r.ExperienceDelta!=(r.Action==NewQuest1203ViewAction.Submit?650:0)||r.TotalExperienceAfter<r.ExperienceDelta||r.TotalExperienceAfter!=v.ServerTotalExperience))throw new InvalidDataException("quest1203_ui_receipt_not_current_commit");
    }
}

// Optional pure request fence for the authenticated coordinator. A closed/cancelled request cannot reopen UI.
// No wire decoding or authorization here; receipt/progress provenance remains coordinator-owned.
public sealed class NewQuest1203ViewAdmission
{
    private readonly TimeProvider clock;
    private long highest, pending, issuedAt;
    private NewQuest1203ViewScope? expected;
    public NewQuest1203ViewAdmission(TimeProvider? time=null){clock=time??TimeProvider.System;}
    public bool Pending=>pending>0;
    public void Expect(long requestId,NewQuest1203ViewScope scope)
    {if(requestId<=highest)throw new InvalidDataException("quest1203_ui_request_sequence");highest=pending=requestId;expected=scope;issuedAt=clock.GetTimestamp();}
    public void Cancel(){pending=0;expected=null;}
    public bool TryAdmit(long requestId,NewQuest1203ViewScope current,NewQuest1203ViewSnapshot value)
    {
        if(pending==0||requestId!=pending)return false;
        var old=expected;Cancel();double elapsed=clock.TimestampFrequency<=0?double.NaN:clock.GetElapsedTime(issuedAt,clock.GetTimestamp()).TotalSeconds;
        if(old is null||!double.IsFinite(elapsed)||elapsed<0||elapsed>=10||!SameTarget(old,current)||!SameTarget(old,value.Scope)||value.Scope.StoreRevision<old.StoreRevision||value.Scope.StoreRevision<current.StoreRevision||value.Scope.StoreRevision==current.StoreRevision&&value.Scope.AggregateSha256!=current.AggregateSha256||value.Scope.StoreRevision==old.StoreRevision&&value.Scope.AggregateSha256!=old.AggregateSha256)return false;
        new NewQuest1203ViewModel(clock).Show(value,false);return true;
    }
    private static bool SameTarget(NewQuest1203ViewScope a,NewQuest1203ViewScope b)=>a with{StoreRevision=b.StoreRevision,AggregateSha256=b.AggregateSha256}==b;
}

public sealed record NewQuest1203ExploreEntryState(bool AuthenticatedServerState, bool ExplicitTestProfile,
    string PolicyId, string SourceQuestRowSha256, NewQuest1203ViewPhase Phase, NewQuest1203ViewScope GuideScope, bool ServerActorAlive);
// Entry intent is ONLY an Open/Explore prompt request. No confirmation token or condition/XP fields.
public sealed record NewQuest1203ExploreOpenIntent(string PolicyId, NewQuest1203ViewScope Scope);
public sealed class NewQuest1203ExploreEntryModel
{
    private NewQuest1203ExploreEntryState? state;
    public long Generation{get;private set;}
    public bool Pending{get;private set;}
    public string Feedback{get;private set;}="";
    public bool Visible=>state is{AuthenticatedServerState:true,ExplicitTestProfile:true,Phase:NewQuest1203ViewPhase.Active,ServerActorAlive:true};
    public bool CanOpen=>Visible&&!Pending;
    public void Bind(NewQuest1203ExploreEntryState value)
    {
        var s=value.GuideScope;
        if(value.PolicyId!=NewQuest1203ViewSource.PolicyId||value.SourceQuestRowSha256!=NewQuest1203ViewSource.QuestRowSha256||s.TargetKind!=NewQuest1203TargetKind.GuideLandmark||s.MapId!=1||s.MapType!=1||s.GuideId!=2||s.EntityId!=0||s.SpawnId!=0||s.PrototypeId!=0||s.EntityGeneration!=0||s.SourceTargetSha256!=NewQuest1203ViewSource.GuideRowSha256||s.ConnectionGeneration<=0||s.MapEpoch<=0||s.WorldRevision<0||s.StoreRevision<0||s.AggregateSha256 is not{Length:64}||!s.AggregateSha256.All(char.IsAsciiHexDigit))throw new InvalidDataException("quest1203_entry_scope");
        if(state?.GuideScope!=s){Pending=false;Feedback="";}state=value;Generation++;
    }
    public bool TryOpen(long generation,out NewQuest1203ExploreOpenIntent? intent)
    {intent=null;if(generation!=Generation||!CanOpen||state is null)return false;Pending=true;Feedback="等待服务器核验Guide2范围；未确认探索";intent=new(state.PolicyId,state.GuideScope);return true;}
    public void ServerFeedback(string text){if(state is null)return;Pending=false;Feedback="服务器："+(text.Length>512?text[..512]:text);Generation++;}
    public void Cancel(){Pending=false;Feedback="已取消核验；未完成探索";Generation++;}
    public void Invalidate(){state=null;Pending=false;Feedback="";Generation++;}
}
