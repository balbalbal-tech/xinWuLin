using Jianxia2.Client.UI;
using Godot;
int count=0;
void Observe(string id,ConfiguredWorldMapView v,WorldMapRouteButton button,string? rawSameMap=null)
{
    string before=v.Signature();
    // Execute the unchanged production override and the exact production closure.
    // No guard is injected here. The controls are managed doubles, not engine events.
    string tooltip=button._GetTooltip(new Vector2(13,17));
    bool unchanged=v.Signature()==before;
    if(!unchanged)throw new Exception("Tooltip mutated view state: "+id);
    Console.WriteLine(JsonSerializer.Serialize(new {
        Case=id,button.Name,button.Text,button.Disabled,button.TooltipText,
        HasRouteTooltip=button.RouteTooltip is not null,InCurrentRows=v.ContainsButton(button),
        Tooltip=tooltip,StateUnchanged=unchanged,RawSameMapDescribe=rawSameMap,State=v.Snapshot("")
    }));
    count++;
}
WorldMapCatalog Catalog(string revision="A")
{
    string prefix=revision=="A"?"":"replacement-";
    return new(revision,new[]{new WorldMapCatalogMap(1,"Start"),new WorldMapCatalogMap(2,"End"),new WorldMapCatalogMap(3,"Island")},
        new[]{new WorldMapCatalogPortal(revision+"-near",1,2,prefix+"near",10,0,2),
              new WorldMapCatalogPortal(revision+"-far",1,3,prefix+"far",100,0,2)},
        Array.Empty<WorldMapCatalogNpc>());
}
ConfiguredWorldMapView Start(bool scoped=false)
{
    var v=new ConfiguredWorldMapView();
    if(scoped)v.ScopeBeforeOpen(1,3);
    v.SetCatalogControlled(Catalog());v.SetLocationControlled(1,0,0,7);
    if(!v.OpenControlled())throw new Exception("open");
    return v;
}
// 1. Same existing button reads live state coordinates, not creation coordinates.
var v=Start();var old=v.Button(2);
Observe("live-near",v,old);
v.SetLocationControlled(1,90,0,7);Observe("same-button-far",v,old);
Observe("repeat-far",v,old);
v.SetLocationControlled(1,double.NaN,0,7);Observe("invalid-coordinate",v,old);
// 2. Search only retires row-generation owners, not the entire view.
v=Start();old=v.Button(2);v.Search("#3");
Observe("old-row-after-query",v,old);Observe("fresh-no-route-row",v,v.Button(3));
v.Search("");Observe("restored-row-route",v,v.Button(2));
// 3. Rebuild invalidates the captured view generation.
v=Start();old=v.Button(2);v.Rebuild();
Observe("old-after-rebuild",v,old);Observe("fresh-after-rebuild",v,v.Button(2));
// 4. Normal catalog replacement also changes generation. This does not isolate
// ReferenceEquals from Current; both real conditions remain in the tested source.
v=Start();old=v.Button(2);v.SetCatalogControlled(Catalog("B"));
Observe("old-after-catalog",v,old);Observe("fresh-after-catalog",v,v.Button(2));
// 5. Real WindowState closes on changed owner even with identical map IDs.
v=Start();old=v.Button(2);v.SetLocationControlled(1,0,0,8);
Observe("old-owner-closed",v,old);v.OpenControlled();
Observe("old-owner-reopened",v,old);Observe("fresh-owner-reopened",v,v.Button(2));
// 6. The old target becomes current: old closure falls back, and a newly built
// current-map row never gets a route callback. The real same-map description is empty.
v=Start();old=v.Button(2);v.SetLocationControlled(2,90,0,7);
Observe("target-became-current-closed",v,old,Catalog().DescribePortalRoute(2,2,true,null,90,0));
v.OpenControlled();
Observe("target-current-old-reopened",v,old,Catalog().DescribePortalRoute(2,2,true,null,90,0));
Observe("target-current-fresh",v,v.Button(2),Catalog().DescribePortalRoute(2,2,true,null,90,0));
// 7. Close/reopen cannot revive the old captured view generation.
v=Start();old=v.Button(2);v.CloseControlled();Observe("old-after-close",v,old);
v.OpenControlled();Observe("old-after-reopen",v,old);Observe("fresh-after-reopen",v,v.Button(2));
// 8. No callback on current-map or disabled rows; allowed no-route remains descriptive.
v=Start(true);Observe("current-static",v,v.Button(1));
Observe("disabled-static",v,v.Button(2));Observe("allowed-no-route",v,v.Button(3));
if(count!=23)throw new Exception("observation count");
