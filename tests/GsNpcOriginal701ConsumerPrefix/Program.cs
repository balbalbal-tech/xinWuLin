using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-consumer701","61",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);var settings=NewOriginalNpcAiSettings.FromOriginal();
using var pair=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input,template,85501,620,1100,settings);
bool refused=false;try{pair.NewEnableOriginal701ConsumerPrefix();}catch(InvalidOperationException){refused=true;}
pair.NewInstallOriginalTemplate701();var random=NewOwnedNpcRand.NewUnpublishedSamples(19);pair.NewEnableOriginal701Selection(random);pair.NewEnableOriginal701CommandProduction();pair.NewEnableOriginal701CommonCompletion();pair.NewEnableOriginal701ConsumerPrefix();
var installed=pair.InspectOriginalSkill701();var root=(Recovered_NpcFreshConstruction)installed.RootLifetime;var skill=installed.Skill??throw new Exception("Actual skill missing.");
Recovered_NpcCurrentByte B(int at)=>root.CopyCurrentRange(at,1)[0];
var oldS=Enumerable.Range(0,6).Select(i=>root.ReadKnownDword(0x1320+i*4)).ToArray();
Check(refused&&pair.InspectOriginal701Consumer() is null,"consumer binds explicitly to installed701 and common completion before the first tick");
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var result=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
var consumer=pair.InspectOriginal701Consumer()??throw new Exception("Actual consumer missing.");var command=pair.InspectOriginal701Command()??throw new Exception("Actual command missing.");
var raw=command.Command??throw new Exception("Produced raw command missing.");
Check(result.BoundaryPc==0x5b88c4&&!result.FullHeartbeatCompleted&&consumer.ReadinessReturned&&consumer.Popped&&consumer.HeaderSelector26==0&&consumer.PlayerNull==true,
 "actual original action0 readiness reaches command3 handler and stops at5bfcb6 admission call");
uint[] copies={0x5af42c,0x5af437,0x5af442,0x5af456,0x5af46a,0x5af478,0x5af486,0x5ae455};
var actual=consumer.Steps.Where(s=>s.Operation is "CurrentQwordCopy" or "Pop" or "DequeuedQwordCopy" or "Write").Select(s=>s.SourcePc).ToArray();
Check(actual.SequenceEqual(copies)&&consumer.Steps.Any(s=>s is{SourcePc:0x5aed18,Bits:0x5af2e1})&&consumer.Steps.Any(s=>s is{SourcePc:0x5ae4b6,Bits:0x5ae4e0}),
 "original current qword copies, pop, dequeued copies and158 clear preserve source order and both jump-table targets");
uint[] words={unchecked((uint)raw.KindAt0x00),unchecked((uint)raw.OperandAt0x04),unchecked((uint)raw.OperandAt0x08),unchecked((uint)raw.OperandAt0x0c),unchecked((uint)raw.OperandAt0x10),unchecked((uint)raw.OperandAt0x14)};
Check(Enumerable.Range(0,6).All(i=>root.ReadKnownDword(0x12f0+i*4)==words[i]&&root.ReadKnownDword(0x1308+i*4)==words[i])&&
 Enumerable.Range(0,6).All(i=>root.ReadKnownDword(0x1320+i*4)==oldS[i])&&B(0x158).IsKnown&&B(0x158).Value==0,
 "real held current and dequeued views contain exact command while successful record and action installation remain unchanged");
Check(consumer.RootQueueMatches&&consumer.Before.Count==1&&consumer.After.Count==0&&consumer.After.MutationVersion==consumer.Before.MutationVersion+1&&
 consumer.After.RawHeadIndex==(consumer.Before.RawHeadIndex+1)%5&&root.ReadKnownDword(0x144c)==0&&root.ReadKnownDword(0x1450)==uint.MaxValue&&B(0x14c4).Value==0&&B(0x14c5).Value==1,
 "actual FIFO pop clears only old head kind, retains operands and advances count/head/version exactly once");
Check(consumer.CacheLookups==1&&ReferenceEquals(consumer.Skill,skill)&&skill.NewCopyLuaQueryObservations().Length==7&&random.Inspect().Attempts==1&&
 B(0x1388).Value==0&&B(0x1389).Value==0&&B(0x138a).Value==0&&root.ReadKnownDword(0x140)==0&&root.ReadKnownDword(0x18d8)==279&&root.ReadKnownDword(0xef8)==279,
 "readiness reuses actual loaded KSkill with no Lua replay or extra draw and leaves current skill/action uninstalled");
var release=pair.RetireUnpublishedSourcePlayer();pair.Continue(AcceptedCoreFrame.From(new(true,280),0));
Check(release.UnlinkedBeforeRetirement&&ReferenceEquals(pair.InspectOriginal701Consumer(),consumer)&&pair.InspectExistingTarget().QueueCount==0&&random.Inspect().Attempts==1,
 "explicit stopped consumer cannot replay after actual target unlink or consume another command");
using var old=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId="62"},template,85502,620,1100,settings);
old.NewInstallOriginalTemplate701();old.NewEnableOriginal701Selection(NewOwnedNpcRand.NewUnpublishedSamples(7));old.NewEnableOriginal701CommandProduction();old.NewEnableOriginal701CommonCompletion();old.Continue(AcceptedCoreFrame.From(new(true,10),0));var oldStop=old.Continue(AcceptedCoreFrame.From(new(true,279),0));
pair.Dispose();bool invalid=false;try{root.ReadKnownDword(0x12f0);}catch(ObjectDisposedException){invalid=true;}
Check(oldStop.BoundaryPc==0x5aaa6a&&old.InspectOriginal701Consumer() is null&&old.InspectExistingTarget().QueueCount==1&&invalid&&!skill.IsAlive&&pair.InspectRelease().UnlinkedBeforePoolRelease,
 "older common capability keeps pending FIFO; actual release invalidates consumer root and borrowed skill");
Console.WriteLine($"PASS {checks} actual original701 consumer-prefix checks; skill admission, attack and damage remain unsupported.");
