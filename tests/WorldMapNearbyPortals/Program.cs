using Jianxia2.Client.UI;
int checks=0;void Check(bool ok){checks++;if(!ok)throw new Exception($"check {checks}");}
WorldMapCatalogPortal P(string k,uint spawn,double x,double z,bool available=true)=>new(k,1,spawn,k,x,z,2,"fixture",available);
var far=P("far",1,100,0);var near=P("near",2,3,4);var equal=P("equal",3,-3,4);var blocked=P("blocked",4,0,0,false);
var remote=new WorldMapCatalogPortal("remote",2,5,"remote",0,0,1,"fixture");
var c=new WorldMapCatalog("fixture",new[]{new WorldMapCatalogMap(1,"one"),new WorldMapCatalogMap(2,"two")},new[]{equal,remote,far,blocked,near},Array.Empty<WorldMapCatalogNpc>());
var ordered=c.PortalsNear(1,0,0);Check(ordered.Select(p=>p.Key).SequenceEqual(new[]{"blocked","near","equal","far"}));
Check(ReferenceEquals(ordered[0],blocked)&&!ordered[0].Available);Check(ReferenceEquals(ordered[1],near));
Check(c.PortalsNear(1,100,0)[0]==far);Check(c.PortalsNear(2,0,0).Single()==remote);Check(c.PortalsNear(99,0,0).Count==0);
foreach(double? invalid in new double?[]{null,double.NaN,double.PositiveInfinity,double.NegativeInfinity}){
 Check(c.PortalsNear(1,invalid,0).Select(p=>p.Key).SequenceEqual(new[]{"far","near","equal","blocked"}));
 Check(c.PortalsNear(1,0,invalid).Select(p=>p.Key).SequenceEqual(new[]{"far","near","equal","blocked"}));
}
Check(c.Portals.Select(p=>p.Key).SequenceEqual(new[]{"far","near","equal","blocked","remote"}));
Check(c.ResolvePortal(new("blocked",1,4,1),1,1)==null);Check(c.ResolvePortal(new("near",1,2,1),1,1)==near);
Check(c.PreviewPortalRoute(1,2)![0]==far); // Display sort never changes route priority/default.
var huge=new WorldMapCatalog("huge",c.Maps,new[]{P("hugefar",1,1e200,1e200),P("hugenear",2,1e200,0)},Array.Empty<WorldMapCatalogNpc>());
Check(huge.PortalsNear(1,0,0)[0].Key=="hugenear"); // Stable hypotenuse avoids square overflow.
Check(c.PortalsNear(1,double.MaxValue,-double.MaxValue).Count==4);
Console.WriteLine($"PASS {checks} actual-source checks; display sort only");
