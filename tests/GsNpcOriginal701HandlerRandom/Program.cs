using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-handler-random701","67",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);var settings=NewOriginalNpcAiSettings.FromOriginal();
NewMobileRuntimeRegistry.NativeTable5PairWorld Make(string id,uint uid)=>NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId=id},template,uid,620,1100,settings);
void Enable(NewMobileRuntimeRegistry.NativeTable5PairWorld p,NewOwnedNpcRand selection)
{p.NewInstallOriginalTemplate701();p.NewEnableOriginal701Selection(selection);p.NewEnableOriginal701CommandProduction();p.NewEnableOriginal701CommonCompletion();p.NewEnableOriginal701ConsumerPrefix();p.NewEnableOriginal701CurrentAdmission();p.NewEnableOriginal701TargetResolution();}
using var pair=Make("67",85801);var selection=NewOwnedNpcRand.NewUnpublishedSamples(23);var random=NewOwnedNpcHandlerRand.NewUnpublishedSamples(0x1f2);
bool early=false;try{pair.NewEnableOriginal701HandlerRandom(random);}catch(InvalidOperationException){early=true;}
Enable(pair,selection);pair.NewEnableOriginal701HandlerRandom(random);
var root=(Recovered_NpcFreshConstruction)pair.InspectOriginalSkill701().RootLifetime;
byte? B(Recovered_NpcFreshConstruction r,int at)=>r.CopyCurrentRange(at,1)[0].Value;
var oldS=Enumerable.Range(0,6).Select(i=>root.ReadKnownDword(0x1320+4*i)).ToArray();var oldRecords=root.CopyCurrentRange(0x13c4,0x79);
var oldAttributes=new[]{root.ReadKnownDword(0x1c0+4*0x97),root.ReadKnownDword(0x1c0+4*0x98)};
Check(early&&random.Inspect().Claimed&&random.Inspect().Seeds.Length==0&&random.Inspect().DrawAttempts==0&&pair.InspectOriginal701HandlerRandom() is null,
 "explicit fresh target capability claims a separate idle handler random owner");
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var result=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
var handler=pair.InspectOriginal701HandlerRandom()??throw new Exception("Actual handler prefix missing.");var target=pair.InspectOriginal701TargetResolution()??throw new Exception("Actual target missing.");var rng=random.Inspect();
Check(result.BoundaryPc==0x5b9155&&!result.FullHeartbeatCompleted&&handler.FrameRead==279&&handler.RawSample==0x1f2&&handler.SignedLowByte==-14&&
 rng.Seeds.SequenceEqual(new uint[]{279})&&rng.DrawAttempts==1&&rng.Draws.SequenceEqual(new[]{0x1f2})&&selection.Inspect().Attempts==1,
 "same actual invocation reads its independent accepted frame then seeds once and draws once before5b9155");
var writes=handler.Steps.Where(x=>x.Operation=="HandlerWrite").ToArray();var offsets=new[]{0x1440,0x1441,0x1442,0x13c4}.Concat(Enumerable.Range(0,10).Select(i=>0x13c4+0xc+12*i)).Append(0x13a0).ToArray();
Check(handler.Steps.Take(4).Select(x=>x.SourcePc).SequenceEqual(new uint[]{0x5b8fc0,0x5b8fc7,0x5b8fcc,0x5b8fd1})&&
 writes.Length==15&&writes.Select(x=>x.Offset).SequenceEqual(offsets)&&writes.All(x=>x.Width==1)&&
 writes.Take(4).Select(x=>x.SourcePc).SequenceEqual(new uint[]{0x5d7630,0x5d75bd,0x5d75c7,0x5d6f12})&&
 writes.Skip(4).Take(10).All(x=>x.SourcePc==0x5d6f35)&&writes[^1].SourcePc==0x5b910b,
 "original frame-seed-draw-lowbyte order precedes fifteen nested scalar writes in exact type0 cleanup order");
var cleared=new HashSet<int>(new[]{0x13c4}.Concat(Enumerable.Range(0,10).Select(i=>0x13c4+0xc+12*i)));
Check(B(root,0x1440)==0xf2&&B(root,0x1441)==1&&B(root,0x1442)==1&&B(root,0x1443)==unchecked((byte)root.CurrentIdentityAt08)&&
 B(root,0x13a0)==0&&cleared.All(x=>B(root,x)==0)&&oldRecords.Where(x=>!cleared.Contains(x.Offset)).All(x=>root.CopyCurrentRange(x.Offset,1)[0]==x),
 "actual low-byte truncation changes1440 while1443 remains UID-derived; clear only source header and ten record flags");
