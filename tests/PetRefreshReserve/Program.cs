using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check{n}");}
foreach(int reserve in new[]{int.MinValue,-1,0,1,100,int.MaxValue})
{
 var a=new Attr();a.D[0x1e8]=reserve;a.D[0x90]=int.MinValue;int resolutions=0;
 PetRefreshReserve.ClearReached609204(()=>{resolutions++;return a;});
 C(resolutions==(reserve>0?3:1));C(a.D[0x1e8]==(reserve>0?0:reserve));C(a.D[0x90]==(reserve>0?unchecked(int.MinValue-reserve):int.MinValue));
 C(a.Trace.SequenceEqual(reserve>0?new[]{"read:488","write:488:0:0",$"write:144:{-reserve}:1"}:new[]{"read:488"}));
}
var owner=new Attr();owner.D[0x1e8]=12;owner.D[0x90]=20;
owner.OnWrite=(id,v,m)=>{if(id==0x1e8)owner.D[0x1e8]=99;};
PetRefreshReserve.ClearReached609204(()=>owner);C(owner.D[0x90]==8);C(owner.D[0x1e8]==99); // saved value, not mutated reserve
// Reread owner pointer independently for each of the three calls.
var a1=new Attr();a1.D[0x1e8]=7;var a2=new Attr();a2.D[0x1e8]=22;var a3=new Attr();a3.D[0x90]=10;
var q=new Queue<Attr>(new[]{a1,a2,a3});PetRefreshReserve.ClearReached609204(()=>q.Dequeue());C(a1.D[0x1e8]==7);C(a2.D[0x1e8]==0);C(a3.D[0x90]==3);C(q.Count==0);
owner=new();owner.D[0x1e8]=8;owner.D[0x90]=10;owner.OnWrite=(id,v,m)=>{if(id==0x1e8)throw new InvalidOperationException();};
try{PetRefreshReserve.ClearReached609204(()=>owner);throw new Exception();}catch(InvalidOperationException){C(owner.D[0x1e8]==0&&owner.D[0x90]==10);C(owner.Trace.Count==2);}
owner=new();owner.D[0x1e8]=8;int i=0;try{PetRefreshReserve.ClearReached609204(()=>++i==3?throw new InvalidOperationException():owner);throw new Exception();}catch(InvalidOperationException){C(owner.D[0x1e8]==0);C(owner.Trace.Count==2);}
Console.WriteLine($"PASS {n} checks; same/dynamically resolved attribute owners; no full60877c/event/script/Host");
class Attr:IDamageRawSource
{
 public Dictionary<int,int>D=new();public List<string>Trace=new();public Action<int,int,int>?OnWrite;
 public int ReadAttribute(int i){Trace.Add($"read:{i}");return D.GetValueOrDefault(i);}
 public void Write60abe0(int i,int v,int m){Trace.Add($"write:{i}:{v}:{m}");D[i]=m==0?v:unchecked(D.GetValueOrDefault(i)+v);OnWrite?.Invoke(i,v,m);}
 public bool Contains4f3858(int o,int k)=>throw new Exception("unexpected map");public int Read4f3770(int o,int k)=>throw new Exception("unexpected map");
}
