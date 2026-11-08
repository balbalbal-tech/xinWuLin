using Jianxia2.Client.UI;
int checks=0;void Check(bool value){checks++;if(!value)throw new Exception($"check {checks}");}
var npc=new WorldMapCatalogNpc(1,100,"守卫",1,2,false,"",true,1000,4379,new string('a',64));
var monster=new WorldMapCatalogNpc(2,200,"守卫",3,4,true,"",false,2000,4379);
var other=new WorldMapCatalogNpc(1,4379,"4379号",1,2,false,"",false,0,12);
var unknown=new WorldMapCatalogNpc(1,300,"unknown",1,2);
var catalog=new WorldMapCatalog("fixture",new[]{new WorldMapCatalogMap(1,"甲"),new WorldMapCatalogMap(2,"乙"),new WorldMapCatalogMap(3,"丙")},Array.Empty<WorldMapCatalogPortal>(),new[]{npc,monster,other,unknown});
foreach(var q in new[]{"原型:4379","原型：4379","prototype:4379","PROTOTYPE: 4379","prototype:0004379"}){
 Check(catalog.Search("实体:"+q).Select(x=>x.Id).SequenceEqual(new uint[]{1,2}));
 Check(WorldMapEntitySearch.Find(catalog,1,q).Count==1&&ReferenceEquals(WorldMapEntitySearch.Find(catalog,1,q)[0],npc));
 Check(WorldMapEntitySearch.Find(catalog,2,q,WorldMapEntityKind.Monster).Count==1);
 Check(WorldMapEntitySearch.Find(catalog,1,q,WorldMapEntityKind.Other).Count==0);
}
foreach(var q in new[]{"原型:","原型:0","prototype:-1","prototype:+4379","prototype:4379.0","prototype:４３７９","prototype:4294967296","prototype:4e3","prototype:4379x","prototype:437"}){
 Check(!catalog.Search("entity:"+q).Any());Check(WorldMapEntitySearch.Find(catalog,1,q).Count==0);
}
Check(catalog.Search("实体:4379").Select(x=>x.Id).SequenceEqual(new uint[]{1}));
Check(WorldMapEntitySearch.Find(catalog,1,"4379").Single()==other);
Check(WorldMapEntitySearch.Find(catalog,1,"守卫").Single()==npc);
Check(WorldMapEntitySearch.Find(catalog,1,null).Count==3);
Check(WorldMapEntitySearch.Find(catalog,3,"原型:4379").Count==0);
Check(!catalog.Search("prototype:4379").Any()); // Explicit entity mode required across maps.
var state=new WorldMapWindowState();state.SetCatalog(catalog);state.SetLocation(1,0,0,7);Check(state.Open());
Check(state.RequestNpc(monster,state.ViewGeneration)==null);Check(state.RequestNpc(other,state.ViewGeneration)==null);
Check(state.RequestNpc(npc,state.ViewGeneration)!=null);Check(state.RequestNpc(npc with{},state.ViewGeneration)==null);
Check(catalog.Portals.Count==0&&catalog.PreviewPortalRoute(1,2)==null);
Console.WriteLine($"PASS {checks} checks; actual search source; no new action authority");
