// NEW TEST-ONLY composition selector; not an original native field. Default preserves prior required boundary.
using GsAiStaticRecovery.RegionUid;
using GsAiStaticRecovery.RecursivePredicate;
using GsAiStaticRecovery.Compiled;
using GsAiStaticRecovery.RelatedObject;
sealed class TickBridge(Fixture f,bool recoveredPosition=false):IActiveAttack2Native {
 public RetainedRangeBridge? RangeBridge;public Func<int>? ActorVirtual;public Func<int,int,int>? Distance;public Action? Restore {get;set;}public int Searches,Distances,Restores,Rands;
 Actor Check(IActorImage a){if(a is not Actor x||!ReferenceEquals(x.Memory,f.M)||!ReferenceEquals(f.M.RequireLiveActor(x.Address),x))throw new InvalidOperationException("required canonical actor");return x;}
 public int ReadGlobalI32(int offset){return f.M.ReadI32(unchecked(f.M.ReadU64(0x1e8e4c8)+(ulong)offset));}
 public uint Frame4D4A8A(){var roots=new FrameRoots(f);object? receiver=roots.ReadWorldSetRootAddress();return unchecked((uint)new GsAiStaticRecovery.CommandProducer.CommandProducerCore(roots,new FrameOnlyNative()).Frame4D4A8A(receiver));}
 public int DispatchAiVirtual10(object vtableOwner,object receiver,IActorImage actor){throw new InvalidOperationException("required original DispatchAiVirtual10");}
 public int ActorVirtual10(IActorImage actor){return ActorVirtual is null?throw new InvalidOperationException("required actual actor virtual10"):ActorVirtual();}
 public void RestoreBaseline58B2A4(IActorImage actor){Restores++;if(Restore is null)throw new InvalidOperationException("required original restore");Restore();}
 public void SwitchCurrent58B248(IActorImage actor,int registry){throw new InvalidOperationException("required original SwitchCurrent58B248");}
 public int RegionUid64140A(int subworld,int region,uint uid){return new RegionUidCore(f.Uid).RegionUid64140A(subworld,region,uid);}
 public IActorImage? PoolLookup4BB42E(int index){return (IActorImage?)f.PoolLookup4BB42E(index);}
 public int ActionEquals4D4906(IActorImage actor,int action){return f.ActionEquals4D4906(Check(actor),action);}
 public int Flags1448And4D48E2(IActorImage actor,int mask){return f.Flags1448And4D48E2(Check(actor),mask);}
 public int Flags138And2004B9EEE(IActorImage actor){return new RelatedObjectCore(f.M).Flags138And200_4B9EEE(Check(actor).Address);}
 public int RecursivePredicate5D0C1A(IActorImage actor){return new RecursivePredicateCore(new Roots(f)).Predicate5D0C1A(Check(actor));}
 public int Attribute4D483A(IActorImage actor,int attribute){return f.Attribute4D483A(Check(actor),attribute);}
 public IActorImage? Search641C32(IActorImage actor,int vision){Searches++;return (IActorImage?)f.Search.Search641C32(Check(actor),vision);}
 public int Index4D48BC(IActorImage actor){return f.Index4D48BC(Check(actor));}
 public uint Uid4B9ECA(IActorImage actor){return f.Uid4B9ECA(Check(actor));}
 public int Distance4CA0A4(int actorIndex,int targetIndex){Distances++;return Distance is null?throw new InvalidOperationException("required actual source distance"):Distance(actorIndex,targetIndex);}
 public Point32 Position5FFC8A(IActorImage actor){if(!recoveredPosition)throw new InvalidOperationException("required original Position5FFC8A");var p=f.Position.PositionValue5FFC8A(Check(actor));return new(p.X,p.Y);}
 public Point32 ApproachPoint641FAA(Point32 actor,Point32 target,int standOff){throw new InvalidOperationException("required original ApproachPoint641FAA");}
 public int CurrentSkillRange56D66A(IActorImage actor){if(RangeBridge is null)throw new InvalidOperationException("required original CurrentSkillRange56D66A");if(!ReferenceEquals(Check(actor),RangeBridge.OriginalActor))throw new InvalidOperationException("required exact retained range actor");return RangeBridge.Range();}
 public int LibcRand44BEE8(){Rands++;throw new InvalidOperationException("required original RNG");}
 public uint LcgF628C6(uint bound){throw new InvalidOperationException("required original LcgF628C6");}
 public void Command5ACA52(IActorImage actor,CommandRequest request){throw new InvalidOperationException("required original Command5ACA52");}
 public int CurrentSkillId56D63C(IActorImage actor){throw new InvalidOperationException("required original CurrentSkillId56D63C");}
 public int CurrentSkillLevel56D652(IActorImage actor){throw new InvalidOperationException("required original CurrentSkillLevel56D652");}
 public int TrySetCurrent5C115E(IActorImage actor,int id,int level){throw new InvalidOperationException("required original TrySetCurrent5C115E");}
 public ISkillImage? SkillLookup6C0140(int id,int level,int mode,int finalArgument){throw new InvalidOperationException("required original SkillLookup6C0140");}
 public int SkillVirtual10(ISkillImage skill,int selector){throw new InvalidOperationException("required original SkillVirtual10");}
 public int SkillVirtual18(ISkillImage skill,int selector,int level){throw new InvalidOperationException("required original SkillVirtual18");}
 public int TemplateId4D48CE(IActorImage actor){throw new InvalidOperationException("required original TemplateId4D48CE");}
 public int BossOverride935066(int templateId,int ratio,int actor1840,IActorImage actor, int actorStateOffset,ref int id,ref int level,byte[] text64){throw new InvalidOperationException("required original BossOverride935066");}
 public ulong Strlen44B3D8(byte[] text64){throw new InvalidOperationException("required original Strlen44B3D8");}
 public void TextEffect5AB1B0(IActorImage actor,int kind,byte[] text64,ulong length,int p4,int p5,int p6){throw new InvalidOperationException("required original TextEffect5AB1B0");}
 public int OwnedSkill56D5EE(IActorImage actor,int id){throw new InvalidOperationException("required original OwnedSkill56D5EE");}
 public int OwnedSkillValue4F24E6(IActorImage actor,int id,int selector){throw new InvalidOperationException("required original OwnedSkillValue4F24E6");}
 public int RegisterSkill6B2E4C(IActorImage actor,int id,int level,int p3,int p4){throw new InvalidOperationException("required original RegisterSkill6B2E4C");}
}

sealed class Roots(Fixture f):IPredicateRoots {public IPredicatePoolImage? ReadPool5D0C30()=>f.Uid.ReadActorPool641938();}
