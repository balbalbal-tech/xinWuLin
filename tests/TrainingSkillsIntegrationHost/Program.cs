using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("usage: TrainingSkillsIntegrationHost.Tests ROOT MAPS FRESH_REPORT");
await new TrainingSkillsSuite(args).Run();
internal sealed partial class TrainingSkillsSuite(string[] args)
{
    private readonly string root=Path.GetFullPath(args[0]), maps=Path.GetFullPath(args[1]), report=Path.GetFullPath(args[2]);
    private readonly string temp=Path.Combine(Path.GetTempPath(),"jianxia2-training-skills-"+Guid.NewGuid().ToString("N"));
    private int assertions,movementTicks;
    private readonly List<string> scenarios=[];
    private void Check(bool condition,string label){assertions++;if(!condition)throw new InvalidOperationException("merged_gameplay:"+label);}
    private void Passed(string label){scenarios.Add(label);Console.WriteLine("PASS "+label);}
    private MergedHostFixture Fixture()=>new(root,maps,temp,seed:1);
    private static Task<StarterStoryReply> Story(MergedHostWire c,ushort op,Versioned r)=>Read<StarterStoryReply>(c,op,r);
    private static Task<StarterStoryReply> StoryState(MergedHostWire c)=>Story(c,StarterStoryOp.StateRequest,new EmptyRequest());
    private static Task<CombatSkillState> Passive(MergedHostWire c)=>Read<CombatSkillState>(c,CombatSkillOp.StateRequest,new EmptyRequest());
    private static Task<ActiveSkillState> Active(MergedHostWire c)=>Read<ActiveSkillState>(c,ActiveSkillOp.StateRequest,new EmptyRequest());
    private static async Task<T> Read<T>(MergedHostWire c,ushort op,Versioned r)=>(await c.Call(op,r)).Json<T>();
    private static ActiveSkillCastRequest CastIntent(ActiveSkillState s)=>new(){CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,CasterGeneration=s.Generation,
        TargetId=s.Target!.EntityId,TargetGeneration=s.Target.Generation,TargetRevision=s.Target.Revision,SkillId=35,SkillLevel=1};
    private static StarterStoryTaskRequest TaskIntent(StarterStoryReply r,int task)=>new(){TaskId=task,Session=r.Menu!.Session,ExpectedRevision=r.State!.Revision};
    private static async Task<StarterStoryReply> Open(MergedHostWire c,string key)
    {var s=await StoryState(c);return await Story(c,StarterStoryOp.Open,new StarterStoryOpenRequest{NpcKey=key,ExpectedRevision=s.State!.Revision});}
    private static async Task Mutate(MergedHostFixture f,MergedHostWire c,Action action)
    {
        string id=Guid.NewGuid().ToString("N");f.Host.BeforeHandle=p=>{if(p.Opcode!=Op.Ping||p.Json<EmptyRequest>().RequestId!=id)return;f.Host.BeforeHandle=null;action();};
        await c.Call(Op.Ping,new EmptyRequest{RequestId=id});
    }
    private async Task<ActiveSkillState> Until(MergedHostWire c,Func<ActiveSkillState,bool> predicate)
    {for(int i=0;i<100;i++){var s=await Active(c);if(predicate(s))return s;await Task.Delay(40);}throw new TimeoutException("merged active scheduler");}
    private async Task WalkPair(MergedHostFixture f,MergedHostWire male,MergedHostWire female,string maleKey,string? femaleKey=null)
    {
        var clients=new[]{male,female};var keys=new[]{maleKey,femaleKey??maleKey};var states=new AdventureMovementState[2];
        for(int i=0;i<2;i++)
        {
            var world=await MergedHostFixture.World(clients[i]);Check(world.Npcs.Count==11,"full city contacts remain visible");
            var position=world.Npcs.Single(n=>n.Key==keys[i]).Position;
            var s=await MergedHostFixture.State(clients[i]);
            var moved=await Read<AdventureMovementReply>(clients[i],AdventureMovementOp.Move,MergedHostFixture.Move(s,position));
            Check(moved.Accepted,"real movement accepted "+keys[i]);states[i]=moved.State!;
        }
        for(int tick=0;states.Any(s=>s.Moving)&&tick<1000;tick++)
        {
            var pending=new List<(int Index,Task<AdventureMovementState> Reply)>();
            f.Clock.Advance(TimeSpan.FromMilliseconds(100));movementTicks++;
            for(int i=0;i<2;i++)if(states[i].Moving)pending.Add((i,clients[i].ChangedAfter(states[i].PositionRevision)));
            foreach(var p in pending){var old=states[p.Index];states[p.Index]=await p.Reply;Check(states[p.Index].Saved&&AdventureNavigation.Distance(old.Position,states[p.Index].Position)<=.400001,"shared scheduler bounds and saves real movement");}
        }
        for(int i=0;i<2;i++)Check(!states[i].Moving&&(await MergedHostFixture.World(clients[i])).Npcs.Single(n=>n.Key==keys[i]).CanContact,"real contact reached "+keys[i]);
    }
    private async Task<StarterStoryReply> Accept(MergedHostWire c,string npc,int task)
    {var state=await Open(c,npc);state=await Story(c,StarterStoryOp.Accept,TaskIntent(state,task));Check(state.Accepted&&state.Saved,"source accept "+task);return state;}
    private async Task<StarterStoryReply> Finish(MergedHostWire c,string npc,int task)
    {var state=await Open(c,npc);state=await Story(c,StarterStoryOp.Finish,TaskIntent(state,task));Check(state.Accepted&&state.Saved,"source finish "+task);return state;}
    private async Task<StarterStoryReply> FinishWithFault(MergedHostFixture f,MergedHostWire c,string npc,int task)
    {
        var state=await Open(c,npc);var intent=TaskIntent(state,task);
        await f.Fault(c,true);byte[] before=File.ReadAllBytes(f.StoreFile);
        var failed=await Story(c,StarterStoryOp.Finish,intent);
        Check(!failed.Accepted&&!failed.Saved&&failed.Code=="starter_save_failed"&&before.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"shared store failure leaves source reward uncommitted");
        await f.Fault(c,false);var retry=await Story(c,StarterStoryOp.Finish,intent with{RequestId=Guid.NewGuid().ToString("N")});
        Check(retry.Accepted&&retry.Saved,"source reward retries atomically with both skill services enabled");return retry;
    }
    private async Task NoGrant(MergedHostFixture f,MergedHostWire c,uint id,string gender)
    {
        var passive=await Passive(c);var active=await Active(c);var p=f.Host.Store.State.AdventurePlayers[id];var a=f.Host.Store.State.Gameplay.Actors[id];
        Check(!passive.Enabled&&!active.Enabled&&passive.Learned.Count==0&&active.SkillId==0&&p.Sect==0&&p.Route==0&&a.Level==1&&a.Skills.Count==0&&p.CombatResources is null&&p.Gender==gender,"ordinary "+gender+" keeps no combat grant");
        var denied=await Read<CombatSkillReply>(c,CombatSkillOp.LearnOrUpgrade,new CombatSkillRequest{ExpectedRevision=passive.Revision});
        Check(!denied.Accepted&&denied.Code=="combat_profile_not_admitted","ordinary player cannot borrow passive ownership");
        var cast=await Read<ActiveSkillReply>(c,ActiveSkillOp.Cast,new ActiveSkillCastRequest{CastSequence=1,ExpectedRevision=0,CasterGeneration=1,TargetId=3500000001,TargetGeneration=1,TargetRevision=1,SkillId=35,SkillLevel=1});
        Check(!cast.Accepted&&cast.Code=="active_profile_not_admitted","ordinary player cannot mint active skill");
    }
    private void CheckFinished(StarterStoryReply state,bool female,bool trainingAccepted=false)
    {
        Check(state.State is{Experience:310,Cash:200,Level:1,InventoryVersion:2,MainTaskNew6B:1}&&state.State.Task3359==(trainingAccepted?11:10)&&state.State.Tasks.Where(t=>t.TaskId!=273).All(t=>t.Completed&&!t.Accepted),"complete source city totals and no automatic level");
        Check(state.State!.Tasks.Where(t=>t.TaskId!=273).Select(t=>t.TaskId).SequenceEqual(female?CityTourPolicy.FemaleFullTaskIds:CityTourPolicy.FullTaskIds),"exact gender source task branch");
        Check(state.State.Items.Count==4&&state.State.Items.Single(i=>i.Detail==96).Quantity==1&&state.State.Items.Single(i=>i.Detail==102).Particular==45&&
            state.State.Items.Single(i=>i.Genre==1).Quantity==20&&state.State.Items.Single(i=>i.Particular==10015).EquipmentSlot==2,"exact owned unopened bag jade medicine weapon");
    }
    internal async Task Run()
    {
        if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");Directory.CreateDirectory(report);Directory.CreateDirectory(temp);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temp,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try{await Live();}
        catch(Exception ex){File.WriteAllText(Path.Combine(report,"failure.json"),JsonSerializer.Serialize(new{passed=false,assertions,movementTicks,scenarios,error=ex.GetType().Name,message=ex.Message},new JsonSerializerOptions{WriteIndented=true}));throw;}
        finally{Directory.Delete(temp,true);}
        var result=new{passed=true,assertions,movementTicks,scenarios,ordinaryActors=2,isolatedQaSkillOwners=2,allProducersEnabledInOneHost=true,
            transport="Actual authenticated loopback BusinessServer, normal creation, source contact and production scheduled movement/impact/regen",syntheticReplies=false,ordinaryActorsImported=false,ordinaryHpInjected=false,explicitPassiveQaHpFixture=95,
            originalGsExecuted=false,originalFullSkillCount=0,fullSkillParity=false,task273Implemented=true,committedTrainingHits=18,committedTrainingDeaths=6,godotExecuted=false,privateStateRemoved=!Directory.Exists(temp)};
        File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(result));
    }
    private async Task Live()
    {
        var auths=Enumerable.Range(0,4).Select(i=>MergedHostFixture.Credentials() with{Username=(i==2?"qa1228_":i==3?"qa35_":"ordinary_")+Guid.NewGuid().ToString("N")[..12]}).ToArray();uint[] ids=new uint[4];long coldMs=0;
        ActiveSkillCastRequest firstIntent=null!,pendingIntent=null!;StarterStoryTaskRequest lateFinish=null!;
        StarterTrainingAttackRequest[] trainingFirst=new StarterTrainingAttackRequest[2];long[] trainingCooldown=new long[2];
        uint passiveSeed=0,activeSeed=0;int passiveHp=0;long passiveExperience=0,passiveCash=0;
        await using(var f=Fixture())
        {
            await f.Host.StartAsync();await using var male=await f.Register(auths[0]);await using var female=await f.Register(auths[1]);
            await using var passive=await f.Register(auths[2]);await using var active=await f.Register(auths[3]);var clients=new[]{male,female,passive,active};
            var catalog=await Read<AdventureCreationCatalog>(female,AdventureOp.CreationCatalogRequest,new EmptyRequest());
            Check(catalog.Choices.Count==2&&catalog.Choices.Single(c=>c.Gender=="female").AppearanceId==10212,"source female option in all-enabled host");
            var names=new[]{"合并男侠","合并女侠","独立被动验收","独立主动验收"};
            for(int i=0;i<4;i++)
            {
                var intent=MergedHostFixture.Intent(names[i]);if(i==1)intent=intent with{Gender="female",AppearanceId=AdventureInitialPolicy.FemaleAppearanceId,PolicyId=AdventureInitialPolicy.FemaleId,PolicyVersion=AdventureInitialPolicy.FemaleVersion};
                var created=await MergedHostFixture.Create(clients[i],intent);Check(created.Accepted&&created.Saved,"normal authenticated creation "+i);ids[i]=created.CharacterId;
                var replay=await MergedHostFixture.Create(clients[i],intent);Check(replay.Accepted&&replay.WasReplay&&replay.CharacterId==ids[i],"ordinary creation replay same owned actor");
                await MergedHostFixture.Select(clients[i],ids[i]);
            }
            await NoGrant(f,male,ids[0],"male");await NoGrant(f,female,ids[1],"female");
            await using(var outsider=await MergedHostWire.Connect(f.Host.Port))
                foreach(ushort op in new[]{StarterStoryOp.StateRequest,StarterTrainingOp.StateRequest,CombatSkillOp.StateRequest,ActiveSkillOp.StateRequest})
                    Check((await outsider.Call(op,new EmptyRequest())).Json<ActionResult>().Error=="authentication_required","all producer states require auth");
            Check((await male.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=ids[3]})).Json<ActionResult>().Error=="character_not_owned","active owner cannot be selected by another account");
            await Mutate(f,passive,()=>f.Host.CombatSkills!.PrepareIsolatedQa(ids[2],1223,53,5000000,5000000));
            await Mutate(f,active,()=>f.Host.ActiveSkills!.PrepareIsolatedQa(ids[3]));
            var ps=await Passive(passive);var learned=await Read<CombatSkillReply>(passive,CombatSkillOp.LearnOrUpgrade,new CombatSkillRequest{ExpectedRevision=ps.Revision});
            Check(learned.Accepted&&learned.Saved&&learned.State!.PassiveActive&&learned.State.Experience==4910000&&learned.State.Cash==4955000,"explicit passive source tuition ownership");
            passiveExperience=learned.State!.Experience;passiveCash=learned.State.Cash!.Value;
            var unsupported=await Read<CombatSkillReply>(passive,CombatSkillOp.LearnOrUpgrade,new CombatSkillRequest{SkillId=35,ExpectedRevision=learned.State.Revision});
            Check(!unsupported.Accepted&&unsupported.Code=="combat_skill_outside_supported_slice","passive opcode cannot grant arbitrary skill");
            Check(!(await Active(passive)).Enabled&&!(await Passive(active)).Enabled&&f.Host.Store.State.CombatSkills.Keys.SequenceEqual(new[]{ids[2]})&&f.Host.Store.State.ActiveSkills.Keys.SequenceEqual(new[]{ids[3]}),"QA ownership registries disjoint");
            var ac=await Active(active);var malformed=CastIntent(ac) with{RequestId="unknown-damage-field"};string raw=JsonSerializer.Serialize(malformed,WireJson.Options);raw=raw[..^1]+",\"damage\":999}";
            Check((await active.Raw(ActiveSkillOp.Cast,raw)).Json<ActionResult>().Error=="malformed_payload","client damage cannot enter authority");
            Check(!(await Read<ActiveSkillReply>(active,ActiveSkillOp.Cast,CastIntent(ac) with{SkillId=177})).Accepted,"unimplemented child stage rejected");
            firstIntent=CastIntent(ac) with{RequestId="merged-first-cast"};var cast=await Read<ActiveSkillReply>(active,ActiveSkillOp.Cast,firstIntent);
            Check(cast.Accepted&&cast.Saved&&cast.State!.Target!.Hp==120&&cast.State.Gas==9,"active pending cast owned and durably debited");
            Passed("authenticated-normal-creation-and-four-disjoint-producer-owners");
            f.Clock.Advance(TimeSpan.FromMilliseconds(200));
            await WalkPair(f,male,female,"yesou");
            var hit=await Until(active,s=>s.PendingCastId=="");
            Check(hit.Target!.Hp==71&&hit.Gas==9&&hit.Events.Count(e=>e.Kind=="Damage")==1&&hit.Events.Count(e=>e.Kind=="Hurt")==1,"late-observed impact during ordinary movement applies damage once");
            var replayCast=await Read<ActiveSkillReply>(active,ActiveSkillOp.Cast,firstIntent);
            Check(replayCast.Accepted&&replayCast.WasReplay&&replayCast.State!.Target!.Hp==71&&replayCast.State.Gas==9,"duplicate old cast does not redamage while city/passive live");
            foreach(var c in new[]{male,female}){await Accept(c,"yesou",261);await Finish(c,"yesou",261);await Accept(c,"yesou",262);}
            await WalkPair(f,male,female,"weapons");
            foreach(var c in new[]{male,female})
            {
                var s=await Finish(c,"weapons",262);s=await Accept(c,"weapons",263);
                var denied=await Story(c,StarterStoryOp.Finish,TaskIntent(s,263));Check(!denied.Accepted&&denied.Code=="starter_equipment_required","source equipment gate retained");
                var item=s.State!.Items.Single();s=await Story(c,StarterStoryOp.Equip,new StarterStoryEquipmentRequest{Session=s.InventoryContext!.Session,ExpectedRevision=s.State.Revision,InstanceId=item.InstanceId,ItemGeneration=item.Generation,EquipmentSlot=2});
                Check(s.Accepted&&s.Saved,"owned source weapon equips");s=await Finish(c,"weapons",263);Check(s.State is{Experience:30,Cash:50},"source starter totals");
            }
            await Accept(male,"weapons",264);await Accept(female,"weapons",265);
            await WalkPair(f,male,female,"mens-clothing","womens-clothing");
            var fm=await Finish(male,"mens-clothing",264);var ff=await Finish(female,"womens-clothing",265);
            Check(fm.Menu is{SourceSpawnId:24831,SourceEntryId:1441}&&ff.Menu is{SourceSpawnId:24878,SourceEntryId:1442},"gender branch source contact identities coexist");
            await Accept(male,"mens-clothing",266);await Accept(female,"womens-clothing",267);
            await WalkPair(f,male,female,"accessories");await Finish(male,"accessories",266);await Finish(female,"accessories",267);
            foreach(var c in new[]{male,female})await Accept(c,"accessories",268);
            string from="accessories";
            foreach(var (task,to) in new[]{(268,"medicine"),(269,"general-store"),(270,"yesou"),(271,"city-guard"),(272,"martial-teacher")})
            {
                if(task!=268)foreach(var c in new[]{male,female})await Accept(c,from,task);
                await WalkPair(f,male,female,to);
                if(task==269)await FinishWithFault(f,male,to,task);else await Finish(male,to,task);
                await Finish(female,to,task);from=to;
            }
            var maleDone=await Open(male,"martial-teacher");var femaleDone=await Open(female,"martial-teacher");CheckFinished(maleDone,false);CheckFinished(femaleDone,true);
            lateFinish=TaskIntent(femaleDone,272) with{RequestId="pre-restart-finish"};
            var rejected=await Story(female,StarterStoryOp.Finish,lateFinish);Check(!rejected.Accepted&&rejected.Code=="starter_task_completed","duplicate source completion refused");
            var rejectedAgain=await Story(female,StarterStoryOp.Finish,lateFinish);Check(rejectedAgain.WasReplay&&!rejectedAgain.Accepted&&rejectedAgain.Effects.Count==0,"completion reply replay grants nothing");
            foreach(var (c,unsupportedTask) in new[]{(male,265),(female,264)})
            {var s=await Open(c,"martial-teacher");var r=await Story(c,StarterStoryOp.Accept,TaskIntent(s,unsupportedTask));Check(!r.Accepted&&r.Code=="starter_task_unsupported","no cross-gender branch");}
            await NoGrant(f,male,ids[0],"male");await NoGrant(f,female,ids[1],"female");
            ps=await Passive(passive);Check(ps.Hp>10&&ps.Hp<=ps.MaxHp&&ps.Experience==passiveExperience&&ps.Cash==passiveCash&&ps.PointContribution==25&&ps.PercentContribution==1,"city and active shared writes retain exactly one passive aggregate and tuition");
            Check((await Active(active)).Hp==100&&(await Passive(male)).Hp==100&&(await Passive(female)).Hp==100,"passive regen confined to its canonical owner");
            Check(f.Host.Store.State.AdventurePlayers[ids[3]].Experience==0&&f.Host.Store.State.Gameplay.Actors[ids[3]].Economy!.Cash==0,"story rewards never enter active owner");
            Passed("full-male-and-female-source-city-branches-with-active-impact-passive-regen-and-store-fault");
            pendingIntent=await BeginTraining(f,male,female,passive,active,ids,trainingFirst,trainingCooldown);
            var pending=await Read<ActiveSkillReply>(active,ActiveSkillOp.Cast,pendingIntent);
            Check(pending.Accepted&&pending.Saved&&pending.State!.Target!.Hp==71&&pending.State.Gas==8,"second active pending receipt persists with both completed city branches");
            coldMs=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();ps=await Passive(passive);passiveHp=ps.Hp;passiveSeed=ps.GlobalRandomSeed;activeSeed=f.Host.Store.State.ActiveSkillWorld!.RandomSeed;
            Check(File.ReadAllBytes(f.StoreFile).SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(f.Host.Store.State,BusinessStore.Json)),"all-producer canonical snapshot equals persisted shared bytes");
        }
        await using(var f=Fixture())
        {
            f.Clock.Advance(TimeSpan.FromMilliseconds(coldMs));await f.Host.StartAsync();
            await using var male=await f.Login(auths[0]);await using var female=await f.Login(auths[1]);await using var passive=await f.Login(auths[2]);await using var active=await f.Login(auths[3]);
            var clients=new[]{male,female,passive,active};for(int i=0;i<4;i++)await MergedHostFixture.Select(clients[i],ids[i]);
            CheckFinished(await StoryState(male),false,true);CheckFinished(await StoryState(female),true,true);
            await CheckTrainingCold(f,male,female,ids,trainingFirst,trainingCooldown);
            var ps=await Passive(passive);var ac=await Active(active);
            Check(ps.Hp==passiveHp&&ps.Experience==passiveExperience&&ps.Cash==passiveCash&&ps.GlobalRandomSeed==passiveSeed&&ps.Learned.Single(x=>x.Id==1228).BaseLevel==1&&ps.PointContribution==25&&ps.PercentContribution==1,"cold passive state no catchup grant or aggregate duplication");
            Check(ac.Target!.Hp==71&&ac.Gas==8&&ac.PendingCastId.Length>0&&f.Host.Store.State.ActiveSkillWorld!.RandomSeed==activeSeed,"cold pending active receipt no seed redraw before impact");
            var late=await Story(female,StarterStoryOp.Finish,lateFinish with{RequestId="late-after-restart"});Check(!late.Accepted&&late.Code=="starter_session_stale"&&late.Effects.Count==0,"old source dialogue intent is fenced after cold restart");
            f.Clock.Advance(TimeSpan.FromMilliseconds(400));var resolved=await Until(active,s=>s.PendingCastId=="");
            Check(resolved.Target!.Hp==22&&resolved.Gas==8&&resolved.Events.Count(e=>e.Kind=="Damage")==2,"cold pending active impact exactly once with all services");
            var replay=await Read<ActiveSkillReply>(active,ActiveSkillOp.Cast,pendingIntent with{RequestId="replay-after-restart"});Check(replay.Accepted&&replay.WasReplay&&replay.State!.Target!.Hp==22&&replay.State.Gas==8,"late active intent reconciles without extra debit or impact");
            await NoGrant(f,male,ids[0],"male");await NoGrant(f,female,ids[1],"female");
            await using var replacement=await f.Login(auths[3]);await MergedHostFixture.Select(replacement,ids[3]);
            Check(!(await active.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActionResult>().Success,"superseded active session cannot query selected owner");
            f.Clock.Advance(TimeSpan.FromMilliseconds(1000));var third=await Read<ActiveSkillReply>(replacement,ActiveSkillOp.Cast,CastIntent(await Active(replacement)));Check(third.Accepted&&third.Saved,"third cast admitted on new owned session");
            f.Clock.Advance(TimeSpan.FromMilliseconds(400));var dead=await Until(replacement,s=>s.Target!.Lifecycle=="dead");
            Check(dead.Target!.Hp==0&&dead.Gas==7&&dead.Events.Where(e=>e.Kind=="Damage").Select(e=>e.Damage).SequenceEqual(new[]{49,49,22})&&dead.Events.Count(e=>e.Kind=="Death")==1,"real primary-only death49/49/22 with distinct hurt events");
            Check(f.Host.Store.State.AdventurePlayers[ids[3]].Experience==0&&f.Host.Store.State.Gameplay.Actors[ids[3]].Economy!.Cash==0,"no invented target death awards");
            await CompleteTraining(f,male,female,passive,replacement,ids);
            coldMs=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
            Passed("cold-shared-save-pending-impact-late-intents-replacement-session-and-no-awards");
        }
        await using(var f=Fixture())
        {
            f.Clock.Advance(TimeSpan.FromMilliseconds(coldMs));await f.Host.StartAsync();await using var active=await f.Login(auths[3]);await MergedHostFixture.Select(active,ids[3]);
            var state=await Active(active);Check(state.Target!.Lifecycle=="dead"&&state.Target.Hp==0&&state.Gas==7&&state.Events.Count(e=>e.Kind=="Death")==1,"terminal cold restart no resurrection or replay");
            Check(f.Host.Store.State.CombatSkills.Keys.SequenceEqual(new[]{ids[2]})&&f.Host.Store.State.ActiveSkills.Keys.SequenceEqual(new[]{ids[3]})&&f.Host.Store.State.AdventurePlayers[ids[0]].CityTour!.Completions.Count==7&&f.Host.Store.State.AdventurePlayers[ids[1]].CityTour!.Completions.Count==7,"terminal shared save retains separate complete receipts and QA owners");
            await using var male=await f.Login(auths[0]);await using var female=await f.Login(auths[1]);
            await MergedHostFixture.Select(male,ids[0]);await MergedHostFixture.Select(female,ids[1]);
            await CheckTrainingComplete(f,male,ids[0]);await CheckTrainingComplete(f,female,ids[1]);
            Passed("terminal-all-producer-cold-reopen-with-both-training-receipts");
        }
    }
}
