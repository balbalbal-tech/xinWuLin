using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

public sealed class NewConfiguredManualLevelQuest1202Session(NewConfiguredManualLevelWorldSave save,Func<NewConfiguredWorldPosition> position,Func<NewConfiguredPopulationSnapshot> roster,NewConfiguredNpcSourceCatalog source):INewConfiguredKillQuestSession
{
    public const string SourceQuestSha256="3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6";
    private NewConfiguredEntity? validatedNpc;private long highest;private Lease? lease;private readonly TimeProvider clock=TimeProvider.System;
    private sealed record Lease(string Token,long At,long Epoch,long WorldRevision,uint Entity,long Generation,long StoreRevision,string AggregateSha256,string Action,Quest1202SubmitAuthorization? Submit);
    public void Invalidate()
    {
        lease=null;
        if(save.IsFaulted)return;
        try{if(save.OwnerLease is {} owner)save.Aggregate.CancelQuest1202Submit(owner);}
        catch(Exception e)when(e is IOException or ObjectDisposedException){/* Local bearer is already retired; never reread a faulted store. */}
    }
    public NewConfiguredQuest1202Result Handle(NewConfiguredQuest1202Action request)
    {
        validatedNpc=null;
        try
        {
            if(request.Version!=1||request.RequestId<=highest||request.RequestId<=0)throw Bad("request_replay");highest=request.RequestId;
            if(request.Action=="Cancel"){Invalidate();return Result(request,"Cancelled");}
            var p=position();var snap=save.Aggregate.Read();
            if(p.ClientMapId!=1||request.MapEpoch!=p.MapEpoch||request.WorldRevision!=p.Revision||snap.Position!=NewConfiguredQuest1201Save.Stored(p))throw Bad("world_fence");
            var actors=roster();var target=actors.Entities.SingleOrDefault(e=>e.Entity.EntityId==request.EntityId);
            if(actors.MapEpoch!=p.MapEpoch||target is null||!target.Alive||target.Generation!=request.Generation||!target.Entity.IsNpc)throw Bad("current_npc_required");
            var e=target.Entity;source.RequireEntity(e);var expected=save.Policy.Verifier;
            if(e.EntityId!=expected.EntityId||e.SourceId!=expected.SpawnId||e.PrototypeId!=expected.PrototypeId||e.SourceRecordSha256!=expected.SourceRecordSha256)throw Bad("source_verifier");
            validatedNpc=e;
            double dx=p.X-e.X,dz=p.Z-e.Z;if(dx*dx+dz*dz>2.25)throw Bad("contact_1_5");
            if(request.Action=="Inspect")
            {
                Invalidate();if(request.Capability!="")throw Bad("inspect_shape");
                if(snap.Quest.Phase==QuestPhase.Completed&&(snap.KillQuest.Phase==KillQuestPhase.NotAccepted||snap.KillQuest.Phase==KillQuestPhase.Ready))
                {
                    var action=snap.KillQuest.Phase==KillQuestPhase.Ready?"Submit":"Accept";
                    var auth=action=="Submit"?save.Aggregate.PrepareQuest1202Submit(save.OwnerLease!,snap,new(Guid.NewGuid().ToString("N"),SourceQuestSha256,save.Policy.Verifier,target.Generation,p.MapEpoch)):null;
                    lease=new(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant(),clock.GetTimestamp(),p.MapEpoch,p.Revision,e.EntityId,target.Generation,snap.StoreRevision,snap.AggregateSha256,action,auth);
                }
                return Result(request,"Snapshot",lease?.Token??"");
            }
            if(request.Action is not ("Accept" or "Submit"))throw Bad("unsupported_action");
            var issued=lease;lease=null;
            if(issued is null||issued.Action!=request.Action||request.Capability is null||request.Capability.Length!=64||!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(request.Capability),Encoding.ASCII.GetBytes(issued.Token))||clock.GetElapsedTime(issued.At,clock.GetTimestamp()).TotalSeconds>=30||issued.Epoch!=p.MapEpoch||issued.WorldRevision!=p.Revision||issued.Entity!=e.EntityId||issued.Generation!=target.Generation||issued.StoreRevision!=snap.StoreRevision||issued.AggregateSha256!=snap.AggregateSha256)throw Bad("capability_invalid_or_expired");
            if(request.Action=="Submit")save.Aggregate.SubmitQuest1202(save.OwnerLease??throw Bad("owner"),snap,issued.Submit??throw Bad("submit_authority"));
            else save.Aggregate.ActivateQuest1202(save.OwnerLease??throw Bad("owner"),snap,new(Guid.NewGuid().ToString("N"),SourceQuestSha256,save.Policy.Verifier,target.Generation,p.MapEpoch));
            return Result(request,request.Action=="Submit"?"Completed":"Accepted");
        }
        catch(ObjectDisposedException){lease=null;return Unknown(request);}
        catch(InvalidOperationException e){Invalidate();return save.IsFaulted?Unknown(request):Result(request,"Rejected:"+e.Message);}
        catch(IOException){Invalidate();return Unknown(request);}
    }
    private NewConfiguredQuest1202Result Result(NewConfiguredQuest1202Action r,string code,string token="")
    {var s=save.Aggregate.Read();var p=position();var receipt=s.KillQuest.RewardReceipt;return new(1,r.RequestId,p.MapEpoch,p.Revision,code,s.KillQuest.Phase.ToString(),s.KillQuest.Count,s.StoreRevision,s.AggregateSha256,token,token==""?0:30,CapabilityAction:token==""?"":lease!.Action,Mode:NewConfiguredAll31CombatProtocol.Mode,RegistrySha256:NewConfiguredAll31CombatProtocol.RegistrySha256,CombatInstanceId:s.Combat?.InstanceId??"",EntityId:r.EntityId,Generation:r.Generation,MapId:p.ClientMapId,TotalExperience:s.TotalExperience,RewardReceipt:receipt is null?null:new(true,s.StoreRevision,s.AggregateSha256,receipt.Sha256,"Submit",receipt.ExperienceDelta,s.TotalExperience),SourceSpawnId:validatedNpc?.SourceId??0,PrototypeId:validatedNpc?.PrototypeId??0,SourceNpcRecordSha256:validatedNpc?.SourceRecordSha256??"");}
    public NewConfiguredQuest1202Result Progress()=>Result(new(1,0,position().MapEpoch,position().Revision,0,0,"Progress"),"Snapshot") with{RewardReceipt=null,Kind="Progress",SourceSpawnId=0,PrototypeId=0,SourceNpcRecordSha256=""};
    private static NewConfiguredQuest1202Result Unknown(NewConfiguredQuest1202Action request)=>new(1,request.RequestId,request.MapEpoch,request.WorldRevision,"CommitOutcomeUnknown","Unknown",0,-1,"",Mode:NewConfiguredAll31CombatProtocol.Mode,RegistrySha256:NewConfiguredAll31CombatProtocol.RegistrySha256);
    private static InvalidOperationException Bad(string code)=>new("quest1202_"+code);
}
