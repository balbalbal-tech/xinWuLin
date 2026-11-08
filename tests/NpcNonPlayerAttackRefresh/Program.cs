using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
int Ref(int value,int pct,int flat,int add){long factor=unchecked((int)((uint)pct+100u));int product=unchecked((int)(factor*value));return unchecked(product/100+flat+add);}
int[]values={int.MinValue,-10001,-101,-1,0,1,99,10001,int.MaxValue};
foreach(int basis in values)foreach(int pct in values)
{
 var o=new Owner();o.Npc.D=new(){{0x15c,0},{0x1814,basis},{0x1810,unchecked(basis+7)},{0x180c,unchecked(-basis)},{0x1824,unchecked(basis-11)}};
 o.D=new(){{0x88,pct},{0x8c,int.MaxValue},{0x9c,-5},{0x98,3},{0x90,unchecked(-pct)},{0x94,-7},{0xa4,9},{0xa0,-11}};
 NpcNonPlayerAttackRefresh.Run60877cNonKind5(o);
 C(o.D[0x7c]==Ref(basis,pct,int.MaxValue,3));C(o.D[0x78]==Ref(unchecked(basis+7),pct,int.MaxValue,-5));C(o.D[0x84]==Ref(unchecked(-basis),unchecked(-pct),-7,-11));C(o.D[0x80]==Ref(unchecked(basis-11),unchecked(-pct),-7,9));
 C(o.Reads.SequenceEqual(new[]{0x88,0x8c,0x9c,0x88,0x8c,0x98,0x90,0x94,0xa4,0x90,0x94,0xa0}));C(o.Writes.SequenceEqual(new[]{0x7c,0x78,0x84,0x80}));C(o.Resolutions==5);
}
// Intentional low > high: native branch does not enter the finalization clamp.
var owner=new Owner();owner.Npc.D=new(){{0x15c,7},{0x1814,1},{0x1810,50},{0x180c,2},{0x1824,60}};
NpcNonPlayerAttackRefresh.Run60877cNonKind5(owner);C(owner.D[0x78]==50&&owner.D[0x7c]==1);C(owner.D[0x80]==60&&owner.D[0x84]==2);
// Independent owner-pointer resolution and duplicate percent reads are observable.
owner=new();owner.Queue=new Queue<INonPlayerAttackNpc>(new[]{new Npc(0x15c,0),new Npc(0x1814,10),new Npc(0x1810,20),new Npc(0x180c,30),new Npc(0x1824,40)});
owner.PercentReads=new Queue<int>(new[]{0,100});NpcNonPlayerAttackRefresh.Run60877cNonKind5(owner);C(owner.D[0x78]==20&&owner.D[0x7c]==20);C(owner.Queue.Count==0);
owner=new();owner.Npc.D[0x15c]=5;try{NpcNonPlayerAttackRefresh.Run60877cNonKind5(owner);throw new Exception();}catch(NotSupportedException){C(owner.Writes.Count==0&&owner.Reads.Count==0&&owner.Resolutions==1);}
owner=new();owner.FailWrite=0x84;try{NpcNonPlayerAttackRefresh.Run60877cNonKind5(owner);throw new Exception();}catch(InvalidOperationException){C(owner.Writes.SequenceEqual(new[]{0x7c,0x78,0x84}));C(!owner.D.ContainsKey(0x80));}
Console.WriteLine($"PASS {n} checks; full non-kind5 arithmetic/read/write branch; observed input fields, no Host");
class Npc:INonPlayerAttackNpc{public Dictionary<int,int>D=new();public Npc(){}public Npc(int o,int v){D[o]=v;}public int ReadDword(int o)=>D.GetValueOrDefault(o);}
class Owner:INonPlayerAttackOwner{public Npc Npc=new();public Queue<INonPlayerAttackNpc>?Queue;public Queue<int>?PercentReads;public int Resolutions,FailWrite=-1;public Dictionary<int,int>D=new();public List<int>Reads=new(),Writes=new();public INonPlayerAttackNpc ResolveNpcA90(){Resolutions++;return Queue?.Dequeue()??Npc;}public int ReadDword(int o){Reads.Add(o);return o==0x88&&PercentReads is not null?PercentReads.Dequeue():D.GetValueOrDefault(o);}public void WriteDword(int o,int v){D[o]=v;Writes.Add(o);if(o==FailWrite)throw new InvalidOperationException();}}
