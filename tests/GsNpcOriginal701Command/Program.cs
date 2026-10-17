using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-command701","41",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);var settings=NewOriginalNpcAiSettings.FromOriginal();
using var pair=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input,template,85301,620,1100,settings);
bool unboundRefused=false;try{pair.NewEnableOriginal701CommandProduction();}catch(InvalidOperationException){unboundRefused=true;}
pair.NewInstallOriginalTemplate701();var random=NewOwnedNpcRand.NewUnpublishedSamples(0,99);pair.NewEnableOriginal701Selection(random);pair.NewEnableOriginal701CommandProduction();
var installed=pair.InspectOriginalSkill701();var root=(Recovered_NpcFreshConstruction)installed.RootLifetime;var skill=installed.Skill??throw new Exception("Actual installed skill missing.");
Check(unboundRefused&&pair.InspectOriginal701Command() is null&&pair.InspectExistingTarget().QueueCount==0,
 "command production binds only to the explicit actual installed selection owner before any source tick");
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var acquired=pair.Inspect();
var result=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));var observed=pair.InspectOriginal701Command()??throw new Exception("Original command observation missing.");
var expected=new Recovered_RawNpcCommand(3,-1,unchecked((int)acquired.PlayerUid),(2<<16)+701,0,0);
Check(result.BoundaryPc==0xe0a2c9&&observed.Disposition==NewOriginal701CommandDisposition.StoredLocally&&observed.Command==expected&&
 observed.TargetUid==acquired.PlayerUid&&acquired.PlayerUid!=(uint)acquired.PlayerIndex&&observed.After.Pending.Count==1&&observed.After.Pending[0]==expected,
 "actual original type/target branch produces command3 with target UID and exact packed701/L2 six-word payload");
Check(observed.SkillType==0&&observed.LevelFlags==0x721c8&&observed.TypeLookups.SequenceEqual(new[]{
 new NewOriginal701TypeLookup(0x5ad03c,0,-1,-1),new NewOriginal701TypeLookup(0x5ad0a2,701,662,0),new NewOriginal701TypeLookup(0x5ad224,701,662,0)})&&
 observed is{PlayerPoolIndex:0,PlayerPoolSlotNull:true},
 "source admission reads the same owned metadata map and actual null Player backing slot0, preserving signed missing-ID result");
uint[] pcs={0x5acc46,0x5acc4f,0x5acc59,0x5acc63,0x5acc6d,0x5acc77,0x5cdf78,0x5acccc};
Check(observed.Before.Count==0&&observed.After.Count==1&&observed.After.MutationVersion==observed.Before.MutationVersion+1&&observed.RootQueueMatches&&
 observed.Writes.Select(x=>x.SourcePc).SequenceEqual(pcs)&&observed.Writes.Take(6).All(x=>x.Width==4)&&
 root.ReadKnownDword(0x144c)==3&&root.ReadKnownDword(0x1450)==uint.MaxValue&&root.ReadKnownDword(0x1454)==acquired.PlayerUid&&root.ReadKnownDword(0x1458)==(2U<<16)+701,
 "one same-FIFO commit establishes all six real root-view words in original source store order");
var held=pair.InspectExistingTarget();
Check(observed.FrameReads.SequenceEqual(new uint[]{279,279})&&root.ReadKnownDword(0x18d8)==279&&root.ReadKnownDword(0x18e4)==279&&
 root.ReadKnownDword(0xf1c)==0&&held.AiStamp==acquired.AiStamp&&held.TargetEFC==acquired.PlayerUid&&held.SameFifo&&held.QueueCount==1&&held.CurrentLinksMatch,
 "two independent original global-frame reads stamp18d8/18e4 after store; caller attack stamp and command consumption remain pending");
pair.Continue(AcceptedCoreFrame.From(new(true,280),0));
Check(pair.InspectExistingTarget().QueueCount==1&&ReferenceEquals(pair.InspectOriginal701Command(),observed)&&random.Inspect().Attempts==1&&skill.NewCopyLuaQueryObservations().Length==7,
 "the unknown post-producer boundary neither consumes nor duplicates the queued command and does not replay random or Lua");
using var old=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId="42"},template,85302,620,1100,settings);
old.NewInstallOriginalTemplate701();old.NewEnableOriginal701Selection(NewOwnedNpcRand.NewUnpublishedSamples(99));old.Continue(AcceptedCoreFrame.From(new(true,10),0));
var oldResult=old.Continue(AcceptedCoreFrame.From(new(true,279),0));
Check(oldResult.BoundaryPc==0xe0a183&&old.InspectExistingTarget().QueueCount==0&&old.InspectOriginal701Command() is null,
 "older selection-only capability retains its previous boundary and empty queue");
pair.Dispose();bool invalid=false;try{root.ReadKnownDword(0x144c);}catch(ObjectDisposedException){invalid=true;}
Check(invalid&&!skill.IsAlive&&random.Inspect().Released&&pair.InspectRelease() is{UnlinkedBeforePoolRelease:true,BothNodesDetached:true,PoolEmpty:true,Released:true},
 "real source-region unlink and owner release invalidate the held root and cache while observation copies remain non-executable");
Console.WriteLine($"PASS {checks} actual original701 command-production checks; queue production only, consumption and damage unsupported.");
