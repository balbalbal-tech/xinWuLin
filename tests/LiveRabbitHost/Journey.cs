using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.Shared;
using StoryReply = Jianxia2.Shared.StarterStoryReply;

internal sealed partial class StarterTownSuite
{
    private readonly List<string> scenarios = [];
    private EarnedCheckpoint? preservedCheckpoint;
    private static async Task<OrdinaryCombatState> Lesson(TrainingHostWire c) => (await c.Call(OrdinaryCombatOp.StateRequest,new EmptyRequest())).Json<OrdinaryCombatState>();
    private static async Task<ActiveSkillState> Combat(TrainingHostWire c) => (await c.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
    private static async Task<NoviceHuntingState> Hunting(TrainingHostWire c) => (await c.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State ?? throw new InvalidDataException("rabbit_state_missing");
    private static ActiveSkillCastRequest CastIntent(ActiveSkillState s,int? rabbit = null)
    {
        var t = rabbit is int id ? s.RabbitTargets.Single(x=>x.EntityId==id) : s.Target!;
        return new() { RequestId=Guid.NewGuid().ToString("N"), CasterGeneration=s.Generation, CastSequence=s.NextCastSequence,
            ExpectedRevision=s.Revision, SkillId=35, SkillLevel=1, TargetId=t.EntityId, TargetGeneration=t.Generation,
            TargetRevision=t.Revision, RabbitTarget=t.RabbitTarget, MovementSession=s.MovementSession, PositionRevision=s.PositionRevision };
    }
    private static NoviceHuntingAttackRequest BasicIntent(NoviceHuntingState s,int id) => new() {RequestId=Guid.NewGuid().ToString("N"),Session=s.Session,ExpectedRevision=s.Revision,TargetId=id,TargetGeneration=s.Targets.Single(x=>x.TargetId==id).Generation};
    private async Task<ActiveSkillState> Until(TrainingHostWire c,Func<ActiveSkillState,bool> predicate,string label)
    {
        for(int n=0;n<240;n++) { var s=await Combat(c); if(predicate(s))return s; await Task.Delay(25); }
        throw new TimeoutException("live_rabbit_scheduler:"+label);
    }
    private static void CopySave(string from,string to)
    {
        Directory.CreateDirectory(to);
        foreach(string d in Directory.GetDirectories(from,"*",SearchOption.AllDirectories))Directory.CreateDirectory(Path.Combine(to,Path.GetRelativePath(from,d)));
        foreach(string file in Directory.GetFiles(from,"*",SearchOption.AllDirectories))
            if(!file.EndsWith(".lock",StringComparison.Ordinal))File.Copy(file,Path.Combine(to,Path.GetRelativePath(from,file)));
    }
    private sealed record EarnedCheckpoint(string Save,AuthRequest Auth,uint Id,long Ticks,int RabbitId);
    private EarnedCheckpoint Capture(TrainingHostFixture f,AuthRequest auth,uint id,int rabbit,string name)
    { string save=Path.Combine(temporary,name);CopySave(f.Save,save);return new(save,auth,id,f.Clock.GetTimestamp(),rabbit); }

    internal async Task Run()
    {
        if(Environment.GetEnvironmentVariable("LIVE_RABBIT_TARGETED_FIXTURE") is {Length:>0} targeted){await RunTargeted(targeted);return;}
        if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");
        Directory.CreateDirectory(report);Directory.CreateDirectory(temporary);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            await Journey();
            ExportSuccessfulFixture();
            File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(new {
                passed=true,assertions,movements,movementTicks,committedHits,committedDeaths,scenarios,
                transport="real authenticated loopback TCP, production frame codec and production client envelopes",
                provenance="genuine male1011 creation, movement and source261–282; genuine martial-teacher GS35 lesson; actual281 fixed-cap storage on same promoted live combat owner; byte-for-byte earned branch checkpoints",
                liveRabbitHeadgearStorageCoexistence=true,coexistenceReport="headgear-storage-live-rabbit-coexistence.json",
                policy=RabbitCombatPolicy.Policy,sourceArithmetic="source35/177/178 and retained RNG, NEW finite ordinary lesson inputs and clock",
                capacityArrangement="Bag has64slots; finite100stamina at2per completed craft yields at most50 craft products. Full64 uses a validated temporary synthetic inert inventory only for capacity rejection, not earned acquisition. Duplicate-slot malformed probe is separate.",
                faults="BeforeReplace and AfterWholeTransitionReplace throw at real filesystem atomic-write seams; not process-kill or power-loss tests",
                originalGsExecuted=false,seededQaProfile=false,seedReset=false,globalGameClaim=false
            },new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine($"PASS LiveRabbitHost {assertions} assertions; {movements} real movement intents");
        }
        finally { Directory.Delete(temporary,true); }
    }

    private async Task Journey()
    {
        string save=Path.Combine(temporary,"ordinary");var auth=TrainingHostFixture.Credentials();uint id;long clock;
        EarnedCheckpoint? rootReady=null,childReady=null;int finalGas;long finalEvents;string finalInventory;
        StoredLiveRabbitCap capProof;WithdrawnLiveRabbitCap withdrawnCap;
        await using(var f=new TrainingHostFixture(root,maps,save))
        {
            await f.Host.StartAsync();await using var c=await f.Register(auth);
            var created=await TrainingHostFixture.Create(c,TrainingHostFixture.Intent("猎兔少侠"));
            Check(created.Accepted,"genuine normal creation");id=created.CharacterId;await TrainingHostFixture.Select(c,id);
            Check(f.Host.Store.State.AdventurePlayers[id].AppearanceId==1011,"male1011 canonical birth");
            var story=await OrdinaryChain(f,c,"male");story=await Story(c,StarterStoryOp.Accept,Intent(story,273));Check(story.Accepted,"accept273");
            foreach(int target in new[]{1,2,3}) { await Walk(f,c,(await Training(c)).Targets.Single(x=>x.TargetId==target).Position,"273 target"+target);for(int n=0;n<3;n++)await Hit(f,c,target); }
            await WalkNpc(f,c,"martial-teacher");story=await Open(c,"martial-teacher");story=await Story(c,StarterStoryOp.Finish,Intent(story,273));
            Check(story.Accepted&&story.State is {Experience:390,Cash:700,Task3359:11},"actual273 completed");
            var lesson=await Lesson(c);
            var opened=(await c.Call(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest {Generation=lesson.Generation,MovementSession=lesson.MovementSession,PositionRevision=lesson.PositionRevision})).Json<OrdinaryCombatReply>();
            Check(opened.Accepted&&opened.State!.CanLearn,"actual 武师 lesson contact");lesson=opened.State!;
            var learned=(await c.Call(OrdinaryCombatOp.Learn,new OrdinaryCombatLearnRequest {Generation=lesson.Generation,MovementSession=lesson.MovementSession,
                PositionRevision=lesson.PositionRevision,LearningToken=lesson.LearningToken,ExpectedActorRevision=lesson.ActorRevision,ExpectedPlayerRevision=lesson.PlayerRevision})).Json<OrdinaryCombatReply>();
            Check(learned.Accepted&&learned.Saved&&learned.State!.Learned.Single()==new CombatLearnedSkill(35,1,1),"earned saved GS35L1 ownership");
            Check((await Combat(c)).RabbitTargets.Count==0,"no rabbit active targets before279 admission");
            await Through279(f,c);
            var hunt=await Hunting(c);var active=await Combat(c);
            Check(hunt.Targets.Count==10&&hunt.Targets.All(t=>t.Hp==50&&t.Generation==1)&&active.RabbitTargets.Count==10,"canonical IDs1–10 gen1 HP50 visible after genuine279");
            Check(active.RabbitTargets.Select(t=>t.EntityId).SequenceEqual(Enumerable.Range(1,10).Select(x=>(long)x))&&active.RabbitTargets.All(t=>t.RabbitTarget is {Kind:"owned-novice-rabbit",GsMap:100,ClientMap:10025} r&&r.CharacterId==id&&r.CharacterGeneration==active.Generation&&r.Admission279Revision==hunt.Admission279Revision),"typed owner/admission/map identity");
            // Freeze a real fixed-10 v1 hit before any v2 promotion.
            await Walk(f,c,hunt.Targets.Single(t=>t.TargetId==10).Position,"legacy rabbit10");await Basic(f,c,10);
            var legacy=f.Host.Store.State.AdventurePlayers[id].NoviceHunting!;
            Check(legacy.Version==1&&legacy.Combat is null&&legacy.Hits.Single().Before-legacy.Hits.Single().After==10&&legacy.Rabbits.Single(t=>t.Id==10).Hp==40,"historical basic-v1 fixed10 retained");
            string legacyHits=JsonSerializer.Serialize(legacy.Hits,BusinessStore.Json);
            await Practice(f,c,"before rabbit promotion");
            bool childCap=false,basicCap=false,practiceAgain=false;
            for(int rabbit=1;rabbit<=9 && !(childCap&&basicCap);rabbit++)
            {
                await Walk(f,c,(await Hunting(c)).Targets.Single(t=>t.TargetId==rabbit).Position,"active rabbit"+rabbit);
                f.Clock.Advance(TimeSpan.FromMilliseconds(2100));await Task.Delay(125);active=await Combat(c);
                Check(active.Gas>0,"finite genuine gas remains for source branch coverage");
                var whole=f.Host.Store.State.ActiveSkills[id].Whole!;
                var oracle=LuohanSource.Resolve(LuohanSource.Row(35,1),RabbitCombatPolicy.Profile,50,whole.ProbabilitySeed);
                var sub=LuohanSubSelection.Resolve(LuohanSource.Row(177,1),RabbitCombatPolicy.Profile,whole.ByteSeed);
                var childOracle=LuohanSource.Resolve(LuohanSource.Row(sub.SelectedSkill,1),RabbitCombatPolicy.Profile,oracle.Damage?.HpAfter??50,oracle.SeedAfter);
                bool rootHit=oracle.Damage?.Damage==49;
                bool keepChild=rootHit&&!childCap&&childOracle.Damage?.Damage==1;
                if(rootHit&&rootReady is null)rootReady=Capture(f,auth,id,rabbit,"earned-root-ready");
                if(keepChild&&childReady is null)childReady=Capture(f,auth,id,rabbit,"earned-child-ready");
                await FenceTests(f,c,active,rabbit);
                var intent=CastIntent(active,rabbit);int observed=c.Observed.Count;long beforeExp=f.Host.Store.State.AdventurePlayers[id].Experience;
                var cast=(await c.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();
                Check(cast.Accepted&&cast.Saved&&cast.State!.Gas==active.Gas-1&&cast.Events.Single().Kind=="Cast","accepted root debits one gas without damage");
                Check(f.Host.Store.State.AdventurePlayers[id].NoviceHunting!.Version==2,"typed first cast promotes v1 atomically");
                await LiveCapPendingCombatGate(f,c,id);
                var replay=(await c.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();
                Check(replay.Accepted&&replay.WasReplay&&replay.State!.Gas==active.Gas-1,"duplicate root intent single debit");
                await Reject(f,c,ActiveSkillOp.Cast,intent with {RequestId=Guid.NewGuid().ToString("N"),TargetId=rabbit==1?2:1},"active_cast_sequence_conflict");
                await Reject(f,c,ActiveSkillOp.Cast,CastIntent(await Combat(c),rabbit),"ordinary_combat_cast_pending","active_cast_pending");
                await Reject(f,c,NoviceHuntingOp.Attack,BasicIntent(await Hunting(c),rabbit),"active_cast_pending");
                string castId=cast.State!.PendingCastId;
                f.Clock.Advance(TimeSpan.FromMilliseconds(399));await Task.Delay(125);
                Check((await Hunting(c)).Targets.Single(t=>t.TargetId==rabbit).Hp==50,"root cannot hit before accepted+400ms");
                f.Clock.Advance(TimeSpan.FromMilliseconds(1));active=await Until(c,s=>s.Events.Any(e=>e.CastId==castId&&e.StageSlot==1&&e.Kind is "Damage" or "Miss"),"root due");
                var rootSlot=f.Host.Store.State.ActiveSkills[id].Whole!.Casts.Single(x=>x.CastId==castId).Slots.Single(x=>x.Slot==1);
                Check(JsonSerializer.Serialize(rootSlot.Impact,BusinessStore.Json)==JsonSerializer.Serialize(oracle,BusinessStore.Json),"root exact source row RNG trace, no reroll");
                Check(rootSlot.DueMs==f.Host.Store.State.ActiveSkills[id].Whole!.Casts.Single(x=>x.CastId==castId).AcceptedMs+400,"root canonical due/slot1");
                await Reconcile(f,c,id,rabbit);
                if(rootHit&&!keepChild&&!basicCap)
                {
                    Check((await Hunting(c)).Targets.Single(t=>t.TargetId==rabbit).Hp==1,"source root49 leaves canonical HP1");
                    await CancelByMovement(f,c,rabbit);active=await Combat(c);
                    Check(active.PendingCastId==""&&active.Events.Any(e=>e.CastId==castId&&e.Kind=="Interrupted"&&e.TerminalReason=="movement"),"movement cancels child before source deadline");
                    f.Clock.Advance(TimeSpan.FromMilliseconds(1000));await Basic(f,c,rabbit);
                    var receipt=f.Host.Store.State.AdventurePlayers[id].NoviceHunting!.Combat!.Receipts.Last();
                    Check(receipt.Kind==RabbitCombatPolicy.Basic&&receipt.HpBefore==1&&receipt.Damage==1&&receipt.HpAfter==0,"basic-v2 min10HP cap1 after source49");
                    Check(f.Host.Store.State.AdventurePlayers[id].Experience==beforeExp+2,"basic terminal canonical +2EXP exactly once");basicCap=true;
                }
                else
                {
                    f.Clock.Advance(TimeSpan.FromMilliseconds(499));await Task.Delay(125);
                    Check(!f.Host.Store.State.ActiveSkills[id].Whole!.Casts.Single(x=>x.CastId==castId).Slots.Any(x=>x.Slot==3&&x.Status=="resolved"),"child cannot dispatch before accepted+900ms");
                    f.Clock.Advance(TimeSpan.FromMilliseconds(1));active=await Until(c,s=>s.PendingCastId=="","child due");
                    var actualCast=f.Host.Store.State.ActiveSkills[id].Whole!.Casts.Single(x=>x.CastId==castId);var child=actualCast.Slots.Single(x=>x.Slot==3);
                    Check(child.DueMs==actualCast.AcceptedMs+900&&child.RequestedSkill==177,"canonical requested child177 slot3 timing");
                    Check(JsonSerializer.Serialize(child.Impact,BusinessStore.Json)==JsonSerializer.Serialize(childOracle,BusinessStore.Json)&&JsonSerializer.Serialize(child.Sub,BusinessStore.Json)==JsonSerializer.Serialize(sub,BusinessStore.Json),"child exact independent byte RNG and source impact trace");
                    if(keepChild)
                    {
                        Check(active.RabbitTargets.Single(x=>x.EntityId==rabbit).Hp==0&&actualCast.Events.Count(x=>x.Kind=="Death")==1&&actualCast.Events.Where(x=>x.Kind=="Damage").Select(x=>x.Damage).SequenceEqual(new[]{49,1}),"root49 childcap1 one canonical death");
                        Check(f.Host.Store.State.AdventurePlayers[id].Experience==beforeExp+2,"skill death grants exactly2 EXP");childCap=true;
                    }
                }
                var end=f.Host.Store.State.ActiveSkills[id].Whole!.Casts.Single(x=>x.CastId==castId);
                Check(end.Events.Where(e=>e.Kind is "Damage" or "Hurt").All(e=>e.RabbitTarget==intent.RabbitTarget&&e.PlayerRevision>0&&e.ImpactId==$"{castId}:{e.StageSlot}"),"damage cue exact owner/target/slot/revision identity");
                Check(end.Events.Count(e=>e.Kind=="Cast")==1&&f.Host.Store.State.AdventurePlayers[id].CombatResources!.Gas==active.Gas,"no child gas debit");
                if(end.Events.Any(e=>e.Kind=="Death"))AssertDeathPublication(c,observed,id,castId);
                while((await Hunting(c)).Targets.Single(t=>t.TargetId==rabbit).Hp>0)await Basic(f,c,rabbit);
                await PickupIfPresent(f,c,rabbit);await Reconcile(f,c,id,rabbit);
                if(!practiceAgain) { await Practice(f,c,"after rabbit promotion");practiceAgain=true; }
            }
            Check(childCap&&basicCap&&rootReady is not null&&childReady is not null,"genuine random source produced both root49/child1 and root49/basic1 within finite gas10");
            for(int rabbit=1;rabbit<=10;rabbit++)
            {
                await Walk(f,c,(await Hunting(c)).Targets.Single(t=>t.TargetId==rabbit).Position,"finish rabbit"+rabbit);
                while((await Hunting(c)).Targets.Single(t=>t.TargetId==rabbit).Hp>0)await Basic(f,c,rabbit);
                await PickupIfPresent(f,c,rabbit);
            }
            var p=f.Host.Store.State.AdventurePlayers[id];
            Check(p.Experience==1130&&p.NoviceHunting!.Rabbits.All(x=>x.Hp==0)&&p.Inventory.Items.Values.Count(x=>x.Name=="兔尾")==5,"ten canonical deaths exactly20 EXP and five genuine pickup items");
            Check(JsonSerializer.Serialize(p.NoviceHunting!.Hits,BusinessStore.Json)==legacyHits,"promotion never rewrites v1 fixed10 history");
            await WalkNpc(f,c,"storage");story=await Open(c,"storage");story=await Story(c,StarterStoryOp.Finish,Intent(story,279));
            Check(story.Accepted&&story.State!.Experience==1430&&story.State.Items.All(x=>x.Name!="兔尾"),"existing279 consumes five earned tails and rewards300 once");
            await Reject(f,c,StarterStoryOp.Finish,Intent(story,279),"starter_task_completed");
            await GrowthAndCraft(f,c,id);await TamperCopies(f,id);
            capProof=await StoreLiveRabbitCap(f,c,id);
            finalGas=p.CombatResources!.Gas;finalEvents=(await Combat(c)).LastEventId;finalInventory=JsonSerializer.Serialize(p.Inventory,BusinessStore.Json);clock=f.Clock.GetTimestamp();
            BusinessStore.Validate(f.Host.Store.State);
        }
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(auth);await TrainingHostFixture.Select(c,id);
            var active=await Combat(c);var hunt=await Hunting(c);var p=f.Host.Store.State.AdventurePlayers[id];
            Check(active.Gas==finalGas&&active.LastEventId==finalEvents&&active.PendingCastId==""&&hunt.QuestCompleted&&hunt.Targets.All(x=>x.Hp==0),"cold reopen retains gas events all ten deaths and279 completion");
            Check(JsonSerializer.Serialize(p.Inventory,BusinessStore.Json)==finalInventory,"cold canonical actual inventory unchanged");BusinessStore.Validate(f.Host.Store.State);
            withdrawnCap=await WithdrawLiveRabbitCap(f,c,id,capProof);clock=f.Clock.GetTimestamp();
        }
        await ReopenWithdrawnLiveRabbitCap(save,auth,id,clock,capProof,withdrawnCap);
        scenarios.Add("genuine male1011 source261–279 plus GS35, source49/child1 and source49/basic1, v1 prefix, ten deaths/five tails, practice interleaving, growth/craft and cold reopen");
        await LifecycleBranches(rootReady!);await SaveFaultBranches(rootReady!,childReady!);await CrossOwner(rootReady!);await LifecyclePreseal(rootReady!);await TwoStagedOwners(rootReady!);await RetainedImpactPreseal(rootReady!);await BasicFailureContract(rootReady!);await CanonicalIdentityFailures(rootReady!);await IdentityBeforeApply(rootReady!);preservedCheckpoint=rootReady;
    }

    private async Task Through279(TrainingHostFixture f,TrainingHostWire c)
    {
        var story=await Open(c,"martial-teacher");story=await Story(c,StarterStoryOp.Accept,Intent(story,274));Check(story.Accepted,"accept274");
        story=await Story(c,StarterStoryOp.TeacherOther,new StarterStoryCommand {ExpectedRevision=story.State!.Revision,Session=story.Menu!.Session});Check(story.Accepted,"actual teacher3378 flag");
        story=await Story(c,StarterStoryOp.Finish,Intent(story,274));Check(story.Accepted,"finish274");
        foreach(var s in new[]{(Id:275,From:"martial-teacher",To:"restaurant"),(Id:276,From:"restaurant",To:"escort"),(Id:277,From:"escort",To:"yesou"),(Id:278,From:"yesou",To:"storage")})
        {
            story=await Open(c,s.From);story=await Story(c,StarterStoryOp.Accept,Intent(story,s.Id));Check(story.Accepted,"accept"+s.Id);
            await WalkNpc(f,c,s.To);story=await Open(c,s.To);
            if(s.Id==277) {story=await Story(c,StarterStoryOp.TeamCreate,new StarterTownTeamRequest {ExpectedRevision=story.State!.Revision,OperationId=story.State.Revision.ToString(System.Globalization.CultureInfo.InvariantCulture)+":"+Guid.NewGuid().ToString("N")});Check(story.Accepted,"real owned solo team for277");}
            story=await Story(c,StarterStoryOp.Finish,Intent(story,s.Id));Check(story.Accepted,"finish"+s.Id);
        }
        Check(story.State is {Experience:1110,Cash:850,Task3359:16},"genuine261–278 balances");
        story=await Story(c,StarterStoryOp.Accept,Intent(story,279));Check(story.Accepted,"genuine279 adoption");
        await Reject(f,c,StarterStoryOp.Finish,Intent(story,279),"novice_actual_items_required");
    }
}
