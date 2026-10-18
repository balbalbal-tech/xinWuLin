using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-target701","65",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);var settings=NewOriginalNpcAiSettings.FromOriginal();
using var pair=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input,template,85701,620,1100,settings);
bool early=false;try{pair.NewEnableOriginal701TargetResolution();}catch(InvalidOperationException){early=true;}
var random=NewOwnedNpcRand.NewUnpublishedSamples(23);
void Enable(NewMobileRuntimeRegistry.NativeTable5PairWorld p,NewOwnedNpcRand rng)
{p.NewInstallOriginalTemplate701();p.NewEnableOriginal701Selection(rng);p.NewEnableOriginal701CommandProduction();p.NewEnableOriginal701CommonCompletion();p.NewEnableOriginal701ConsumerPrefix();p.NewEnableOriginal701CurrentAdmission();}
Enable(pair,random);pair.NewEnableOriginal701TargetResolution();
var root=(Recovered_NpcFreshConstruction)pair.InspectOriginalSkill701().RootLifetime;
byte? B(Recovered_NpcFreshConstruction r,int at)=>r.CopyCurrentRange(at,1)[0].Value;
var oldS=Enumerable.Range(0,6).Select(i=>root.ReadKnownDword(0x1320+4*i)).ToArray();
var oldStamp=root.CopyCurrentRange(0x18dc,4);
Check(early&&pair.InspectOriginal701TargetResolution() is null&&B(root,0x1441)==0,
 "target capability requires fresh admission and reads actual source-produced initialization byte0");
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var result=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
var target=pair.InspectOriginal701TargetResolution()??throw new Exception("Actual target prefix missing.");
var lookup=target.Lookup??throw new Exception("Actual resolver missing.");
var admitted=pair.InspectOriginal701CurrentAdmission()??throw new Exception("Actual admission missing.");
var resolved=lookup.TargetRootLifetime as Recovered_NpcFreshConstruction??throw new Exception("Actual target root missing.");
Check(result.BoundaryPc==0x5b8fb6&&!result.FullHeartbeatCompleted&&target.SourceReturnValue is null&&lookup.Supported&&lookup.ReturnedIndex>0&&
 lookup.CommandUid==root.ReadKnownDword(0x12f8)&&resolved.CurrentIdentityAt08==lookup.CommandUid&&resolved.CurrentIndexAt0c==lookup.ReturnedIndex&&resolved.CurrentKindAt15c==5&&
 lookup.TargetPlayerLifetime is not null&&lookup.PlayerPoolIndex==1,
 "same real heartbeat resolves current C UID through native NPC and Player ownership and stops before second frame/random entry");
var inputSteps=lookup.Steps.Take(4).ToArray();
Check(inputSteps.Select(x=>x.Offset).SequenceEqual(new[]{0x12f4,0x12f8,0x7c,0x74})&&inputSteps[0].Bits==uint.MaxValue&&
 lookup.Steps.Count(x=>x.Operation=="NormalChainFirst")==1&&lookup.Steps.Count(x=>x.Operation=="NormalChainNext")==1&&
 lookup.Steps.Count(x=>x.Operation=="ExactNpcPool")==2&&lookup.Steps.Any(x=>x.SourcePc==0x5b8b55&&x.Bits is null)&&
 lookup.Steps.Any(x=>x.SourcePc==0x4b9f14&&x.Offset==0x13c&&x.Bits==1)&&lookup.Steps.Any(x=>x.SourcePc==0x5b8bc8&&x.Bits>0),
 "original operand order, real First/Next node18 identity, positive index relookup and target13C Player lookup are observed");
var writes=target.Steps.Where(x=>x.Operation=="TargetWrite").ToArray();byte uidLow=unchecked((byte)root.CurrentIdentityAt08);
Check(writes.Select(x=>x.SourcePc).SequenceEqual(new uint[]{0x5d76b1,0x5d7630,0x5d75bd,0x5d75c7,0x5b8c64})&&
 writes.Select(x=>x.Offset).SequenceEqual(new[]{0x13c0,0x1440,0x1441,0x1442,0x1443})&&writes.All(x=>x.Width==1)&&
 B(root,0x13c0)==0&&B(root,0x1440)==uidLow&&B(root,0x1441)==1&&B(root,0x1442)==1&&B(root,0x1443)==uidLow&&
 target.Steps.Where(x=>x.SourcePc is 0x5b8c35 or 0x5b8c58).Count()==2,
 "13C0 reset then actual UID-derived four byte writes preserve nested source order and repeated UID reads");
