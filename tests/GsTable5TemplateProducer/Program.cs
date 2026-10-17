using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;

int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
bool Throws(Action a){try{a();return false;}catch(InvalidOperationException){return true;}catch(ArgumentOutOfRangeException){return true;}}
var dipi=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);
var hunhun=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Hunhun);
var eba=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Eba);
Check(dipi.PhysicalRow==47 && dipi.OriginalName=="地痞" && dipi.OriginalTemplateKey1380==0xedacd627,
 "pinned GBK original row produces native hash rather than physical row47");
Check(hunhun.OriginalTemplateKey1380==0xeda8b81c && eba.OriginalTemplateKey1380==0xeda1e62c &&
 new[]{dipi,hunhun,eba}.All(x=>x.TableAi==5&&x.RegistryId==3&&x.Vision==300&&x.Interval==9&&x.HpRecoveryFlag14D0==1),
 "three original rows parse AI fields and blank column46 source default1");
Check(ReferenceEquals(dipi,NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi)) &&
 Throws(()=>NewSourceTable5TemplateCapability.FromOriginal((OriginalTable5Human)48)),
 "canonical source capability is stable and cannot select original AI4 row48");
var registry=Recovered_Table5RegistryOwner.NewConstructSlot3Projection();
var npc=NewOrdinaryNpcRuntime.NewCreateWithOriginalTable5(dipi,registry,81001,new object(),96,96,0);
var inspect=npc.Inspect();var root=(Recovered_NpcFreshConstruction)inspect.RootLifetime;var fifo=inspect.FifoLifetime;
Check(root.ReadKnownDword(0x1380)==dipi.OriginalTemplateKey1380 && ReferenceEquals(root.NewReadAppliedTable5Capability(),dipi),
 "production factory writes actual1380 from source capability without fixture reflection or scalar seeding");
Check(root.ReadKnownDword(0x14d0)==1 && root.ReadKnownDword(0xf10)==300 && root.ReadKnownDword(0xf14)==9,
 "factory sets original regeneration flag and bridge installs source vision/interval");
Check(!root.CurrentEf8.PointerAtA8IsNull && !root.CurrentEf8.PointerAtB0IsNull && ReferenceEquals(root.CurrentEf8.OwnerAtB8,root) &&
 inspect.SameFifo && inspect.PoolResolvesSame && inspect.Kind==0,
 "unpublished identity is followed by actual same-root ownership, registry and FIFO installation");
var run=npc.Continue(AcceptedCoreFrame.From(new(true,10),0))??throw new Exception("heartbeat missing");
Check(run.BoundaryPc==0xe09991 && run.Prefix!.PrefixTrace.Any(t=>t.PC==0x58b41b&&t.Bits==0xe09052),
 "real runtime Continue reaches recovered common-loop through existing heartbeat callback");
Check(root.ReadKnownDword(0x18e8)==10 && root.ReadKnownDword(0xef8)==0 && ReferenceEquals(fifo,npc.Inspect().FifoLifetime),
 "unknown world-search producer still stops before success stamp and does not replace FIFO");
var second=NewOrdinaryNpcRuntime.NewCreateWithOriginalTable5(hunhun,registry,81002,new object(),128,96,0);
var third=NewOrdinaryNpcRuntime.NewCreateWithOriginalTable5(eba,registry,81003,new object(),160,96,0);
Check(((Recovered_NpcFreshConstruction)second.Inspect().RootLifetime).ReadKnownDword(0x1380)==hunhun.OriginalTemplateKey1380 &&
 ((Recovered_NpcFreshConstruction)third.Inspect().RootLifetime).ReadKnownDword(0x1380)==eba.OriginalTemplateKey1380 && registry.Counters.LogicalAllocations==1,
 "independent source-backed identities share one registry allocation");
var legacy=new NewOrdinaryNpcRuntime(81004,1183,new object(),192,96,0);var old=(Recovered_NpcFreshConstruction)legacy.Inspect().RootLifetime;
Check(old.ReadKnownDword(0x14d0)==1183 && old.CopyCurrentRange(0x1380,4).All(b=>!b.IsKnown) && old.CurrentEf8.PointerAtA8IsNull && old.NewReadAppliedTable5Capability() is null,
 "existing NEW numeric template profile and unknown1380 remain unchanged with AI disabled");
npc.Dispose();second.Dispose();third.Dispose();legacy.Dispose();
Check(registry.Counters.LogicalReleases==0,"owned-root cleanup preserves registry-owned allocation");
registry.ReleaseSlot3At5546B6();
Check(Throws(()=>NewOrdinaryNpcRuntime.NewCreateWithOriginalTable5(dipi,registry,81005,new object(),96,96,0)),
 "released registry refuses factory activation before construction");
Console.WriteLine($"PASS {checks} source-template producer checks; no reflection, manual hash seeding, live map spawn, Host scan or command3.");
