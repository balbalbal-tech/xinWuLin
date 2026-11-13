using System.Globalization;
using System.Text.Json;
using Jianxia2.Client.UI;
int n=0;void Check(bool ok,string why){n++;if(!ok)throw new Exception(why);}
CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("ar-SA");
var data=JsonDocument.Parse(File.ReadAllText(args[0]));
var maps=data.RootElement.GetProperty("maps").EnumerateArray().Select(m=>new WorldMapCatalogMap(m.GetProperty("clientMapId").GetUInt32(),m.GetProperty("displayName").GetString()!)).ToArray();
var portals=maps.Select((m,i)=>new WorldMapCatalogPortal("p"+m.Id,1,(uint)i+1,"导游",0,0,m.Id,Available:i%3==0){AvailabilityKnown=i%3!=2}).ToArray();
var catalog=new WorldMapCatalog("test",maps,portals,Array.Empty<WorldMapCatalogNpc>());
foreach(var p in portals)
{
 string name=catalog.Find(p.TargetMapId)!.Name;
 Check(WorldMapPortalFilter.Matches(catalog,p,null),"null all");Check(WorldMapPortalFilter.Matches(catalog,p,"  "),"empty all");
 Check(WorldMapPortalFilter.Matches(catalog,p," "+name+" "),"full name");
 Check(WorldMapPortalFilter.Matches(catalog,p,name[..1]),"partial name");
 Check(WorldMapPortalFilter.Matches(catalog,p,p.TargetMapId.ToString(CultureInfo.InvariantCulture)),"id invariant");
 Check(!WorldMapPortalFilter.Matches(catalog,p,"导游"),"source NPC not destination");
 Check(!WorldMapPortalFilter.Matches(catalog,p,"not-present-target"),"no match");
 Check(WorldMapPortalFilter.Matches(catalog,p,"#"+p.TargetMapId),"explicit exact destination map id");
 Check((catalog.ResolvePortal(new(p.Key,1,p.SpawnId,1),1,1) is not null)==p.Available,"filter leaves admission unchanged");
}
var c=new WorldMapCatalog("english",new[]{new WorldMapCatalogMap(1,"Source"),new WorldMapCatalogMap(25,"Quanzhou")},new[]{new WorldMapCatalogPortal("a",1,1,"Guide",0,0,25),new WorldMapCatalogPortal("b",1,1,"Guide",0,0,25,Available:false)},Array.Empty<WorldMapCatalogNpc>());
foreach(var p in c.Portals){Check(WorldMapPortalFilter.Matches(c,p,"QUAN"),"case insensitive");Check(WorldMapPortalFilter.Matches(c,p,"2"),"id substring");Check(!WorldMapPortalFilter.Matches(c,p,"２５"),"ascii ids only");}
Check(c.Portals.Count(p=>WorldMapPortalFilter.Matches(c,p,"Quanzhou"))==2,"same-NPC options remain separate");
Check(c.Portals.Count(p=>WorldMapPortalFilter.Matches(c,p,"missing"))==0,"empty result");
Check(c.Portals.Count(p=>WorldMapPortalFilter.Matches(c,p,""))==2,"clear restores all");
Console.WriteLine($"PASS {n} assertions across {maps.Length} configured map destinations");
