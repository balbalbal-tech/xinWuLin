using Jianxia2.SourceComponents;
int checks=0;
void Check(bool yes,string why){checks++;if(!yes)throw new Exception(why);}
void Run(Fixture f,int force=0,int argument=0)=>MissileRetirementDispatch.RunE275c4(f.Missile,force,argument,f);
foreach(int force in new[]{0,1,-1,255,256,257,-256,-257,int.MinValue,int.MaxValue})
{
 var f=new Fixture();Run(f,force);
 bool forced=unchecked((byte)force)!=0;
 Check(f.Queue2.Count==(forced?1:0)&&f.Queue3.Count==0,"low byte decides exact world queue");
 Check(f.Missile.D[0x8c]==(forced?0:3),"forced request does not enter phase3");
 Check(f.Missile.ByteReads==(forced?0:1)&&f.Original.Queries.Count==(forced?0:1),"forced branch skips level and skill query");
 if(forced)
 {
  Check(f.Queue2.TryPop(out var message)&&message==new WorldMessage(0xfa1,3,0,0),"exact real intrusive queue message");
  Check(f.Trace.Take(2).SequenceEqual(new[]{"read:2c","read:3c"}),"slot captured before current world");
 }
}
foreach(sbyte level in new sbyte[]{sbyte.MinValue,-1,0,1,sbyte.MaxValue})
foreach(int selector in new[]{int.MinValue,0,1,int.MaxValue})
{
 var f=new Fixture();f.Missile.Level=level;f.Original.Selector48=selector;Run(f);
 Check(f.Missile.D[0x8c]==3&&f.Queue2.Count==0,"normal phase3 is not physical release or forced queue");
 Check(f.Original.Queries.Single()==(0x48,(int)level),"signed fallback reaches selector48");
 Check(f.Emissions==(selector>0?1:0),"positive selector reaches actual successor stage2");
 if(selector>0)Check(f.Original.LevelReads.All(x=>x==((int)level,0x1b8)),"stage2 uses original selector48 successor offset");
}
foreach(int argument in new[]{int.MinValue,-1,1,int.MaxValue})
{
 var f=new Fixture();Run(f,256,argument);
 Check(f.Missile.ByteReads==0&&f.Original.Queries.Single()==(0x48,argument),"full signed explicit argument preserved");
}
{
 var f=new Fixture();f.Original.Selector48=1;f.Original.OnQuery=()=>f.Missile.Skill=f.Replacement;Run(f);
 Check(f.Original.LevelReads.Count==0&&f.Replacement.LevelReads.Count==3,"retirement rereads skill after selector mutation");
}
{
 var f=new Fixture();f.Original.Selector48=1;f.Missile.D[0x2c]=0;Run(f);
 Check(f.Emissions==0&&f.Missile.D[0x8c]==3,"actual successor admission rejection preserves phase3");
}
{
 var f=new Fixture();f.Original.Selector48=1;f.ThrowEmit=true;
 try{Run(f);throw new Exception("expected emission failure");}catch(InvalidOperationException){checks++;}
 Check(f.Missile.D[0x8c]==3&&f.Queue2.Count==0,"failed successor does not roll back phase or fabricate queue");
}
{
 var f=new Fixture();f.Original.Selector47=1;f.Original.Selector48=1;f.Missile.D[0x88]=10;f.Template.D[0x50]=1;
 Check(MissileExpiryDispatch.VisitPhaseOne(f.Missile,f)==MissileExpiryBoundary.RetirementRequested,"actual expiry composes normal retirement");
 Check(f.Missile.D[0x8c]==3&&f.Emissions==2&&f.Queue2.Count==0,"phase2 effect then stage1 then phase3 stage2, not physical release");
 Check(f.Trace.Where(x=>x is "phase:2" or "effect" or "emit" or "phase:3").SequenceEqual(new[]{"phase:2","effect","emit","phase:3","emit"}),"ordered combined component trace");
 Check(f.Original.LevelReads.Select(x=>x.Item2).SequenceEqual(new[]{0x1b4,0x1b4,0x1b4,0x1b8,0x1b8,0x1b8}),"actual successor stage1 and stage2 offsets");
}
{
 var f=new Fixture();f.Missile.D[0x88]=10;f.Template.D[0x50]=1;f.OnEffect=()=>{f.Missile.Level=-2;f.Missile.D[0x8c]=77;};
 MissileExpiryDispatch.VisitPhaseOne(f.Missile,f);
 Check(f.Original.Queries.SequenceEqual(new[]{(0x47,7),(0x48,-2)})&&f.Missile.D[0x8c]==3,"retirement observes fresh level after normally returning effect");
}
{
 var f=new Fixture();f.Missile.D[0x90]=-1;
 MissileExpiryDispatch.VisitPhaseOne(f.Missile,f);
 Check(f.Queue2.Count==1&&f.Missile.D[0x8c]==0&&f.Effects==0,"actual negative-region expiry produces only forced queue request");
}
{
 var f=new Fixture();f.Missile.D[0x3c]=9;
 try{Run(f,1);throw new Exception("unknown world accepted");}catch(InvalidOperationException){checks++;}
 Check(f.Queue2.Count==0&&f.Queue3.Count==0&&f.Missile.D[0x8c]==0,"unknown world is not replaced by default queue");
}
{
 var f=new Fixture();Run(f,1);
 try{Run(f,1);throw new Exception("full queue accepted");}catch(InvalidOperationException){checks++;}
 Check(f.Queue2.Count==1&&f.Queue3.Count==0,"capacity failure cannot report second enqueue");
}
{
 var f=new Fixture();f.Missile.D[0x2c]=-99;Run(f,1);
 Check(f.Queue2.TryPop(out var message)&&message.Arg1==-99,"native request index remains observed, not coerced to positive");
}
foreach(bool alias in new[]{false,true})
{
 var q=new MissileWorldMessageSlice(1);
 try{_=new MissileRetirementQueueBinding(new[]{new KeyValuePair<int,MissileWorldMessageSlice>(2,q),new KeyValuePair<int,MissileWorldMessageSlice>(alias?3:2,q)});throw new Exception("ambiguous mapping accepted");}
 catch(ArgumentException){checks++;}
}
{
 var f=new Fixture();try{f.Binding.QueueRetirement(2,0xfa1,3,1,0);throw new Exception("foreign request accepted");}catch(ArgumentException){checks++;}
 Check(f.Queue2.Count==0,"out-of-slice queue request rejected before mutation");
}
Console.WriteLine($"PASS {checks} actual expiry/retirement/successor/finite-world-queue component checks; no Host, damage or physical release claim");
class Obj:IMissileSuccessorObject
{
 public Dictionary<int,int>D=new();public virtual int ReadDword(int offset)=>D.GetValueOrDefault(offset);
}
class Skill:Obj,IMissileExpirySkill
{
 public int Selector47,Selector48;public List<(int,int)>Queries=new(),LevelReads=new();public Action?OnQuery;
 public int Virtual18(int selector,int level){Queries.Add((selector,level));OnQuery?.Invoke();return selector switch{0x47=>Selector47,0x48=>Selector48,_=>throw new Exception("selector")};}
 public int ReadLevelDword(int level,int offset){LevelReads.Add((level,offset));return 695;}
}
class Missile:Obj,IMissileExpiryObject
{
 public Skill Skill=null!;public sbyte Level=7;public int ByteReads;public List<string>Trace=null!;
 public override int ReadDword(int offset){Trace.Add($"read:{offset:x}");return base.ReadDword(offset);}
 public sbyte ReadSignedByte(int offset){if(offset!=0x38)throw new Exception("byte offset");ByteReads++;return Level;}
 public void WriteDword(int offset,int value){D[offset]=value;Trace.Add($"phase:{value}");}
 public IMissileExpirySkill ReadSkill30()=>Skill;
}
class Fixture:IMissileExpiryCalls,IMissileRetirementCalls
{
 public Missile Missile=new();public Skill Original=new(),Replacement=new(),Next=new();public Obj Template=new(),Npc=new();
 public MissileWorldMessageSlice Queue2=new(1),Queue3=new(1);public MissileRetirementQueueBinding Binding;
 public List<string>Trace=new();public int Emissions,Effects;public bool ThrowEmit;public Action?OnEffect;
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
 public (int X,int Y) Position5d7ab4(IMissileSuccessorObject m)=>(120,140);
 public int Emit6a3714(IMissileSuccessorSkill s,int i,int l,int x,int y,int k,byte b){Emissions++;Trace.Add("emit");if(ThrowEmit)throw new InvalidOperationException("emit failed");return -7;}
 public int Spawn6ab104(IMissileSuccessorSkill s,int i,int l,int x,int y)=>throw new Exception("unexpected spawn");
}
