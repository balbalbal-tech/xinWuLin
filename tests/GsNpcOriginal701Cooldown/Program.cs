using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.NativeSkill701;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-cooldown701","67",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);var settings=NewOriginalNpcAiSettings.FromOriginal();
NewMobileRuntimeRegistry.NativeTable5PairWorld Make(string id,uint uid)=>NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId=id},template,uid,620,1100,settings);
void Enable(NewMobileRuntimeRegistry.NativeTable5PairWorld p)
{p.NewInstallOriginalTemplate701();p.NewEnableOriginal701Selection(NewOwnedNpcRand.NewUnpublishedSamples(23));p.NewEnableOriginal701CommandProduction();p.NewEnableOriginal701CommonCompletion();p.NewEnableOriginal701ConsumerPrefix();p.NewEnableOriginal701CurrentAdmission();p.NewEnableOriginal701TargetResolution();p.NewEnableOriginal701HandlerRandom(NewOwnedNpcHandlerRand.NewUnpublishedSamples(0x1f2));}
using var pair=Make("67",85901);bool early=false;try{pair.NewEnableOriginal701Cooldown();}catch(InvalidOperationException){early=true;}
Enable(pair);pair.NewEnableOriginal701Cooldown();var groups=pair.InspectOriginal701CooldownGroups()??throw new Exception("Real owned group producer missing.");
Check(early&&pair.InspectOriginal701Cooldown() is null&&groups.ProducedGroups==4&&groups.RejectedGroup==4&&groups.RejectedId==30223&&groups.BoundaryPc==0x6c398d,
 "explicit capability produces first four original groups then takes actual missing-metadata branch before group4 writes");
Check(groups.RawAudit.Length==25&&groups.RawAudit.Sum(x=>x.KnownNormalizedIds.Count(v=>v is null))==20&&groups.RawAudit.All(x=>!x.RawIds.Contains(701))&&
 groups.Normalized701==701&&groups.RawAudit.All(x=>x.KnownNormalizedIds.All(v=>v!=701)),
 "all25 original groups are audited separately;20 missing metadata IDs remain unknown rather than inferred unrelated roots");
Check(groups.Installed.Length==8&&groups.Installed.Single(x=>x.Key==465).Members.SequenceEqual(new[]{967,968,969,970})&&
 groups.Installed.Single(x=>x.Key==970).Members.SequenceEqual(new[]{465,967,968,969,458,463,464})&&
 groups.Installed.All(x=>x.Members.Distinct().Count()==x.Members.Length&&!x.Members.Contains(x.Key))&&!groups.Installed.Any(x=>x.Key==401||x.Key==701),
 "actual nonempty2B8 map keeps directed original order and cross-group dedup; invalid group is not partially admitted");
var root=(Recovered_NpcFreshConstruction)pair.InspectOriginalSkill701().RootLifetime;int timer=0x14d8+0x278;
var treeBefore=root.CopyCurrentRange(timer,0x30);var skillBefore=pair.InspectOriginalSkill701();
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var result=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
var observation=pair.InspectOriginal701Cooldown()??throw new Exception("Actual cooldown continuation missing.");
var query=observation.Query??throw new Exception("Actual query missing.");
Check(result.BoundaryPc==0x5b920b&&!result.FullHeartbeatCompleted&&observation.FrameRead==279&&query.Supported&&query.Remaining==0&&
 query.RootChildHeaderMatches&&query.TimerLookups==1&&query.ComparedNodes==0&&query.GroupQueries is[{Supported:true,BoundaryPc:0x6c3f4e,NormalizedId:701,Value:0}],
 "same held root queries its constructed278 tree and owned2B8 absence before reaching5b920b target-admission boundary");
Check(observation.Steps.Take(6).Select(x=>x.SourcePc).SequenceEqual(new uint[]{0x5b915c,0x5b9170,0x5b9181,0x5b9195,0x5b91cc,0x5b91d8})&&
 observation.Steps.Skip(6).Select(x=>x.SourcePc).SequenceEqual(new uint[]{0x6b5459,0x6b5484,0x6b54b3,0x6b551c})&&
 treeBefore.SequenceEqual(root.CopyCurrentRange(timer,0x30))&&observation.RootQueueMatches&&observation.Before.Count==0&&observation.After.Count==0&&
 observation.Before.MutationVersion==observation.After.MutationVersion&&observation.Before.RawHeadIndex==observation.After.RawHeadIndex&&
 ReferenceEquals(skillBefore.Skill,pair.InspectOriginalSkill701().Skill)&&root.ReadKnownDword(0x140)==0,
 "repeated metadata reads and separate frame read preserve query order; no timer insertion, FIFO mutation, skill replacement or action");
using var cache=NewOwnedSkill701Cache.NewCreateUnpublished701Only();var absent=cache.NewQueryOriginal701CooldownGroup(701,0);cache.NewInitializeOriginal701CooldownGroups();
var zero=cache.NewQueryOriginal701CooldownGroup(701,0);var negative=cache.NewQueryOriginal701CooldownGroup(701,-1);var outside=cache.NewQueryOriginal701CooldownGroup(702,0);
var clone=cache.NewInspectOriginal701CooldownGroups()??throw new Exception("Copied group snapshot missing.");clone.Installed[0].Members[0]=701;bool twice=false;try{cache.NewInitializeOriginal701CooldownGroups();}catch(InvalidOperationException){twice=true;}
Check(!absent.Supported&&absent.Value is null&&zero is{Supported:true,Value:0,NormalizedId:701}&&negative is{Supported:true,BoundaryPc:0x6c3eb4,Value:0}&&
 !outside.Supported&&outside.Value is null&&twice&&cache.NewInspectOriginal701CooldownGroups()!.Installed.All(x=>!x.Members.Contains(701)),
 "uninitialized and outside-domain groups remain unsupported; explicit producer is one-shot and observations cannot mutate owned maps");
using var old=Make("68",85902);Enable(old);old.Continue(AcceptedCoreFrame.From(new(true,10),0));var oldResult=old.Continue(AcceptedCoreFrame.From(new(true,279),0));
pair.RetireUnpublishedSourcePlayer();pair.Continue(AcceptedCoreFrame.From(new(true,280),0));
Check(oldResult.BoundaryPc==0x5b9155&&old.InspectOriginal701Cooldown() is null&&old.InspectOriginal701CooldownGroups() is null&&
 ReferenceEquals(observation,pair.InspectOriginal701Cooldown())&&pair.InspectOriginal701HandlerRandom()!.Steps.Count(x=>x.Operation=="HandlerWrite")==15,
 "earlier capability keeps5b9155; target retirement cannot replay the stopped cooldown or regenerate handler effects");
cache.Dispose();bool dead=false;try{cache.NewQueryOriginal701CooldownGroup(701,0);}catch(ObjectDisposedException){dead=true;}
pair.Dispose();Check(dead&&!skillBefore.Skill!.IsAlive&&pair.InspectRelease().UnlinkedBeforePoolRelease,
 "cache release invalidates group queries and actual pair release unlinks before child and skill lifetime end");
Console.WriteLine($"PASS {checks} actual original701 cooldown checks; partial finite manager only; target admission/action/damage unsupported.");
