using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.ActiveAiOwnership;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-common701","51",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);var settings=NewOriginalNpcAiSettings.FromOriginal();
using var pair=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input,template,85401,620,1100,settings);
bool refused=false;try{pair.NewEnableOriginal701CommonCompletion();}catch(InvalidOperationException){refused=true;}
pair.NewInstallOriginalTemplate701();var random=NewOwnedNpcRand.NewUnpublishedSamples(19);pair.NewEnableOriginal701Selection(random);pair.NewEnableOriginal701CommandProduction();pair.NewEnableOriginal701CommonCompletion();
var installed=pair.InspectOriginalSkill701();var root=(Recovered_NpcFreshConstruction)installed.RootLifetime;var skill=installed.Skill??throw new Exception("Actual skill missing.");
Check(refused&&pair.InspectOriginal701CommonReturn() is null,"common completion binds only after the actual original command producer before first tick");
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var acquisition=pair.Inspect();
var result=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
var complete=pair.InspectOriginal701CommonReturn()??throw new Exception("Actual common return missing.");
var produced=pair.InspectOriginal701Command()??throw new Exception("Actual source command missing.");
var prefix=result.Prefix??throw new Exception("Actual heartbeat prefix missing.");
int returned=prefix.PrefixTrace.ToList().FindIndex(x=>x.PC==0xe09b32&&x.Operation=="CommonLoopReturned1");
int timer=prefix.PrefixTrace.ToList().FindIndex(x=>x.PC==0x58b432&&x.Operation=="Write");
int consumer=prefix.PrefixTrace.ToList().FindIndex(x=>x.PC==0x5aaa6a&&x.Operation=="ReachedCommand");
Check(result.BoundaryPc==0x5aaa6a&&!result.FullHeartbeatCompleted&&prefix.Command is null&&complete is{SourceReturnPc:0xe09b32,SourceReturnValue:1,ConsumerStopped:true}&&returned>=0&&timer>returned&&consumer>timer,
 "actual common loop returns1, then caller writes timer and reaches the real command boundary without consuming command3");
var expected=new[]{new AiCommonFieldWrite(0xe09512,0xf68,0),new AiCommonFieldWrite(0xe0952a,0xf20,279),new AiCommonFieldWrite(0xe0953e,0xf1c,279),new AiCommonFieldWrite(0xe09552,0xf60,279)};
Check(complete.Writes.SequenceEqual(expected)&&complete.GlobalFrameReads.SequenceEqual(new uint[]{279,279,279})&&
 root.ReadKnownDword(0xf68)==0&&root.ReadKnownDword(0xf20)==279&&root.ReadKnownDword(0xf1c)==279&&root.ReadKnownDword(0xf60)==279&&acquisition.AcquireFrameF20==10,
 "four original caller writes preserve order and three separate accepted global-frame reads on the real root");
Check(complete.SameRootAndQueue&&complete.Queue.Count==1&&complete.Queue.MutationVersion==produced.After.MutationVersion&&complete.Queue.Pending[0]==produced.Command&&
 pair.InspectExistingTarget() is{QueueCount:1,SameFifo:true,CurrentLinksMatch:true}&&ReferenceEquals(pair.InspectExistingTarget().SourceLifetime,installed.RootLifetime),
 "common return keeps the exact produced command, FIFO mutation version and held source ownership");
Check(produced.FrameReads.SequenceEqual(new uint[]{279,279})&&root.ReadKnownDword(0x18d8)==279&&root.ReadKnownDword(0x18e4)==279&&
 root.ReadKnownDword(0xef8)==279&&pair.Inspect().CurrentViewEFC==acquisition.PlayerUid&&pair.Inspect().HeldViewEFC==acquisition.PlayerUid,
 "queued suffix precedes common return and original timer stamp, with target views still agreeing");
pair.Continue(AcceptedCoreFrame.From(new(true,280),0));
Check(ReferenceEquals(pair.InspectOriginal701CommonReturn(),complete)&&pair.InspectExistingTarget().QueueCount==1&&random.Inspect().Attempts==1&&skill.NewCopyLuaQueryObservations().Length==7,
 "explicit consumer boundary retains the pending command without repeat draw, cache load or caller stamps");
using var lost=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId="52"},template,85402,620,1100,settings);
lost.NewInstallOriginalTemplate701();var lostRandom=NewOwnedNpcRand.NewUnpublishedSamples(8);lost.NewEnableOriginal701Selection(lostRandom);lost.NewEnableOriginal701CommandProduction();lost.NewEnableOriginal701CommonCompletion();
lost.Continue(AcceptedCoreFrame.From(new(true,10),0));var retired=lost.RetireUnpublishedSourcePlayer();lost.Continue(AcceptedCoreFrame.From(new(true,279),0));
Check(retired.UnlinkedBeforeRetirement&&lost.InspectExistingTarget() is{TargetEFC:0,TargetF00:0,FlagF24:1,FieldF5C:0,QueueCount:0,PlayerRetired:true}&&
 lost.InspectOriginal701CommonReturn() is null&&lost.InspectOriginal701Command() is null&&lostRandom.Inspect().Attempts==0,
 "real target unlink before selection follows original target-clear branch and never creates a command or success-return writes");
using var old=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId="53"},template,85403,620,1100,settings);
old.NewInstallOriginalTemplate701();old.NewEnableOriginal701Selection(NewOwnedNpcRand.NewUnpublishedSamples(7));old.NewEnableOriginal701CommandProduction();old.Continue(AcceptedCoreFrame.From(new(true,10),0));
var oldStop=old.Continue(AcceptedCoreFrame.From(new(true,279),0));pair.Dispose();bool invalid=false;try{root.ReadKnownDword(0xf1c);}catch(ObjectDisposedException){invalid=true;}
Check(oldStop.BoundaryPc==0xe0a2c9&&old.InspectOriginal701CommonReturn() is null&&old.InspectExistingTarget() is{QueueCount:1,AiStamp:10}&&invalid&&!skill.IsAlive&&pair.InspectRelease().UnlinkedBeforePoolRelease,
 "older command-only capability retains its boundary; completed source owner still unlinks before release");
Console.WriteLine($"PASS {checks} actual original701 common-return checks; command3 consumer and damage remain unsupported.");
