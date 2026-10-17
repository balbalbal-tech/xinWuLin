using System.Reflection;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;

int checks=0;uint next=70000;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
T Field<T>(object o,string name)=>(T)(o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o)??throw new Exception(name));
AcceptedCoreFrame Frame(long n)=>AcceptedCoreFrame.From(new(true,n),0);
// Fixture-only synthetic scalar seeding, explicitly not a production source producer.
// The callback then runs against the actual owned root/current projection/FIFO.
void SeedRoot(Recovered_NpcFreshConstruction root,int offset,uint bits)
{
 var write=typeof(Recovered_NpcFreshConstruction).GetMethod("WriteCurrent",BindingFlags.Instance|BindingFlags.NonPublic)!;
 for(int i=0;i<4;i++)write.Invoke(root,new object[]{offset+i,new Recovered_NpcCurrentByte(offset+i,true,unchecked((byte)(bits>>(8*i))),null,null)});
}
void SeedEfc(FiniteWalkAuthority a,int value)
{
 var state=Field<WalkState>(a,"state");var f=typeof(WalkState).GetField("Data",BindingFlags.Instance|BindingFlags.NonPublic)!;
 var old=(WalkInitialState)f.GetValue(state)!;f.SetValue(state,old with {FieldEFC=Known<int>.Of(value)});
}
(NewOrdinaryNpcRuntime Runtime,Recovered_NpcFreshConstruction Root,FiniteWalkAuthority Authority) Make(uint? key=0xedacd627)
{
 var r=new NewOrdinaryNpcRuntime(++next,1183,new object(),96,96,0,100,100);
 var root=(Recovered_NpcFreshConstruction)r.Inspect().RootLifetime;var a=Field<FiniteWalkAuthority>(r,"authority");
 if(key is {} k)SeedRoot(root,0x1380,k);
 return(r,root,a);
}
FiniteHeartbeatResult Full(FiniteWalkAuthority a,Recovered_NpcFreshConstruction r,int frame,int? config)=>a.ContinueHeldFiniteHeartbeatAndApply(Frame(frame),new()
{
 RootLifetime=r,ExpectedRevision=a.Snapshot().RootRevision,Provenance="TEST synthetic timeout-config and rooted scalar fixture; no live producer",
 GlobalAiTimeout126F94=config is {} c?Known<int>.Of(c):default
});
var registry=Recovered_Table5RegistryOwner.NewConstructSlot3Projection();
var unknown=Make(null);
Check(unknown.Authority.NewInstallHeldOriginalTable5Ai(registry).Disposition==AiBindingDisposition.Unsupported && unknown.Root.CurrentEf8.PointerAtA8IsNull,
 "NEW mobile14d0=1183 cannot stand in for unknown original1380 identity");
var ai4=Make(0xed830866);
Check(ai4.Authority.NewInstallHeldOriginalTable5Ai(registry).Disposition==AiBindingDisposition.Unsupported && ai4.Root.ReadKnownDword(0xf14)==0,
 "actual original AI4 name hash is rejected without field changes");
var rowNumber=Make(47);
Check(rowNumber.Authority.NewInstallHeldOriginalTable5Ai(registry).Disposition==AiBindingDisposition.Unsupported,
 "physical table row47 is not accepted as original template name hash");
var first=Make();var fifo=first.Runtime.Inspect().FifoLifetime;var history=first.Root.CopyInitializationFacts();
Check(first.Authority.NewInstallHeldOriginalTable5Ai(registry).Disposition==AiBindingDisposition.Applied &&
 !first.Root.CurrentEf8.PointerAtA8IsNull && !first.Root.CurrentEf8.PointerAtB0IsNull && ReferenceEquals(first.Root.CurrentEf8.OwnerAtB8,first.Root) &&
 first.Root.ReadKnownDword(0xf10)==300 && first.Root.ReadKnownDword(0xf14)==9 && ReferenceEquals(fifo,first.Runtime.Inspect().FifoLifetime),
 "typed registry install preserves real self owner and same FIFO with original vision/interval");
Check(first.Authority.NewInstallHeldOriginalTable5Ai(registry).Disposition==AiBindingDisposition.Unsupported,
 "existing held AI pointers cannot be silently replaced");
var entered=first.Authority.ContinueHeldPrefixAndApply(Frame(10));
Check(entered.BoundaryPc==0xe09991 && entered.PrefixTrace.Any(t=>t.PC==0x58b41b&&t.Bits==0xe09052) &&
 entered.PrefixTrace.Any(t=>t.Operation=="ResolvedMember"&&t.Offset==0x50&&t.Bits==0xe0a656),
 "actual root heartbeat dispatch resolves table5 virtual and proactive member then stops at world-search boundary");
Check(first.Root.ReadKnownDword(0x18e8)==10 && first.Root.ReadKnownDword(0xef8)==0 && first.Root.CopyInitializationFacts().SequenceEqual(history),
 "unsupported callback retains entry stamp but not post-AI stamp or constructor-history changes");
var sameFrame=first.Authority.ContinueHeldPrefixAndApply(Frame(10));
Check(sameFrame.Disposition==HeldPrefixDisposition.SourceReturned && !sameFrame.PrefixTrace.Any(t=>t.PC==0x58b41b),
 "same-frame source entry returns before callback replay");