Check(handler.RootQueueMatches&&handler.Before.Count==0&&handler.After.Count==0&&handler.Before.RawHeadIndex==handler.After.RawHeadIndex&&
 handler.Before.MutationVersion==handler.After.MutationVersion&&handler.Before.MutationVersion==target.After.MutationVersion&&
 root.ReadKnownDword(0x140)==0&&Enumerable.Range(0,6).All(i=>root.ReadKnownDword(0x1320+4*i)==oldS[i])&&
 root.ReadKnownDword(0x1c0+4*0x97)==oldAttributes[0]&&root.ReadKnownDword(0x1c0+4*0x98)==oldAttributes[1]&&target.Skill.NewCopyLuaQueryObservations().Length==7,
 "empty consumed FIFO, action, S, skipped97/98 and same loaded skill remain unchanged");
using var missing=Make("68",85802);var absent=NewOwnedNpcHandlerRand.NewUnpublishedSamples();Enable(missing,NewOwnedNpcRand.NewUnpublishedSamples(7));missing.NewEnableOriginal701HandlerRandom(absent);
var mr=(Recovered_NpcFreshConstruction)missing.InspectOriginalSkill701().RootLifetime;var beforeRecords=mr.CopyCurrentRange(0x13c4,0x79);
missing.Continue(AcceptedCoreFrame.From(new(true,10),0));var stopped=missing.Continue(AcceptedCoreFrame.From(new(true,279),0));var absentObservation=missing.InspectOriginal701HandlerRandom()??throw new Exception("Actual unsupported draw missing.");missing.Continue(AcceptedCoreFrame.From(new(true,280),0));
Check(stopped.BoundaryPc==0x5b8fcc&&absentObservation.RawSample is null&&absentObservation.Steps.Count(x=>x.Operation=="HandlerWrite")==0&&
 absent.Inspect().Seeds.SequenceEqual(new uint[]{279})&&absent.Inspect().DrawAttempts==1&&absent.Inspect().Draws.Length==0&&
 ReferenceEquals(missing.InspectOriginal701HandlerRandom(),absentObservation)&&B(mr,0x1440)==unchecked((byte)mr.CurrentIdentityAt08)&&
 mr.CopyCurrentRange(0x13c4,0x79).SequenceEqual(beforeRecords)&&absentObservation.After.Count==0,
 "missing sample stops at actual draw boundary after one seed without inferred cleanup, rollback, requeue or replay");
using var old=Make("69",85803);Enable(old,NewOwnedNpcRand.NewUnpublishedSamples(7));bool exclusive=false;try{old.NewEnableOriginal701HandlerRandom(random);}catch(InvalidOperationException){exclusive=true;}
old.Continue(AcceptedCoreFrame.From(new(true,10),0));var oldStop=old.Continue(AcceptedCoreFrame.From(new(true,279),0));
using var modern=Make("70",85804);Enable(modern,NewOwnedNpcRand.NewUnpublishedSamples(7));var modernRandom=NewOwnedNpcHandlerRand.NewSystemRandomAdaptation();modern.NewEnableOriginal701HandlerRandom(modernRandom);
modern.Continue(AcceptedCoreFrame.From(new(true,10),0));var modernStop=modern.Continue(AcceptedCoreFrame.From(new(true,279),0));var modernRead=modernRandom.Inspect();
Check(exclusive&&oldStop.BoundaryPc==0x5b8fb6&&old.InspectOriginal701HandlerRandom() is null&&modernStop.BoundaryPc==0x5b9155&&
 modernRead.Seeds.SequenceEqual(new uint[]{279})&&modernRead.DrawAttempts==1&&modernRead.Draws.Length==1&&modernRead.Draws[0]>=0,
 "claimed adapter cannot cross owners; earlier capability keeps its boundary and explicit modern seed adaptation executes one draw");
pair.RetireUnpublishedSourcePlayer();pair.Continue(AcceptedCoreFrame.From(new(true,280),0));pair.Dispose();missing.Dispose();modern.Dispose();
Check(random.Inspect().Released&&absent.Inspect().Released&&modernRandom.Inspect().Released&&random.Inspect().DrawAttempts==1&&!target.Skill.IsAlive&&pair.InspectRelease().UnlinkedBeforePoolRelease,
 "stopped handler does not reseed after target exit; disposal releases both random and skill owners after unlink");
Console.WriteLine($"PASS {checks} actual original701 handler-random checks; metadata/action/damage suffix remains unsupported.");
