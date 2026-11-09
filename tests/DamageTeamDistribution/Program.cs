using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void C(bool v){checks++;if(!v)throw new Exception($"check {checks}");}
DamageCountedScaling Begin(long amount){var o=new DamageCountedScaling(amount);o.RunReached5ca10c(new Empty());o.ContinueAt5ca2e9(11,_=>0,_=>0,()=>0,()=>0);o.ContinueAt5ca5fe(_=>0,_=>0,()=>null,_=>null,_=>99);o.ContinueAt5ca8d1(new Empty());o.ContinueNonNullHeldAt5caa7b(new Entries(),_=>0,_=>0,_=>null,(_,_,_)=>{});return o;}
foreach(int amount in new[]{1,5,101,2000})foreach(int ratio in new[]{0,1,50,100,200,65535})foreach(int count in new[]{0,1,2,8})
{
 var o=Begin(amount);var target=new Npc(9,(10<<16)|ratio);var recipient=new Npc(4,1);var team=new Slots(count);int calls=0;
 o.ContinueTeamAt5cae3c(target,()=>team,()=>9,_=>new Player(recipient),(a,b)=>{C(a==9&&b==4);return 10;},(n,p,b)=>{C(ReferenceEquals(n,recipient)&&b==100&&p.Length==10&&p[0]==0x35&&p[9]==0);C(BinaryPrimitives.ReadInt32LittleEndian(p.AsSpan(1))==4);calls++;});
 int budget=amount*ratio/100;int share=count==0?0:Math.Max(1,budget/count);bool applied=budget>0&&count>0;
 C(o.Amount==amount-(applied?budget:0)&&calls==(applied?count:0));C(recipient.Hp==100000-(applied?share*count:0));C(o.TeamCompleted);
 o.ContinueAfterTeamTo5cb2f0(new Empty());C(o.ReachedSeriesMatrix);
}
// All candidates cached before writes. Lookup/distance mutation must not replace cached identities.
var cached=Begin(5);var old=new Npc(3,1);var replacement=new Npc(7,1);var current=old;int distances=0;
cached.ContinueTeamAt5cae3c(new Npc(9,(10<<16)|100),()=>new Slots(2),()=>9,_=>new Player(current),(a,b)=>{distances++;current=replacement;return 0;},(_,_,_)=>{});
C(distances==2&&old.Hp==99998&&replacement.Hp==99998&&cached.Amount==0);
// Failure after an HP write preserves it but does not perform final budget subtraction.
var fail=Begin(101);var victim=new Npc(1,1);try{fail.ContinueTeamAt5cae3c(new Npc(9,(10<<16)|100),()=>new Slots(2),()=>9,_=>new Player(victim),(_,_)=>0,(_,_,_)=>throw new ApplicationException());}catch(ApplicationException){}
C(fail.Faulted&&fail.Amount==101&&victim.Hp==99950&&!fail.TeamCompleted);
try{fail.ContinueAfterTeamTo5cb2f0(new Empty());throw new Exception();}catch(InvalidOperationException){checks++;}
foreach(int distance in new[]{-1,11}){var x=Begin(100);var n=new Npc(1,1);x.ContinueTeamAt5cae3c(new Npc(9,(10<<16)|100),()=>new Slots(2),()=>9,_=>new Player(n),(_,_)=>distance,(_,_,_)=>throw new Exception());C(x.Amount==100&&n.Hp==100000);}
Console.WriteLine($"PASS {checks}; explicit team/player/pool-distance/HP callbacks; no Host or network delivery");
sealed class Empty:ICountedDamageTarget{public int ReadAttribute(int id)=>0;public void Write60abe0(int i,int v,int m)=>throw new Exception();}
sealed class Entries:IHeldDamageEntries{public int ReadCount52cf82()=>0;public HeldDamageEntry ReadEntry52cfbc(int i)=>throw new Exception();}
sealed class Slots(int count):IDamageTeamSlots{public short ReadMemberWord(int i)=>(short)(i<count?1:0);}
sealed class Player(ITeamDamageNpc npc):IDamageTeamPlayer{public ITeamDamageNpc? ResolveNpc4e3452()=>npc;}
sealed class Npc(int id,int packed):ITeamDamageNpc{public int Hp=100000;public int ReadPoolIndex0c()=>id;public int ReadAttribute(int a)=>a==0x16d?packed:throw new Exception();public int ReadIdentity4b9eca()=>id;public void Write60abe0(int a,int v,int m){if(a!=2||m!=1)throw new Exception();Hp+=v;}}
