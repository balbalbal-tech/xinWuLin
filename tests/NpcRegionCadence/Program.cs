using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check{n}");}
foreach(int deadline in new[]{-2,-1,0,1,100,int.MinValue,int.MaxValue})foreach(int frame in new[]{-1,0,1,100})
{
 var o=new Obj();o.D[0x1840]=deadline;var c=new Calls{Frame=frame};
 C(NpcRegionCadence.ReachedPrimaryExpiry6ce725(o,c)==(deadline!=-1&&deadline<frame));
 c.Player=1;C(!NpcRegionCadence.ReachedPrimaryExpiry6ce725(o,c));
 C(NpcRegionCadence.ReachedSecondaryExpiry6cea5d(o,c)==(deadline!=-1&&deadline<frame));
}
var obj=new Obj();var calls=new Calls();obj.D[0x1840]=-1;
C(!NpcRegionCadence.ReachedSecondaryExpiry6cea5d(obj,calls));C(calls.FrameReads==0);
obj.Sequence=new Queue<int>(new[]{0,-1});calls.Frame=0;C(NpcRegionCadence.ReachedSecondaryExpiry6cea5d(obj,calls)); // second -1 is NOT rechecked as sentinel
obj.Sequence=null;obj.Reads.Clear();calls.Player=1;NpcRegionCadence.ReachedPrimaryExpiry6ce725(obj,calls);C(obj.Reads.Count==0);
foreach(int budget in new[]{0,99,100})foreach(int timer in new[]{-2,0,1,int.MinValue})
{
 obj=new();obj.D[0x1340]=timer;calls=new();int b=budget,ordinal=7;
 NpcRegionCadence.ReachedSecondaryUpdate6cead5(obj,calls,ref b,ref ordinal);
 bool update=budget<=99&&timer<=0;C(calls.Updates==(update?1:0));C(b==budget+(update?1:0));C(ordinal==8);C(obj.D[0x1340]==(update?17:unchecked(timer-1)));
}
// Callback's timer write is overwritten by18; exceptions leave counters and timer at completed side effects only.
obj=new();calls=new(){OnUpdate=o=>o.WriteDword(0x1340,99)};int count=0,ord=0;NpcRegionCadence.ReachedSecondaryUpdate6cead5(obj,calls,ref count,ref ord);C(obj.D[0x1340]==17);
obj=new();calls=new(){OnUpdate=o=>{o.WriteDword(0x1340,9);throw new InvalidOperationException();}};count=0;ord=0;
try{NpcRegionCadence.ReachedSecondaryUpdate6cead5(obj,calls,ref count,ref ord);throw new Exception();}catch(InvalidOperationException){C(count==0&&ord==0&&obj.D[0x1340]==9);}
// Same explicit NPC owner receives the preceding lifetime binder and then the actual expiry gates.
obj=new();byte[]name=new byte[32];name[0]=65;MissileNpcLifetimeBinding.BindReached6ab2f7(obj,name,4,5,1,new Lifetime());
calls=new(){Frame=118};C(obj.D[0x1840]==118);C(!NpcRegionCadence.ReachedPrimaryExpiry6ce725(obj,calls));calls.Frame=119;C(NpcRegionCadence.ReachedPrimaryExpiry6ce725(obj,calls));C(NpcRegionCadence.ReachedSecondaryExpiry6cea5d(obj,calls));
Console.WriteLine($"PASS {n} checks; reached lifetime gates/cadence only; no OnRemove, full tick or reclamation");
class Obj:INpcRegionCadenceObject,IMissileCreatedNpc
{public Dictionary<int,int>D=new();public List<int>Reads=new();public Queue<int>?Sequence;public int ReadDword(int o){Reads.Add(o);return Sequence?.Dequeue()??D.GetValueOrDefault(o);}public void WriteDword(int o,int v)=>D[o]=v;public Dictionary<int,byte> Bytes=new();public void WriteByte(int o,byte v)=>Bytes[o]=v; }
class Calls:INpcRegionCadenceCalls
{public int Player,Frame,FrameReads,Updates;public Action<INpcRegionCadenceObject>?OnUpdate;public int PlayerFlag4b9eee(INpcRegionCadenceObject n)=>Player;public int ReadGlobalFrame1c(){FrameReads++;return Frame;}public void Update5aa094(INpcRegionCadenceObject n){Updates++;OnUpdate?.Invoke(n);}}
class Lifetime:IMissileNpcLifetimeCalls{public int CasterGuid4b9eca()=>4;public int CasterIndex4b9edc()=>5;public int ReadGlobalFrame1c()=>100;public int OriginalSkillVirtual20(int s,int l)=>1;}
