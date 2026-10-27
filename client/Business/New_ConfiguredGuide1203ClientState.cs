using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed record NewConfiguredGuideClientContext(long ConnectionGeneration,long ServerConnectionGeneration,uint MapId,uint MapType,long MapEpoch,long WorldRevision);
public sealed record NewConfiguredGuideClientDelivery(string Kind,string Code,NewQuest1203ViewSnapshot? Snapshot=null);
// Pure authenticated-transport presentation boundary. No server authority, storage assembly or client completion inference.
public sealed class NewConfiguredGuide1203ClientState
{
    private readonly TimeProvider clock;
    private NewConfiguredGuideClientContext? bound,issuedContext;
    private NewConfiguredGuide1203Request? pending;
    private NewConfiguredGuide1203Npc? issuedNpc;
    private NewQuest1203ViewSnapshot? promptSnapshot;
    private long sequence,issuedAt,promptAt;
    public NewConfiguredGuide1203View? View{get;private set;}
    public bool Pending=>pending is not null;
    public bool HasPrompt=>promptSnapshot?.Capability is not null;
    public NewConfiguredGuide1203Request? PendingRequest=>pending;
    public NewConfiguredGuide1203ClientState(TimeProvider? time=null){clock=time??TimeProvider.System;}
    private static bool Hash(string? s)=>s is{Length:64}&&s.All(char.IsAsciiHexDigit);
    private static void Require([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)] bool condition,string reason){if(!condition)throw new InvalidDataException("guide1203_client_"+reason);}
    private static bool Valid(NewConfiguredGuideClientContext c)=>c.ConnectionGeneration>0&&c.ServerConnectionGeneration>0&&c.MapId==1&&c.MapType==1&&c.MapEpoch>0&&c.WorldRevision>0;
    private bool Bound(NewConfiguredGuideClientContext c)=>bound is{} b&&Valid(c)&&b.ConnectionGeneration==c.ConnectionGeneration&&b.ServerConnectionGeneration==c.ServerConnectionGeneration&&b.MapEpoch==c.MapEpoch&&b.MapId==c.MapId&&b.MapType==c.MapType;
    public void Bind(NewConfiguredGuideClientContext c){Reset();Require(Valid(c),"bind_scope");bound=c;}
    public void Reset(){bound=issuedContext=null;pending=null;issuedNpc=null;promptSnapshot=null;View=null;}
    public void Retire(){pending=null;issuedContext=null;issuedNpc=null;promptSnapshot=null;}
    public bool Expired
    {
        get{if(!Pending&&!HasPrompt)return false;double e=clock.TimestampFrequency<=0?double.NaN:clock.GetElapsedTime(Pending?issuedAt:promptAt,clock.GetTimestamp()).TotalSeconds;return !double.IsFinite(e)||e<0||e>=10;}
    }
    public bool ScopeCurrent(NewConfiguredGuideClientContext c)=>Bound(c)&&(issuedContext is null||issuedContext.WorldRevision==c.WorldRevision);
    private NewConfiguredGuide1203Request Issue(NewConfiguredGuideClientContext c,NewConfiguredGuideOperation op,NewConfiguredGuideAction action,uint target,Guid token,NewConfiguredGuide1203Npc? npc=null)
    {Require(Bound(c)&&!Pending,"issue_scope_or_pending");issuedContext=c;issuedNpc=npc;issuedAt=clock.GetTimestamp();return pending=new(checked(++sequence),c.MapEpoch,c.WorldRevision,op,action,target,token);}
    public NewConfiguredGuide1203Request Read(NewConfiguredGuideClientContext c){Retire();return Issue(c,NewConfiguredGuideOperation.Read,NewConfiguredGuideAction.Accept,0,Guid.Empty);}
    public NewConfiguredGuide1203Request Open(NewConfiguredGuideClientContext c,NewConfiguredGuideAction action,NewConfiguredGuide1203Npc? npc)
    {
        Retire();Require(Enum.IsDefined(action),"open_action");if(action==NewConfiguredGuideAction.Explore)Require(npc is null&&View?.Phase=="Active","explore_requires_server_active");else RequireNpc(npc,c,action);
        return Issue(c,NewConfiguredGuideOperation.Open,action,npc?.EntityId??0,Guid.Empty,npc);
    }
    public NewConfiguredGuide1203Request? Confirm(NewConfiguredGuideClientContext c,NewQuest1203ViewIntent intent)
    {
        if(!Bound(c)||Pending||Expired||promptSnapshot is not{} s||s.Capability is not{} cap||intent.QuestId!=1203||intent.PolicyId!=s.PolicyId||intent.Scope!=s.Scope||intent.Action!=cap.Action||intent.OpaqueCapabilityToken!=cap.OpaqueToken||c.WorldRevision!=s.Scope.WorldRevision)return null;
        Require(Guid.TryParseExact(cap.OpaqueToken,"N",out var token)&&token!=Guid.Empty,"token_shape");var npc=issuedNpc;promptSnapshot=null;
        return Issue(c,NewConfiguredGuideOperation.Confirm,Enum.Parse<NewConfiguredGuideAction>(intent.Action.ToString()),s.Scope.EntityId,token,npc);
    }
    public NewConfiguredGuide1203Request? Cancel(NewConfiguredGuideClientContext? c)
    {bool had=Pending||HasPrompt;Retire();return had&&c is not null&&Bound(c)?new(checked(++sequence),c.MapEpoch,c.WorldRevision,NewConfiguredGuideOperation.Cancel,NewConfiguredGuideAction.Accept,0,Guid.Empty):null;}
    public NewConfiguredGuideClientDelivery Receive(NewConfiguredGuide1203Reply r,NewConfiguredGuideClientContext c,NewConfiguredGuide1203Npc? currentNpc)
    {
        if(pending is not{} q||r.RequestId!=q.RequestId)return new("Ignored","retired_or_foreign");
        var before=View;var expectedNpc=issuedNpc;var issued=issuedContext;bool expired=Expired;pending=null;
        if(!Bound(c)||issued!=c||expired){Retire();return new("Ignored","stale_scope_or_timeout");}
        Require(r.Version==1&&r.Mode==NewConfiguredGuide1203Protocol.Mode&&r.PolicyId==NewQuest1203ViewSource.PolicyId&&r.SourceQuestRowSha256==NewQuest1203ViewSource.QuestRowSha256,"profile");
        Require(r.MapId==c.MapId&&r.MapType==c.MapType&&r.MapEpoch==c.MapEpoch&&r.WorldRevision==c.WorldRevision&&r.ServerConnectionGeneration==c.ServerConnectionGeneration,"response_scope");
        Require(r.Code is{Length:>0 and <=128}&&!r.Code.Any(char.IsControl),"result_code");
        if(r.Code is "authority_uncertain" or "commit_uncertain" or "cancel_uncertain" or "session_closed" or "source_changed_after_authority" or "host_mapping_uncertain" or "world_changed_after_authority" or "host_session_closed"){Reset();throw new InvalidDataException("guide1203_commit_outcome_unknown_no_retry:"+r.Code);}
        if(!r.Accepted){Require(r.Prompt is null&&r.Receipt is null,"rejected_capability_or_receipt");Retire();return new("Rejected",r.Code);}
        string expectedCode=q.Operation switch{NewConfiguredGuideOperation.Read=>"state",NewConfiguredGuideOperation.Open=>"prompt",NewConfiguredGuideOperation.Confirm=>"committed",_=>"invalid"};Require(r.Code==expectedCode,"operation_result");
        var v=r.View??throw new InvalidDataException("guide1203_missing_view");ValidateView(v);
        if(before is not null)Require(v.StoreRevision>=before.StoreRevision&&(v.StoreRevision!=before.StoreRevision||v==before),"view_rollback_or_equivocation");
        if(q.TargetEntityId!=0){RequireNpc(r.SourceNpc,c,q.Action);Require(currentNpc==expectedNpc&&r.SourceNpc==expectedNpc,"npc_current_roster_mismatch");}else Require(r.SourceNpc is null,"guide_or_read_fake_npc");
        if(q.Operation==NewConfiguredGuideOperation.Read){Require(r.Prompt is null&&r.Receipt is null,"read_must_not_authorize_or_claim_reward");View=v;issuedContext=null;return new("State",r.Code);}
        var scope=Scope(c,v,q.Action,r.SourceNpc);
        NewQuest1203ViewCapability? cap=null;NewQuest1203ViewReceipt? receipt=null;
        if(q.Operation==NewConfiguredGuideOperation.Open)
        {
            Require(r.Receipt is null&&r.Prompt is not null,"prompt_shape");var p=r.Prompt!;
            Require(p.Token!=Guid.Empty&&p.Action==q.Action.ToString()&&p.TargetEntityId==q.TargetEntityId&&p.ExpiresAfterMilliseconds is >0 and <=10000&&p.ExpiresAfterMilliseconds%1000==0&&p.MapEpoch==c.MapEpoch&&p.WorldRevision==c.WorldRevision&&p.ServerConnectionGeneration==c.ServerConnectionGeneration,"prompt_scope");
            Require(p.SourceTargetId==(q.Action==NewConfiguredGuideAction.Explore?2u:scope.SpawnId)&&p.SourceTargetSha256==scope.SourceTargetSha256&&p.HashDomain==(q.Action==NewConfiguredGuideAction.Explore?"CanonicalDecodedLandmarkRowSha256":"BinarySpawnRowSha256"),"prompt_source_domain");
            Require(p.Notice==Notice(q.Action)&&p.ButtonText==Button(q.Action),"prompt_notice");
            cap=new(Enum.Parse<NewQuest1203ViewAction>(p.Action),p.Token.ToString("N"),scope,p.ExpiresAfterMilliseconds/1000);promptAt=clock.GetTimestamp();
        }
        else
        {
            Require(r.Prompt is null&&before is not null&&v.StoreRevision==before.StoreRevision+1&&v.AggregateSha256!=before.AggregateSha256,"commit_store_fence");
            var ack=r.Receipt;Require(ack is{PersistenceAcknowledged:true}&&ack.Action==q.Action.ToString()&&ack.EventId!=Guid.Empty&&ack.StoreRevision==v.StoreRevision&&ack.AggregateSha256==v.AggregateSha256&&ack.TotalExperienceAfter==v.TotalExperience,"current_receipt");
            long delta=q.Action==NewConfiguredGuideAction.Submit?650:0;Require(ack!.ExperienceDelta==delta&&v.TotalExperience==checked(before!.TotalExperience+delta),"receipt_delta");
            Require(q.Action switch{NewConfiguredGuideAction.Accept=>before.Phase=="NotAccepted"&&v.Phase=="Active"&&ack.EventId==v.QuestInstance,NewConfiguredGuideAction.Explore=>before.Phase=="Active"&&v.Phase=="Ready"&&v.QuestInstance==before.QuestInstance&&ack.EventId==v.ExplorationEvent,_=>before.Phase=="Ready"&&v.Phase=="Completed"&&v.QuestInstance==before.QuestInstance&&v.ExplorationEvent==before.ExplorationEvent&&ack.EventId==v.SubmissionEvent},"receipt_event_transition");
            receipt=new(true,v.StoreRevision,v.AggregateSha256,ack.EventId,Enum.Parse<NewQuest1203ViewAction>(ack.Action),ack.ExperienceDelta,v.TotalExperience);
        }
        var snapshot=new NewQuest1203ViewSnapshot(NewQuest1203ViewMode.NewExecutionCandidate,r.PolicyId,r.SourceQuestRowSha256,scope,true,Enum.Parse<NewQuest1203ViewPhase>(v.Phase),v.ExplorationEvent is null?0:1,v.TotalExperience,cap is not null,"服务器未授予此动作能力",cap,receipt);
        var check=new NewQuest1203ViewModel(clock);check.Show(snapshot,true);Require(cap is null||check.CanAct,"prompt_phase_action");
        View=v;promptSnapshot=cap is null?null:snapshot;return new(cap is null?"Committed":"Prompt",r.Code,snapshot);
    }
    public NewQuest1203ExploreEntryState? Entry(NewConfiguredGuideClientContext c)
    {if(!Bound(c)||View is null)return null;return new(true,true,NewQuest1203ViewSource.PolicyId,NewQuest1203ViewSource.QuestRowSha256,Enum.Parse<NewQuest1203ViewPhase>(View.Phase),Scope(c,View,NewConfiguredGuideAction.Explore,null),true);}
    public static NewQuest1203ViewScope Scope(NewConfiguredGuideClientContext c,NewConfiguredGuide1203View v,NewConfiguredGuideAction action,NewConfiguredGuide1203Npc? npc)
        =>new(c.ConnectionGeneration,c.MapId,c.MapType,c.MapEpoch,c.WorldRevision,v.StoreRevision,v.AggregateSha256,action switch{NewConfiguredGuideAction.Accept=>NewQuest1203TargetKind.PublisherNpc,NewConfiguredGuideAction.Explore=>NewQuest1203TargetKind.GuideLandmark,_=>NewQuest1203TargetKind.VerifierNpc},npc?.EntityId??0,npc?.SpawnId??0,npc?.PrototypeId??0,npc?.Generation??0,action==NewConfiguredGuideAction.Explore?2u:0,npc?.SourceRecordSha256??NewQuest1203ViewSource.GuideRowSha256);
    private static void ValidateView(NewConfiguredGuide1203View v)
    {
        Require(Enum.TryParse<NewQuest1203ViewPhase>(v.Phase,out var phase)&&Enum.IsDefined(phase)&&v.StoreRevision>=0&&Hash(v.AggregateSha256)&&v.TotalExperience>=0,"view_shape");
        Require(phase==NewQuest1203ViewPhase.NotAccepted?v.QuestInstance==Guid.Empty&&v.ExplorationEvent is null&&v.SubmissionEvent is null:v.QuestInstance!=Guid.Empty,"quest_instance");
        Require(phase switch{NewQuest1203ViewPhase.NotAccepted or NewQuest1203ViewPhase.Active=>v.ExplorationEvent is null&&v.SubmissionEvent is null,NewQuest1203ViewPhase.Ready=>v.ExplorationEvent is{} e&&e!=Guid.Empty&&v.SubmissionEvent is null,_=>v.ExplorationEvent is{} e&&e!=Guid.Empty&&v.SubmissionEvent is{} done&&done!=Guid.Empty},"view_events");
    }
    private static void RequireNpc(NewConfiguredGuide1203Npc? n,NewConfiguredGuideClientContext c,NewConfiguredGuideAction action)
    {
        bool accept=action==NewConfiguredGuideAction.Accept;Require(action!=NewConfiguredGuideAction.Explore&&n is not null&&n.Alive&&n.EntityId==(accept?100013420u:100013548u)&&n.SpawnId==(accept?13420u:13548u)&&n.PrototypeId==(accept?1002u:1067u)&&n.Generation>0&&n.MapId==1&&n.MapEpoch==c.MapEpoch&&n.Role=="Npc"&&n.SourceTable=="creature_spawn"&&n.SourceRecordSha256==(accept?NewQuest1203ViewSource.PublisherSha256:NewQuest1203ViewSource.VerifierSha256),"npc_source");
    }
    public static string Notice(NewConfiguredGuideAction a)=>a==NewConfiguredGuideAction.Accept?"临时NEW任务：大破辽援。到指定地点后需再次点击确认探索；不代表原版剧情或战斗已恢复。":a==NewConfiguredGuideAction.Explore?NewQuest1203ViewSource.Notice:"临时NEW规则：向武林盟精英护卫交付，获得650经验；奖励仅记入同一服务器存档一次。";
    public static string Button(NewConfiguredGuideAction a)=>a==NewConfiguredGuideAction.Accept?"确认接取（临时NEW任务）":a==NewConfiguredGuideAction.Explore?"确认探索（临时NEW规则）":"确认交付（650经验）";
}
