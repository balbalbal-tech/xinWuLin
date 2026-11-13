using Jianxia2.Client.UI;
using Godot;
int count=0;
void Write(string id,ConfiguredWorldMapView v){Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(v.Snapshot(id)));count++;}
void SameAfter(ConfiguredWorldMapView v,Action action)
{string before=v.Signature();action();if(v.Signature()!=before)throw new Exception("stale/blocked callback changed current view");}
WorldMapCatalog Catalog(string rev,bool includeNine=true,bool includeCurrent=true)
{
    var maps=new List<WorldMapCatalogMap>{new(8,"West")};
    if(includeNine)maps.Add(new(9,"North"));
    if(includeCurrent)maps.Add(new(25,"Current"));
    var portals=includeCurrent?new[]{new WorldMapCatalogPortal("to-west",25,1,"West entrance",10,20,8)}:Array.Empty<WorldMapCatalogPortal>();
    return new(rev,maps,portals,Array.Empty<WorldMapCatalogNpc>());
}
ConfiguredWorldMapView Start(bool scoped=false)
{
    var v=new ConfiguredWorldMapView();if(scoped)v.ScopeBeforeOpen(8,25);
    v.SetCatalogControlled(Catalog("fixture"));v.SetLocationControlled(25,7);
    if(!v.OpenControlled())throw new Exception("open");return v;
}
var v=Start();
Write("initial-overview",v);
v.Click(25);Write("same-map-detail",v);
v.Click(8);Write("view-b",v);
v.Click(9);Write("view-c",v);
v.Search("#8");Write("hide-selected",v);
v.Search("");Write("clear-selected",v);
v.Rebuild();Write("rebuild",v);
v.Search("#999");Write("zero-result",v);
v.Search("");Write("zero-clear",v);
var old=v.Button(8);v.Search("#25");SameAfter(v,old.EmitPressed);Write("old-row-after-query",v);
v.Search("");old=v.Button(8);v.Rebuild();SameAfter(v,old.EmitPressed);Write("old-row-after-rebuild",v);
v.Overview();Write("overview-back",v);
v.Click(9);Write("reenter-c",v);
old=v.Button(8);v.CloseControlled();SameAfter(v,old.EmitPressed);Write("close-old-callback",v);
if(!v.OpenControlled())throw new Exception("reopen");Write("reopen",v);
v.Click(9);old=v.Button(8);v.SetLocationControlled(25,8);SameAfter(v,old.EmitPressed);Write("owner-retire",v);
if(!v.OpenControlled())throw new Exception("owner reopen");Write("owner-reopen",v);
v.Click(9);v.SetCatalogControlled(Catalog("without-nine",includeNine:false));Write("catalog-fallback",v);
old=v.Button(8);v.SetCatalogControlled(Catalog("without-current",includeNine:false,includeCurrent:false));SameAfter(v,old.EmitPressed);Write("catalog-removes-current",v);
if(v.OpenControlled())throw new Exception("missing current opened");Write("missing-current-open-rejected",v);
v.SetCatalogControlled(Catalog("restored"));if(!v.OpenControlled())throw new Exception("restored open");Write("catalog-restored-reopen",v);
var scoped=Start(true);SameAfter(scoped,scoped.Button(9).EmitPressed);Write("scope-blocked",scoped);
scoped.Click(8);Write("scope-allowed-click",scoped);
scoped.Routes(true);Write("route-filter",scoped);
v.Click(9);v.Routes(true);Write("route-hides-selected",v);
v.Routes(false);Write("route-clear",v);
v.SetLocationControlled(8,9);if(!v.OpenControlled())throw new Exception("current change open");Write("current-change-reopen",v);
v.Click(9);Write("current-change-view-c",v);
if(count!=28)throw new Exception("case count");
