using System.Globalization;
using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
WorldMapCatalogPortal P(string key,uint source,uint spawn,uint target,double x,double z)=>new(key,source,spawn,key,x,z,target);
var first=P("first",1,1,2,3,4);
var second=P("second",2,2,3,900,900);
WorldMapCatalog C(params WorldMapCatalogPortal[] rows)=>new("fixture",new[]{new WorldMapCatalogMap(1,"one"),new WorldMapCatalogMap(2,"two"),new WorldMapCatalogMap(3,"three")},rows,Array.Empty<WorldMapCatalogNpc>());
var catalog=C(first,second);
string Text(double? x,double? z)=>catalog.DescribePortalRoute(1,3,true,null,x,z);
Check(Text(0,0).Contains("直线约 5.0 坐标单位"),"same-map norm, not sum of route coordinates");
Check(Text(3,4).Contains("直线约 0.0 坐标单位"),"zero not suppressed");
Check(Text(3,4).Contains("不是到达证明"),"zero grants nothing");
Check(Text(6,8).Contains("直线约 5.0 坐标单位"),"symmetric distance");
Check(Text(3,0).Contains("直线约 4.0 坐标单位"),"new coordinates recomputed");
Check(Text(0,0).Contains("不是步行距离"),"not navigation length");
Check(Text(0,0).Contains("逐段到达入口后仍由服务器校验"),"authority remains explicit");
foreach(var invalid in new double?[]{null,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
{
 Check(!Text(invalid,0).Contains("距首段入口直线"),"invalid x no label");
 Check(!Text(0,invalid).Contains("距首段入口直线"),"invalid z no label");
}
Check(!catalog.DescribePortalRoute(1,3,true).Contains("距首段入口直线"),"old overload unchanged");
Check(!catalog.DescribePortalRoute(1,3,false,null,0,0).Contains("距首段入口直线"),"disabled preview");
Check(!catalog.DescribePortalRoute(1,3,true,new uint[]{1,3},0,0).Contains("距首段入口直线"),"allowed maps fence");
Check(catalog.DescribePortalRoute(1,1,true,null,0,0)=="","same map no route");
Check(!catalog.DescribePortalRoute(3,1,true,null,0,0).Contains("距首段入口直线"),"no reverse synthesis");
foreach(var culture in new[]{"fr-FR","zh-CN","ar-SA"})
{
 CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo(culture);
 Check(Text(0,0).Contains("直线约 5.0 坐标单位"),"invariant decimal");
}
CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
foreach(double distance in new[]{1e-200,1e200})
{
 var text=C(P("scaled",1,1,3,distance,0)).DescribePortalRoute(1,3,true,null,0,0);
 Check(text.Contains(distance==1e200?"直线约 1E+200":"直线约 1E-200"),"bounded scientific extreme label");
 Check(text.Length<700,"bounded display size");
}
Check(!C(P("overflow",1,1,3,double.MaxValue,0)).DescribePortalRoute(1,3,true,null,-double.MaxValue,0).Contains("距首段入口直线"),"unrepresentable norm omitted");
var near=P("near",1,4,2,0,1);
var competing=C(first,near,second);
Check(competing.DescribePortalRoute(1,3,true,null,0,0).Contains("首段入口：near"),"nearest tie preserved");
Check(competing.DescribePortalRoute(1,3,true,null,0,0).Contains("直线约 1.0"),"measurement belongs to chosen entry");
Check(ReferenceEquals(competing.PreviewPortalRoute(1,3,null,0,0)![0],near),"original catalog identity");
Check(!C(first with{Available=false},second).DescribePortalRoute(1,3,true,null,0,0).Contains("距首段入口直线"),"blocked first entry");
var uncertain=C(first,second with{Available=false,AvailabilityKnown=false});
Check(uncertain.DescribePortalRoute(1,3,true,null,0,0).Contains("后续 1 段尚未在来源地图验证"),"unknown future admission remains explicit");
Check(uncertain.DescribePortalRoute(1,3,true,null,0,0).Contains("直线约 5.0"),"unknown future coordinates not measured");
Console.WriteLine($"PASS {checks} WORLD_MAP_ROUTE_DISTANCE_LABEL; actual catalog source, no Godot/Main/server run");
