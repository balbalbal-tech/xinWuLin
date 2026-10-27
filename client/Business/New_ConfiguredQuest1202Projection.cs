using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public static class NewConfiguredQuest1202Projection
{
    private static void Require(bool value,string code){if(!value)throw new InvalidDataException("quest1202_client_"+code);}
    private static bool Hash(string? s)=>s is {Length:64}&&s.All(char.IsAsciiHexDigit);
    private static void Common(NewConfiguredQuest1202Result r,NewConfiguredCombatClientContext c,string instance,long previous,string aggregate)
    {
        Require(r.Version==1&&(c.Mode==NewQuest1202ViewSource.ModeId||c.Mode==NewConfiguredAll31CombatProtocol.Mode)&&r.Mode==c.Mode&&r.RegistrySha256==(c.Mode==NewConfiguredAll31CombatProtocol.Mode?NewConfiguredAll31CombatProtocol.RegistrySha256:NewQuest1202ViewSource.RegistrySha256)&&r.SourceQuestSha256==NewQuest1202ViewSource.QuestRowSha256,"profile");
        Require(c.ConnectionGeneration>0&&c.MapId==1&&r.MapId==1&&r.MapEpoch==c.MapEpoch&&r.WorldRevision>=0&&instance.Length>0&&r.CombatInstanceId==instance,"scope");
        Require(r.StoreRevision>=0&&r.StoreRevision>=previous&&Hash(r.AggregateSha256)&&(r.StoreRevision!=previous||r.AggregateSha256==aggregate),"store_fence");
        Require(Enum.TryParse<NewQuest1202ViewPhase>(r.Phase,out var phase)&&Enum.IsDefined(phase)&&r.KillCount is >=0 and <=3&&r.TotalExperience>=0,"state");
        Require(phase switch{NewQuest1202ViewPhase.NotAccepted=>r.KillCount==0,NewQuest1202ViewPhase.Active=>r.KillCount<3,_=>r.KillCount==3},"phase_progress");
    }
    public static void ValidateProgress(NewConfiguredQuest1202Result r,NewConfiguredCombatClientContext c,string instance,long previous,string aggregate)
    {Common(r,c,instance,previous,aggregate);Require(r.Kind=="Progress"&&r.RequestId==0&&r.Code=="Snapshot"&&r.EntityId==0&&r.Generation==0&&r.SourceSpawnId==0&&r.PrototypeId==0&&r.SourceNpcRecordSha256==""&&r.Capability==""&&r.CapabilityAction==""&&r.ExpiresAfterSeconds==0,"progress_shape");}
    public static NewQuest1202ViewSnapshot Project(NewConfiguredQuest1202Result r,NewConfiguredQuest1202Action q,NewConfiguredCombatClientContext c,string instance,long previous,string aggregate)
    {
        Common(r,c,instance,previous,aggregate);
        Require(r.Kind=="Response"&&r.RequestId==q.RequestId&&q.RequestId>0&&r.MapEpoch==q.MapEpoch&&r.WorldRevision==q.WorldRevision&&r.EntityId==q.EntityId&&r.EntityId==100013420&&r.Generation==q.Generation&&r.Generation>0&&r.SourceSpawnId==13420&&r.PrototypeId==1002&&r.SourceNpcRecordSha256==NewQuest1202ViewSource.NpcRecordSha256,"correlation");
        Require(q.Action switch{"Inspect"=>r.Code=="Snapshot","Accept"=>r.Code=="Accepted","Submit"=>r.Code=="Completed",_=>false},"action_result");
        Require(q.Action!="Accept"||r.Phase=="Active"&&r.KillCount==0,"accepted_state");
        Require(q.Action!="Submit"||r.Phase=="Completed"&&r.KillCount==3,"completed_state");
        var s=new NewQuest1202ViewScope(c.ConnectionGeneration,1,r.MapEpoch,r.WorldRevision,r.EntityId,r.SourceSpawnId,r.PrototypeId,r.Generation,r.SourceNpcRecordSha256,r.StoreRevision,r.AggregateSha256);
        NewQuest1202ViewCapability? accept=null,submit=null;
        if(r.Capability!="")
        {Require(q.Action=="Inspect"&&r.CapabilityAction is "Accept" or "Submit"&&r.ExpiresAfterSeconds is >=1 and <=30&&Hash(r.Capability),"capability");Require(r.CapabilityAction=="Accept"?r.Phase=="NotAccepted":r.Phase=="Ready","capability_phase");var cap=new NewQuest1202ViewCapability(Enum.Parse<NewQuest1202ViewAction>(r.CapabilityAction),r.Capability,s,r.ExpiresAfterSeconds);if(cap.Action==NewQuest1202ViewAction.Accept)accept=cap;else submit=cap;}
        else Require(r.CapabilityAction==""&&r.ExpiresAfterSeconds==0,"empty_capability");
        NewQuest1202ViewReceipt? receipt=null;
        if(q.Action=="Submit")
        {var x=r.RewardReceipt;Require(x is {PersistenceAcknowledged:true,Action:"Submit",ExperienceDelta:200}&&x.StoreRevision==r.StoreRevision&&x.AggregateSha256==r.AggregateSha256&&Hash(x.ReceiptSha256)&&x.TotalExperienceAfter==r.TotalExperience,"submit_receipt");receipt=new(true,x!.StoreRevision,x.AggregateSha256,x.ReceiptSha256,NewQuest1202ViewAction.Submit,x.ExperienceDelta,x.TotalExperienceAfter);}
        var result=new NewQuest1202ViewSnapshot(NewQuest1202ViewMode.NewExecutionCandidate,r.Mode,r.RegistrySha256,r.SourceQuestSha256,s,true,Enum.Parse<NewQuest1202ViewPhase>(r.Phase),r.KillCount,r.TotalExperience,accept is not null,submit is not null,"服务器未授予接取能力","服务器未授予提交能力",accept,submit,receipt);
        new NewQuest1202ViewModel().Show(result,true);return result;
    }
}
