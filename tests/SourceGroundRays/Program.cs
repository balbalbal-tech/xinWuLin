using System.IO.Compression;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Shared;
int count=0;void Check(bool v,string text){if(!v)throw new Exception(text);count++;Console.WriteLine("PASS "+text);}
object Mesh(int layer,float y,bool reverse=false)=>new {kind="mesh",layer,trigger=false,vertices=new float[]{0,y,0,0,y,2,2,y,0},indices=reverse?new[]{0,2,1}:new[]{0,1,2}};
var box=new {kind="box",layer=21,trigger=true,bounds=new[]{.25,-1,.25,.75,.5,.75},planes=new[]{new[]{1d,0,0,-.75},new[]{-1d,0,0,.25},new[]{0d,1,0,-.5},new[]{0d,-1,0,-1},new[]{0d,0,1,-.75},new[]{0d,0,-1,.25}}};
using var fixture=JsonDocument.Parse(JsonSerializer.Serialize(new{schemaVersion=1,mask=SourceGroundSampler.GroundMask,queriesHitTriggers=true,queriesHitBackfaces=false,shapes=new object[]{Mesh(28,0),Mesh(28,2),Mesh(0,4,true),box}}));
var ground=SourceGroundSampler.FromJson(fixture.RootElement);const int road=1<<28,refract=1<<21;
Check(ground.ShapeCount==4&&ground.SurfaceCount==3,"all layers preserved; backface-only triangle excluded");
Check(ground.TryRaycastDown(new(.5f,2.2f,.5f),.3f,road,out var hit)&&hit.Y==2,"0.3 ray hits nearby upper floor");
Check(!ground.TryRaycastDown(new(.5f,1,.5f),.3f,road,out hit)&&hit.Y==1,"short ray cannot reach lower floor and miss preserves input");
Check(ground.TryRaycastDown(new(.5f,1,.5f),float.PositiveInfinity,road,out hit)&&hit.Y==0,"roof above ray origin is not selected");
Check(ground.TryRaycastDown(new(.5f,1,.5f),float.PositiveInfinity,refract,out hit)&&hit.Y==.5f,"layer subset selects actual trigger box");
Check(ground.TryRaycastDown(new(.5f,1,.5f),10,SourceGroundSampler.GroundMask,out hit)&&hit.Y==.5f,"nearest intersection wins among multiple layers");
Check(!ground.TryRaycastDown(new(.5f,0,.5f),10,refract,out _),"origin inside convex box does not hit containing shape");
Check(!ground.TryRaycastDown(new(.5f,5,.5f),10,1,out _),"downward backface excluded");
Check(!ground.TryRaycastDown(new(.5f,5,.5f),10,0,out _),"empty mask gives no hit");
try{ground.TryRaycastDown(new(.5f,1,.5f),10,1<<7,out _);throw new Exception("accepted");}catch(InvalidDataException){Check(true,"unexported layer request is unavailable rather than empty");}
try{ground.TryRaycastDown(new(.5f,1,.5f),float.NaN,road,out _);throw new Exception("accepted");}catch(InvalidDataException){Check(true,"NaN ray bound rejected");}
Check(!ground.TrySampleActorGround(new(99,7,99),out var y)&&y==7,"existing display miss preserves original networkY");
Check(ground.TrySampleActorGround(new(.5f,1,.5f),out y)&&y==2&&Math.Abs(ground.ResolveActorPosition(new(.5f,1,.5f)).Y-2.29f)<1e-6,"existing display uses plus1 length10 and only then plus.29");
string path=args.Length==1?args[0]:"client/assets/maps/10025_quanzhou/ground.json.gz";
using var input=File.OpenRead(path);using var decoded=new GZipStream(input,CompressionMode.Decompress);using var source=JsonDocument.Parse(decoded);var actual=SourceGroundSampler.FromJson(source.RootElement);
Check(actual.ShapeCount>0&&actual.SurfaceCount>0,"actual exported map collider data loaded");
foreach(var point in new[]{new Vec3(74.416f,0,79.4823f),new Vec3(74.416f,3,79.4823f),new Vec3(67.1f,0,31.5f)})
{
    bool display=actual.TrySampleActorGround(point,out var oldY);bool ray=actual.TryRaycastDown(new(point.X,point.Y+1,point.Z),10,SourceGroundSampler.GroundMask,out hit);
    Check(display==ray&&(!display||oldY==hit.Y),"actual multi-layer display/ray agreement at "+point);
}
Console.WriteLine($"PASS {count} source ground ray checks");
