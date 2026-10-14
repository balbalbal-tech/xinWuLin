using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
var hero=ObjGuid.Create(77,11);var npc=ObjGuid.Create(24849,10);var instance=InstGuid.Create(1,25,1);
var map=new MobileMapPresentation(Guid.NewGuid(),1,1,hero,instance,new(20,0,30));
MobileBootstrapSnapshot Snapshot(MobileHeroPresentation? h,MobileNpcPresentation? n)=>new(map,true,h,n is null?new Dictionary<ObjGuid,MobileNpcPresentation>():new Dictionary<ObjGuid,MobileNpcPresentation>{{npc,n}});
var h=new MobileHeroPresentation(hero,instance,new(20,0,30),900,"hero",1,100,100,0,false);
var n=new MobileNpcPresentation(npc,instance,new(74,0,79),"npc",80);
if(!args.Contains("--late-failure-only"))
foreach(bool isHero in new[]{true,false})foreach(bool pending in new[]{false,true}){
 var guid=isHero?hero:npc;object old=isHero?h:n;var original=isHero?Snapshot(h,null):Snapshot(null,n);
 var replacement=isHero?Snapshot(h with{},null):Snapshot(null,n with{});
 var view=new AdventureView();view.Seed(original,guid,old,pending);
 if(pending){Check(view.PendingCurrent(guid),"original pending admitted");view.SnapshotOnly(replacement);Check(!view.PendingCurrent(guid),"replacement invalidates old pending even if value-equal");}
 CancellationToken oldToken=pending?view.PendingToken(guid):default;
 view.Apply(replacement);
 Check(view.Started==1&&view.ActiveLoads==1,"sameGUID replacement starts exactly one new actor load");
 Check(view.Released==(pending?0:1),"old published actor released exactly once");
 if(pending)Check(oldToken.IsCancellationRequested,"old pending cancellation requested");
 Check(view.PendingCurrent(guid),"new pending owns latest creation");
 view.Apply(replacement);Check(view.Started==1&&view.Released==(pending?0:1),"unchanged snapshot does not restart actors");
 Check(view.HasNpc==!isHero,"NPC diagnostics preserved");
}
foreach(bool isHero in new[]{true,false})
{
 var guid=isHero?hero:npc;object projection=isHero?h:n;var original=isHero?Snapshot(h,null):Snapshot(null,n);
 var replacement=isHero?Snapshot(h with{},null):Snapshot(null,n with{});
 var view=new AdventureView();view.Seed(original,guid,projection,true);var oldPending=view.CapturePending(guid);
 // Simulate a failure already queued after the new snapshot is published but
 // before reconciliation gets a chance to cancel/rebind the old load.
 view.SnapshotOnly(replacement);view.DeliverFailure(guid,oldPending);
 Check(view.Failures==0,"late old-creation failure before reconciliation cannot fail replacement");
 view.Apply(replacement);var newPending=view.CapturePending(guid);view.DeliverFailure(guid,oldPending);
 Check(view.Failures==0,"late replaced-pending failure cannot fail replacement");
 Check(view.PendingCurrent(guid),"replacement remains publishable after stale failure");
 view.DeliverFailure(guid,newPending);Check(view.Failures==1,"current-creation asset error still fails closed");
 var removed=new AdventureView();removed.Seed(original,guid,projection,true);var removedPending=removed.CapturePending(guid);
 removed.SnapshotOnly(Snapshot(null,null));removed.DeliverFailure(guid,removedPending);
 Check(removed.Failures==0,"removed-creation failure cannot fail map");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="verbatim production view lifecycle methods with engine boundary doubles; not Godot execution"}));
