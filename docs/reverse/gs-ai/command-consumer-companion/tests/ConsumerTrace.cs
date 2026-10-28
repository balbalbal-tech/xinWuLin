using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CommandConsumer;
using GsAiStaticRecovery.RecursivePredicate;
interface INamed {string Name{get;}}
sealed class Script
{
 readonly Queue<(string Call,object? Value)> steps=new();public readonly List<string> Trace=new();public int Remaining=>steps.Count;
 public void Expect(string call,object? value=null)=>steps.Enqueue((call,value));
 public static string F(object? value)=>value switch{null=>"null",INamed n=>n.Name,ulong v=>$"u64:{v:x16}",Fp32Bits b=>$"f32:{b.Bits:x8}",_=>value.ToString()!};
 object? Next(string call)
 {
  if(steps.Count==0)throw new Exception("Unexpected "+call);var s=steps.Dequeue();
  if(s.Call!=call)throw new Exception($"Expected {s.Call}; actual {call}");Trace.Add(call+"=>"+F(s.Value));return s.Value;
 }
 public T Take<T>(string call)=>(T)Next(call)!;
 public T Check<T>(string call,T actual){var expected=Next(call);if(!Equals(expected,actual))throw new Exception($"{call}: expected{F(expected)}, actual{F(actual)}");return actual;}
 public void Store(string call)=>Next(call);
}
sealed class Actor(Script s):IConsumerActorImage,INamed
{
 public string Name=>"A";
 public int ReadI32(long o)=>s.Take<int>($"A.R32+{o:x}");
 public short ReadI16(long o)=>s.Take<short>($"A.R16+{o:x}");
 public sbyte ReadI8(long o)=>s.Take<sbyte>($"A.R8+{o:x}");
 public ulong ReadU64(long o)=>s.Take<ulong>($"A.R64+{o:x}");
 public void WriteI32(long o,int v)=>s.Store($"A.W32+{o:x}={v}");
 public void WriteU64(long o,ulong v)=>s.Store($"A.W64+{o:x}={v:x16}");
 public ICommandQueueImage QueueAddress144C()=>s.Take<ICommandQueueImage>("A.queue@144c");
}
sealed class QueueImage(Script s):ICommandQueueImage,INamed
{
 public string Name=>"Q";
 public sbyte ReadI8(int o)=>s.Take<sbyte>($"Q.R8+{o:x}");
 public void WriteI8(int o,sbyte v)=>s.Store($"Q.W8+{o:x}={v}");
 public ICommandSlotImage? SlotAddressAtByteOffset(long o)=>s.Take<ICommandSlotImage?>($"Q.slot@{o}");
}
sealed class Slot(Script s,string name):ICommandSlotImage,INamed
{public string Name=>name;public void WriteI32(int o,int v)=>s.Store($"{name}.W32+{o:x}={v}");}
sealed class Related(Script s):IPredicateActorImage,INamed
{public string Name=>"Related";public int ReadI32(long o)=>s.Take<int>($"Related.R32+{o:x}");}
sealed class Roots(Script s):IConsumerRoots
{
 public ICommandSkillManager ReadSkillManager()=>s.Take<ICommandSkillManager>("skill-manager-root");
 public IConsumerPacketSender ReadPacketSender2950()=>s.Take<IConsumerPacketSender>("packet-sender-root+2950");
}
sealed class Memory(Script s):IConsumerMemory
{
 public ulong ReadSlotU64(ICommandSlotImage slot,int o)=>s.Take<ulong>($"{((INamed)slot).Name}.R64+{o:x}");
 public IConsumerVirtual20 ReadSlot20(ICommandSkillVTable t)=>s.Take<IConsumerVirtual20>(((INamed)t).Name+".slot20");
}
sealed class Native(Script s):IConsumerNative
{
 public int Gate5AE9EE(IConsumerActorImage a,ICommandSlotImage slot)=>s.Take<int>($"GATE(A,{((INamed)slot).Name})");
 public int Dispatch5AE43E(IConsumerActorImage a)=>s.Take<int>("DISPATCH(A)");
 public int Timing6AA83C(ICommandSkillImage skill,int index,int level,int mode,int last)=>s.Take<int>($"TIMING({((INamed)skill).Name},{index},{level},{mode},{last})");
 public void AfterNormalization5D75D0(IConsumerActorImage a)=>s.Store("AFTER_NORMALIZATION(A)");
 public void ExtraCommand25_5CE15A(IConsumerActorImage a,int zero)=>s.Store("EXTRA25(A,"+zero+")");
 public IPredicateActorImage? Resolve5FFB94(IConsumerActorImage a)=>s.Take<IPredicateActorImage?>("RESOLVE(A)");
}
sealed class Packet(Script s):IConsumerPacketSender,INamed
{
 public string Name=>"Packet";
 public void Send64935A(IConsumerActorImage a,byte c,int p1,int p2,int p3,int p4,int p5)=>s.Store($"SEND_BOUNDARY(A,{c},{p1},{p2},{p3},{p4},{p5})");
}
sealed class Manager(Script s):ICommandSkillManager,INamed
{
 public string Name=>"Manager";
 public ICommandSkillImage? Lookup6C0140(int id,int level,int mode,int last)=>s.Take<ICommandSkillImage?>($"LOOKUP({id},{level},{mode},{last})");
}
sealed class Skill(Script s,string name):ICommandSkillImage,INamed
{public string Name=>name;public ICommandSkillVTable ReadVTable00()=>s.Take<ICommandSkillVTable>(name+".vtable00");}
sealed class Table(Script s,string name):ICommandSkillVTable,INamed
{
 public string Name=>name;public ICommandVirtual10 ReadSlot10()=>s.Take<ICommandVirtual10>(name+".slot10");
 public ICommandVirtual18 ReadSlot18()=>s.Take<ICommandVirtual18>(name+".slot18");
}
sealed class V10(Script s,string name):ICommandVirtual10,INamed
{public string Name=>name;public int Invoke(ICommandSkillImage r,int sel)=>s.Take<int>($"{name}({((INamed)r).Name},{sel})");}
sealed class V18(Script s,string name):ICommandVirtual18,INamed
{public string Name=>name;public int Invoke(ICommandSkillImage r,int sel,int level)=>s.Take<int>($"{name}({((INamed)r).Name},{sel},{level})");}
sealed class V20(Script s,string name):IConsumerVirtual20,INamed
{public string Name=>name;public int Invoke(ICommandSkillImage r,int sel,int level,IConsumerActorImage a)=>s.Take<int>($"{name}({((INamed)r).Name},{sel},{level},A)");}
sealed class Constants(Script s):IConsumerConstantImage
{public Fp32Bits Read13939A8()=>s.Take<Fp32Bits>("CONST13939A8");}
sealed class RecordedFp(Script s,IConsumerFloat32 fp):IConsumerFloat32
{
 public Fp32Bits Cvtsi2ss(int v)=>s.Check("CVTSI2SS:"+v,fp.Cvtsi2ss(v));
 public Fp32Bits Divss(Fp32Bits a,Fp32Bits b)=>s.Check($"DIVSS:{a.Bits:x8}/{b.Bits:x8}",fp.Divss(a,b));
 public Fp32Bits Mulss(Fp32Bits a,Fp32Bits b)=>s.Check($"MULSS:{a.Bits:x8}*{b.Bits:x8}",fp.Mulss(a,b));
 public int Cvttss2si(Fp32Bits v)=>s.Check($"CVTTSS2SI:{v.Bits:x8}",fp.Cvttss2si(v));
}