Check(target.SkillType==0&&ReferenceEquals(target.Skill,admitted.Skill)&&target.Skill.NewCopyLuaQueryObservations().Length==7&&random.Inspect().Attempts==1&&
 target.Before.Count==0&&target.After.Count==0&&target.Before.MutationVersion==target.After.MutationVersion&&target.Before.MutationVersion==admitted.After.MutationVersion&&
 target.Before.RawHeadIndex==target.After.RawHeadIndex&&target.RootQueueMatches&&root.ReadKnownDword(0x140)==0&&
 Enumerable.Range(0,6).All(i=>root.ReadKnownDword(0x1320+4*i)==oldS[i])&&root.CopyCurrentRange(0x18dc,4).SequenceEqual(oldStamp)&&
 target.Steps.Any(x=>x.SourcePc==0x5b8c8a&&x.Offset==0x18&&x.Bits==0)&&!target.Steps.Any(x=>x.SourcePc>=0x5b8fb6&&x.SourcePc<=0x5b8fe5),
 "same borrowed KSkill selector4 and empty consumed FIFO remain intact; no second frame/random, action, S or type8 stamp is claimed");
using var lost=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId="66"},template,85702,620,1100,settings);
Enable(lost,NewOwnedNpcRand.NewUnpublishedSamples(7));lost.Continue(AcceptedCoreFrame.From(new(true,10),0));var oldStop=lost.Continue(AcceptedCoreFrame.From(new(true,279),0));
var oldRoot=(Recovered_NpcFreshConstruction)lost.InspectOriginalSkill701().RootLifetime;
var live=lost.InspectCurrentOriginal701TargetLookup();var retirement=lost.RetireUnpublishedSourcePlayer();
var before=oldRoot.CopyCurrentRange(0x12f0,0x160);var missing=lost.InspectCurrentOriginal701TargetLookup();
Check(oldStop.BoundaryPc==0x5b8ab3&&lost.InspectOriginal701TargetResolution() is null&&live.ReturnedIndex>0&&
 retirement.UnlinkedBeforeRetirement&&retirement.PoolSlotIsEmpty&&retirement.NoNodeLinks&&missing.Supported&&missing.ReturnedIndex==0&&
 missing.CommandUid==retirement.Uid&&missing.BoundaryPc==0x5b8b35&&missing.CallerRejectionReturn==0&&missing.TargetWasRetired&&
 missing.Steps.Count(x=>x.Operation=="Kind4ChainFirst")==1&&missing.Steps.Where(x=>x.Operation=="NeighborRead").Select(x=>x.Offset).SequenceEqual(Enumerable.Range(0,8).Select(i=>0x128+4*i))&&
 missing.Steps.Where(x=>x.Operation=="NeighborRead").All(x=>x.Bits==uint.MaxValue)&&oldRoot.CopyCurrentRange(0x12f0,0x160).SequenceEqual(before),
 "real unlink makes shared read-only current UID resolver return0 with original caller rejection mapping; blocked handler is not resumed");
var release=pair.RetireUnpublishedSourcePlayer();pair.Continue(AcceptedCoreFrame.From(new(true,280),0));
Check(release.UnlinkedBeforeRetirement&&ReferenceEquals(pair.InspectOriginal701TargetResolution(),target)&&random.Inspect().Attempts==1&&B(root,0x1441)==1,
 "actual target exit after stopped suffix cannot replay initialization or advance second random draw");
pair.Dispose();bool invalid=false;try{pair.InspectCurrentOriginal701TargetLookup();}catch(ObjectDisposedException){invalid=true;}
Check(invalid&&!target.Skill.IsAlive&&pair.InspectRelease().UnlinkedBeforePoolRelease,
 "owner disposal unlinks before pool release and invalidates diagnostic and borrowed skill lifetimes");
Console.WriteLine($"PASS {checks} actual original701 target-resolution checks; random/action/damage suffix remains unsupported.");
