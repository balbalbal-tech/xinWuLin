using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok){checks++;if(!ok)throw new Exception($"check {checks}");}
WorldMapCatalog Chain(int n,bool future=false,bool blocked=false)=>new("test",Enumerable.Range(1,n+1).Select(i=>new WorldMapCatalogMap((uint)i,$"地图{i}")),Enumerable.Range(1,n).Select(i=>new WorldMapCatalogPortal($"edge{i}",(uint)i,(uint)i,$"门{i}",i,0,(uint)i+1,"NEW-configured-map-guide-network-v1",!blocked&&(!future||i==1)){AvailabilityKnown=!future||i==1}),Array.Empty<WorldMapCatalogNpc>());
foreach(int length in new[]{1,4,8,9,10,17,4095}){
 var catalog=Chain(length);var route=catalog.PreviewPortalRoute(1,(uint)length+1)!;var text=catalog.DescribePortalRoute(1,(uint)length+1,true);var first=text.Split('\n')[0];
 Check(route.Count==length);Check(first.EndsWith($"地图{length+1} [{length+1}]"));Check(text.Contains($"（{length}段）"));
 Check(route.All(p=>ReferenceEquals(p,catalog.Portals[(int)p.SpawnId-1])));
 if(length>8){Check(first.Contains($"省略{length-8}个中间地图"));Check(first.Contains("地图5 [5]"));Check(first.Contains($"地图{length-2} [{length-2}]"));Check(first.Split(" → ").Length==10);}
 else {Check(!first.Contains("省略"));Check(first.Split(" → ").Length==length+1);}
 Check(text.Contains("逐段到达入口后仍由服务器校验"));Check(text.Contains($"{length}/{length} 段 NEW"));
 Check(catalog.PreviewPortalRoute((uint)length+1,1)==null);Check(catalog.DescribePortalRoute(1,1,true)=="");
}
var unknown=Chain(10,true);Check(unknown.DescribePortalRoute(1,11,true).Contains("后续 9 段尚未"));
Check(unknown.PreviewPortalRoute(1,11,new uint[]{1,2,11})==null);
Check(Chain(10,false,true).PreviewPortalRoute(1,11)==null);
Check(unknown.DescribePortalRoute(1,11,false).Contains("未开放传送入口"));
Console.WriteLine($"PASS {checks} checks; actual catalog text and route source; no engine/network or travel permission change");
