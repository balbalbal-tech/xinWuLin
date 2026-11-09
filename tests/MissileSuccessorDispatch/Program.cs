using Jianxia2.SourceComponents;
int checks=0;
void Eq<T>(T a,T b){checks++;if(!EqualityComparer<T>.Default.Equals(a,b))throw new Exception($"{a} != {b}");}
Fixture Fresh()=>new();
int Run(Fixture f,int stage=0)=>MissileSuccessorDispatch.Run6a3260(f.Original,stage,7,f.Missile,f);
var f=Fresh();Eq(Run(f),-7);Eq(f.Trace.Last(),"emit:3:7:-1:99:2:0");Eq(f.Original.Offsets.Count,3);Eq(f.Original.Offsets[0],(7,0x1bc));
f=Fresh();f.Next.D[0x18]=0x13;f.Missile.D[0x54]=0;Eq(Run(f,1),-7);Eq(f.Trace.Last(),"emit:3:7:120:140:2:1");Eq(f.Original.Offsets[0],(7,0x1b4));
f=Fresh();f.Next.D[0x18]=0x16;Eq(Run(f,2),-9);Eq(f.Trace.Last(),"spawn:4:7:120:140");Eq(f.Original.Offsets[0],(7,0x1b8));
f=Fresh();f.Next.D[0x18]=999;Eq(Run(f),1);Eq(f.Trace.Count,2);Eq(f.Next.Reads.Count,3);
f=Fresh();Eq(MissileSuccessorDispatch.Run6a3260(f.Original,0,7,null,f),0);Eq(f.Trace.Count,0);
foreach(var field in new[]{0x2c,0x4c})foreach(int value in new[]{0,-1,10,11}){f=Fresh();f.Missile.D[field]=value;Eq(Run(f),0);Eq(f.Trace.Count,0);}
foreach(int stage in new[]{-1,3}){f=Fresh();Eq(Run(f,stage),0);Eq(f.Original.Offsets.Count,0);}
foreach(int value in new[]{0,-1,65536}){f=Fresh();f.Original.Value=value;Eq(Run(f),0);Eq(f.Original.Offsets.Count,value<=0?1:2);}
f=Fresh();f.Original.Sequence=new Queue<int>(new[]{1,65535,-17});Eq(Run(f),-7);Eq(f.Trace[1],"lookup:-17:7:0:-1");
f=Fresh();f.MissingNpc=true;Eq(Run(f),0);Eq(f.Original.Offsets.Count,0);
foreach(int field in new[]{0x50,0x3c}){f=Fresh();f.Missile.D[field]=-1;Eq(Run(f),0);}
f=Fresh();f.Npc.D[0x7c]=-1;Eq(Run(f),0);
f=Fresh();f.MissingSkill=true;Eq(Run(f),0);
f=Fresh();f.OnPosition=()=>f.Missile.D[0x2c]=8;f.Missile.D[0x54]=0;Eq(Run(f),-7);Eq(f.Trace.Last(),"emit:8:7:120:140:2:0");
f=Fresh();f.ThrowLeaf=true;try{Run(f);throw new Exception("missing throw");}catch(InvalidOperationException){checks++;}
Console.WriteLine($"PASS {checks} checks");
class Obj:IMissileSuccessorSkill
{
 public Dictionary<int,int>D=new();public List<int>Reads=new();public List<(int,int)>Offsets=new();public int Value=695;public Queue<int>?Sequence;
 public int ReadDword(int o){Reads.Add(o);return D.GetValueOrDefault(o);}
 public int ReadLevelDword(int l,int o){Offsets.Add((l,o));return Sequence is null?Value:Sequence.Dequeue();}
}
class Fixture:IMissileSuccessorCalls
{
 public Obj Original=new(),Next=new(),Missile=new(),Npc=new();public List<string>Trace=new();public bool MissingNpc,MissingSkill,ThrowLeaf;public Action?OnPosition;
 public Fixture(){Next.D[0x18]=1;Missile.D=new(){{0x2c,3},{0x4c,4},{0x50,22},{0x3c,2},{0x54,99}};Npc.D=new(){{0x74,2},{0x7c,0}};}
 public int ReadMissileCapacity14()=>10;public int ReadNpcCapacity08()=>10;
 public IMissileSuccessorObject? LookupNpc4bb42e(int i){Trace.Add($"npc:{i}");return MissingNpc?null:Npc;}
 public int Guid4b9eca(IMissileSuccessorObject n)=>22;
 public IMissileSuccessorSkill? LookupSkill6c0140(int i,int l,int z,int m){Trace.Add($"lookup:{i}:{l}:{z}:{m}");return MissingSkill?null:Next;}
 public (int X,int Y) Position5d7ab4(IMissileSuccessorObject m){Trace.Add("position");OnPosition?.Invoke();return(120,140);}
 public int Emit6a3714(IMissileSuccessorSkill s,int i,int l,int x,int y,int k,byte b){Trace.Add($"emit:{i}:{l}:{x}:{y}:{k}:{b}");if(ThrowLeaf)throw new InvalidOperationException();return -7;}
 public int Spawn6ab104(IMissileSuccessorSkill s,int i,int l,int x,int y){Trace.Add($"spawn:{i}:{l}:{x}:{y}");return -9;}
}
