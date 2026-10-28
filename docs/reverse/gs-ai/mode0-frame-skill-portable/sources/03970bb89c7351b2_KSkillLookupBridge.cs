using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CommandConsumer;
using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillLookupPartial;
using GsAiStaticRecovery.KSkillFields;
sealed class LookupBridge(Fixture fixture):IConsumerRoots,ISkillTypeMemory,IMode0SkillDispatch,IKSkillFieldMemory {
 public readonly Fixture F=fixture;
 public readonly Dictionary<ulong,Manager> Managers=[];
 public readonly Dictionary<ulong,Skill> Skills=[];
 
 public int Lookups,Calls28,Calls10;
 public readonly List<ulong> ManagerReads=[];
 public int ReadI32(ulong a)=>unchecked((int)F.M.Get(unchecked((long)a),4));
 public ulong ReadU64(ulong a){ulong value=F.M.Get(unchecked((long)a),8);if(Skills.ContainsKey(a)){_=RequireSkill(a);if(value!=0x1c228b0)throw new RequiredLookupBoundary("required proven KSkill vptr");}return value;}
 public Skill RequireSkill(ulong a){if(!Skills.TryGetValue(a,out var s)||!s.Live)throw new RequiredLookupBoundary("required live canonical skill");return s;}
 public ICommandSkillManager ReadSkillManager(){ulong a=ReadU64(0x1e8d920);ManagerReads.Add(a);if(!Managers.TryGetValue(a,out var m)||!m.Live)throw new RequiredLookupBoundary("required live canonical manager");return m;}
 public IConsumerPacketSender ReadPacketSender2950()=>F; // existing explicit observation fixture, not network
 public int InvokeCaptured28(ulong function,ulong receiver,ulong data,int rowId,int level,int existing){
  Skill s=RequireSkill(receiver);if(function!=0x6aa77e)throw new RequiredLookupBoundary("required original slot28 function");
  Calls28++;return new KSkillLeaves(this).InitializedOnly6AA77E(s.Address,data,rowId,level,existing);
 }
 public Manager AddManager(ulong address){var m=new Manager(this,address);Managers.Add(address,m);return m;}
 public Skill AddSkill(ulong address){var s=new Skill(this,address);Skills.Add(address,s);return s;}
 public sealed class Manager(LookupBridge bridge,ulong address):ICommandSkillManager {
  public bool Live=true;public ulong Address=>address;
  public ICommandSkillImage? Lookup6C0140(int id,int level,int mode,int last){
   if(!Live||!ReferenceEquals(bridge.Managers[address],this))throw new RequiredLookupBoundary("required canonical manager receiver");
   bridge.Lookups++;ulong result=new Mode0Lookup(bridge,bridge).Lookup6C0140Partial(address,id,level,mode,last);
   return result==0?null:bridge.RequireSkill(result);
  }
 }
 public sealed class Skill(LookupBridge bridge,ulong address):ICommandSkillImage {
  public bool Live=true;public ulong Address=>address;public Store Memory=>bridge.F.M;
  public ICommandSkillVTable ReadVTable00(){if(!ReferenceEquals(bridge.RequireSkill(address),this))throw new RequiredLookupBoundary("required same skill");return new Table(bridge,bridge.ReadU64(address));}
 }
 sealed class Table(LookupBridge b,ulong address):ICommandSkillVTable {
  public ICommandVirtual10 ReadSlot10()=>new Call10(b,b.ReadU64(unchecked(address+0x10)));
  public ICommandVirtual18 ReadSlot18()=>new Call18(b,b.ReadU64(unchecked(address+0x18)));
 }
 sealed class Call10(LookupBridge b,ulong function):ICommandVirtual10 {
  public int Invoke(ICommandSkillImage receiver,int selector){
   if(receiver is not Skill s||!ReferenceEquals(b.RequireSkill(s.Address),s))throw new RequiredLookupBoundary("required canonical virtual10 receiver");
   if(function!=0x6b13e4)throw new RequiredLookupBoundary("required original virtual10 semantics");
   b.Calls10++;return new KSkillLeaves(b).Field6B13E4(s.Address,selector);
  }
 }
 sealed class Call18(LookupBridge b,ulong function):ICommandVirtual18 {
  public int Invoke(ICommandSkillImage receiver,int selector,int level){
   if(receiver is not Skill s||!ReferenceEquals(b.RequireSkill(s.Address),s))throw new RequiredLookupBoundary("required canonical virtual18 receiver");
   if(function!=0x6b1400)throw new RequiredLookupBoundary("required original virtual18 function");
   return new KSkillLeaves(b).Field6B1400(s.Address,selector,level);
  }
 }

}
