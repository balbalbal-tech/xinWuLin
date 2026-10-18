using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-current-admission701","63",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);var settings=NewOriginalNpcAiSettings.FromOriginal();
using var pair=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input,template,85601,620,1100,settings);
bool refused=false;try{pair.NewEnableOriginal701CurrentAdmission();}catch(InvalidOperationException){refused=true;}
pair.NewInstallOriginalTemplate701();var random=NewOwnedNpcRand.NewUnpublishedSamples(23);pair.NewEnableOriginal701Selection(random);pair.NewEnableOriginal701CommandProduction();pair.NewEnableOriginal701CommonCompletion();pair.NewEnableOriginal701ConsumerPrefix();pair.NewEnableOriginal701CurrentAdmission();
var installed=pair.InspectOriginalSkill701();var root=(Recovered_NpcFreshConstruction)installed.RootLifetime;var skill=installed.Skill??throw new Exception("Actual skill missing.");
Recovered_NpcCurrentByte B(Recovered_NpcFreshConstruction r,int at)=>r.CopyCurrentRange(at,1)[0];
var oldS=Enumerable.Range(0,6).Select(i=>root.ReadKnownDword(0x1320+4*i)).ToArray();
Check(refused&&pair.InspectOriginal701CurrentAdmission() is null&&B(root,0x14d8+4).Value==0&&B(root,0x14d8+5).Value==0&&installed.SlotId==701&&installed.EffectiveLevel==255,
 "current admission requires the explicit consumer; actual default child field stays distinct from installed701 slot");
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var result=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
var admitted=pair.InspectOriginal701CurrentAdmission()??throw new Exception("Actual admission missing.");var consumer=pair.InspectOriginal701Consumer()??throw new Exception("Actual consumer missing.");
Check(result.BoundaryPc==0x5b8ab3&&!result.FullHeartbeatCompleted&&admitted.SourceReturnValue==1&&admitted.SkillId==701&&admitted.Level==2&&admitted.MetadataType==0&&admitted.EffectiveLevel==255&&admitted.DefaultSkill==0,
 "real popped command enters5bfcb6 and reaches exact handler cache-return boundary after original admission1");
var writes=admitted.Steps.Where(s=>s.Operation=="AdmissionWrite").ToArray();
Check(writes.Select(x=>x.SourcePc).SequenceEqual(new uint[]{0x5bfcde,0x5bfcee,0x5c0f66,0x5c0f7c})&&
 writes.Select(x=>x.Offset).SequenceEqual(new[]{0x1394,0x1396,0x1388,0x138a})&&writes.Select(x=>x.Width).SequenceEqual(new[]{2,1,2,1})&&
 admitted.Steps[0]==writes[0]&&admitted.Steps[1]==writes[1]&&admitted.Steps[2].SourcePc==0x5bfd12&&
 admitted.Steps.Any(x=>x.SourcePc==0x5c0faa&&x.Bits==1)&&admitted.Steps.Any(x=>x.SourcePc==0x5b88c9&&x.Bits==1),
 "original reset, metadata read, current-skill writes and true return preserve exact source order and widths");
var attributes=admitted.Steps.Where(x=>x.SourcePc is 0x5c009c or 0x5c00c2).ToArray();
var expected=Enumerable.Range(0,4).SelectMany(i=>new[]{0x1c0+4*(0x145+i),0x1c0+4*(0x149+i)}).ToArray();
Check(attributes.Select(x=>x.Offset).SequenceEqual(expected)&&attributes.All(x=>x.Bits==0)&&admitted.Accumulation177==0&&
 admitted.Steps.Any(x=>x.SourcePc==0x5c0147&&x.Offset==0x14d8+4&&x.Width==2&&x.Bits==0)&&
 admitted.Steps.Where(x=>x.SourcePc is 0x5b8a37 or 0x5b8a4c or 0x5b8a63 or 0x5b8a74).Select(x=>x.Offset).SequenceEqual(new[]{0x1388,0x138a,0x138a,0x1388}),
 "source replacement/default/accumulation fields are actually read and repeated manager operands preserve source order");
Check(B(root,0x1388).Value==0xbd&&B(root,0x1389).Value==2&&B(root,0x138a).Value==2&&
 B(root,0x1394).Value==0&&B(root,0x1395).Value==0&&B(root,0x1396).Value==0&&
 B(root,0x1390).Value==0xbd&&B(root,0x1391).Value==2&&B(root,0x1392).Value==2&&
 root.ReadKnownDword(0x140)==0&&Enumerable.Range(0,6).All(i=>root.ReadKnownDword(0x1320+4*i)==oldS[i]),
 "real current1388/138A installs701/L2 while selected1390/1392, action and successful record remain separate");
Check(admitted.RootQueueMatches&&admitted.Before.Count==0&&admitted.After.Count==0&&admitted.Before.MutationVersion==admitted.After.MutationVersion&&
 admitted.Before.MutationVersion==consumer.After.MutationVersion&&admitted.After.RawHeadIndex==consumer.After.RawHeadIndex&&
 admitted.CacheLookups==1&&ReferenceEquals(admitted.Skill,skill)&&ReferenceEquals(consumer.Skill,skill)&&skill.NewCopyLuaQueryObservations().Length==7&&random.Inspect().Attempts==1,
 "admission never requeues or repops and reuses the same owned cache without Lua replay or extra random draw");
var release=pair.RetireUnpublishedSourcePlayer();pair.Continue(AcceptedCoreFrame.From(new(true,280),0));
Check(release.UnlinkedBeforeRetirement&&ReferenceEquals(pair.InspectOriginal701CurrentAdmission(),admitted)&&pair.InspectExistingTarget().QueueCount==0&&random.Inspect().Attempts==1,
 "unsupported target/action suffix remains stopped after real target unlink without repeating admitted writes");
using var old=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId="64"},template,85602,620,1100,settings);
old.NewInstallOriginalTemplate701();old.NewEnableOriginal701Selection(NewOwnedNpcRand.NewUnpublishedSamples(7));old.NewEnableOriginal701CommandProduction();old.NewEnableOriginal701CommonCompletion();old.NewEnableOriginal701ConsumerPrefix();old.Continue(AcceptedCoreFrame.From(new(true,10),0));var oldStop=old.Continue(AcceptedCoreFrame.From(new(true,279),0));
var oldRoot=(Recovered_NpcFreshConstruction)old.InspectOriginalSkill701().RootLifetime;
pair.Dispose();bool invalid=false;try{root.ReadKnownDword(0x12f0);}catch(ObjectDisposedException){invalid=true;}
Check(oldStop.BoundaryPc==0x5b88c4&&old.InspectOriginal701CurrentAdmission() is null&&B(oldRoot,0x1388).Value==0&&
 invalid&&!skill.IsAlive&&pair.InspectRelease().UnlinkedBeforePoolRelease,
 "previous consumer capability keeps its admission boundary; actual disposal invalidates admitted root/cache after unlink");
Console.WriteLine($"PASS {checks} actual original701 current-admission checks; target/action installation and damage remain unsupported.");
