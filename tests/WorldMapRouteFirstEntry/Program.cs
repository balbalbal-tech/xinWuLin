using Jianxia2.Client.UI;
int checks=0;void Check(bool v){checks++;if(!v)throw new Exception($"check {checks}");}
WorldMapCatalogPortal P(string key,uint from,uint spawn,uint to,double x,bool available=true,bool known=true)=>new(key,from,spawn,key,x,0,to,"test",available){AvailabilityKnown=known};
var portals=new[]{P("far",1,1,2,90),P("near",1,2,3,10),P("far-end",2,3,4,0),P("near-end",3,4,4,0)};
WorldMapCatalog C(IEnumerable<WorldMapCatalogPortal> p)=>new("test",Enumerable.Range(1,5).Select(i=>new WorldMapCatalogMap((uint)i,$"map{i}")),p,Array.Empty<WorldMapCatalogNpc>());
var c=C(portals);
Check(c.PreviewPortalRoute(1,4)![0].Key=="far"); // Old signature keeps stable original tie order.
Check(c.PreviewPortalRoute(1,4,null,0,0)![0].Key=="near");
Check(c.PreviewPortalRoute(1,4,null,100,0)![0].Key=="far");
Check(c.PreviewPortalRoute(1,4,null,50,0)![0].Key=="far");
foreach(var invalid in new double?[]{null,double.NaN,double.PositiveInfinity,double.NegativeInfinity}){
 Check(c.PreviewPortalRoute(1,4,null,invalid,0)![0].Key=="far");Check(c.PreviewPortalRoute(1,4,null,0,invalid)![0].Key=="far");}
Check(c.PreviewPortalRoute(1,4,null,0,0)!.All(p=>portals.Any(original=>ReferenceEquals(original,p))));
var fewer=C(portals.Append(P("direct",1,5,4,1000)));Check(fewer.PreviewPortalRoute(1,4,null,0,0)![0].Key=="direct");
var uncertain=C(portals.Select(p=>p.Key=="near-end"?p with{Available=false,AvailabilityKnown=false}:p));Check(uncertain.PreviewPortalRoute(1,4,null,0,0)![0].Key=="far");
var blocked=C(portals.Select(p=>p.Key=="near"?p with{Available=false}:p));Check(blocked.PreviewPortalRoute(1,4,null,0,0)![0].Key=="far");
Check(c.PreviewPortalRoute(1,4,new uint[]{1,2,4},0,0)![0].Key=="far");
Check(c.PreviewPortalRoute(1,4,new uint[]{1,4},0,0)==null);
Check(c.PreviewPortalRoute(4,1,null,0,0)==null);
Check(c.PreviewPortalRoute(1,1,null,0,0)!.Count==0);
Check(c.DescribePortalRoute(1,4,true,null,0,0).Contains("首段入口：near"));
Check(c.DescribePortalRoute(1,4,true,null,0,0).Contains("直线距离不表示可达路线"));
Check(!c.DescribePortalRoute(1,4,true).Contains("直线更近"));
Check(c.DescribePortalRoute(1,4,false,null,0,0).Contains("未开放传送入口"));
// Merging graph: a later equal-hop path must replace an earlier farther first leg.
var merged=C(new[]{P("far",1,1,2,100),P("near",1,2,3,1),P("a",2,3,4,0),P("b",3,4,4,0),P("finish",4,5,5,0)});
Check(merged.PreviewPortalRoute(1,5,null,0,0)![0].Key=="near");
Check(C(portals.Reverse()).PreviewPortalRoute(1,4,null,0,0)![0].Key=="near");
Check(c.PreviewPortalRoute(1,4,null,double.MaxValue,double.MaxValue)![0].Key=="far");
// Finite coordinates must not collapse distinct entry distances after squaring.
foreach(double scale in new[]{1e200,1e-200}){
 var numeric=C(new[]{P("numeric-far",1,1,4,2*scale),P("numeric-near",1,2,4,scale)});
 Check(numeric.PreviewPortalRoute(1,4,null,0,0)![0].Key=="numeric-near");
 Check(numeric.PortalsNear(1,0,0)[0].Key=="numeric-near");
 Check(numeric.PreviewPortalRoute(1,4,null,0,0)![0]==numeric.PortalsNear(1,0,0)[0]);
 Check(numeric.PreviewPortalRoute(1,4)![0].Key=="numeric-far");
}
Console.WriteLine($"PASS {checks} checks; actual route source; no movement or admission changes");
