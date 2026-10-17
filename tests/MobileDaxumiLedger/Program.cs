using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;

// Private-proposal/replay fixture only. No live world/contact/TCP authority.
if(args.Length!=2)throw new ArgumentException("existing practice JSON; fresh output directory");
string output=Path.GetFullPath(args[1]);if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label)
{try{action();}catch(Exception e)when(e is InvalidOperationException or InvalidDataException or NotSupportedException or OverflowException){Check(true,label);return;}throw new Exception("accepted: "+label);}
T Clone<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json),BusinessStore.Json)!;
var state=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(args[0]),BusinessStore.Json)!;BusinessStore.Validate(state);
uint id=state.MobileMetricRecords.Single(p=>p.Value.PracticeSkill is not null).Key;int generation=checked((int)state.MobileMetricRecords[id].CharacterGeneration);
StoredMobilePracticeSkill Skill()=>state.MobileMetricRecords[id].PracticeSkill!;
Check(Skill().WeituoLearning is null&&Skill().DaxumiLearning is null&&Skill().Casts.All(c=>c.Status!="pending"),"valid captured baseline without new lessons");
long now=Skill().Casts.Select(c=>Math.Max(c.CooldownUntilMs,c.Impacts.Select(i=>i.ResolvedMs).DefaultIfEmpty(0).Max())).Append(Skill().Learning.LearnedMs).Max()+5000;
using var store=new BusinessStore(Path.Combine(output,"empty-owner"));store.ConfigureMobileGrowth(true);store.ConfigureMobilePractice(true);
var contact=new MobilePracticeSupplyContact("declared-fixture-contact",24849,1);
Reject(()=>store.StageMobilePracticeDaxumiLearn(Clone(state),id,generation,"no-weituo",now,contact,17),"NEW learning requires independently learned38");
store.StageMobilePracticeWeituoLearn(state,id,generation,"weituo-lesson",now++,contact,0x12345678);
string prefix=MobilePracticeSkillPolicy.PracticeHash(Skill());var before=Skill();
var lesson=store.StageMobilePracticeDaxumiLearn(state,id,generation,"daxumi-lesson",now++,contact,0x11223344);
Check(lesson.SkillId==41&&lesson.SkillLevel==1&&MobilePracticeSkillPolicy.PracticeHash(lesson.Prefix)==prefix,"41 source-pinned lesson preserves exact historical prefix");
Check(Skill().Gas==before.Gas&&Skill().ProbabilitySeed==before.ProbabilitySeed&&Skill().ByteSeed==before.ByteSeed&&Skill().WeituoSelectionSeed==before.WeituoSelectionSeed,"lesson preserves all resource and existing RNG owners");
Check(Skill().DaxumiSelectionSeed==0x11223344&&store.State.MobileMetricRecords.Count==0,"independent41 selector only in private proposal");
Check(store.StageMobilePracticeDaxumiLearn(state,id,generation,"daxumi-lesson",now,contact,99)==lesson,"idempotent lesson cannot reset selector");
Reject(()=>store.StageMobilePracticeDaxumiLearn(Clone(state),id,generation,"different-lesson",now,contact,99),"different duplicate lesson rejected");
store.StageMobilePracticeWenshuLearn(state,id,generation,"wenshu-lesson",now++,contact,0x87654321);
if(Skill().SecondLearning is null)store.StageMobilePracticeSecondLearn(state,id,generation,"jiaye-lesson",now++,contact);
if(Skill().FuhuLearning is null)store.StageMobilePracticeFuhuLearn(state,id,generation,"fuhu-lesson",now++,contact);
BusinessStore.Validate(state);Check(Skill().DaxumiLearning is not null&&Skill().WeituoLearning is not null&&Skill().WenshuLearning is not null&&Skill().SecondLearning is not null&&Skill().FuhuLearning is not null,"five optional lesson prefixes validate together");
var target=new MobilePracticeTargetStamp("declared-fixture-world",28735,1,1,144,144,9);
Reject(()=>store.StageMobilePracticeRoot(Clone(state),id,generation,"41-without-trigger",now,target,41),"learned41 alone does not authorize cast");
if(Skill().Gas<6)store.StageMobilePracticeSupply(state,id,generation,"supply",now++,contact);
var origin=new MobileWenshuOrigin(8,1,100<<5,100<<5);
MobileWenshuCell[] Cells(int width,int hp,long revision,uint uid)=>Enumerable.Range(0,width*width).Select(i=>new MobileWenshuCell(100-width/2+i/width,100-width/2+i%width,hp>0&&i==width*width/2?new[]{target with{Hp=hp,Revision=revision,TargetUid=uid}}:Array.Empty<MobilePracticeTargetStamp>())).ToArray();
MobileWenshuAllocation[] Allocate(int root,int stage,long sequence)=>Enumerable.Range(0,MobilePracticeMissileSource.MissileCount(root,stage)).Select(i=>{var a=MobilePracticeMissileSource.Allocation(root,stage,i);return new MobileWenshuAllocation(new(stage,i,sequence*10+stage*2+i+1),a.Prototype,a.DelayFrames,a.LifeFrames);}).ToArray();
MobilePracticeRootReceipt Run(int rootSkill,long started,long? chain,uint uid)
{
    int gas=Skill().Gas;uint other=Skill().SelectionSeed!.Value;
    var root=store.StageMobilePracticeRoot(state,id,generation,"cast-"+rootSkill,started,target with{TargetUid=uid},rootSkill,chain);
    Check(root.GasAfter==gas-2&&root.DaxumiSourceSequence==chain,"one committed root gas2 and chain evidence "+rootSkill);
    int hp=144;long revision=1;
    root=store.StageMobileWenshuDispatch(state,id,generation,root.Sequence,started,100,0,origin,Allocate(rootSkill,0,root.Sequence),target with{TargetUid=uid});
    for(long frame=100;frame<140&&root.Status=="pending";frame++)
    {
        long tick=started+frame-100;
        if(MobilePracticeMissileSource.StageCount(rootSkill)>1&&frame==100+MobilePracticeMissileSource.NextWait(rootSkill))
            root=store.StageMobileWenshuDispatch(state,id,generation,root.Sequence,tick,frame,1,origin,Allocate(rootSkill,1,root.Sequence),target with{TargetUid=uid,Hp=Math.Max(hp,1),Revision=revision});
        foreach(var dispatch in root.MissileLedger!.Events.Where(e=>e.Kind=="dispatch").ToArray())
        foreach(var a in dispatch.Allocations!)
        {
            var events=root.MissileLedger!.Events;if(events.Any(e=>e.Kind=="retire"&&e.Missile==a.Key))continue;
            long? activated=events.FirstOrDefault(e=>e.Kind=="activate"&&e.Missile==a.Key)?.Frame;
            long? collided=events.FirstOrDefault(e=>e.Kind=="collision"&&e.Missile==a.Key&&e.Cells!.Count>0)?.Frame;
            var action=MobilePracticeMissileSource.InspectTick(rootSkill,a.Key.StageOrdinal,a.Key.MissileOrdinal,dispatch.Frame,frame,activated,collided);
            if(action==MobileWenshuCollision.TickAction.Activate)root=store.StageMobileWenshuActivate(state,id,generation,root.Sequence,tick,frame,a.Key);
            else if(action==MobileWenshuCollision.TickAction.Retire)root=store.StageMobileWenshuRetire(state,id,generation,root.Sequence,tick,frame,a.Key,collided.HasValue?"collision":"expired");
            else if(action==MobileWenshuCollision.TickAction.ProbeCollision)
            {
                int width=MobilePracticeMissileSource.Allocation(rootSkill,a.Key.StageOrdinal,a.Key.MissileOrdinal).Width;
                var cells=Cells(width,hp,revision,uid);root=store.StageMobileWenshuCollision(state,id,generation,root.Sequence,tick,frame,a.Key,cells,hp>0?cells:Array.Empty<MobileWenshuCell>());
                foreach(var cell in root.MissileLedger!.Events.Last().Cells!){hp=cell.Impact.HpAfter;revision++;}
            }
        }
    }
    Check(root.Status=="resolved"&&root.MissileLedger!.Events.Count(e=>e.Kind=="dispatch")==MobilePracticeMissileSource.StageCount(rootSkill),"actual finite stage count reaches resolved "+rootSkill);
    Check(Skill().SelectionSeed==other,"legacy39 independent selector unchanged "+rootSkill);BusinessStore.Validate(state);return root;
}
now+=3000;var weituo=Run(38,now,null,28735);long completed=MobilePracticeSkillPolicy.DaxumiResolvedAt(weituo);now=weituo.CooldownUntilMs;
var ready=Clone(state);
Reject(()=>store.StageMobilePracticeRoot(Clone(ready),id,generation,"cross-world",now,target with{SessionEpoch="another-world"},41,weituo.Sequence),"world epoch mismatch rejected");
Reject(()=>store.StageMobilePracticeRoot(Clone(ready),id,generation,"expired",completed+4000,target,41,weituo.Sequence),"exact deadline is expired");
Reject(()=>store.StageMobilePracticeRoot(Clone(ready),id,generation,"wrong-source",now,target,41,weituo.Sequence-1),"non38 or unknown source cannot open chain");
uint byteBefore=Skill().ByteSeed;var daxumi=Run(41,now,weituo.Sequence,28736);
var sub=daxumi.MissileLedger!.Events.Single(e=>e.Kind=="dispatch").DispatchSub;
Check(sub==DaxumiSource.SelectStage(byteBefore,MobilePracticeSkillPolicy.Profile),"single root dispatch consumes actual zero-probability three-byte sub selection");
var impact=daxumi.MissileLedger.Events.Where(e=>e.Kind=="collision").SelectMany(e=>e.Cells!).Single().Impact;
Check(impact.Daxumi is {} d&&d.SeedAfter==impact.Trace.SeedAfter&&d.Damage==impact.Trace.Damage&&impact.Trace.FetterDraw is null,"full independent amplifier trace accompanies compatible summary");
if(impact.Daxumi!.Outcome=="hit")Check(impact.Daxumi.GroupPercent==6&&impact.Daxumi.Damage!.PreDefense==212,"real replayed ID4 operator produced212");
Check(daxumi.MissileLedger.Events.SelectMany(e=>e.Allocations??[]).Single().Prototype==48,"exactly one48 allocation with no invented child");
Reject(()=>store.StageMobilePracticeRoot(Clone(state),id,generation,"reuse-chain",daxumi.CooldownUntilMs,target,41,weituo.Sequence),"one source38 cannot authorize a second41");
var corrupted=Clone(state);var owner=corrupted.MobileMetricRecords[id].PracticeSkill!;
var bad=daxumi with{MissileLedger=daxumi.MissileLedger with{Events=daxumi.MissileLedger.Events.Select(e=>e.Cells is null?e:e with{Cells=e.Cells.Select(c=>c with{Impact=c.Impact with{Daxumi=c.Impact.Daxumi! with{GroupPercent=c.Impact.Daxumi!.GroupPercent+1}}}).ToArray()}).ToArray()}};
corrupted.MobileMetricRecords[id]=corrupted.MobileMetricRecords[id] with{PracticeSkill=owner with{Casts=owner.Casts.Take(owner.Casts.Count-1).Append(bad).ToArray()}};
Reject(()=>BusinessStore.Validate(corrupted),"tampered operator trace rejected by whole replay");
var cold=Clone(state);BusinessStore.Validate(cold);Check(MobilePracticeSkillPolicy.PracticeHash(cold.MobileMetricRecords[id].PracticeSkill)==MobilePracticeSkillPolicy.PracticeHash(Skill()),"cold JSON replay preserves exact resources and all three selector streams");
File.WriteAllBytes(Path.Combine(output,"daxumi-proposal.json"),JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json));
Console.WriteLine($"FINALPASS {checks} Daxumi private ledger checks; no live window authority or wire exercised");
