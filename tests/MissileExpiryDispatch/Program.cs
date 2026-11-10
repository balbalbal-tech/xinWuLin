using Jianxia2.SourceComponents;
int checks=0;
void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
MissileExpiryBoundary Run(Fixture f)=>MissileExpiryDispatch.VisitPhaseOne(f.Missile,f);
// Signed lifespan/speed tests, including the native type1/type2 speed exception.
foreach(int kind in new[]{-1,0,1,2,3})
foreach(int age in new[]{int.MinValue,9,10,int.MaxValue})
foreach(int speed in new[]{int.MinValue,0,1,int.MaxValue})
{
 var f=new Fixture();f.Template.D[0x20]=kind;f.Missile.D[0x88]=age;f.Missile.D[0x0c]=speed;
 bool terminate=age>=10 || (speed<=0&&kind is not(1 or 2));
 Check(Run(f)==(terminate?MissileExpiryBoundary.RetirementRequested:MissileExpiryBoundary.ContinuePhaseOne),"native lifespan/speed boundary");
 Check(f.TemplateLookups==(terminate?2:1),"fresh template requery only at expiry");
 Check(f.Trace.Count(x=>x.StartsWith("retire:"))==(terminate?1:0),"retire request once or absent");
 Check(f.Missile.D.GetValueOrDefault(0x8c)==0,"zero expiry flag never enters phase2");
}
{
 var f=new Fixture();f.Missile.D[0x90]=-1;f.Template.D[0x50]=1;
 Check(Run(f)==MissileExpiryBoundary.RetirementRequested,"negative region forces retire");
 Check(f.Trace.SequenceEqual(new[]{"retire:1:0:phase0"})&&f.TemplateLookups==0,"forced branch does not inspect template or effect");
}
foreach(int frame in new[]{int.MinValue,19,20,int.MaxValue})
foreach(int selector in new[]{int.MinValue,0,1,int.MaxValue})
{
 var f=new Fixture();f.Missile.D[0x88]=10;f.Template.D[0x50]=-1;f.Frame=frame;f.Original.Selector=selector;
 Check(Run(f)==MissileExpiryBoundary.RetirementRequested,"nonzero signed flag enters ordered expiry");
 Check(f.Missile.D[0x8c]==2,"phase written before frame check");
 Check(f.Effects==(frame>=20?1:0),"signed inclusive global frame gate");
 Check(f.Emissions==(selector>0?1:0),"positive selector reaches actual successor dispatcher");
 Check(f.Trace.Last()=="retire:0:0:phase2","effect/child attempt precedes retire");
 Check(f.Original.SelectorLevels.SequenceEqual(new[]{7}),"source signed byte passed to selector");
 if(selector>0)Check(f.Original.LevelReads.All(x=>x==(7,0x1b4)),"actual stage1 successor offsets");
}
{
 var f=new Fixture();f.Missile.D[0x88]=10;f.OnTemplate=()=>{if(f.TemplateLookups==2)f.Template.D[0x50]=1;};
 f.OnEffect=()=>f.Missile.D[0x8c]=77;
 Run(f);Check(f.Effects==1&&f.Trace.Last()=="retire:0:0:phase77","fresh template and changed phase do not suppress retirement");
 Check(f.Trace.IndexOf("phase:2")<f.Trace.IndexOf("effect"),"phase installed before effect leaf");
}
{
 var f=new Fixture();f.Missile.D[0x88]=10;f.Template.D[0x50]=1;
 f.OnEffect=()=>f.Missile.Skill=f.Replacement;f.Replacement.Selector=1;
 Run(f);Check(f.Original.SelectorLevels.Count==0&&f.Replacement.LevelReads.Count==3,"post-effect skill is read live");
}
{
 var f=new Fixture();f.Original.Selector=1;f.Original.OnSelector=()=>f.Missile.Skill=f.Replacement;
 MissileExpiryDispatch.EnterEffect(f.Missile,0,f);
 Check(f.Original.LevelReads.Count==0&&f.Replacement.LevelReads.Count==3,"post-selector skill is reread for successor");
}
foreach(sbyte level in new sbyte[]{sbyte.MinValue,-1,0,1,sbyte.MaxValue})
{
 var f=new Fixture();f.Missile.Level=level;f.Original.Selector=1;
 MissileExpiryDispatch.EnterEffect(f.Missile,0,f);
 Check(f.Original.SelectorLevels.Single()==level&&f.Original.LevelReads.All(x=>x.Item1==level),"signed byte no clamp");
}
foreach(int argument in new[]{int.MinValue,-1,1,int.MaxValue})
{
 var f=new Fixture();MissileExpiryDispatch.EnterEffect(f.Missile,argument,f);
 Check(f.Original.SelectorLevels.Single()==argument,"nonzero argument preserved as int");
 Check(f.Missile.ByteReads==0,"explicit level does not read byte fallback");
}
{
 var f=new Fixture();f.Missile.D[0x88]=10;f.Template.D[0x50]=1;f.ThrowEffect=true;
 try{Run(f);throw new Exception("expected leaf failure");}catch(InvalidOperationException){checks++;}
 Check(f.Missile.D[0x8c]==2&&!f.Trace.Any(x=>x.StartsWith("retire:")),"failed effect retains earlier write without fabricated retirement");
}
{
 var f=new Fixture();f.Missile.D[0x88]=10;f.Template.D[0x50]=1;f.Original.Selector=1;f.ThrowEmit=true;
 try{Run(f);throw new Exception("expected successor failure");}catch(InvalidOperationException){checks++;}
 Check(f.Effects==1&&f.Missile.D[0x8c]==2&&!f.Trace.Any(x=>x.StartsWith("retire:")),"failed successor retains effect without invented return");
}
{
 var f=new Fixture();f.Missile.D[0x88]=10;f.Template.D[0x50]=1;f.Original.Selector=1;f.Missile.D[0x2c]=0;
 Run(f);Check(f.Emissions==0&&f.Trace.Last().StartsWith("retire:"),"real successor admission rejection still permits retire request");
}
{
 var f=new Fixture();f.OnGlobalRead=()=>f.Missile.D[0xcc]=21;
 MissileExpiryDispatch.EnterEffect(f.Missile,0,f);
 Check(f.Effects==0,"CC is read after current global frame dependency");
}
{
 var f=new Fixture();f.Missile.D[0x88]=10;f.Template.D[0x50]=1;f.ThrowRetire=true;
 try{Run(f);throw new Exception("expected retirement dependency failure");}catch(InvalidOperationException){checks++;}
 Check(f.Effects==1&&f.Missile.D[0x8c]==2,"retirement failure does not undo prior phase/effect");
}
Console.WriteLine($"PASS {checks} source expiry / actual successor component checks; no Host, damage or physical release claim");
class Obj:IMissileSuccessorObject
{
 public Dictionary<int,int>D=new();public virtual int ReadDword(int offset)=>D.GetValueOrDefault(offset);
}
class Skill:Obj,IMissileExpirySkill
{
 public int Selector;public List<int>SelectorLevels=new();public List<(int,int)>LevelReads=new();public Action?OnSelector;
 public int Virtual18(int selector,int level){if(selector!=0x47)throw new Exception("selector");SelectorLevels.Add(level);OnSelector?.Invoke();return Selector;}
 public int ReadLevelDword(int level,int offset){LevelReads.Add((level,offset));return 695;}
}
class Missile:Obj,IMissileExpiryObject
{
 public Skill Skill=null!;public sbyte Level=7;public int ByteReads;public List<string>Trace=null!;
 public sbyte ReadSignedByte(int offset){if(offset!=0x38)throw new Exception("byte offset");ByteReads++;return Level;}
 public void WriteDword(int offset,int value){D[offset]=value;Trace.Add($"phase:{value}");}
 public IMissileExpirySkill ReadSkill30()=>Skill;
}
class Fixture:IMissileExpiryCalls
{
 public Missile Missile=new();public Skill Original=new(),Replacement=new(),Next=new();public Obj Template=new(),Npc=new();
 public List<string>Trace=new();public int Frame=20,TemplateLookups,Effects,Emissions;public Action?OnTemplate,OnEffect,OnGlobalRead;public bool ThrowEffect,ThrowEmit,ThrowRetire;
 public Fixture(){Missile.Skill=Original;Missile.Trace=Trace;Missile.D=new(){{0x08,10},{0x0c,1},{0x90,0},{0xcc,20},{0x2c,3},{0x4c,4},{0x50,22},{0x3c,2},{0x54,99}};Npc.D=new(){{0x74,2},{0x7c,0}};Next.D[0x18]=1;}
 public IMissileSuccessorObject LookupTemplate69ba20(int id){TemplateLookups++;OnTemplate?.Invoke();return Template;}
 public int ReadGlobalFrame1c(){int frame=Frame;OnGlobalRead?.Invoke();return frame;}
 public void EffectE25d96(IMissileExpiryObject m){Effects++;Trace.Add("effect");OnEffect?.Invoke();if(ThrowEffect)throw new InvalidOperationException("effect failed");}
 public void RequestRetirementE275c4(IMissileExpiryObject m,int force,int argument){Trace.Add($"retire:{force}:{argument}:phase{m.ReadDword(0x8c)}");if(ThrowRetire)throw new InvalidOperationException("retire failed");}
 public int ReadMissileCapacity14()=>10;public int ReadNpcCapacity08()=>10;
 public IMissileSuccessorObject? LookupNpc4bb42e(int i)=>Npc;
 public int Guid4b9eca(IMissileSuccessorObject n)=>22;
 public IMissileSuccessorSkill? LookupSkill6c0140(int i,int l,int z,int m)=>Next;
 public (int X,int Y) Position5d7ab4(IMissileSuccessorObject m)=>(120,140);
 public int Emit6a3714(IMissileSuccessorSkill s,int i,int l,int x,int y,int k,byte b){Emissions++;Trace.Add("emit");if(ThrowEmit)throw new InvalidOperationException("emit failed");return -7;}
 public int Spawn6ab104(IMissileSuccessorSkill s,int i,int l,int x,int y)=>throw new Exception("unexpected spawn");
}
