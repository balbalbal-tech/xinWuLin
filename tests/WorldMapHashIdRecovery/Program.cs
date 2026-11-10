using Jianxia2.Client.UI;
using System.Globalization;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++checks}: {name}");}
var npc=new WorldMapCatalogNpc(25,123,"Guard 9123",1,2,SourceNpc:true,EntityId:1,PrototypeId:2,SourceRecordSha256:new string('a',64));
var other=new WorldMapCatalogNpc(25,9123,"#123",3,4);
var monster=new WorldMapCatalogNpc(125,123,"Wolf",5,6,Monster:true);
var catalog=new WorldMapCatalog("exact-id-fixture",[new(25,"Quanzhou"),new(125,"Map 25"),new(uint.MaxValue,"Maximum")],[],[other,monster,npc]);
bool Maps(string? query,params uint[] ids)=>catalog.Search(query).Select(x=>x.Id).SequenceEqual(ids);
bool Entities(string? query,params uint[] ids)=>WorldMapEntitySearch.Find(catalog,25,query).Select(x=>x.SpawnId).SequenceEqual(ids);
Check(Maps("#25",25),"exact map excludes substring and numeric names");
Check(Maps(" #25 ",25),"outer whitespace trimmed");
Check(Maps("#00025",25),"leading zero exact id");
Check(Maps("#4294967295",uint.MaxValue),"uint maximum exact id");
Check(Maps("25",25,125),"bare map substring retained");
Check(Maps("QUAN",25),"case-insensitive names retained");
Check(Maps(null,25,125,uint.MaxValue),"null map query retained");
Check(Maps("entity:#123",25,125),"same spawn id can exist on multiple maps");
Check(Maps("实体：#9123",25),"fullwidth Chinese prefix supports exact id");
Check(Maps(" ENTITY: #123 ",25,125),"English prefix whitespace and case retained");
Check(Maps("实体:#999"),"unknown exact entity id has no map matches");
Check(Entities("#123",123),"exact local spawn excludes substring and literal name");
Check(Entities(" #9123 ",9123),"local exact query whitespace");
Check(Entities("123",123,9123),"bare spawn substring retained");
Check(Entities("guard",123),"local name match retained");
Check(Entities("",123,9123),"local empty query retained");
Check(ReferenceEquals(WorldMapEntitySearch.Find(catalog,25,"#123").Single(),npc),"exact supplied row identity retained");
Check(WorldMapEntitySearch.Find(catalog,25,"#123",WorldMapEntityKind.SourceNpc).Count==1,"exact search composes with NPC filter");
Check(WorldMapEntitySearch.Find(catalog,25,"#123",WorldMapEntityKind.Monster).Count==0,"role filter cannot be bypassed");
Check(WorldMapEntitySearch.Find(catalog,125,"#123",WorldMapEntityKind.Monster).Single()==monster,"selected map scope retained");
Check(WorldMapEntitySearch.Find(catalog,999,"#123").Count==0,"unknown map stays empty");
foreach(string query in new[]{"#","#0","#-1","#+25","# 25","#25x","#25.0","#２５","#٢٥","#4294967296","#00000000025","##25","#25\0"})
{
 string shown=query.Replace("\0","\\0",StringComparison.Ordinal);
 Check(Maps(query),$"invalid exact map fails closed: {shown}");
 Check(Maps("entity:"+query),$"invalid global exact entity fails closed: {shown}");
 Check(Entities(query),$"invalid local exact entity fails closed: {shown}");
}
var original=CultureInfo.CurrentCulture;
try{CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("ar-SA");Check(Maps("#25",25)&&Entities("#123",123),"exact IDs are invariant across current culture");}
finally{CultureInfo.CurrentCulture=original;}
Check(catalog.Maps.Count==3&&catalog.Npcs.Count==3,"search leaves catalog untouched");
Console.WriteLine($"PASS TOTAL {checks} WORLD_MAP_EXACT_ID_SEARCH");

