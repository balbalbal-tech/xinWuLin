using GsAiStaticRecovery.CurrentRange;
using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.SkillLookupPartial;
using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.KSkillFields;
using GsRecovery.Slot20New20261029;
sealed class Store:ISkillTypeMemory,IKSkillFieldMemory {
 public Dictionary<ulong,byte> Data=new();public List<string> Events=new();public Action<ulong,int>? After;
 public void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)Data[unchecked(a+(ulong)i)]=unchecked((byte)(v>>(8*i)));}
 public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);public void U(ulong a,ulong v)=>Put(a,v,8);
 public ulong Get(ulong a,int n){Events.Add($"{n}:{a:x}");ulong v=0;for(int i=0;i<n;i++)v|=(ulong)Data[unchecked(a+(ulong)i)]<<(8*i);After?.Invoke(a,n);return v;}
 public int ReadI32(ulong a)=>unchecked((int)Get(a,4));public ulong ReadU64(ulong a)=>Get(a,8);
}
sealed class Actor(Store m,ulong address):ICommandActorImage {
 public Store Memory=>m;public ulong Address=>address;
 public int ReadI32(long o)=>m.ReadI32(unchecked(address+(ulong)o));
 public short ReadI16(long o)=>unchecked((short)m.Get(unchecked(address+(ulong)o),2));
 public sbyte ReadI8(long o)=>unchecked((sbyte)m.Get(unchecked(address+(ulong)o),1));
 public void WriteI32(long o,int v)=>throw new InvalidOperationException("not part of range fragment");
 public ICommandQueueImage QueueAddress144C()=>throw new InvalidOperationException("not part of range fragment");
}
sealed class Bridge:ICurrentRangeRoots,ICurrentRangeMemory,IMode0SkillDispatch,ISlot18Dispatch {
 public const ulong A=0x1000000,M=0x10000,S=0x40000,T=0x1c228b0,N=0x20000,Rows=0x30000,Cache=0x35000;
 public readonly Store Memory=new();public readonly Actor Actor;public readonly ManagerView Manager;public readonly SkillView Skill;public int Calls28,Calls20,Calls18;
 public Bridge(){Actor=new(Memory,A);Manager=new(this,M);Skill=new(this,S);Seed();}
 void Seed(){var m=Memory;m.Put(A+0x1390,7,2);m.Put(A+0x1392,3,1);m.I(A+0xf00,1);m.I(A+0xefc,-1);m.I(A+0x778,0);m.U(0x1e8d920,M);m.U(M+0x118,N);m.I(N+32,7);m.I(N+36,1);m.U(N+16,0);m.U(N+24,0);m.U(M+0xc8,Rows);m.I(Rows+76,7);m.I(Rows+76+0x30,10);m.U(M+0xd0,Cache);m.U(Cache+8,S);m.U(M+0xf0,0xabc0);m.U(S,T);m.U(T+0x28,0x6aa77e);m.U(T+0x20,0x6ab57e);m.U(T+0x18,0x6b1400);m.I(S+8,7);m.I(S+3*352+0x98,1);m.I(S+3*352+3*4+0x98,100);m.U(A+0x1978,0);}
 public void Modifier(int add=25,int percent=0){var m=Memory;m.U(A+0x1978,0x70000);m.I(0x70020,7);m.U(0x70010,0);m.U(0x70018,0);m.U(0x70038,0x71000);m.I(0x71020,3);m.U(0x71010,0);m.U(0x71018,0);m.I(0x71028,add);m.I(0x7102c,percent);}
 public int Range(ICommandActorImage? a=null)=>new CurrentRangeCore(this,this).Range56D66A(a??Actor);
 void RequireSkill(ulong a){if(a!=S||!Skill.Live||!ReferenceEquals(Skill.Owner,this))throw new RequiredLookupBoundary("required live canonical skill");}
 public ICommandSkillManager ReadSkillManager(){ulong address=Memory.ReadU64(0x1e8d920);if(address!=M||!Manager.Live)throw new RequiredLookupBoundary("required live canonical manager");return Manager;}
 public int InvokeCaptured28(ulong fn,ulong receiver,ulong data,int row,int level,int existing){RequireSkill(receiver);if(fn!=0x6aa77e)throw new RequiredLookupBoundary("unknown28 required");Calls28++;return new KSkillLeaves(Memory).InitializedOnly6AA77E(receiver,data,row,level,existing);}
 public int InvokeCaptured(ulong fn,ulong receiver,int selector,int level){RequireSkill(receiver);if(fn!=0x6b1400)throw new RequiredLookupBoundary("unknown18 required");Calls18++;return new KSkillLeaves(Memory).Field6B1400(receiver,selector,level);}
 public ICurrentRangeVirtual20 ReadSlot20(ICommandSkillVTable table){if(table is not Table t||!ReferenceEquals(t.Owner,this))throw new RequiredLookupBoundary("foreign table");return new Call20(this,Memory.ReadU64(unchecked(t.Address+0x20)));}
 public sealed class ManagerView(Bridge b,ulong address):ICommandSkillManager {
  public bool Live=true;
  public ICommandSkillImage? Lookup6C0140(int id,int level,int mode,int last){if(!Live||!ReferenceEquals(this,b.Manager))throw new RequiredLookupBoundary("manager identity required");ulong result=new Mode0Lookup(b.Memory,b).Lookup6C0140Partial(address,id,level,mode,last);if(result==0)return null;b.RequireSkill(result);return b.Skill;}
 }
 public sealed class SkillView(Bridge b,ulong address):ICommandSkillImage {
  public Bridge Owner=>b;public bool Live=true;public ulong Address=>address;
  public ICommandSkillVTable ReadVTable00(){b.RequireSkill(address);ulong table=b.Memory.ReadU64(address);if(table!=T)throw new RequiredLookupBoundary("unknown KSkill table required");return new Table(b,table);}
 }
 sealed class Table(Bridge b,ulong address):ICommandSkillVTable {
  public Bridge Owner=>b;public ulong Address=>address;
  public ICommandVirtual10 ReadSlot10()=>throw new RequiredLookupBoundary("unused slot10 boundary");
  public ICommandVirtual18 ReadSlot18()=>throw new RequiredLookupBoundary("use captured raw slot18 in actual20");
 }
 sealed class Call20(Bridge b,ulong fn):ICurrentRangeVirtual20 {
  public int Invoke(ICommandSkillImage receiver,int selector,int level,ICommandActorImage actor){if(!ReferenceEquals(receiver,b.Skill)||!ReferenceEquals(actor,b.Actor)||!ReferenceEquals(b.Actor.Memory,b.Memory))throw new RequiredLookupBoundary("same canonical actor skill backing required");if(fn!=0x6ab57e)throw new RequiredLookupBoundary("unknown20 required");b.Calls20++;return new Slot20(b.Memory,b).Read6AB57E(b.Skill.Address,selector,level,b.Actor.Address);}
 }
}
