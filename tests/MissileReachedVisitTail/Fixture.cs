using Jianxia2.SourceComponents;
class Obj:IMissileSuccessorObject
{
 public Dictionary<int,int>D=new();public virtual int ReadDword(int offset)=>D.GetValueOrDefault(offset);
}
class Skill:Obj,IMissileExpirySkill
{
 public int Selector47,Selector48;public List<(int,int)>Queries=new(),LevelReads=new();public Action?OnQuery=null;
 public int Virtual18(int selector,int level){Queries.Add((selector,level));OnQuery?.Invoke();return selector switch{0x47=>Selector47,0x48=>Selector48,_=>throw new Exception("selector")};}
 public int ReadLevelDword(int level,int offset){LevelReads.Add((level,offset));return 695;}
}
class Missile:Obj,IMissileExpiryObject
{
 public Skill Skill=null!;public sbyte Level=7;public int ByteReads;public List<string>Trace=null!;
 public override int ReadDword(int offset){Trace.Add($"read:{offset:x}");return base.ReadDword(offset);}
 public sbyte ReadSignedByte(int offset){if(offset!=0x38)throw new Exception("byte offset");ByteReads++;return Level;}
 public void WriteDword(int offset,int value){D[offset]=value;Trace.Add($"write:{offset:x}:{value}");}
 public IMissileExpirySkill ReadSkill30()=>Skill;
}
class Fixture:IMissileReachedVisitCalls
{
 public Missile Missile=new();public Skill Original=new(),Replacement=new(),Next=new();public Obj Template=new(),Npc=new();
 public MissileWorldMessageSlice Queue2=new(1),Queue3=new(1);public MissileRetirementQueueBinding Binding;
 public List<string>Trace=new();public int Emissions,Effects;public bool ThrowEmit,ThrowPosition,ThrowMove;public Action?OnEffect=null,OnPosition,OnMove;public object? MovedNpc;public int Moves,Positions;public (int,int,int,int)? MovedValues;
 public Fixture(){Binding=new(new Dictionary<int,MissileWorldMessageSlice>{{2,Queue2},{3,Queue3}});Missile.Skill=Original;Missile.Trace=Trace;Missile.D=new(){{0x08,10},{0x0c,1},{0x90,0},{0xcc,20},{0x8c,0},{0x2c,3},{0x4c,4},{0x50,22},{0x3c,2},{0x54,99}};Npc.D=new(){{0x74,2},{0x7c,0}};Next.D[0x18]=1;}
 public IMissileSuccessorObject LookupTemplate69ba20(int id)=>Template;
 public int ReadGlobalFrame1c()=>20;
 public void EffectE25d96(IMissileExpiryObject m){Effects++;Trace.Add("effect");OnEffect?.Invoke();}
 public void RequestRetirementE275c4(IMissileExpiryObject m,int force,int argument)=>MissileRetirementDispatch.RunE275c4(m,force,argument,this);
 public void QueueWorldMessage6d85f4(int world,int command,int a,int b,int c)=>Binding.QueueRetirement(world,command,a,b,c);
 public int ReadMissileCapacity14()=>10;public int ReadNpcCapacity08()=>10;
 public IMissileSuccessorObject? LookupNpc4bb42e(int i)=>Npc;
 public int Guid4b9eca(IMissileSuccessorObject n)=>22;
 public IMissileSuccessorSkill? LookupSkill6c0140(int i,int l,int z,int m)=>Next;
 public (int X,int Y) Position5d7ab4(IMissileSuccessorObject m){Positions++;Trace.Add("position");OnPosition?.Invoke();if(ThrowPosition)throw new InvalidOperationException("position failed");return(120,140);}
 public void MoveCapturedAssociated6401f0(object npc,int x,int y,int a,int b){Moves++;MovedNpc=npc;MovedValues=(x,y,a,b);Trace.Add("linked");OnMove?.Invoke();if(ThrowMove)throw new InvalidOperationException("linked update failed");}
 public int Emit6a3714(IMissileSuccessorSkill s,int i,int l,int x,int y,int k,byte b){Emissions++;Trace.Add("emit");if(ThrowEmit)throw new InvalidOperationException("emit failed");return -7;}
 public int Spawn6ab104(IMissileSuccessorSkill s,int i,int l,int x,int y)=>throw new Exception("unexpected spawn");
}
