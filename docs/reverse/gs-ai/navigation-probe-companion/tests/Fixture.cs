using GsAiStaticRecovery.NavigationProbe;
using GsAiStaticRecovery.Position;
sealed class Fixture:IProbeMemory,IPositionRoots,IProbeNative {
 readonly Dictionary<ulong,byte> bytes=new(); readonly Dictionary<ulong,IPositionActorImage> actors=new();public readonly List<string> Trace=new();public int Flags,Angles;public Func<ulong,int,int,byte>? Flag;public Func<int,int,int,int,int>? Angle;public Action<string>? After;public readonly NavigationProbe Core;
 public Fixture(){actors.Add(0x1000,new Actor(this,0x1000));actors.Add(0x9000,new Actor(this,0x9000));Core=new(this,this,this);U(0x1118,0x1000);foreach(ulong a in new[]{0x1090UL,0x108cUL,0x1084UL,0x1080UL,0x1074UL})I(a,0);I(0x107c,-1);U(0x1e8df68,0x2000);U(0x2000,0x3000);U(0x1e8c050,0x4000);U(0x4000,0x5000);I(0x5000,1024);U(0x1e8a8b0,0x6000);U(0x6000,0x7000);I(0x7000,0);}
 void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)bytes[unchecked(a+(ulong)i)]=(byte)((v>>(8*i))&255);}
 public void U(ulong a,ulong v)=>Put(a,v,8);public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);
 ulong Get(ulong a,int n){ulong v=0;for(int i=0;i<n;i++)v|=(ulong)bytes[unchecked(a+(ulong)i)]<<(8*i);return v;}
 public int ReadI32(ulong a){int v=unchecked((int)Get(a,4));string e=$"I@{a:x}={v}";Trace.Add(e);After?.Invoke(e);return v;}
 public ulong ReadU64(ulong a){ulong v=Get(a,8);string e=$"U@{a:x}={v:x}";Trace.Add(e);After?.Invoke(e);return v;}
 public IPositionActorImage RequirePositionActor(ulong a){if(!actors.TryGetValue(a,out var actor))throw new InvalidOperationException("unmapped owner");Trace.Add("Actor@"+a.ToString("x"));return actor;}
 sealed class Actor(Fixture f,ulong a):IPositionActorImage {public int ReadI32(int o)=>f.ReadI32(unchecked(a+(ulong)o));}
 public IPositionWorldTable ReadWorldTable5FFCCF(){ulong root=ReadU64(0x1e8df68);return new Worlds(ReadU64(root));}
 sealed class Worlds(ulong address):IPositionWorldTable {public IPositionWorldImage AtByteOffset(long o)=>new World(unchecked(address+(ulong)o));}
 sealed class World(ulong address):IPositionWorldImage {public int ReadI32(int o)=>throw new InvalidOperationException($"unsupported position world read {address:x}+{o}");public IPositionRegionTable ReadRegions18()=>throw new InvalidOperationException("unsupported position regions");}
 public int Angle516D81(int x,int y,int tx,int ty){Angles++;Trace.Add($"Angle({x},{y},{tx},{ty})");return Angle is null?throw new InvalidOperationException("required original angle"):Angle(x,y,tx,ty);}
 public byte WorldFlag6D9C9E(ulong world,int x,int y){Flags++;Trace.Add($"Flag({world:x},{x},{y})");return Flag is null?throw new InvalidOperationException("required original world flag"):Flag(world,x,y);}
}
