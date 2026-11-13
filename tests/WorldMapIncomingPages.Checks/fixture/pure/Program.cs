using System.Globalization;
using Jianxia2.Client.UI;
int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("fr-FR");
var maps=Enumerable.Range(1,10).Select(i=>new WorldMapCatalogMap((uint)i,"地图"+i)).ToArray();
WorldMapCatalog Catalog(params WorldMapCatalogPortal[] p)=>new("test",maps,p,Array.Empty<WorldMapCatalogNpc>());
var a=new WorldMapCatalogPortal("a",1,10,"入口甲",12.5,30.2,5,"NEW-worlddb-retained-portal-link-v1");
var b=new WorldMapCatalogPortal("b",2,20,"入口乙",1,2,5,"NEW-configured-map-guide-network-v1",false,"target_not_navigable");
var u=new WorldMapCatalogPortal("u",3,30,"入口丙",2,3,5,"",false){AvailabilityKnown=false};
var self=new WorldMapCatalogPortal("self",5,50,"同图",1,1,5);
var outgoing=new WorldMapCatalogPortal("out",5,51,"去别图",1,1,1);
var c=Catalog(outgoing,self,u,b,a);
var text=WorldMapIncomingPortals.Describe(c,5,true);
foreach(string expected in new[]{"3 条","地图1 [1]","入口甲 [出生点 10]","X 12.5 / Z 30.2","保留的来源连接","NEW 导游连接","来源图待核验","目录来源：未标明","target_not_navigable","不是从当前位置出发的路线","服务器验证","不能远程传送"})Check(text.Contains(expected),expected);
Check(!text.Contains("同图")&&!text.Contains("去别图"),"exclude self/outgoing");
Check(text.IndexOf("入口甲")<text.IndexOf("入口乙")&&text.IndexOf("入口乙")<text.IndexOf("入口丙"),"stable source order");
Check(WorldMapIncomingPortals.Describe(c,5,false)=="","disabled portal scope");
Check(WorldMapIncomingPortals.Describe(c,5,true,new uint[]{1,2})=="","selected outside scope");
Check(WorldMapIncomingPortals.Describe(c,999,true)=="","unknown map");
var scoped=WorldMapIncomingPortals.Describe(c,5,true,new uint[]{2,5});
Check(scoped.Contains("1 条")&&scoped.Contains("入口乙")&&!scoped.Contains("入口甲")&&!scoped.Contains("入口丙"),"source scope");
Check(WorldMapIncomingPortals.Describe(Catalog(),5,true).Contains("不代表原版没有入口"),"no invented absence");
Check(WorldMapIncomingPortals.Describe(Catalog(self,outgoing),5,true).Contains("未收录"),"no cross-map incoming");
var many=Enumerable.Range(1,9).Select(i=>new WorldMapCatalogPortal("k"+i,(uint)i,(uint)i,"entry"+i,1,1,10)).Reverse().ToArray();
var longText=WorldMapIncomingPortals.Describe(Catalog(many),10,true);
Check(longText.Contains("9 条")&&longText.Contains("另有 5 条"),"truncation disclosed");
Check(longText.Split('\n').Count(l=>l.StartsWith("• "))==4,"four entries bounded");
Check(!longText.Contains("entry5")&&longText.Contains("不是推荐排序"),"not ranking claim");
var tieA=a with{Key="z",Name="last-key"};var tieB=a with{Key="a",Name="first-key"};
var ties=WorldMapIncomingPortals.Describe(Catalog(tieA,tieB),5,true);
Check(ties.IndexOf("first-key")<ties.IndexOf("last-key"),"exact key tiebreak");
Check(c.PreviewPortalRoute(2,5) is null,"blocked reference not route admission");
Check(c.PreviewPortalRoute(3,5) is null,"unknown reference not current first leg");
Check(c.ResolvePortal(new("b",2,20,1),2,1) is null,"blocked request unchanged");
Check(c.ResolvePortal(new("u",3,30,1),3,1) is null,"unknown request unchanged");
Check(c.ResolvePortal(new("a",1,10,1),1,1)==a,"available request unchanged");
Console.WriteLine($"PASS {checks} assertions");

int pageChecks=0;
void WritePage(string id,WorldMapCatalog catalog,uint map,bool enabled,IReadOnlyCollection<uint>? allowed,int index)
{
    var page=WorldMapIncomingPortals.ReadPage(catalog,map,enabled,allowed,index);
    bool identity=page.Entries.All(row=>catalog.Portals.Any(original=>ReferenceEquals(row,original)));
    bool readOnly=((ICollection<WorldMapCatalogPortal>)page.Entries).IsReadOnly;
    if(page.Entries.Count>4||!identity||!readOnly)throw new Exception("page containment");
    Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{
        Case=id,page.PageIndex,page.PageCount,page.Total,Keys=page.Entries.Select(p=>p.Key).ToArray(),
        Available=page.Entries.Select(p=>p.Available).ToArray(),Known=page.Entries.Select(p=>p.AvailabilityKnown).ToArray(),
        page.Text,OriginalEntries=identity,ReadOnlyEntries=readOnly}));
    pageChecks++;
}
WritePage("nine-first",Catalog(many),10,true,null,0);
WritePage("nine-next",Catalog(many),10,true,null,1);
WritePage("nine-last",Catalog(many),10,true,null,2);
WritePage("negative-page",Catalog(many),10,true,null,int.MinValue);
WritePage("huge-page",Catalog(many),10,true,null,int.MaxValue);
WritePage("empty",Catalog(),10,true,null,0);
WritePage("disabled",Catalog(many),10,false,null,1);
WritePage("outside-scope",Catalog(many),10,true,new uint[]{1,2},0);
WritePage("unknown-map",Catalog(many),999,true,null,0);
WritePage("source-scope",Catalog(many),10,true,new uint[]{2,5,8,10},0);
WritePage("four",Catalog(many),10,true,new uint[]{1,2,3,4,10},0);
WritePage("five-second",Catalog(many),10,true,new uint[]{1,2,3,4,5,10},1);
WritePage("status-short",c,5,true,null,0);
var statusRows=many.Select(p=>p.SpawnId==2?p with{Available=false,AvailabilityCode="blocked"}:
    p.SpawnId==3?p with{Available=false,AvailabilityKnown=false}:p).ToArray();
WritePage("status-paged",Catalog(statusRows),10,true,null,0);
WritePage("ties",Catalog(tieA,tieB),5,true,null,0);
WritePage("no-incoming",Catalog(self,outgoing),5,true,null,0);
if(pageChecks!=16)throw new Exception("page count");
