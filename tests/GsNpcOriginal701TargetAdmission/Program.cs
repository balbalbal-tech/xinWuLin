using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.NativeSkill701;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-target-entry701","69",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);var settings=NewOriginalNpcAiSettings.FromOriginal();
NewMobileRuntimeRegistry.NativeTable5PairWorld Make(string id,uint uid)=>NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId=id},template,uid,620,1100,settings);
void Enable(NewMobileRuntimeRegistry.NativeTable5PairWorld p)
{p.NewInstallOriginalTemplate701();p.NewEnableOriginal701Selection(NewOwnedNpcRand.NewUnpublishedSamples(23));p.NewEnableOriginal701CommandProduction();p.NewEnableOriginal701CommonCompletion();p.NewEnableOriginal701ConsumerPrefix();p.NewEnableOriginal701CurrentAdmission();p.NewEnableOriginal701TargetResolution();p.NewEnableOriginal701HandlerRandom(NewOwnedNpcHandlerRand.NewUnpublishedSamples(0x1f2));p.NewEnableOriginal701Cooldown();}
using var pair=Make("69",85903);bool early=false;try{pair.NewEnableOriginal701TargetAdmission();}catch(InvalidOperationException){early=true;}
Enable(pair);pair.NewEnableOriginal701TargetAdmission();bool twice=false;try{pair.NewEnableOriginal701TargetAdmission();}catch(InvalidOperationException){twice=true;}
Check(early&&twice&&pair.InspectOriginal701TargetAdmission() is null,"explicit target-entry capability requires the actual cooldown owner and is one-shot before execution");
var installed=pair.InspectOriginalSkill701();var root=(Recovered_NpcFreshConstruction)installed.RootLifetime;
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var result=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
var observation=pair.InspectOriginal701TargetAdmission()??throw new Exception("Actual callee prefix missing.");var entry=observation.Entry;
var admitted=pair.InspectOriginal701CurrentAdmission()??throw new Exception("Prior admission missing.");
var earlier=pair.InspectOriginal701TargetResolution()??throw new Exception("Earlier lookup missing.");
var target=entry.TargetLifetime as Recovered_NpcFreshConstruction??throw new Exception("Actual target root missing.");
Check(result.BoundaryPc==0x6a0a55&&!result.FullHeartbeatCompleted&&entry.CalleeReturnValue is null&&!entry.DiagnosticOnly&&
 ReferenceEquals(entry.Skill,installed.Skill)&&ReferenceEquals(entry.Skill,admitted.Skill)&&ReferenceEquals(entry.SourceLifetime,root)&&
 ReferenceEquals(target,earlier.Lookup!.TargetRootLifetime)&&entry.TargetIndex==target.CurrentIndexAt0c&&entry.TargetUid==target.CurrentIdentityAt08,
 "same invocation calls actual6a0776 prefix through fresh UID lookup and stops at6a0a55 without a successful callee return or attack");
Check(entry.Steps.Take(10).Select(x=>x.SourcePc).SequenceEqual(new uint[]{0x5b9212,0x5b9220,0x5b922e,0x5b9231,0x5b9237,0x5b9246,0x6a07bc,0x6a07ec,0x6a0800,0x6a082e})&&
 entry.Steps.Where(x=>x.Operation=="BindCurrentCReference").Select(x=>x.Offset).SequenceEqual(new[]{0x12f8,0x12f4})&&
 entry.Steps.Where(x=>x.Operation=="DereferenceCurrentC").Select(x=>x.Offset).SequenceEqual(new[]{0x12f4,0x12f8})&&
 entry.SourceIndex==root.CurrentIndexAt0c&&entry.Level==admitted.Level&&entry.SkillId==701&&entry.MaxExpand>=2&&entry.Steps.Any(x=>x.SourcePc==0x6a0871)&&entry.Steps.Any(x=>x.SourcePc==0x6a08bd),
 "C references are bound in caller order and dereferenced in callee order with same held skill metadata and a second actual pool lookup");
