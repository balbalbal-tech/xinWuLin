using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.Distance;
using GsAiStaticRecovery.Position;
using GsAiStaticRecovery.RecursivePredicate;

interface INamed {string Name{get;}}
sealed class Script
{
    readonly Queue<(string Call,object? Result)> steps=new();public readonly List<string> Trace=new();
    public int Remaining=>steps.Count;
    public void Expect(string call,object? result)=>steps.Enqueue((call,result));
    public static string F(object? value)=>value switch
    {null=>"null",INamed n=>n.Name,Fp32Bits b=>$"f32:{b.Bits:x8}",Fp64Bits b=>$"f64:{b.Bits:x16}",_=>value.ToString()!};
    object? Pop(string call)
    {
        if(steps.Count==0)throw new Exception("Unexpected call "+call);
        var next=steps.Dequeue();if(next.Call!=call)throw new Exception($"Call order: expected {next.Call}, actual {call}");
        Trace.Add(call+"=>"+F(next.Result));return next.Result;
    }
    public T Take<T>(string call)=> (T)Pop(call)!;
    public T Check<T>(string call,T actual)
    {
        object? expected=Pop(call);if(!Equals(expected,actual))throw new Exception($"Value at {call}: expected {F(expected)}, actual {F(actual)}");return actual;
    }
    public Actor Actor(string name)=>new(this,name);
    public Pool Pool(string name)=>new(this,name);
    public PointerArray Array(string name)=>new(this,name);
}
sealed class Actor(Script s,string name):IPredicateActorImage,INamed
{public string Name=>name;public int ReadI32(long o)=>s.Take<int>($"{name}.i32+{o:x}");}
sealed class Pool(Script s,string name):IPredicatePoolImage,INamed
{
 public string Name=>name;public int ReadCapacity08()=>s.Take<int>(name+".capacity08");
 public IPredicatePointerArrayImage? ReadArray00()=>s.Take<IPredicatePointerArrayImage?>(name+".array00");
}
sealed class PointerArray(Script s,string name):IPredicatePointerArrayImage,INamed
{public string Name=>name;public IPredicateActorImage? ReadActorAtByteOffset(long o)=>s.Take<IPredicateActorImage?>($"{name}.actor@{o}");}
sealed class Roots(Script s):IDistanceRoots,IPositionRoots
{
 public IPredicatePoolImage? ReadActorPool()=>s.Take<IPredicatePoolImage?>("pool-root");
 public IPositionWorldTable ReadWorldTable5FFCCF()=>s.Take<IPositionWorldTable>("world-root");
}
sealed class WorldTable(Script s,string name):IPositionWorldTable,INamed
{public string Name=>name;public IPositionWorldImage? AtByteOffset(long o)=>s.Take<IPositionWorldImage?>($"{name}.world@{o}");}
sealed class World(Script s,string name):IPositionWorldImage,INamed
{
 public string Name=>name;public int ReadI32(int o)=>s.Take<int>($"{name}.i32+{o:x}");
 public IPositionRegionTable ReadRegions18()=>s.Take<IPositionRegionTable>(name+".regions18");
}
sealed class Regions(Script s,string name):IPositionRegionTable,INamed
{public string Name=>name;public IPositionRegionImage AtByteOffset(long o)=>s.Take<IPositionRegionImage>($"{name}.region@{o}");}
sealed class Region(Script s,string name):IPositionRegionImage,INamed
{public string Name=>name;public int ReadI32(int o)=>s.Take<int>($"{name}.i32+{o:x}");}
sealed class RecordedConversions(Script s,IDistanceConversions fp):IDistanceConversions
{
 public Fp32Bits Cvtsi2ss(int v)=>s.Check("CVTSI2SS:"+v,fp.Cvtsi2ss(v));
 public Fp64Bits DuplicateLowAndCvtps2pd(Fp32Bits v)=>s.Check($"UNPCKLPS_CVTPS2PD:{v.Bits:x8}",fp.DuplicateLowAndCvtps2pd(v));
 public int Cvttsd2si(Fp64Bits v)=>s.Check($"CVTTSD2SI:{v.Bits:x16}",fp.Cvttsd2si(v));
}
sealed class ScriptedSqrt(Script s):IDistanceSqrt
{public Fp64Bits Sqrt44B538(Fp64Bits v)=>s.Take<Fp64Bits>($"REQUIRED_SQRT:{v.Bits:x16}");}
static class Plan
{
 public static void Lookup(Script s,string name,int index,Actor? actor,int capacity=10)
 {
  var p=s.Pool(name);var a=s.Array(name+"Array");s.Expect("pool-root",p);
  if(index<0)return;s.Expect(name+".capacity08",capacity);if(capacity<=index)return;
  s.Expect(name+".array00",a);s.Expect($"{name}Array.actor@{(long)index*8}",actor);
 }
 public static void Read(Script s,Actor a,int o,int value)=>s.Expect($"{a.Name}.i32+{o:x}",value);
 public static void Worlds(Script s,Actor a,Actor b,int aw=1,int bw=1)
 {Read(s,a,0x74,aw);Read(s,b,0x74,bw);}
 public static void Regions(Script s,Actor a,Actor b,int ar=3,int br=3)
 {Read(s,a,0x7c,ar);Read(s,b,0x7c,br);}
 public static int Same(Script s,Actor a,Actor b,int acx,int bcx,int afx,int bfx,int acy,int bcy,int afy,int bfy)
 {
  Read(s,a,0x80,acx);Read(s,b,0x80,bcx);Read(s,a,0x8c,afx);Read(s,b,0x8c,bfx);
  Read(s,a,0x84,acy);Read(s,b,0x84,bcy);Read(s,a,0x90,afy);Read(s,b,0x90,bfy);
  int dx=unchecked(((acx-bcx)<<5)+((afx-bfx)>>10));int dy=unchecked(((acy-bcy)<<5)+((afy-bfy)>>10));
  return unchecked(dx*dx+dy*dy); // test-side source projection; never sqrt
 }
 public static (int X,int Y) Position(Script s,Actor a,string name,int region,int worldIndex,int cx,int cy,int fx,int fy,int ox,int oy,int bound=20)
 {
  Read(s,a,0x90,fy);Read(s,a,0x8c,fx);Read(s,a,0x84,cy);Read(s,a,0x80,cx);Read(s,a,0x7c,region);
  var t=new WorldTable(s,name+"Table");var w=new World(s,name+"World");s.Expect("world-root",t);Read(s,a,0x74,worldIndex);
  s.Expect($"{name}Table.world@{(long)worldIndex*0xc70}",region<0?null:w);
  if(region<0)return(0,0);s.Expect(name+"World.i32+28",bound);if(bound<=region)return(0,0);
  var xr=new Regions(s,name+"XRegions");var yr=new Regions(s,name+"YRegions");var x=new Region(s,name+"X");var y=new Region(s,name+"Y");
  s.Expect(name+"World.regions18",xr);s.Expect($"{name}XRegions.region@{(long)region*0x1f88}",x);s.Expect(name+"X.i32+168",ox);
  s.Expect(name+"World.regions18",yr);s.Expect($"{name}YRegions.region@{(long)region*0x1f88}",y);s.Expect(name+"Y.i32+16c",oy);
  return(unchecked(ox+(cx<<5)+(fx>>10)),unchecked(oy+(cy<<5)+(fy>>10)));
 }
 public static int Fp(Script s,int square,Fp64Bits scriptedSqrtReturn)
 {
  Fp32Bits f=ReferenceFp32.FromInt(square);Fp64Bits d=ReferenceConversions.WidenFinite(f);int result=ReferenceConversions.Truncate(scriptedSqrtReturn);
  s.Expect("CVTSI2SS:"+square,f);s.Expect($"UNPCKLPS_CVTPS2PD:{f.Bits:x8}",d);
  s.Expect($"REQUIRED_SQRT:{d.Bits:x16}",scriptedSqrtReturn);s.Expect($"CVTTSD2SI:{scriptedSqrtReturn.Bits:x16}",result);return result;
 }
}
