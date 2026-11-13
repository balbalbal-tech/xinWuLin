using System.Globalization;
using System.Text.Json;
using Jianxia2.Client.UI;

CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("ar-SA");
var maps=new[]{
    new WorldMapCatalogMap(1,"Origin"),
    new WorldMapCatalogMap(25,"Quanzhou"),
    new WorldMapCatalogMap(125,"Quanzhou 25 annex"),
    new WorldMapCatalogMap(250,"map:abc #25 name"),
    new WorldMapCatalogMap(26,"地图:abc #bad entity:25")};
var portals=new[]{
    new WorldMapCatalogPortal("a",1,10,"Guide",0,0,25),
    new WorldMapCatalogPortal("b",1,10,"Guide",0,0,25,Available:false),
    new WorldMapCatalogPortal("c",1,25,"Guide",0,0,125),
    new WorldMapCatalogPortal("d",1,30,"Guide",0,0,250,Available:false){AvailabilityKnown=false},
    new WorldMapCatalogPortal("e",1,40,"Guide",0,0,26),
    new WorldMapCatalogPortal("f",1,50,"Guide",0,0,1)};
var catalog=new WorldMapCatalog("explicit-destination",maps,portals,
    new[]{new WorldMapCatalogNpc(125,25,"Entity",0,0)});
var state=new WorldMapWindowState();state.SetCatalog(catalog);state.SetLocation(1,0,0,7);
if(!state.Open())throw new Exception("fixture open");
var queries=new (string Case,string? Query)[]{
    ("null",null),
    ("empty",""),
    ("spaces","  "),
    ("name_case","QUAN"),
    ("bare_digits","25"),
    ("bare_substring","2"),
    ("hash_destination","#25"),
    ("hash_not_spawn","#125"),
    ("hash_unavailable_destination","#250"),
    ("hash_unknown","#999"),
    ("map_ascii","map:25"),
    ("map_case","MAP:25"),
    ("map_chinese","地图:25"),
    ("map_full_colon","地图：25"),
    ("map_trim"," map: 25 "),
    ("hash_leading_zero","#025"),
    ("invalid_hash_name_collision","#bad"),
    ("invalid_map_name_collision","map:abc"),
    ("invalid_chinese_name_collision","地图:abc"),
    ("map_zero","map:0"),
    ("hash_zero","#0"),
    ("entity_prefix_keeps_name_semantics","entity:25"),
    ("hash_inner_space","# 25"),
    ("entrance_name_not_target","Guide"),
    ("full_width_bare_digits","２５"),
};
foreach(var q in queries)
{
    long generation=state.ViewGeneration;long epoch=state.OwnerEpoch;
    var visible=catalog.Portals.Where(p=>WorldMapPortalFilter.Matches(catalog,p,q.Query)).ToArray();
    var available=visible.Where(p=>catalog.ResolvePortal(new(p.Key,1,p.SpawnId,7),1,7)is not null).Select(p=>p.Key).ToArray();
    bool sameRecords=visible.All(p=>catalog.Portals.Any(original=>ReferenceEquals(original,p)));
    Console.WriteLine(JsonSerializer.Serialize(new{
        q.Case,q.Query,VisibleKeys=visible.Select(p=>p.Key).ToArray(),AvailableKeys=available,
        DirectoryIds=catalog.Search(q.Query).Select(m=>m.Id).ToArray(),
        StateUnchanged=state.ViewGeneration==generation&&state.OwnerEpoch==epoch&&state.IsOpen&&state.CurrentMapId==1&&state.SelectedMapId==1&&ReferenceEquals(state.Catalog,catalog),
        SameRecords=sameRecords,TotalRecords=catalog.Portals.Count}));
}
