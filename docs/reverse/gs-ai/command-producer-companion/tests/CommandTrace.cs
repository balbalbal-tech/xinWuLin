using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.RecursivePredicate;
interface INamed {string Name{get;}}
sealed class Script
{
 readonly Queue<(string Call,object? Value)> expected=new();public readonly List<string> Trace=new();
 public int Remaining=>expected.Count;
 public void Expect(string call,object? value=null)=>expected.Enqueue((call,value));
 static string F(object? v)=>v switch{null=>"null",INamed n=>n.Name,_=>v.ToString()!};
 public T Take<T>(string call)
 {
  if(expected.Count==0)throw new Exception("Unexpected "+call);var e=expected.Dequeue();
  if(e.Call!=call)throw new Exception($"Expected {e.Call}; actual {call}");Trace.Add(call+"=>"+F(e.Value));return (T)e.Value!;
 }
 public void Store(string call)=>Take<object?>(call);
}
sealed class Actor(Script s,string name="A"):ICommandActorImage,INamed
{
 public string Name=>name;public int ReadI32(long o)=>s.Take<int>($"{name}.i32+{o:x}");
 public short ReadI16(long o)=>s.Take<short>($"{name}.i16+{o:x}");
 public sbyte ReadI8(long o)=>s.Take<sbyte>($"{name}.i8+{o:x}");
 public void WriteI32(long o,int v)=>s.Store($"{name}.W32+{o:x}={v}");
 public ICommandQueueImage QueueAddress144C()=>s.Take<ICommandQueueImage>(name+".queue@144c");
}
sealed class Related(Script s):IPredicateActorImage,INamed
{public string Name=>"Related";public int ReadI32(long o)=>s.Take<int>($"Related.i32+{o:x}");}
sealed class Pool(Script s):IPredicatePoolImage,INamed
{
 public string Name=>"Pool";public int ReadCapacity08()=>s.Take<int>("Pool.capacity08");
 public IPredicatePointerArrayImage? ReadArray00()=>s.Take<IPredicatePointerArrayImage?>("Pool.array00");
}
sealed class PointerArray(Script s):IPredicatePointerArrayImage,INamed
{public string Name=>"Array";public IPredicateActorImage? ReadActorAtByteOffset(long o)=>s.Take<IPredicateActorImage?>($"Array.actor@{o}");}
sealed class QueueImage(Script s):ICommandQueueImage,INamed
{
 public string Name=>"Q";public sbyte ReadI8(int o)=>s.Take<sbyte>($"Q.i8+{o:x}");
 public void WriteI8(int o,sbyte v)=>s.Store($"Q.W8+{o:x}={v}");
 public ICommandSlotImage? SlotAddressAtByteOffset(long o)=>s.Take<ICommandSlotImage?>($"Q.slot@{o}");
}
sealed class Slot(Script s):ICommandSlotImage,INamed
{public string Name=>"Slot";public void WriteI32(int o,int v)=>s.Store($"Slot.W32+{o:x}={v}");}
sealed class Global(Script s,string name):ICommandGlobalImage,INamed
{
 public string Name=>name;public IPredicatePoolImage? ReadRelatedPool12A9E0()=>s.Take<IPredicatePoolImage?>(name+".pool12a9e0");
 public int ReadI32(int o)=>s.Take<int>($"{name}.i32+{o:x}");
}
sealed class Root(Script s):ICommandRoots
{
 public ICommandGlobalImage ReadGlobalVariable()=>s.Take<ICommandGlobalImage>("global-root");
 public object? ReadWorldSetRootAddress()=>s.Take<object?>("world-set-root-address");
 public ICommandSkillManager ReadSkillManager()=>s.Take<ICommandSkillManager>("skill-manager-root");
}
sealed class Native(Script s):ICommandProducerNative
{
 public int Gate5ACCE2(ICommandActorImage a,int c,int p1,int p2,int p3,int p4)=>s.Take<int>($"GATE({((INamed)a).Name},{c},{p1},{p2},{p3},{p4})");
 public int Action23Effect5BB940(ICommandActorImage a)=>s.Take<int>($"EFFECT23({((INamed)a).Name})");
}
sealed class SkillManager(Script s):ICommandSkillManager,INamed
{
 public string Name=>"Manager";public ICommandSkillImage? Lookup6C0140(int id,int level,int mode,int last)=>s.Take<ICommandSkillImage?>($"LOOKUP({id},{level},{mode},{last})");
}
sealed class Skill(Script s):ICommandSkillImage,INamed
{public string Name=>"Skill";public ICommandSkillVTable ReadVTable00()=>s.Take<ICommandSkillVTable>("Skill.vtable00");}
sealed class VTable(Script s,string name):ICommandSkillVTable,INamed
{
 public string Name=>name;public ICommandVirtual10 ReadSlot10()=>s.Take<ICommandVirtual10>(name+".slot10");
 public ICommandVirtual18 ReadSlot18()=>s.Take<ICommandVirtual18>(name+".slot18");
}
sealed class Virtual10(Script s):ICommandVirtual10,INamed
{public string Name=>"V10";public int Invoke(ICommandSkillImage a,int sel)=>s.Take<int>($"V10({((INamed)a).Name},{sel})");}
sealed class Virtual18(Script s):ICommandVirtual18,INamed
{public string Name=>"V18";public int Invoke(ICommandSkillImage a,int sel,int level)=>s.Take<int>($"V18({((INamed)a).Name},{sel},{level})");}
static class Plan
{
 public static void Prefix(Script s,CommandRequest32 r,int gate=1,int? relatedFlags=null,int index=1,bool nullPool=false)
 {
  s.Expect("A.i32+1448",0);s.Expect($"GATE(A,{r.Command},{r.P1},{r.P2},{r.P3},{r.P4})",gate);if(gate==0)return;
  s.Expect("A.i32+13c",index);var g=new Global(s,"GPool");s.Expect("global-root",g);s.Expect("GPool.pool12a9e0",nullPool?null:new Pool(s));
  if(index<0||nullPool)return;s.Expect("Pool.capacity08",10);s.Expect("Pool.array00",new PointerArray(s));
  s.Expect($"Array.actor@{(long)index*8}",relatedFlags.HasValue?new Related(s):null);
  if(relatedFlags.HasValue)s.Expect("Related.i32+8720c",relatedFlags.Value);
 }
 public static void Current(Script s,int[] actions,short id,sbyte level,Skill? skill)
 {
  foreach(int a in actions)s.Expect("A.i32+140",a);
  if(actions.Length==5&&actions[^1]!=16)return;
  s.Expect("A.i8+138a",level);s.Expect("A.i16+1388",id);s.Expect("skill-manager-root",new SkillManager(s));s.Expect($"LOOKUP({id},{level},0,-1)",skill);
 }
 public static void SkillType(Script s,int type)
 {s.Expect("Skill.vtable00",new VTable(s,"Table10"));s.Expect("Table10.slot10",new Virtual10(s));s.Expect("V10(Skill,4)",type);}
 public static void Skill42(Script s,sbyte level,int result)
 {s.Expect("Skill.vtable00",new VTable(s,"Table18"));s.Expect("Table18.slot18",new Virtual18(s));s.Expect("A.i8+138a",level);s.Expect($"V18(Skill,66,{level})",result);}
 public static QueueImage Clear(Script s)
 {var q=new QueueImage(s);s.Expect("A.queue@144c",q);s.Expect("Q.W8+78=0");s.Expect("Q.W8+79=0");return q;}
 public static bool Append(Script s,CommandRequest32 r,int? replacedP4=null,sbyte count=0,sbyte head=0,sbyte? indexCount=null,sbyte? incrementCount=null,QueueImage? q=null)
 {
  q??=new QueueImage(s);s.Expect("A.queue@144c",q);s.Expect("Q.i8+78",count);if(count>4)return false;
  s.Expect("Q.i8+79",head);sbyte c2=indexCount??count,c3=incrementCount??count;s.Expect("Q.i8+78",c2);s.Expect("Q.i8+78",c3);s.Expect($"Q.W8+78={unchecked((sbyte)(c3+1))}");
  int offset=((head+c2)%5)*24;s.Expect("Q.slot@"+offset,new Slot(s));
  int[] values={r.Command,r.P1,r.P2,r.P3,replacedP4??r.P4,r.P5};for(int i=0;i<6;i++)s.Expect($"Slot.W32+{i*4:x}={values[i]}");return true;
 }
 public static void Tail(Script s,int flags138=0,int freshFlags1448=0,int firstFrame=100,int secondFrame=101)
 {
  s.Expect("A.i32+138",flags138);if((flags138&0x200)!=0){s.Expect("A.i32+1448",freshFlags1448);s.Expect($"A.W32+1448={freshFlags1448&unchecked((int)0xfff7ffff)}");}
  s.Expect("global-root",new Global(s,"GStamp"));s.Expect("GStamp.i32+1c",firstFrame);s.Expect("A.W32+18d8="+firstFrame);
  s.Expect("world-set-root-address",null);s.Expect("global-root",new Global(s,"GFrame"));s.Expect("GFrame.i32+1c",secondFrame);s.Expect("A.W32+18e4="+secondFrame);
 }
}
