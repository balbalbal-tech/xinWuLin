using System.Diagnostics;
using System.Net.Security;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;
// Explicit, unregistered server capability. Clients may choose a destination,
// never the current pose, elapsed time, map, XP or level. No legacy Join changes.
internal sealed class RebindMobileMapSession:IDisposable
{
 internal static string IdentitySha256=>G.Policy.Hash(new{Version=1,Mode="NEW-rebind-authoritative-navigation-v1",Entry=RebindMapEntrySession.IdentitySha256,Speed=NewConfiguredWorldContract.Speed,TickCapMilliseconds=250,Authority="server-stopwatch-source-navigation-root-cas"});
 readonly object gate=new();readonly NewConfiguredManualLevelWorldSave save;readonly NewConfiguredWorldCatalog catalog;
 readonly Queue<NewConfiguredWorldPathPoint> path=new();RebindMapEntrySession map=null!;
 NewConfiguredWorldPosition position;CombatQuestSnapshot? routeRoot;long previous;bool closed;
 RebindMobileMapSession(NewConfiguredManualLevelWorldSave save,NewConfiguredWorldCatalog catalog){this.save=save;this.catalog=catalog;var p=save.Position;position=p with{MapEpoch=checked(p.MapEpoch+1),Revision=checked(p.Revision+1)};}
 internal static RebindMobileMapSession Enter(SslStream transport,NewConfiguredManualLevelWorldSave save,NewOrdinaryCharacterSelectionAuthorization authorization,string selectionId,string identity,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population)
 {
  if(identity!=IdentitySha256||!transport.IsAuthenticated||!transport.IsEncrypted||!transport.IsServer||!save.Aggregate.IsCombinedGuideRebindProfile)throw new InvalidOperationException("mobile_map_explicit_authority_required");
  var result=new RebindMobileMapSession(save,catalog);
  result.map=RebindMapEntrySession.Enter(transport,save,authorization,selectionId,RebindMapEntrySession.IdentitySha256,result.gate,catalog,population,()=>result.position,()=>!result.closed);
  return result;
 }
 internal CombatQuestSnapshot ReadCurrent(){lock(gate){ObjectDisposedException.ThrowIf(closed,this);return map.ReadCurrent();}}
 internal NewRebindGuideFrameRoute AttachTaskDispatcher(SslStream stream,NewGuide1267SourceBinding binding,G.IMonotonicClock clock)
 {lock(gate){_=ReadCurrent();return new(stream,map,catalog,binding,clock,externalReader:true);}}
 internal RebindLevelUpgradeService AttachLevelDispatcher(SslStream stream)
 {lock(gate){_=ReadCurrent();return new(stream,map,RebindLevelUpgradeService.IdentitySha256);}}
 internal NewRebindNpcCandidates ReadNpcCandidates(string selection,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding)
 {lock(gate)return map.WithCurrent((store,lease,journal,root)=>RebindNpcCandidates.Build(root,selection,population,binding));}
 internal NewRebindNpcRoles ReadNpcRoles(string selection,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding)
 {lock(gate)return map.WithCurrent((store,lease,journal,root)=>RebindNpcRoles.Build(root,selection,population,binding));}
 internal bool Moving{get{lock(gate){_=ReadCurrent();return path.Count!=0;}}}
 internal bool RequestDestination(long revision,string rootHash,double x,double z)
 {
  lock(gate)
  {
   var root=ReadCurrent();if(root.StoreRevision!=revision||root.AggregateSha256!=rootHash||!double.IsFinite(x)||!double.IsFinite(z))return false;
   var found=catalog.FindAuthoritativePath(position.ClientMapId,position.X,position.Z,x,z);
   if(found is null||found.Count>NewConfiguredWorldContract.MaximumPathPoints)return false;
   path.Clear();foreach(var p in found)path.Enqueue(p);routeRoot=root;previous=Stopwatch.GetTimestamp();return true;
  }
 }
 internal bool Advance()
 {
  lock(gate)
  {
   var root=ReadCurrent();if(path.Count==0)return false;
   if(routeRoot is null||root.StoreRevision!=routeRoot.StoreRevision||root.AggregateSha256!=routeRoot.AggregateSha256){Stop();return false;}
   long now=Stopwatch.GetTimestamp();double budget=Math.Min(.25,Math.Max(0,(now-previous)/(double)Stopwatch.Frequency))*NewConfiguredWorldContract.Speed;previous=now;
   var next=position;bool changed=false;
   while(path.TryPeek(out var target)&&budget>0)
   {
    double dx=target.X-next.X,dz=target.Z-next.Z,d=Math.Sqrt(dx*dx+dz*dz);
    double x=d<=budget?target.X:next.X+dx/d*budget,z=d<=budget?target.Z:next.Z+dz/d*budget;
    if(!catalog.TryResolveMovementStep(position.ClientMapId,next.X,next.Z,x,z,out var step)){Stop();break;}
    if(step.X!=next.X||step.Z!=next.Z){next=next with{X=step.X,Z=step.Z};changed=true;}
    if(d<=budget){budget-=d;path.Dequeue();}else budget=0;
   }
   if(!changed)return false;
   next=next with{Revision=checked(position.Revision+1)};
   try{NewConfiguredWorldContract.Validate(next);save.Aggregate.UpdateWorld(save.OwnerLease!,root,NewConfiguredQuest1201Save.Stored(next));position=next;routeRoot=map.ReadCurrent();return true;}
   catch{Dispose();throw;} // Commit may have published: no invented rollback/retry.
  }
 }
 internal void Stop(){lock(gate){path.Clear();routeRoot=null;previous=Stopwatch.GetTimestamp();}}
 public void Dispose(){lock(gate){if(closed)return;closed=true;Stop();map?.Dispose();}}
}
