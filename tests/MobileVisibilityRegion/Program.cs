using Jianxia2.MobileVisibility;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Maps;
int checks=0;void Check(bool x){if(!x)throw new Exception("check"+(checks+1));checks++;}
void Reject(Action a){try{a();}catch(ArgumentException){Check(true);return;}throw new Exception("unexpected acceptance");}
string nav=Path.Combine(args[0],MobileMapDefinition.Resolve(8).NavigationRelativePath),gs=args[1];
var described=Recovered_MapInputs.DescribeMap(105,File.ReadAllBytes(Path.Combine(gs,"map-list.raw")),File.ReadAllBytes(Path.Combine(gs,"worldset-1.raw")),File.ReadAllBytes(Path.Combine(gs,"105.wor")),1,new[]{1});
Check(described.Rect==new Recovered_RegionRect(85,87,101,101));
var p=New_VisibilityRegionProjection.Load(MobileMapDefinition.Resolve(8),described.Rect,nav,true);var b=p.Bounds;
Check(b.MinX==2.25&&b.MinZ==(double)(float)3.3000001907348633&&b.MaxX==(double)(float)73.63333892822266&&b.MaxZ==(double)(float)59.466670989990234);
Check(p.TryProject(new(b.MinX,b.MaxZ),out var first)&&first.X==43520&&first.Y==89088&&first.RegionIndex==0);
Check(p.TryProject(new(b.MaxX,b.MinZ),out var last)&&last.X==52223&&last.Y==104447&&last.RegionIndex==254);
Check(!p.TryProject(new(b.MinX-.001,b.MinZ),out _));Check(!p.TryProject(new(double.NaN,b.MinZ),out _));
var normal=New_VisibilityRegionProjection.Load(MobileMapDefinition.Resolve(8),described.Rect,nav,false);
Check(normal.TryProject(new(b.MinX,b.MinZ),out var unflipped)&&unflipped.RegionIndex==0);
var world=new object();var slots=Enumerable.Range(0,255).Select(_=>new object()).ToArray();var t=p.BindTopology(world,slots);var array=t.ReadRegionArray(world);var region=t.ResolveRegion(array,first.RegionIndex);
Check(ReferenceEquals(region,slots[0]));Check(t.ReadNeighborIndexAt128(region,0)==17);Check(t.ReadNeighborIndexAt128(region,2)==-1);Check(t.ReadNeighborIndexAt128(region,6)==1);
Reject(()=>p.BindTopology(world,slots.Take(254).ToArray()));Reject(()=>New_VisibilityRegionProjection.Load(MobileMapDefinition.Resolve(8),new(0,0,1,1),nav,true));
Console.WriteLine($"PASS {checks} visibility classification/topology checks");
