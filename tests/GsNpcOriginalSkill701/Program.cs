using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("Exact navigation resource path required.");
int checks=0;void Check(bool yes,string text){if(!yes)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
var nav=MetricNavigation.Load(args[0],MobileMapDefinition.Resolve(8));
var input=new NewMobileAdmissionInput("native-skill701","21",1,"unpublished",1,100,100,600L*65536,1100L*65536);
var template=NewSourceTable5TemplateCapability.FromOriginal(OriginalTable5Human.Dipi);
Check(Enum.GetValues<OriginalTable5Human>().All(h=>{
 var a=NewSourceTable5TemplateCapability.FromOriginal(h).CopyOriginalSkillSlots();return a.Length==4&&a[0]==new OriginalTable5SkillSlot(701,2,100)&&a.Skip(1).All(x=>x==default);
}),"all three exact original rows produce four template tuples, with only first701/L2/100");
using var pair=NewMobileRuntimeRegistry.NewCreateNativeTable5PairWithOriginalSettings(nav,input,template,85101,620,1100,NewOriginalNpcAiSettings.FromOriginal());
var before=pair.InspectOriginalSkill701();var identities=pair.Inspect();
Check(before is{MapCount:0,MapSlot:0,IndexCount:0,Skill:null,RootMapReferencesMatch:true}&&before.AiIds.All(x=>x==-1)&&before.AiLevels.All(x=>x is null)&&before.AiWeights.All(x=>x==0),
 "actual fresh child has empty map and index, with source-unknown AI levels preserved");
Check(pair.NewInstallOriginalTemplate701()==NewNpcSkill701InstallDisposition.Installed,"actual held cache load and original first NPC installation complete");
var installed=pair.InspectOriginalSkill701();var skill=installed.Skill??throw new Exception("Actual borrowed skill missing.");
Check(installed is{MapCount:1,MapSlot:1,IndexCount:1,SlotId:701,BaseLevel:2,EffectiveLevel:255,SlotFlag:1,RootMapReferencesMatch:true}&&
 installed.ChildOwnerIndex==identities.SourceIndex&&ReferenceEquals(before.RootLifetime,installed.RootLifetime)&&installed.MapEntryLifetime is not null&&
 installed.AiIds.SequenceEqual(new int?[]{701,0,0,0})&&installed.AiLevels.SequenceEqual(new int?[]{2,0,0,0})&&installed.AiWeights.SequenceEqual(new int?[]{100,0,0,0})&&
 skill.IsAlive&&skill.NewTryReadKnownInt32(0x98+2*0x160,out int loaded)&&loaded==1,
 "same root map and slot hold effectiveFF while AI F3C remains source L2, backed by actual loaded KSkill");
uint[] expected={0x4fc5b7,0x6b34a2,0x6b34c2,0x6b34e1,0xf6121f,0x6b590e,0x5adce6,0x5add11,0x5add3a,
 0x5adc38,0x5adc51,0x5adc6a,0x5adc38,0x5adc51,0x5adc6a,0x5adc38,0x5adc51,0x5adc6a};
var root=(Recovered_NpcFreshConstruction)installed.RootLifetime;var bytes=root.CopyCurrentIndexBacking();
Check(installed.Writes.Select(w=>w.SourcePc).SequenceEqual(expected)&&Enumerable.Range(0,64).All(i=>BitConverter.ToInt32(bytes,i*8)==i&&BitConverter.ToInt32(bytes,i*8+4)==i)&&
 pair.NewInstallOriginalTemplate701()==NewNpcSkill701InstallDisposition.UnsupportedRepeatedInstallation&&ReferenceEquals(pair.InspectOriginalSkill701().MapEntryLifetime,installed.MapEntryLifetime)&&skill.NewCopyLuaQueryObservations().Length==7,
 "source store order and no-swap committed backing are exact; unsupported repeat leaves identity and original Lua transcript unchanged");
pair.Continue(AcceptedCoreFrame.From(new(true,10),0));var acquired=pair.Inspect();var dispatch=pair.Continue(AcceptedCoreFrame.From(new(true,279),0));
Check(acquired.TargetEFC==acquired.PlayerUid&&dispatch.BoundaryPc==0xe09e6f&&pair.InspectExistingTarget().QueueCount==0&&acquired.SamePool&&acquired.SameFifo&&
 ReferenceEquals(acquired.SourceLifetime,installed.RootLifetime),"installed actual root still searches its real region; unrecovered selection remains stopped before command3");
pair.Dispose();bool rootInvalid=false;try{root.CopyCurrentIndexBacking();}catch(ObjectDisposedException){rootInvalid=true;}
var released=root.CopyNewOwnerReleaseEvents();int mapAt=Array.IndexOf(released,"NEW owned skill map release before index backing"),backingAt=Array.IndexOf(released,"NEW release 14d8 backing");
Check(rootInvalid&&!skill.IsAlive&&!skill.NewTryReadKnownInt32(8,out _)&&mapAt>=0&&backingAt>mapAt&&pair.InspectRelease() is{BothNodesDetached:true,PoolEmpty:true,Released:true},
 "original region unlinks before actual roots retire, owned map precedes backing release, cache disposal invalidates borrowed skill");
using var old=NewMobileRuntimeRegistry.NewCreateNativeTable5Pair(nav,input with{CharacterId="22"},template,85102,620,1100);
var untouched=old.InspectOriginalSkill701();
Check(untouched is{IndexCount:0,MapCount:0,Skill:null}&&untouched.AiLevels.All(x=>x is null),"older explicit pair factory does not automatically install a skill or invent unknown levels");
Console.WriteLine($"PASS {checks} actual NPC original701 installation checks; managed ordered-map adaptation, no live scene or command3.");
