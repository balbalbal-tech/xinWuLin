using Jianxia2.Client.UI;
using Godot;
var projection=OriginalWorldMapLocalMap.Resolve(25)!;
var a=new WorldMapCatalogPortal("A",25,1,"A",projection.MinX,projection.MaxZ,8);
WorldMapCatalog Catalog()=>new("fixture",new[]{new WorldMapCatalogMap(25,"Current"),new WorldMapCatalogMap(8,"Remote")},new[]{a},Array.Empty<WorldMapCatalogNpc>());
string[] cases={"normal","self-new-position","self-same-position","self-unknown","self-out-of-bounds","self-layout-not-ready","stale-self","owner-change","close"};
foreach(string name in cases)
{
 var v=new ConfiguredWorldMapView();v.Start(Catalog(),a.X,a.Z);v.QueueFirst();
 var button=v.SelfCenterButton(name=="stale-self"?-1:0);
 if(name=="self-new-position")v.PositionControlled(projection.MaxX,projection.MinZ);
 if(name=="self-unknown")v.PositionControlled(double.NaN,a.Z);
 if(name=="self-out-of-bounds")v.PositionControlled(projection.MaxX+1,a.Z);
 if(name=="self-layout-not-ready")v.TrackedScroll.GetHScrollBar().Page=0;
 if(name=="owner-change")v.ChangeOwner();
 if(name=="close")v.CloseControlled();
 object before=v.SelfSnapshot();
 bool invoked=name!="normal";
 if(invoked)button.EmitPressed(); // Explicit injection, not native input.
 object afterAction=v.SelfSnapshot();
 if(name=="self-layout-not-ready")v.TrackedScroll.GetHScrollBar().Page=80; // Later valid layout; rejected action must not steal the owner.
 Deferred.Take()();
 if(Deferred.Queue.Count!=0)throw new Exception("unexpected deferred count");
 Console.WriteLine(JsonSerializer.Serialize(new {Case=name,BeforeAction=before,AfterAction=afterAction,AfterDeferred=v.SelfSnapshot(),SelfActionInvoked=invoked}));
}
