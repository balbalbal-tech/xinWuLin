using GsAiStaticRecovery.Compiled;
// Test-only provider: only Schedule's clock/dispatch are scripted. All34 other
// native interface members reject access, never default true/zero/gameplay.
sealed class ComposedCoreNative(Script s):IActiveAttack2Native
{
 public int ReadGlobalI32(int offset)=>throw new NotSupportedException("Outside composition scope: ReadGlobalI32");
 public uint Frame4D4A8A()=>s.Call<uint>("Clock");
 public int DispatchAiVirtual10(object vtableOwner,object receiver,IActorImage actor)=>s.Call<int>($"Dispatch({Script.Name(vtableOwner)},{Script.Name(receiver)},{Script.Name(actor)})");
 public int ActorVirtual10(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: ActorVirtual10");
 public void RestoreBaseline58B2A4(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: RestoreBaseline58B2A4");
 public void SwitchCurrent58B248(IActorImage actor,int registry)=>throw new NotSupportedException("Outside composition scope: SwitchCurrent58B248");
 public int RegionUid64140A(int subworld,int region,uint uid)=>throw new NotSupportedException("Outside composition scope: RegionUid64140A");
 public IActorImage? PoolLookup4BB42E(int index)=>throw new NotSupportedException("Outside composition scope: PoolLookup4BB42E");
 public int ActionEquals4D4906(IActorImage actor,int action)=>throw new NotSupportedException("Outside composition scope: ActionEquals4D4906");
 public int Flags1448And4D48E2(IActorImage actor,int mask)=>throw new NotSupportedException("Outside composition scope: Flags1448And4D48E2");
 public int Flags138And2004B9EEE(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: Flags138And2004B9EEE");
 public int RecursivePredicate5D0C1A(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: RecursivePredicate5D0C1A");
 public int Attribute4D483A(IActorImage actor,int attribute)=>throw new NotSupportedException("Outside composition scope: Attribute4D483A");
 public IActorImage? Search641C32(IActorImage actor,int vision)=>throw new NotSupportedException("Outside composition scope: Search641C32");
 public int Index4D48BC(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: Index4D48BC");
 public uint Uid4B9ECA(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: Uid4B9ECA");
 public int Distance4CA0A4(int actorIndex,int targetIndex)=>throw new NotSupportedException("Outside composition scope: Distance4CA0A4");
 public Point32 Position5FFC8A(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: Position5FFC8A");
 public Point32 ApproachPoint641FAA(Point32 actor,Point32 target,int standOff)=>throw new NotSupportedException("Outside composition scope: ApproachPoint641FAA");
 public int CurrentSkillRange56D66A(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: CurrentSkillRange56D66A");
 public int LibcRand44BEE8()=>throw new NotSupportedException("Outside composition scope: LibcRand44BEE8");
 public uint LcgF628C6(uint bound)=>throw new NotSupportedException("Outside composition scope: LcgF628C6");
 public void Command5ACA52(IActorImage actor,CommandRequest request)=>throw new NotSupportedException("Outside composition scope: Command5ACA52");
 public int CurrentSkillId56D63C(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: CurrentSkillId56D63C");
 public int CurrentSkillLevel56D652(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: CurrentSkillLevel56D652");
 public int TrySetCurrent5C115E(IActorImage actor,int id,int level)=>throw new NotSupportedException("Outside composition scope: TrySetCurrent5C115E");
 public ISkillImage? SkillLookup6C0140(int id,int level,int mode,int finalArgument)=>throw new NotSupportedException("Outside composition scope: SkillLookup6C0140");
 public int SkillVirtual10(ISkillImage skill,int selector)=>throw new NotSupportedException("Outside composition scope: SkillVirtual10");
 public int SkillVirtual18(ISkillImage skill,int selector,int level)=>throw new NotSupportedException("Outside composition scope: SkillVirtual18");
 public int TemplateId4D48CE(IActorImage actor)=>throw new NotSupportedException("Outside composition scope: TemplateId4D48CE");
 public int BossOverride935066(int templateId,int ratio,int actor1840,IActorImage actor, int actorStateOffset,ref int id,ref int level,byte[] text64)=>throw new NotSupportedException("Outside composition scope: BossOverride935066");
 public ulong Strlen44B3D8(byte[] text64)=>throw new NotSupportedException("Outside composition scope: Strlen44B3D8");
 public void TextEffect5AB1B0(IActorImage actor,int kind,byte[] text64,ulong length,int p4,int p5,int p6)=>throw new NotSupportedException("Outside composition scope: TextEffect5AB1B0");
 public int OwnedSkill56D5EE(IActorImage actor,int id)=>throw new NotSupportedException("Outside composition scope: OwnedSkill56D5EE");
 public int OwnedSkillValue4F24E6(IActorImage actor,int id,int selector)=>throw new NotSupportedException("Outside composition scope: OwnedSkillValue4F24E6");
 public int RegisterSkill6B2E4C(IActorImage actor,int id,int level,int p3,int p4)=>throw new NotSupportedException("Outside composition scope: RegisterSkill6B2E4C");
}
