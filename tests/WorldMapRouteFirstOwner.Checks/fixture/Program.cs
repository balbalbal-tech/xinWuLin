using Jianxia2.Client.UI;
using Godot;
var projection=OriginalWorldMapLocalMap.Resolve(25)!;
var a=new WorldMapCatalogPortal("A",25,1,"A",projection.MinX,projection.MaxZ,8);
var b=new WorldMapCatalogPortal("B",25,2,"B",projection.MaxX,projection.MinZ,8);
var same=new WorldMapCatalogPortal("same",25,3,"Same point",projection.MinX,projection.MaxZ,8);
var invalid=new WorldMapCatalogPortal("invalid",25,4,"Invalid",projection.MaxX+1,projection.MinZ,8);
var c=new WorldMapCatalogNpc(25,10,"C",projection.MaxX,projection.MaxZ);
WorldMapCatalog Catalog(string revision="fixture")=>new(revision,new[]{new WorldMapCatalogMap(25,"Current"),new WorldMapCatalogMap(8,"Remote")},new[]{a,b,same,invalid},new[]{c});
string[] cases={"normal","portal-B","entity-C","same-point-new-target","invalid-portal-clear","filter-clear","center-B","stale-portal","hidden-portal","rejected-center","stale-entity","read-only-description","owner-change","close","catalog-change","consume-once"};
foreach(string name in cases)
{
 var v=new ConfiguredWorldMapView();v.Start(Catalog(),a.X,a.Z);v.QueueFirst();
 switch(name)
 {
  case "portal-B":v.PortalButton(b).EmitPressed();break;
  case "entity-C":v.Entity(c);break;
  case "same-point-new-target":v.PortalButton(same).EmitPressed();break;
  case "invalid-portal-clear":v.PortalButton(invalid).EmitPressed();break;
  case "filter-clear":v.ClearResultsControlled(7);break;
  case "center-B":v.CenterButton(b).EmitPressed();break;
  case "stale-portal":v.PortalButton(b,offset:-1).EmitPressed();break;
  case "hidden-portal":v.PortalButton(b,visible:false).EmitPressed();break;
  case "rejected-center":v.CenterButton(invalid).EmitPressed();break;
  case "stale-entity":v.Entity(c,stale:true);break;
  case "read-only-description":
   if(!v.ReadOnlyDescription().Contains("首段入口：A"))throw new Exception("description");break;
  case "owner-change":v.ChangeOwner();break;
  case "close":v.CloseControlled();break;
  case "catalog-change":v.ChangeCatalog(Catalog("replacement"));break;
 }
 object before=v.Snapshot();
 Action callback=Deferred.Take();callback();
 int invocations=1;
 // Deliberate duplicate invocation tests identity consumption only. The real
 // Godot deferred delivery is one-shot; this is not evidence of native duplication.
 if(name=="consume-once"){callback();invocations++;}
 if(Deferred.Queue.Count!=0)throw new Exception("unexpected deferred count");
 Console.WriteLine(JsonSerializer.Serialize(new {Case=name,Before=before,After=v.Snapshot(),DeferredInvocations=invocations}));
}
