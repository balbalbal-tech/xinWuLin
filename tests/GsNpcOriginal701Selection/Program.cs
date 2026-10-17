using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-selection701","31",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);
var settings=NewOriginalNpcAiSettings.FromOriginal();
using var pair=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input,template,85201,620,1100,settings);
var random=NewOwnedNpcRand.NewUnpublishedSamples(int.MaxValue,123);
bool missingInstall=false;try{pair.NewEnableOriginal701Selection(random);}catch(InvalidOperationException){missingInstall=true;}
pair.NewInstallOriginalTemplate701();var installed=pair.InspectOriginalSkill701();
var skill=installed.Skill??throw new Exception("Actual installed borrowed KSkill missing.");
pair.NewEnableOriginal701Selection(random);
Check(missingInstall&&random.Inspect() is{Claimed:true,Released:false,Attempts:0}&&pair.InspectOriginal701Selection() is null,
 "explicit selection owns its random adaptation only after actual original701 installation and before the first tick");
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var acquired=pair.Inspect();
var result=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
var selected=pair.InspectOriginal701Selection()??throw new Exception("Actual selection observation missing.");
Check(result.BoundaryPc==0xe0a183&&selected is{SelectedSlot:0,SkillId:701,Level:2}&&selected.Draws.Length==1&&
 selected.Draws[0]==new NewOriginal701Draw(0x58b51b,0,int.MaxValue,100,47,100)&&random.Inspect().Attempts==1&&random.Inspect().Draws.SequenceEqual(new[]{int.MaxValue}),
 "original single-weight selector still consumes exactly one real draw, with original remainder and first-hit semantics");
Check(selected.Before==new NewCurrentNpcSkill701(0,0)&&selected.After==new NewCurrentNpcSkill701(701,2)&&selected.SetCurrentReturned==true&&
 selected.Writes.SequenceEqual(new[]{new NewNpcSkill701Write(0x5c11cd,0x1390,2,701),new NewNpcSkill701Write(0x5c11dd,0x1392,1,2)})&&pair.InspectOriginalSkill701().EffectiveLevel==255,
 "source setter reads effectiveFF as unsigned255 and writes actual current1390 short then1392 byte");
Check(selected is{Distance:20,Range:128,CacheLookups:2}&&ReferenceEquals(selected.Skill,skill)&&skill.IsAlive&&skill.NewCopyLuaQueryObservations().Length==7&&
 skill.NewTryReadKnownInt32(0x364,out int actualRange)&&actualRange==selected.Range,
 "actual positions and empty1928 modifier map preserve original-script range, with two same-object cache reuses and no Lua replay");
var held=pair.InspectExistingTarget();var chase=pair.InspectChaseSettings();
Check(held.TargetEFC==acquired.PlayerUid&&held.TargetF00==(uint)acquired.PlayerIndex&&held.AiStamp==acquired.AiStamp&&held.QueueCount==0&&
 held.SameFifo&&held.CurrentLinksMatch&&ReferenceEquals(held.SourceLifetime,installed.RootLifetime)&&chase is{LastAttackF1C:0,AttackDue:true,BoundaryPc:0xe0a183},
 "unrecovered admission stops before command3, retaining target, owner, FIFO and original attack stamp");
pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
Check(random.Inspect().Attempts==1&&random.Inspect().Draws.Length==1&&ReferenceEquals(pair.InspectOriginal701Selection(),selected),
 "subsequent blocked tick does not replay selection or consume another random sample");
using var missing=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId="32"},template,85202,620,1100,settings);
missing.NewInstallOriginalTemplate701();var noSamples=NewOwnedNpcRand.NewUnpublishedSamples();missing.NewEnableOriginal701Selection(noSamples);
missing.Continue(AcceptedCoreFrame.From(new(true,10),0));var stopped=missing.Continue(AcceptedCoreFrame.From(new(true,279),0));
var unavailable=missing.InspectOriginal701Selection();missing.Continue(AcceptedCoreFrame.From(new(true,279),0));
Check(stopped.BoundaryPc==0x58b51b&&unavailable is{SelectedSlot:-1,CacheLookups:0,Before:null,After:null}&&unavailable.Writes.Length==0&&
 noSamples.Inspect().Attempts==1&&noSamples.Inspect().Draws.Length==0,
 "unavailable random sample stops at the original call boundary without field mutation, cache lookup or retry draw");
using var old=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input with{CharacterId="33"},template,85203,620,1100,settings);
old.NewInstallOriginalTemplate701();old.Continue(AcceptedCoreFrame.From(new(true,10),0));var oldStop=old.Continue(AcceptedCoreFrame.From(new(true,279),0));
pair.Dispose();missing.Dispose();
Check(oldStop.BoundaryPc==0xe09e6f&&old.InspectOriginal701Selection() is null&&random.Inspect().Released&&noSamples.Inspect().Released&&!skill.IsAlive&&
 pair.InspectRelease() is{BothNodesDetached:true,PoolEmpty:true,Released:true},
 "unbound older capability stays at its prior boundary; owned random and borrowed cache release with the real region/root lifetime");
Console.WriteLine($"PASS {checks} actual original701 selection checks; NEW external-rand adapter, command3 remains unsupported.");
