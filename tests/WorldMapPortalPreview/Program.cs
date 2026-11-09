using Jianxia2.Client.UI;
int n=0,maps=0;void Check(bool value,string label){n++;if(!value)throw new Exception(label);}
for(uint id=1;id<=518;id++)
{
 var map=OriginalWorldMapLocalMap.Resolve(id);if(map is null)continue;maps++;
 foreach(var xy in new[]{(map.MinX,map.MinZ),(map.MaxX,map.MaxZ),((map.MinX+map.MaxX)/2,(map.MinZ+map.MaxZ)/2)})
 foreach(int status in new[]{0,1,2})
 {
  var p=new WorldMapCatalogPortal("portal",id,1,"入口",xy.Item1,xy.Item2,999,Available:status==0){AvailabilityKnown=status!=2};
  var c=new WorldMapCatalog("test",new[]{new WorldMapCatalogMap(id,"来源"),new WorldMapCatalogMap(999,"目标")},new[]{p},Array.Empty<WorldMapCatalogNpc>());
  Check(WorldMapPortalPreview.TryLocate(c,id,p,map,1000,600,300,200,null,out var t),"all availability states preview");
  Check(t.X>=0&&t.X<=1000&&t.Y>=0&&t.Y<=600&&t.Horizontal>=0&&t.Horizontal<=700&&t.Vertical>=0&&t.Vertical<=400,"bounded display");
  Check(WorldMapPortalPreview.TryLocate(c,id,p,map,1000,600,300,200,new[]{id},out _),"target need not be allowed for read-only source preview");
  Check(!WorldMapPortalPreview.TryLocate(c,id,p,map,1000,600,300,200,Array.Empty<uint>(),out _),"source scope enforced");
  Check(!WorldMapPortalPreview.TryLocate(c,id,p with{},map,1000,600,300,200,null,out _),"copied row not catalog identity");
  Check(!WorldMapPortalPreview.TryLocate(c,999,p,map,1000,600,300,200,null,out _),"wrong selected map");
  Check((c.ResolvePortal(new("portal",id,1,10),id,10) is not null)==(status==0),"preview does not change availability");
 }
}
var m=new OriginalWorldMapLocalMap(1,1,"map",0,0,100,100,100,100);
var portal=new WorldMapCatalogPortal("a",1,1,"入口",50,50,2);
var catalog=new WorldMapCatalog("a",new[]{new WorldMapCatalogMap(1,"a"),new WorldMapCatalogMap(2,"b")},new[]{portal},Array.Empty<WorldMapCatalogNpc>());
bool Locate(WorldMapCatalog? c,WorldMapCatalogPortal? p,OriginalWorldMapLocalMap? projection,double page=100)=>WorldMapPortalPreview.TryLocate(c,1,p,projection,1000,1000,page,100,null,out _);
Check(!Locate(null,portal,m),"missing catalog");Check(!Locate(catalog,null,m),"missing row");Check(!Locate(catalog,portal,null),"missing image calibration");
foreach(double page in new[]{0,-1,double.NaN,double.PositiveInfinity})Check(!Locate(catalog,portal,m,page),"invalid layout");
foreach(var bad in new[]{m with{MapId=2},m with{MinX=60},m with{MaxZ=40},m with{MinX=double.NaN},m with{MaxZ=m.MinZ}})Check(!Locate(catalog,portal,bad),"bad calibration/bounds");
var state=new WorldMapWindowState();state.SetCatalog(catalog);state.SetLocation(1,50,50,10);state.Open();long generation=state.ViewGeneration;
Check(Locate(catalog,portal,m),"preview before close");state.Close();Check(state.RequestPortal("a",1,1,generation) is null,"old action closed");
state.Open();generation=state.ViewGeneration;state.SetLocation(1,50,50,11);Check(state.RequestPortal("a",1,1,generation) is null,"old owner action retired");
Check(maps==173,"all original calibrations");Console.WriteLine($"PASS {n} assertions across {maps} calibrations");