ModernRegression();
void ModernRegression()
{
int modernChecks=0;
void ModernCheck(bool ok,string label){modernChecks++;if(!ok)throw new Exception(label);}
var maps=new[]{new WorldMapCatalogMap(1,"25号营地"),new WorldMapCatalogMap(25,"泉州"),new WorldMapCatalogMap(125,"山道"),new WorldMapCatalogMap(uint.MaxValue,"边界")};
var npc=new WorldMapCatalogNpc(125,25,"地图:25",0,0,PrototypeId:4379);
var portal=new WorldMapCatalogPortal("p",1,1,"fixture",0,0,25,Available:false);
var catalog=new WorldMapCatalog("fixture",maps,new[]{portal},new[]{npc});
foreach(var query in new[]{"地图:25","地图：25","map:25","MAP:25"," mAp: 25 ","地图:00025"})
{
 var result=catalog.Search(query).ToArray();
 ModernCheck(result.Length==1&&ReferenceEquals(result[0],maps[1]),"exact map and catalog identity: "+query);
}
foreach(var query in new[]{"地图:","map: ","地图:0","map:-25","map:+25","map:2.5","map:2e1","map:２５","map:4294967296","map:25x","map:2 5","map:999","map:泉州"})
 ModernCheck(!catalog.Search(query).Any(),"invalid/unlisted exact map does not fall back: "+query);
ModernCheck(catalog.Search("地图:4294967295").Single().Id==uint.MaxValue,"uint max valid");
ModernCheck(catalog.Search("25").Select(x=>x.Id).SequenceEqual(new uint[]{1,25,125}),"legacy numeric substring and name preserved");
ModernCheck(catalog.Search("泉").Single().Id==25,"legacy name substring");
ModernCheck(catalog.Search(null).Count()==4&&catalog.Search("  ").Count()==4,"empty returns catalog");
ModernCheck(catalog.Search("实体:地图:25").Single().Id==125,"entity query priority");
ModernCheck(catalog.Search("entity:25").Single().Id==125,"entity spawn search preserved");
ModernCheck(catalog.Search("实体:原型:4379").Single().Id==125,"entity prototype search preserved");
foreach(var culture in new[]{"fr-FR","ar-SA","zh-CN"})
{
 CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo(culture);
 ModernCheck(catalog.Search("map:25").Single().Id==25,"invariant exact parse");
 ModernCheck(!catalog.Search("map:٢٥").Any(),"ascii id only");
}
var state=new WorldMapWindowState();state.SetCatalog(catalog);state.SetLocation(1,0,0,7);ModernCheck(state.Open(),"open current map");
long generation=state.ViewGeneration;
_ = catalog.Search("map:25").ToArray();
ModernCheck(state.CurrentMapId==1&&state.SelectedMapId==1&&state.ViewGeneration==generation,"search does not select or replace state");
ModernCheck(catalog.ResolvePortal(new("p",1,1,7),1,7)==null,"blocked entrance still blocked");
ModernCheck(catalog.PreviewPortalRoute(1,25)==null,"search grants no route");
Console.WriteLine($"PASS {modernChecks} WORLD_MAP_EXACT_ID_SEARCH; actual catalog source; no UI or server execution");
}

var prototypeRow=new WorldMapCatalogNpc(25,555,"Prototype guard",0,0,SourceNpc:true,PrototypeId:123,EntityId:1,SourceRecordSha256:new string('a',64));
var exactSpawn=new WorldMapCatalogNpc(25,123,"Exact spawn",0,0,Monster:true,PrototypeId:555);
var modernCatalog=new WorldMapCatalog("modern-syntax",[new(25,"test")],[],[prototypeRow,exactSpawn]);
Check(ReferenceEquals(WorldMapEntitySearch.Find(modernCatalog,25,"#123").Single(),exactSpawn),"hash selects spawn not prototype");
Check(ReferenceEquals(WorldMapEntitySearch.Find(modernCatalog,25,"原型:123").Single(),prototypeRow),"local prototype preserved");
Check(ReferenceEquals(WorldMapEntitySearch.Find(modernCatalog,25,"prototype:555").Single(),exactSpawn),"English prototype preserved");
Check(WorldMapEntitySearch.Find(modernCatalog,25,"#123",WorldMapEntityKind.SourceNpc).Count==0,"hash cannot bypass modern role filter");
Check(modernCatalog.Search("entity:prototype:123").Single().Id==25,"directory prototype retained");
Check(!modernCatalog.Search("实体:#555x").Any(),"invalid spawn cannot broaden to prototype");
Console.WriteLine($"PASS {checks} RECOVERED_HASH_CHECKS + 36 MODERN_CHECKS; current candidate only; no UI/full Client/server");
