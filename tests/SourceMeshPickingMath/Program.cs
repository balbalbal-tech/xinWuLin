using Godot;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text.Json;
if(args.Length!=1 || !Path.IsPathFullyQualified(args[0]))throw new ArgumentException("Absolute path to the built real Jianxia2.Client.dll required");
var assembly=Assembly.LoadFrom(args[0]);
var method=assembly.GetType("Jianxia2.Client.World.ActorView",true)!.GetMethod("TryMeshBoxHit",BindingFlags.Static|BindingFlags.NonPublic)
    ??throw new MissingMethodException("ActorView.TryMeshBoxHit");
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
(bool hit,float distance) Hit(Aabb box,Vector3 origin,Vector3 direction,float maximum)
{
 object?[] input=[box,origin,direction,maximum,0f];
 try { return ((bool)method.Invoke(null,input)!, (float)input[4]!); }
 catch(TargetInvocationException e) when(e.InnerException is not null){ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}
}
var box=new Aabb(Vector3.Zero,Vector3.One);
var first=Hit(box,new Vector3(-2,.5f,.5f),Vector3.Right,10);
Check(first.hit&&first.distance==2,"real_method_smoke");
bool Close(float a,float b)=>MathF.Abs(a-b)<=MathF.Max(0.00002f,MathF.Abs(b)*0.00002f);
var transforms=new (string name,Transform3D value)[]
{
 ("identity",Transform3D.Identity),
 ("translated",new Transform3D(Basis.Identity,new Vector3(120,-38,17))),
 ("nonuniform",new Transform3D(new Basis(new Vector3(4,0,0),new Vector3(0,.25f,0),new Vector3(0,0,2)),new Vector3(11,2,-7))),
 ("reflected",new Transform3D(new Basis(new Vector3(-3,0,0),new Vector3(0,2,0),new Vector3(0,0,.5f)),new Vector3(-12,8,3))),
 ("rotated_scaled",new Transform3D(new Basis(Vector3.Up,.7f)*new Basis(new Vector3(2,0,0),new Vector3(0,3,0),new Vector3(0,0,.5f)),new Vector3(9,-3,6))),
 ("sheared",new Transform3D(new Basis(new Vector3(2,.4f,.2f),new Vector3(.6f,3,.1f),new Vector3(.2f,.3f,1)),new Vector3(4,5,6)))
};
int normalizationCounterexamples=0;
foreach(var (name,transform) in transforms)
 for(int axis=0;axis<3;axis++)
 {
  var localOrigin=new Vector3(.5f,.5f,.5f);localOrigin[axis]=-2;
  var localAxis=Vector3.Zero;localAxis[axis]=1;
  var worldOrigin=transform*localOrigin;var worldAxis=transform.Basis*localAxis;
  var worldDirection=worldAxis.Normalized();float expected=2*worldAxis.Length();
  var inverse=transform.AffineInverse();var o=inverse*worldOrigin;var d=inverse.Basis*worldDirection;
  var hit=Hit(box,o,d,expected+1);
  Check(hit.hit&&Close(hit.distance,expected),name+" world_t axis"+axis);
  Check((worldOrigin+worldDirection*hit.distance).DistanceTo(transform*(localOrigin+localAxis*2))<.001f,name+" world_contact");
  Check(!Hit(box,o,d,expected-.01f).hit,name+" maximum_world_distance");
  var normalized=Hit(box,o,d.Normalized(),expected+10);
  if(!Close(worldAxis.Length(),1))
  { Check(normalized.hit&&!Close(normalized.distance,expected),name+" detects_local_normalization_mutant");normalizationCounterexamples++; }
 }
Check(normalizationCounterexamples>=10,"counterexample_fixture_coverage");
// Real adapter uses the prior hit as the next maximum. Exercise its numerical
// contract without constructing an ActorView, registry, camera or engine object.
var nearTransform=new Transform3D(new Basis(new Vector3(3,0,0),Vector3.Up,Vector3.Back),new Vector3(4,-.5f,-.5f));
var farTransform=new Transform3D(new Basis(new Vector3(.25f,0,0),Vector3.Up,Vector3.Back),new Vector3(7,-.5f,-.5f));
foreach(var order in new[]{new[]{nearTransform,farTransform},new[]{farTransform,nearTransform}})
{
 float maximum=20;int chosen=-1;
 for(int i=0;i<order.Length;i++)
 {
  var inverse=order[i].AffineInverse();var hit=Hit(box,inverse*Vector3.Zero,inverse.Basis*Vector3.Right,maximum);
  if(hit.hit){maximum=hit.distance;chosen=i;}
 }
 Check(chosen>=0&&order[chosen]==nearTransform&&Close(maximum,4),"nearest_world_distance_order_independent");
}
Check(Hit(box,new Vector3(.5f,.5f,.5f),Vector3.Right,10)==(true,0f),"inside_zero");
Check(Hit(box,new Vector3(-2,.5f,.5f),Vector3.Right,2)==(true,2f),"maximum_inclusive");
Check(Hit(box,new Vector3(3,.5f,.5f),Vector3.Left,10)==(true,2f),"negative_direction");
Check(!Hit(box,new Vector3(-2,2,.5f),Vector3.Right,10).hit,"parallel_outside");
Check(Hit(box,new Vector3(-2,1,.5f),Vector3.Right,10).hit,"parallel_boundary");
Check(!Hit(box,new Vector3(-2,.5f,.5f),Vector3.Left,10).hit,"behind_origin");
Check(Hit(new Aabb(Vector3.Zero,Vector3.Zero),new Vector3(-2,0,0),Vector3.Right,2)==(true,2f),"zero_size_boundary");
Check(!Hit(box,Vector3.Zero,Vector3.Zero,1).hit,"zero_direction");
foreach(float maximum in new[]{0f,-1f,float.NaN,float.PositiveInfinity,float.NegativeInfinity})
 Check(!Hit(box,Vector3.Zero,Vector3.Right,maximum).hit,"invalid_maximum");
for(int axis=0;axis<3;axis++)
{
 var negative=Vector3.One;negative[axis]=-1;
 Check(!Hit(new Aabb(Vector3.Zero,negative),Vector3.Zero,Vector3.Right,10).hit,"negative_size");
 foreach(float bad in new[]{float.NaN,float.PositiveInfinity,float.NegativeInfinity})
 {
  var vector=Vector3.Zero;vector[axis]=bad;
  Check(!Hit(box,vector,Vector3.Right,10).hit,"nonfinite_origin");
  Check(!Hit(box,Vector3.Zero,vector,10).hit,"nonfinite_direction");
  Check(!Hit(new Aabb(vector,Vector3.One),Vector3.Zero,Vector3.Right,10).hit,"nonfinite_box_origin");
  Check(!Hit(new Aabb(Vector3.Zero,vector),Vector3.Zero,Vector3.Right,10).hit,"nonfinite_box_size");
 }
}
Console.WriteLine(JsonSerializer.Serialize(new{checks,normalizationCounterexamples,clientSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[0]))).ToLowerInvariant(),godotSharpSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(Vector3).Assembly.Location))).ToLowerInvariant(),nativeEngineStarted=false,nodeCreated=false,skeletonPoseTested=false,visualAcceptance=false}));