sealed record Spec(string Name)
{
 public int Command{get;init;}=2;
 public int? PostDispatchCommand{get;init;}
 public sbyte PeekCount{get;init;}=1;public sbyte Head{get;init;}=0;
 public int Gate{get;init;}=1;public int Dispatch{get;init;}=1;
 public sbyte PopCount{get;init;}=1;
 public int SkillMode{get;init;}=0; //0null,1type!=20,2next<=0,3replacementnull,4replacement
 public short AuxCondition{get;init;}=0;public short LookupAuxId{get;init;}=901;
 public short ActualId{get;init;}=701;public sbyte ActualLevel{get;init;}=2;
 public byte Opaque{get;init;}=0xa5;
 public int ThirdId{get;init;}=703;
 public int Num0{get;init;}=30;public int Num1{get;init;}=40;
 public int Den0{get;init;}=6;public int Den1{get;init;}=8;
 public int Default0{get;init;}=123;public int Default1{get;init;}=-456;
 public byte B0{get;init;}=0x80;public byte B1{get;init;}=0xfe;
 public short FinalAuxCondition{get;init;}=0;public short FinalAuxId{get;init;}=902;public byte FinalAuxLevel{get;init;}=255;
 public int FlagsAfterNormalization{get;init;}=0;public int? AfterCommand{get;init;}
 public int FlagsFirst{get;init;}=0;public int FlagsSecond{get;init;}=0;
 public int RelatedMode{get;init;}=0; //0null,1equal,2different
 public int Attribute{get;init;}=unchecked((int)0x87654321);
 public bool ChangePacketFieldsAfterNative{get;init;}=false;
 public string Domain{get;init;}="valid-storage-with-explicit-scripted-unknown-callees";
}
static class Plan
{
 static ulong Pair(int lo,int hi)=>((ulong)unchecked((uint)hi)<<32)|unchecked((uint)lo);
 static ulong[] Words(int[] v)=>new[]{Pair(v[0],v[1]),Pair(v[2],v[3]),Pair(v[4],v[5])};
 public static void R32(Script s,int o,int v)=>s.Expect($"A.R32+{o:x}",v);
 public static void R16(Script s,int o,short v)=>s.Expect($"A.R16+{o:x}",v);
 public static void R8(Script s,int o,sbyte v)=>s.Expect($"A.R8+{o:x}",v);
 public static void W32(Script s,int o,int v)=>s.Expect($"A.W32+{o:x}={v}");
 static void CopyActor(Script s,int from,int to,ulong[] v)
 {for(int i=0;i<3;i++){s.Expect($"A.R64+{from+i*8:x}",v[i]);s.Expect($"A.W64+{to+i*8:x}={v[i]:x16}");}}
 public static int Pack(byte b0,byte b1,int a,int b)=>unchecked(b0|(b1<<8)|(((a/10)&255)<<16)|(((b/10)&255)<<24));
 public static int FpRatio(Script s,int a,int b)
 {
  if(b<=0)return 0;
  var x=ReferenceFp32.FromInt(a);var y=ReferenceFp32.FromInt(b);var d=ReferenceFp32.Divide(x,y);var c=new Fp32Bits(0x42c80000);var m=ReferenceConsumerFp.Multiply100(d,c);int r=ReferenceFp32.Truncate(m);
  s.Expect("CVTSI2SS:"+a,x);s.Expect("CVTSI2SS:"+b,y);s.Expect($"DIVSS:{x.Bits:x8}/{y.Bits:x8}",d);s.Expect("CONST13939A8",c);s.Expect($"MULSS:{d.Bits:x8}*{c.Bits:x8}",m);s.Expect($"CVTTSS2SI:{m.Bits:x8}",r);return r;
 }
 static void Lookup(Script s,int id,int level,Skill? result)
 {s.Expect("skill-manager-root",new Manager(s));s.Expect($"LOOKUP({id},{level},0,-1)",result);}
 static void V10Call(Script s,string skill,string tag,int selector,int result)
 {s.Expect(skill+".vtable00",new Table(s,tag+"Table"));s.Expect(tag+"Table.slot10",new V10(s,tag));s.Expect($"{tag}({skill},{selector})",result);}
 public static void Build(Script s,Spec p)
 {
  var q=new QueueImage(s);var slot=new Slot(s,"Captured");s.Expect("A.queue@144c",q);s.Expect("Q.R8+78",p.PeekCount);if(p.PeekCount<=0)return;
  s.Expect("Q.R8+79",p.Head);s.Expect("Q.slot@"+p.Head*24,slot);s.Expect("GATE(A,Captured)",p.Gate);if(p.Gate==0)return;
  int[] original={p.Command,11,-22,33,-44,55};var raw=Words(original);
  for(int i=0;i<3;i++){s.Expect($"Captured.R64+{i*8:x}",raw[i]);s.Expect($"A.W64+{0x12f0+i*8:x}={raw[i]:x16}");}
  s.Expect("A.queue@144c",q);s.Expect("Q.R8+78",p.PopCount);
  if(p.PopCount>0)
  {
   s.Expect("Q.R8+79",p.Head);s.Expect("Q.slot@"+p.Head*24,slot);s.Expect("Captured.W32+0=0");
   s.Expect("Q.R8+79",p.Head);sbyte increment=unchecked((sbyte)(p.Head+1));s.Expect("Q.W8+79="+increment);s.Expect("Q.R8+79",increment);s.Expect("Q.W8+79="+(sbyte)(increment%5));
   s.Expect("Q.R8+78",p.PopCount);s.Expect("Q.W8+78="+unchecked((sbyte)(p.PopCount-1)));
  }
  CopyActor(s,0x12f0,0x1308,raw);s.Expect("DISPATCH(A)",p.Dispatch);if(p.Dispatch==0)return;
  int[] current=(int[])original.Clone();current[0]=p.PostDispatchCommand??p.Command;
  CopyActor(s,0x12f0,0x1320,Words(current));R32(s,0x12f0,current[0]);if(current[0]!=3)R32(s,0x12f0,current[0]);
  if(current[0]is 3 or 25)
  {
   R16(s,0x1388,p.ActualId);R8(s,0x138a,p.ActualLevel);R8(s,0x13c0,unchecked((sbyte)p.Opaque));
   current[3]=unchecked((ushort)p.ActualId|((byte)p.ActualLevel<<16)|(p.Opaque<<24));W32(s,0x12fc,current[3]);
   R16(s,0x1394,p.AuxCondition);R8(s,0x138a,3);int lookupId;
   if(p.AuxCondition>0){lookupId=p.LookupAuxId;R16(s,0x1394,p.LookupAuxId);}else{lookupId=p.ActualId;R16(s,0x1388,p.ActualId);}
   var selected=p.SkillMode==0?null:new Skill(s,"Selected");Lookup(s,lookupId,3,selected);
   if(selected!=null)
   {
    V10Call(s,"Selected","Type",4,p.SkillMode==1?19:20);
    if(p.SkillMode!=1)V10Call(s,"Selected","FirstNext",18,p.SkillMode==2?0:702);
   }
   if(p.SkillMode>=3)
   {
    R8(s,0x138a,-1);V10Call(s,"Selected","FreshNext",18,p.ThirdId);
    var replacement=p.SkillMode==4?new Skill(s,"Replacement"):null;Lookup(s,p.ThirdId,-1,replacement);
    if(replacement!=null)
    {
     s.Expect("Replacement.vtable00",new Table(s,"Table20"));s.Expect("Table20.slot20",new V20(s,"V20"));R8(s,0x138a,4);s.Expect("V20(Replacement,16,4,A)",p.Num0);
     s.Expect("Replacement.vtable00",new Table(s,"Table18"));s.Expect("Table18.slot18",new V18(s,"V18"));R8(s,0x138a,5);s.Expect("V18(Replacement,17,5)",p.Num1);
     R8(s,0x138a,6);R32(s,0xc,201);s.Expect("TIMING(Replacement,201,6,0,-1)",p.Den0);
     R8(s,0x138a,7);R32(s,0xc,202);s.Expect("TIMING(Replacement,202,7,1,-1)",p.Den1);
     int a=FpRatio(s,p.Num0,p.Den0),b=FpRatio(s,p.Num1,p.Den1);R8(s,0x1440,unchecked((sbyte)p.B0));R8(s,0x1441,unchecked((sbyte)p.B1));current[4]=Pack(p.B0,p.B1,a,b);
    }
    else
    {R8(s,0x1440,unchecked((sbyte)p.B0));R8(s,0x1441,unchecked((sbyte)p.B1));current[4]=p.B0|(p.B1<<8)|0x0a0a0000;}
   }
   else
   {R8(s,0x1440,unchecked((sbyte)p.B0));R8(s,0x1441,unchecked((sbyte)p.B1));R32(s,0x1398,p.Default0);R32(s,0x139c,p.Default1);current[4]=Pack(p.B0,p.B1,p.Default0,p.Default1);}
   W32(s,0x1300,current[4]);current[5]=0;W32(s,0x1304,0);R16(s,0x1394,p.FinalAuxCondition);
   if(p.FinalAuxCondition>0)
   {R16(s,0x1394,p.FinalAuxId);R8(s,0x1396,unchecked((sbyte)p.FinalAuxLevel));current[5]=0x40000000|(ushort)p.FinalAuxId|(p.FinalAuxLevel<<16);W32(s,0x1304,current[5]);}
   s.Expect("AFTER_NORMALIZATION(A)");current[0]=p.AfterCommand??current[0];R32(s,0x138,p.FlagsAfterNormalization);
   if((p.FlagsAfterNormalization&0x200)!=0)
   {R32(s,0x12f0,current[0]);if(current[0]==25)s.Expect("EXTRA25(A,0)");}
   if(p.ChangePacketFieldsAfterNative){current[1]=101;current[2]=102;current[3]=103;current[4]=104;current[5]=105;}
  }
  R32(s,0x138,p.FlagsFirst);
  if((p.FlagsFirst&0x200)==0)
  {
   R32(s,0x12f0,current[0]);if(current[0]!=2){R32(s,0x12f0,current[0]);if(current[0]!=18)R32(s,0x12f0,current[0]);}
   if(current[0]is 2 or 18 or 24){R32(s,0x424,p.Attribute);current[3]=unchecked(p.Attribute<<16);W32(s,0x12fc,current[3]);}
  }
  R32(s,0x138,p.FlagsSecond);
  if((p.FlagsSecond&0x200)!=0)
  {
   s.Expect("RESOLVE(A)",p.RelatedMode==0?null:new Related(s));if(p.RelatedMode==0)return;
   s.Expect("Related.R32+5b20",p.RelatedMode==1?42:43);R32(s,8,42);if(p.RelatedMode==1)return;
  }
  for(int i=5;i>=0;i--)R32(s,0x12f0+i*4,current[i]);s.Expect("packet-sender-root+2950",new Packet(s));
  s.Expect($"SEND_BOUNDARY(A,{unchecked((byte)current[0])},{current[1]},{current[2]},{current[3]},{current[4]},{current[5]})");
 }
}
