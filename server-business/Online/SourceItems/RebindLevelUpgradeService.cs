using System.Net.Security;
using System.Runtime.CompilerServices;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;
// Explicit server capability only. No wire registration, XP grant or client level input.
internal sealed class RebindLevelUpgradeService:IDisposable
{
 internal static string IdentitySha256=>G.Policy.Hash(new{Version=1,Mode="NEW-rebind-explicit-manual-level-v1",Entry=RebindMapEntrySession.IdentitySha256,Authority="durable-source-cost-one-root-one-use",Automatic=false});
 internal sealed record Intent(long StoreRevision,string RootSha256,int FromLevel,int ToLevel,long ExperienceCost,long AvailableExperience);
 static readonly ConditionalWeakTable<RebindMapEntrySession,object> Claims=new();
 readonly RebindMapEntrySession map;LevelUpgradeAuthorization? capability;Intent? pending;bool closed;
 internal RebindLevelUpgradeService(SslStream stream,RebindMapEntrySession map,string identity)
 {if(identity!=IdentitySha256||!stream.IsAuthenticated||!stream.IsEncrypted||!stream.IsServer)throw new InvalidOperationException("level_explicit_authority_required");map.RequireTransport(stream);lock(Claims){if(Claims.TryGetValue(map,out _))throw new InvalidOperationException("level_owner_already_claimed");Claims.Add(map,new());}this.map=map;}
 internal Intent Prepare(long revision,string hash)
 {
  lock(map.Gate){ObjectDisposedException.ThrowIf(closed,this);return map.WithCurrent((store,lease,journal,root)=>{
   if(root.StoreRevision!=revision||root.AggregateSha256!=hash)throw new InvalidOperationException("level_stale_root");
   CancelCore(store,lease);var fence=new GuideWorldFence(root.Position,root.ConnectionGeneration,true);
   capability=store.PrepareLevelUpgrade(lease,root,fence);
   return pending=new(root.StoreRevision,root.AggregateSha256,root.DerivedLevel,checked(root.DerivedLevel+1),capability.QuotedExperienceCost,root.AvailableExperience);
  });}
 }
 internal CombatQuestSnapshot Confirm(Intent intent)
 {
  lock(map.Gate){ObjectDisposedException.ThrowIf(closed,this);
   if(!ReferenceEquals(intent,pending)||capability is null)throw new InvalidOperationException("level_foreign_or_retired_intent");
   var cap=capability;pending=null;capability=null;
   return map.WithCurrent((store,lease,journal,root)=>{
    if(root.StoreRevision!=intent.StoreRevision||root.AggregateSha256!=intent.RootSha256){store.CancelLevelUpgrade(lease);throw new InvalidOperationException("level_intent_root_changed");}
    return store.ConfirmLevelUpgrade(lease,root,cap,new(root.Position,root.ConnectionGeneration,true));
   });
  }
 }
 internal void Cancel(){lock(map.Gate){ObjectDisposedException.ThrowIf(closed,this);map.WithCurrent((store,lease,journal,root)=>{CancelCore(store,lease);return true;});}}
 void CancelCore(FreshCombatQuestStore store,AggregateLease lease){if(capability is not null)store.CancelLevelUpgrade(lease);capability=null;pending=null;}
 public void Dispose(){lock(map.Gate){if(closed)return;try{if(capability is not null)Cancel();}finally{closed=true;capability=null;pending=null;}}}
}
