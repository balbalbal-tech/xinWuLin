using System.Globalization;
using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
var maps=new[]{new WorldMapCatalogMap(1,"25号营地"),new WorldMapCatalogMap(25,"泉州"),new WorldMapCatalogMap(125,"山道"),new WorldMapCatalogMap(uint.MaxValue,"边界")};
var npc=new WorldMapCatalogNpc(125,25,"地图:25",0,0,PrototypeId:4379);
var portal=new WorldMapCatalogPortal("p",1,1,"fixture",0,0,25,Available:false);
var catalog=new WorldMapCatalog("fixture",maps,new[]{portal},new[]{npc});
foreach(var query in new[]{"地图:25","地图：25","map:25","MAP:25"," mAp: 25 ","地图:00025"})
{
 var result=catalog.Search(query).ToArray();
 Check(result.Length==1&&ReferenceEquals(result[0],maps[1]),"exact map and catalog identity: "+query);
}
foreach(var query in new[]{"地图:","map: ","地图:0","map:-25","map:+25","map:2.5","map:2e1","map:２５","map:4294967296","map:25x","map:2 5","map:999","map:泉州"})
 Check(!catalog.Search(query).Any(),"invalid/unlisted exact map does not fall back: "+query);
Check(catalog.Search("地图:4294967295").Single().Id==uint.MaxValue,"uint max valid");
Check(catalog.Search("25").Select(x=>x.Id).SequenceEqual(new uint[]{1,25,125}),"legacy numeric substring and name preserved");
Check(catalog.Search("泉").Single().Id==25,"legacy name substring");
Check(catalog.Search(null).Count()==4&&catalog.Search("  ").Count()==4,"empty returns catalog");
Check(catalog.Search("实体:地图:25").Single().Id==125,"entity query priority");
Check(catalog.Search("entity:25").Single().Id==125,"entity spawn search preserved");
Check(catalog.Search("实体:原型:4379").Single().Id==125,"entity prototype search preserved");
foreach(var culture in new[]{"fr-FR","ar-SA","zh-CN"})
{
 CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo(culture);
 Check(catalog.Search("map:25").Single().Id==25,"invariant exact parse");
 Check(!catalog.Search("map:٢٥").Any(),"ascii id only");
}
var state=new WorldMapWindowState();state.SetCatalog(catalog);state.SetLocation(1,0,0,7);Check(state.Open(),"open current map");
long generation=state.ViewGeneration;
_ = catalog.Search("map:25").ToArray();
Check(state.CurrentMapId==1&&state.SelectedMapId==1&&state.ViewGeneration==generation,"search does not select or replace state");
Check(catalog.ResolvePortal(new("p",1,1,7),1,7)==null,"blocked entrance still blocked");
Check(catalog.PreviewPortalRoute(1,25)==null,"search grants no route");
Console.WriteLine($"PASS {checks} WORLD_MAP_EXACT_ID_SEARCH; actual catalog source; no UI or server execution");