var other=Make(0xeda8b81c);other.Authority.NewInstallHeldOriginalTable5Ai(registry);
Check(registry.Counters.LogicalAllocations==1 && !other.Root.CurrentEf8.PointerAtA8IsNull,
 "two real held roots borrow one registry allocation");
SeedEfc(other.Authority,55);
Check(other.Authority.ContinueHeldPrefixAndApply(Frame(10)).BoundaryPc==0xe091dd && other.Root.ReadKnownDword(0xefc)==55,
 "existing target is read from authoritative WalkState projection and stops at e0b0fa");
var expired=Make(0xeda1e62c);expired.Authority.NewInstallHeldOriginalTable5Ai(registry);
SeedRoot(expired.Root,0xf64,1);SeedRoot(expired.Root,0xf00,5);SeedRoot(expired.Root,0xf24,0);SeedRoot(expired.Root,0xf5c,9);
SeedRoot(expired.Root,0xefc,999);SeedEfc(expired.Authority,77);
var timeout=Full(expired.Authority,expired.Root,20,1);var pt=timeout.Prefix??throw new Exception("prefix");
Check(expired.Root.ReadKnownDword(0xf64)==0 && expired.Root.ReadKnownDword(0xefc)==0 && expired.Authority.Snapshot().Root.FieldEFC.Value==0 &&
 expired.Root.ReadKnownDword(0xf00)==0 && expired.Root.ReadKnownDword(0xf24)==1 && expired.Root.ReadKnownDword(0xf5c)==0,
 "timeout writes same real root including current EFC owner rather than stale999 backing");
Check(pt.PrefixTrace.Where(t=>t.PC is 0xe090f4 or 0xe09102 or 0xe09110 or 0xe0911e or 0xe0912c).Select(t=>t.PC)
 .SequenceEqual(new uint[]{0xe090f4,0xe09102,0xe09110,0xe0911e,0xe0912c}) && expired.Root.ReadKnownDword(0xef8)==20,
 "five actual writes retain source order and same invocation reaches post-callback stamp");
var missingConfig=Make();missingConfig.Authority.NewInstallHeldOriginalTable5Ai(registry);SeedRoot(missingConfig.Root,0xf64,1);
Check(Full(missingConfig.Authority,missingConfig.Root,20,null).BoundaryPc==0xe090cb && missingConfig.Root.ReadKnownDword(0xf64)==1 && missingConfig.Root.ReadKnownDword(0xef8)==0,
 "missing real global timeout config remains unknown and blocks success stamp");
var obj=Make();obj.Authority.NewInstallHeldOriginalTable5Ai(registry);SeedRoot(obj.Root,0xf08,9);SeedRoot(obj.Root,0xf04,123);
var cleared=obj.Authority.ContinueHeldPrefixAndApply(Frame(10));
Check(obj.Root.ReadKnownDword(0xf08)==0 && obj.Root.ReadKnownDword(0xf04)==0 && obj.Root.ReadKnownDword(0xef8)==10 &&
 cleared.PrefixTrace.Any(t=>t.PC==0xe0977b) && cleared.PrefixTrace.Any(t=>t.PC==0xe09789),
 "null object-action member clears two actual fields and reaches stamp without pool lookup");
var corrupt=Make();corrupt.Authority.NewInstallHeldOriginalTable5Ai(registry);SeedRoot(corrupt.Root,0,0);
Check(corrupt.Authority.ContinueHeldPrefixAndApply(Frame(10)).BoundaryPc==0xe0907c && corrupt.Root.ReadKnownDword(0xef8)==0,
 "malformed actual KNpc vptr bytes are not replaced with a claimed virtual result");
Check(first.Authority.NewUninstallHeldTable5Ai().Disposition==AiBindingDisposition.Applied && first.Root.CurrentEf8.PointerAtA8IsNull &&
 first.Root.CurrentEf8.PointerAtB0IsNull && registry.Counters.LogicalReleases==0,
 "explicit uninstall clears actual borrowed fields without releasing shared registry");
first.Authority.ContinueHeldPrefixAndApply(Frame(11));
Check(first.Root.ReadKnownDword(0xef8)==11,"known-null uninstalled strategy follows source skip-callback stamp");
var released=Make();released.Authority.NewInstallHeldOriginalTable5Ai(registry);registry.ReleaseSlot3At5546B6();
Check(released.Authority.ContinueHeldPrefixAndApply(Frame(10)).BoundaryPc==0x58b3f2 && released.Root.ReadKnownDword(0xef8)==0 &&
 released.Authority.NewUninstallHeldTable5Ai().Disposition==AiBindingDisposition.Unsupported,
 "released registry blocks callback and source virtual30 before dereference");
foreach(var x in new[]{unknown,ai4,rowNumber,first,other,expired,missingConfig,obj,corrupt,released})x.Runtime.Dispose();
Check(registry.Counters.LogicalReleases==1,"root resource disposal never releases registry-owned shared allocation again");
Console.WriteLine($"PASS {checks} actual-held-root checks; fixture scalar seeding explicit; no scene spawn, Host scan, original ELF or command3 execution.");