Check(target.CurrentKindAt15c==5&&target.ReadKnownDword(0x140)==0&&entry.TargetProtected==false&&
 entry.Steps.Where(x=>x.Operation.StartsWith("TargetActionEquals")).Select(x=>x.Offset).SequenceEqual(new[]{0x140,0x140})&&
 entry.Steps.Where(x=>x.Operation.StartsWith("TargetAttributeC")).Select(x=>x.Offset).SequenceEqual(new[]{0x1c0+4*0xc1,0x1c0+4*0xc2})&&
 entry.Steps.Where(x=>x.Operation.StartsWith("TargetAttributeC")).All(x=>x.Bits==0)&&
 !entry.Steps.Any(x=>x.Offset==0x15c||x.Operation=="ExpectedOwnerUidRead"),
 "protection reads action140 twice then actual known C1/C2; native kind5 is not action5 and null owner skips EC as in source");
var cooldown=pair.InspectOriginal701Cooldown()??throw new Exception("Cooldown missing.");
Check(observation.RootQueueMatches&&observation.Before.Count==0&&observation.After.Count==0&&
 observation.Before.RawHeadIndex==cooldown.After.RawHeadIndex&&observation.Before.MutationVersion==cooldown.After.MutationVersion&&
 observation.Before.RawHeadIndex==observation.After.RawHeadIndex&&observation.Before.MutationVersion==observation.After.MutationVersion&&
 root.ReadKnownDword(0x12f4)==uint.MaxValue&&root.ReadKnownDword(0x12f8)==entry.TargetUid&&root.ReadKnownDword(0x140)==0&&
 !entry.Steps.Any(x=>x.Operation.Contains("Write"))&&pair.InspectOriginal701HandlerRandom()!.Steps.Count(x=>x.Operation=="HandlerWrite")==15,
 "callee prefix makes no command, FIFO, action, timer or target write and retains the prior single handler cleanup");
using var cache=NewOwnedSkill701Cache.NewCreateUnpublished701Only();using var other=NewOwnedSkill701Cache.NewCreateUnpublished701Only();
cache.NewGetOriginal(701,2,out var own);if(own is null)throw new Exception("Owned cache view missing.");
var metadata=cache.NewInspectInputs();
Check(cache.NewTryReadOriginal701EntryMetadata(own,out int id,out int index,out int max)&&id==701&&index==metadata.OriginalIndex&&max==metadata.MaxExpandLevel&&
 !other.NewTryReadOriginal701EntryMetadata(own,out _,out _,out _)&&!cache.NewTryReadOriginal701EntryMetadata(entry.Skill,out _,out _,out _),
 "MaxExpand comes from the same owned metadata record and foreign borrowed KSkill identities are refused");
var retired=pair.RetireUnpublishedSourcePlayer();var diagnostic=pair.InspectCurrentOriginal701SkillEntry();pair.Continue(AcceptedCoreFrame.From(new(true,280),0));
Check(retired.UnlinkedBeforeRetirement&&retired.PoolSlotIsEmpty&&diagnostic.DiagnosticOnly&&diagnostic.CalleeReturnValue==0&&diagnostic.BoundaryPc==0x6a089a&&
 diagnostic.TargetLifetime is null&&diagnostic.TargetIndex==0&&diagnostic.TargetUid==entry.TargetUid&&
 diagnostic.Steps.Count(x=>x.Operation=="NeighborRead")==8&&!diagnostic.Steps.Any(x=>x.Operation=="CallTargetStatus5d0c1a")&&
 ReferenceEquals(observation,pair.InspectOriginal701TargetAdmission()),
 "real unlink and pool retirement make the read-only current-C diagnostic reject through both chains and eight neighbors without replaying the handler");
using var old=Make("70",85904);Enable(old);old.Continue(AcceptedCoreFrame.From(new(true,10),0));var oldResult=old.Continue(AcceptedCoreFrame.From(new(true,279),0));
pair.Dispose();cache.Dispose();
Check(oldResult.BoundaryPc==0x5b920b&&old.InspectOriginal701TargetAdmission() is null&&!entry.Skill.IsAlive&&!own.IsAlive&&pair.InspectRelease().UnlinkedBeforePoolRelease,
 "earlier capability keeps5b920b and disposal invalidates real borrowed skills after unlink-before-release");
Console.WriteLine($"PASS {checks} actual original701 target-entry checks;6a0a55 suffix, action and damage remain unsupported.");
