using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
internal sealed partial class StarterTownSuite
{
    private static async Task<OrdinaryCombatState> Lesson(TrainingHostWire c)=>(await c.Call(OrdinaryCombatOp.StateRequest,new EmptyRequest())).Json<OrdinaryCombatState>();
    private static async Task<ActiveSkillState> Combat(TrainingHostWire c)=>(await c.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
    private static OrdinaryCombatOpenRequest OpenIntent(OrdinaryCombatState s)=>new(){Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision};
    private static OrdinaryCombatLearnRequest LearnIntent(OrdinaryCombatState s)=>new(){RequestId=Guid.NewGuid().ToString("N"),Generation=s.Generation,MovementSession=s.MovementSession,
        PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision};
    private static ActiveSkillCastRequest CastIntent(ActiveSkillState s)=>new(){RequestId=Guid.NewGuid().ToString("N"),CasterGeneration=s.Generation,CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,
        SkillId=35,SkillLevel=1,TargetId=s.Target!.EntityId,TargetGeneration=s.Target.Generation,TargetRevision=s.Target.Revision,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision};
    private async Task<ActiveSkillState> Until(TrainingHostWire c,Func<ActiveSkillState,bool> predicate)
    {for(int n=0;n<160;n++){var s=await Combat(c);if(predicate(s))return s;await Task.Delay(25);}throw new TimeoutException("ordinary_combat_scheduler");}
    internal async Task Run()
    {
        if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");Directory.CreateDirectory(report);Directory.CreateDirectory(temporary);
        try
        {
            var legacy=new ActiveSkillCastRequest{CastSequence=1,ExpectedRevision=2,CasterGeneration=1,TargetId=3500000001,TargetGeneration=1,TargetRevision=3,SkillId=35,SkillLevel=1};
            Check(JsonSerializer.Serialize(legacy)=="{\"CastSequence\":1,\"ExpectedRevision\":2,\"CasterGeneration\":1,\"TargetId\":3500000001,\"TargetGeneration\":1,\"TargetRevision\":3,\"SkillId\":35,\"SkillLevel\":1,\"Version\":1,\"RequestId\":\"\"}","original absent-fence intent serialization preserves historical cast hashes");
            await Journey();
            File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(new{passed=true,assertions,movements,movementTicks,committedHits,committedDeaths,
                policy=OrdinaryCombatTrainingPolicy.Id,scope="real ordinary account source261-273, original martial NPC contact, NEW free GS35L1 lesson, durable combat ownership, whole35/177 practice target, resource/cooldown/death and cold relog; no original sect acquisition or kill rewards",originalGsExecuted=false,seededQaProfile=false,globalGameClaim=false},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine($"PASS ordinary combat {assertions} assertions; original273 deaths {committedDeaths}");
        }
        finally{Directory.Delete(temporary,true);}
    }
    private async Task Journey()
    {
        string save=Path.Combine(temporary,"ordinary");var auth=TrainingHostFixture.Credentials();uint id;long clock;OrdinaryCombatLearnRequest learn=null!;ActiveSkillCastRequest first=null!;
        int finalGas=0,finalHp=0;long finalEvents=0;string namespaceId="";
        string exhaustedSave=Path.Combine(temporary,"exhaustion"),pendingSave=Path.Combine(temporary,"pending-crash");long exhaustClock=0,pendingClock=0;
        await using(var f=new TrainingHostFixture(root,maps,save))
        {
            await f.Host.StartAsync();await using var c=await f.Register(auth);
            var created=await TrainingHostFixture.Create(c,TrainingHostFixture.Intent("习武少侠"));Check(created.Accepted,"ordinary created, no fixture import");id=created.CharacterId;await TrainingHostFixture.Select(c,id);
            var initial=await Lesson(c);Check(initial.Enabled&&initial.Learned.Count==0&&initial.Combat is null,"ordinary lesson unowned before learning");
            await Reject(f,c,OrdinaryCombatOp.Open,OpenIntent(initial),"ordinary_combat_complete273_first");
            await Reject(f,c,ActiveSkillOp.Cast,new ActiveSkillCastRequest{CastSequence=1,ExpectedRevision=1,CasterGeneration=1,TargetId=3_500_000_000L+id,TargetGeneration=1,TargetRevision=1,SkillId=35,SkillLevel=1},"active_profile_not_admitted");
            var story=await OrdinaryChain(f,c,"male");story=await Story(c,StarterStoryOp.Accept,Intent(story,273));Check(story.Accepted,"normal273 accept");
            foreach(int target in new[]{1,2,3}){var training=await Training(c);await Walk(f,c,training.Targets.Single(t=>t.TargetId==target).Position,"target"+target);await Hit(f,c,target);await Hit(f,c,target);await Hit(f,c,target);}
            await WalkNpc(f,c,"martial-teacher");story=await Open(c,"martial-teacher");story=await Story(c,StarterStoryOp.Finish,Intent(story,273));
            Check(story.Accepted&&story.State is{Experience:390,Cash:700,Task3359:11},"source273 earned completion");
            var p=f.Host.Store.State.AdventurePlayers[id];var a=f.Host.Store.State.Gameplay.Actors[id];
            var baselineView=await Lesson(c);
            await MutateNegative(f,c,()=>a.Level=99);
            try{await Reject(f,c,OrdinaryCombatOp.Open,OpenIntent(baselineView),"ordinary_combat_growth_history_unknown");}finally{await MutateNegative(f,c,()=>a.Level=1);}
            await MutateNegative(f,c,()=>a.Potential=1);
            try{await Reject(f,c,OrdinaryCombatOp.Open,OpenIntent(baselineView),"ordinary_combat_growth_history_unknown");}finally{await MutateNegative(f,c,()=>a.Potential=0);}
            await MutateNegative(f,c,()=>p.Sect=1);
            try{await Reject(f,c,OrdinaryCombatOp.Open,OpenIntent(baselineView),"ordinary_combat_profile_unsupported");}finally{await MutateNegative(f,c,()=>p.Sect=0);}
            BusinessStore.Validate(f.Host.Store.State);
            string ordinaryBefore=JsonSerializer.Serialize(new{p.Hp,p.MaxHp,p.Experience,p.Sect,p.Route,p.Inventory,p.Tasks,a.Level,a.Potential,a.Economy,a.Skills,p.StarterTraining,p.CityTour},BusinessStore.Json);
            ExportPrivateFixture(save,auth,id,"before-learning",f.Clock.GetTimestamp());
            var opened=(await c.Call(OrdinaryCombatOp.Open,OpenIntent(await Lesson(c)))).Json<OrdinaryCombatReply>();Check(opened.Accepted&&opened.State!.CanLearn,"actual teacher learning token");
            learn=LearnIntent(opened.State!);
            string oldMenu=story.Menu!.Session;
            var closed=await Story(c,StarterStoryOp.Close,new StarterStoryCloseRequest{Session=oldMenu});Check(closed.Accepted,"current original menu close revokes pending lesson");
            await Reject(f,c,OrdinaryCombatOp.Learn,learn,"ordinary_combat_contact_expired");
            story=await Open(c,"martial-teacher");opened=(await c.Call(OrdinaryCombatOp.Open,OpenIntent(await Lesson(c)))).Json<OrdinaryCombatReply>();Check(opened.Accepted,"fresh menu lesson after close");
            var staleClose=await Story(c,StarterStoryOp.Close,new StarterStoryCloseRequest{Session=oldMenu});Check(!staleClose.Accepted&&staleClose.Code=="starter_session_stale","stale prior close cannot close newer menu");
            Check((await Lesson(c)).LearningToken==opened.State!.LearningToken,"stale close preserves fresh learning capability");
            var older=LearnIntent(opened.State!);story=await Open(c,"martial-teacher");
            await Reject(f,c,OrdinaryCombatOp.Learn,older,"ordinary_combat_contact_expired");
            opened=(await c.Call(OrdinaryCombatOp.Open,OpenIntent(await Lesson(c)))).Json<OrdinaryCombatReply>();Check(opened.Accepted,"reopened original menu gets fresh lesson");learn=LearnIntent(opened.State!);
            await Reject(f,c,OrdinaryCombatOp.Learn,learn with{RequestId=Guid.NewGuid().ToString("N"),LearningToken="invented"},"ordinary_combat_contact_expired");
            await Reject(f,c,OrdinaryCombatOp.Learn,learn with{RequestId=Guid.NewGuid().ToString("N"),Generation=2},"ordinary_combat_revision_stale");
            await f.Fault(c,true);string live=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
            var failed=(await c.Call(OrdinaryCombatOp.Learn,learn)).Json<OrdinaryCombatReply>();Check(!failed.Accepted&&failed.Code=="ordinary_combat_save_failed","learning failed write rejects");
            Check(f.StateJson()==live&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"failed learning no skill/resource/grant mutation");await f.Fault(c,false);
            var learned=(await c.Call(OrdinaryCombatOp.Learn,learn)).Json<OrdinaryCombatReply>();
            Check(learned.Accepted&&learned.Saved&&!learned.WasReplay&&learned.State!.Learned.Single()==new CombatLearnedSkill(35,1,1),"real saved learning after failed-write same-request retry");
            namespaceId=learned.State!.CombatNamespace;Check(namespaceId==OrdinaryCombatTrainingPolicy.Namespace&&namespaceId!="life","explicit combat namespace");
            Check(JsonSerializer.Serialize(new{p.Hp,p.MaxHp,p.Experience,p.Sect,p.Route,p.Inventory,p.Tasks,a.Level,a.Potential,a.Economy,a.Skills,p.StarterTraining,p.CityTour},BusinessStore.Json)==ordinaryBefore,"learning preserves actual source history, equipment, HP, stats, balances and life skills");
            Check(learned.State.Combat is{IsolatedQaProfile:false,SkillId:35,SkillLevel:1,Gas:10}&&p.Route==0&&p.Sect==0,"no mature-QA/faction/route spoof");
            string learnedJson=f.StateJson();var replay=(await c.Call(OrdinaryCombatOp.Learn,learn)).Json<OrdinaryCombatReply>();Check(replay.Accepted&&replay.WasReplay&&f.StateJson()==learnedJson,"learn durable replay no second grant");
            await Reject(f,c,OrdinaryCombatOp.Learn,learn with{RequestId=Guid.NewGuid().ToString("N")},"ordinary_combat_already_learned");
            ExportPrivateFixture(save,auth,id,"learned",f.Clock.GetTimestamp());
            Tamper(f,id);
            // Reuse an actual source task262 equipped item; only the explicitly
            // pinned NEW lesson profile supplies attack inputs, not item bonuses.
            Check(p.Inventory.Equipment.ContainsKey(2),"normal earned bracer remains equipped");
            await Walk(f,c,(await Combat(c)).Target!.Position,"ordinary practice target");
            CopySave(save,exhaustedSave);exhaustClock=f.Clock.GetTimestamp();
            first=CastIntent(await Combat(c));
            await Reject(f,c,ActiveSkillOp.Cast,first with{RequestId=Guid.NewGuid().ToString("N"),MovementSession="stale"},"ordinary_combat_cast_movement_fence_stale");
            await Reject(f,c,ActiveSkillOp.Cast,first with{RequestId=Guid.NewGuid().ToString("N"),SkillId=34},"active_whole_skill_level_conflict");
            await Reject(f,c,ActiveSkillOp.Cast,first with{RequestId=Guid.NewGuid().ToString("N"),CasterGeneration=2},"active_revision_conflict");
            await Reject(f,c,ActiveSkillOp.Cast,first with{RequestId=Guid.NewGuid().ToString("N"),TargetGeneration=2},"active_target_fence_conflict");
            await Reject(f,c,ActiveSkillOp.Cast,first with{RequestId=Guid.NewGuid().ToString("N"),TargetRevision=99},"active_target_fence_conflict");
            var cast=(await c.Call(ActiveSkillOp.Cast,first)).Json<ActiveSkillReply>();Check(cast.Accepted&&cast.Saved&&cast.State!.Gas==9&&cast.Events.Single().Kind=="Cast","ordinary cast spends exactly one gas");
            CopySave(save,pendingSave);pendingClock=f.Clock.GetTimestamp();
            var noRefill=(await c.Call(OrdinaryCombatOp.Learn,learn)).Json<OrdinaryCombatReply>();Check(noRefill.Accepted&&noRefill.WasReplay&&noRefill.State!.Combat!.Gas==9,"lesson replay during accepted cast cannot refill gas");
            var repeated=(await c.Call(ActiveSkillOp.Cast,first)).Json<ActiveSkillReply>();Check(repeated.Accepted&&repeated.WasReplay&&repeated.State!.Gas==9,"cast replay debits once");
            await Reject(f,c,ActiveSkillOp.Cast,CastIntent(await Combat(c)),"ordinary_combat_cast_pending");
            f.Clock.Advance(TimeSpan.FromMilliseconds(1000));var done=await Until(c,s=>s.PendingCastId.Length==0);Check(done.Events.Any(e=>e.Kind=="Completed"),"server scheduler whole-cast completion");
            await Reject(f,c,ActiveSkillOp.Cast,CastIntent(done),"active_cooldown");
            Check(done.Events.Where(e=>e.Kind=="Damage").Sum(e=>e.Damage)==120-done.Target!.Hp,"authoritative HP subtracts Damage once, never Hurt again");
            for(int n=0;done.Target!.Hp>0&&n<9;n++)
            {
                f.Clock.Advance(TimeSpan.FromMilliseconds(2100));var next=await Combat(c);var r=(await c.Call(ActiveSkillOp.Cast,CastIntent(next))).Json<ActiveSkillReply>();Check(r.Accepted&&r.Saved,"next actual paid cast");
                f.Clock.Advance(TimeSpan.FromMilliseconds(1000));done=await Until(c,s=>s.PendingCastId.Length==0);
            }
            Check(done.Target!.Hp==0&&done.Target.Lifecycle=="dead"&&done.Events.Count(e=>e.Kind=="Death")==1,"practice target terminal death exactly once");
            Check(done.Gas==10-f.Host.Store.State.ActiveSkills[id].LastCastSequence,"resource receipt conservation");
            await Reject(f,c,ActiveSkillOp.Cast,CastIntent(done),"active_target_dead");
            finalGas=done.Gas!.Value;finalHp=done.Target.Hp;finalEvents=done.LastEventId;
            Tamper(f,id);BusinessStore.Validate(f.Host.Store.State);
            Check(p.Experience==390&&a.Economy!.Cash==700&&a.Level==1&&a.Skills.Count==0,"practice no XP/loot/cash/life skill grants");
            clock=f.Clock.GetTimestamp();
        }
        await PendingAndExhaustion(auth,id,pendingSave,pendingClock,exhaustedSave,exhaustClock,learn);
        await using(var f=new TrainingHostFixture(root,maps,save,initialClockTicks:clock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(auth);await TrainingHostFixture.Select(c,id);
            var lesson=await Lesson(c);var active=await Combat(c);
            Check(lesson.Learned.Single()==new CombatLearnedSkill(35,1,1)&&lesson.CombatNamespace==namespaceId,"cold learned namespace+levels retained");
            Check(active.Gas==finalGas&&active.Target!.Hp==finalHp&&active.LastEventId==finalEvents&&active.PendingCastId.Length==0,"cold resource/death/events retained, no autoheal/refill/recast");
            var replay=(await c.Call(OrdinaryCombatOp.Learn,learn)).Json<OrdinaryCombatReply>();Check(replay.Accepted&&replay.WasReplay,"cold old lesson intent replay only");
            var replayCast=(await c.Call(ActiveSkillOp.Cast,first)).Json<ActiveSkillReply>();Check(replayCast.Accepted&&replayCast.WasReplay&&replayCast.State!.Gas==finalGas&&replayCast.State.LastEventId==finalEvents,"cold accepted cast replay no reroll");
            var growth=(await c.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>();Check(growth.State is not null&&growth.State.CanUpgrade,"learning does not disable normal growth");
            var cg=growth.State!;
            var upgrade=(await c.Call(OrdinaryGrowthOp.Upgrade,new OrdinaryGrowthRequest{Generation=cg.Generation,ExpectedActorRevision=cg.ActorRevision,ExpectedPlayerRevision=cg.PlayerRevision})).Json<OrdinaryGrowthReply>();
            Check(upgrade.Accepted&&upgrade.Saved&&upgrade.State!.Level==2,"real paid ordinary growth after combat ownership");
            f.Clock.Advance(TimeSpan.FromMilliseconds(1100));
            for(int n=0;n<100;n++){var g=(await c.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>();if(g.State!.PendingTimer==false)break;await Task.Delay(25);}
            var cp=f.Host.Store.State.AdventurePlayers[id];var ca=f.Host.Store.State.Gameplay.Actors[id];
            var craft=(await c.Call(OrdinaryCraftingOp.Start,new OrdinaryCraftingStartRequest{Generation=ca.Generation,ExpectedActorRevision=ca.Revision,ExpectedPlayerRevision=cp.Revision,RecipeId=1})).Json<OrdinaryCraftingReply>();
            Check(craft.Accepted&&craft.Saved,"ordinary life craft can start alongside learned combat namespace");f.Clock.Advance(TimeSpan.FromMilliseconds(3100));
            OrdinaryCraftingReply crafted=craft;for(int n=0;n<100;n++){crafted=(await c.Call(OrdinaryCraftingOp.StateRequest,new EmptyRequest())).Json<OrdinaryCraftingReply>();if(crafted.State?.Pending is null)break;await Task.Delay(25);}
            Check(crafted.State?.LastReceipt is{Status:"completed"}&&ca.Skills.Keys.SequenceEqual(new[]{1})&&f.Host.Store.State.ActiveSkills[id].Learned.Keys.SequenceEqual(new[]{35}),"life skill1 and combat35 independently owned after real crafting");
            Check(cp.CombatResources!.Gas==finalGas&&cp.Hp==100&&cp.Route==0&&cp.Sect==0,"growth and crafting never refill gas or alter HP/route");
            BusinessStore.Validate(f.Host.Store.State);
            Check((await c.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"leave character before normal second creation");
            var female=await TrainingHostFixture.Create(c,TrainingHostFixture.Intent("习武女侠") with{Gender="female",AppearanceId=AdventureInitialPolicy.FemaleAppearanceId,PolicyId=AdventureInitialPolicy.FemaleId,PolicyVersion=AdventureInitialPolicy.FemaleVersion});
            Check(female.Accepted,"ordinary female creation preserved:"+female.Code);await TrainingHostFixture.Select(c,female.CharacterId);
            await Reject(f,c,OrdinaryCombatOp.Open,OpenIntent(await Lesson(c)),"ordinary_combat_male1_only");
        }
    }
    private void Tamper(TrainingHostFixture f,uint id)
    {
        Action<OnlineState>[] changes=[
            s=>s.ActiveSkills[id].OrdinaryTraining!.CombatNamespace="life",
            s=>s.ActiveSkills[id].OrdinaryTraining!.Generation++,
            s=>s.ActiveSkills[id].OrdinaryTraining!.Training273CompletionRevision--,
            s=>s.ActiveSkills[id].OrdinaryTraining!.RequestSha256="bad",
            s=>s.ActiveSkills[id].Learned[35]=new(35,2,2),
            s=>s.ActiveSkills[id].Learned[34]=new(34,1,1),
            s=>s.ActiveSkills[id].Whole!.Profile=s.ActiveSkills[id].Whole!.Profile with{Attack=999},
            s=>s.AdventurePlayers[id].CombatResources!.Gas=s.AdventurePlayers[id].CombatResources!.Gas==0?1:0,
            s=>s.AdventurePlayers[id].Route=4,
            s=>s.AdventurePlayers[id].Sect=1,
            s=>s.Gameplay.Actors[id].Level=99,
            s=>s.Gameplay.Actors[id].Potential=1,
            s=>s.ActiveSkills[id].Target.Hp=119,
            s=>s.ActiveSkills[id].Target.MaxHp=int.MaxValue,
            s=>s.AdventurePlayers[id].CombatResources!.Gas=int.MinValue,
            s=>s.ActiveSkills[id].OrdinaryTraining!.LearnedPosition=AdventureInitialPolicy.Spawn,
            s=>{if(s.ActiveSkills[id].Whole!.Casts.Count>0)s.ActiveSkills[id].Whole!.Casts[0].Intent=s.ActiveSkills[id].Whole!.Casts[0].Intent with{SkillLevel=2};else s.ActiveSkills[id].OrdinaryTraining!.Intent=s.ActiveSkills[id].OrdinaryTraining!.Intent with{ExpectedActorRevision=999};},
            s=>s.ActiveSkills[id].OrdinaryTraining=null];
        foreach(var mutate in changes){var next=JsonSerializer.Deserialize<OnlineState>(f.StateJson(),BusinessStore.Json)!;mutate(next);bool denied=false;try{BusinessStore.Validate(next);}catch(InvalidDataException){denied=true;}Check(denied,"cold tamper rejected");}
    }
    private static void CopySave(string from,string to)
    {
        Directory.CreateDirectory(to);
        foreach(string d in Directory.GetDirectories(from,"*",SearchOption.AllDirectories))Directory.CreateDirectory(Path.Combine(to,Path.GetRelativePath(from,d)));
        foreach(string f in Directory.GetFiles(from,"*",SearchOption.AllDirectories))if(!f.EndsWith(".lock",StringComparison.Ordinal))File.Copy(f,Path.Combine(to,Path.GetRelativePath(from,f)));
    }
    private async Task PendingAndExhaustion(AuthRequest auth,uint id,string crash,long crashClock,string exhaustion,long exhaustionClock,OrdinaryCombatLearnRequest learn)
    {
        // Branches are byte-for-byte genuine durable snapshots, never imported
        // QA actors or invented source completion/skill/resource receipts.
        await using(var f=new TrainingHostFixture(root,maps,crash,initialClockTicks:crashClock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(auth);await TrainingHostFixture.Select(c,id);
            f.Clock.Advance(TimeSpan.FromSeconds(10));var v=await Combat(c);
            Check(v.PendingCastId==""&&v.Gas==9&&v.Target!.Hp==120&&v.Events.Count(e=>e.Kind=="Interrupted")==1,"pending crash load cancels old session, retains one debit and no impact");
            Check(v.Events.Last().Kind=="Completed"&&v.Events.Last().TerminalReason=="logout","pending cold cancellation durably terminal");BusinessStore.Validate(f.Host.Store.State);
        }
        await using(var f=new TrainingHostFixture(root,maps,exhaustion,initialClockTicks:exhaustionClock))
        {
            await f.Host.StartAsync();await using var c=await f.Login(auth);await TrainingHostFixture.Select(c,id);
            for(int n=0;n<10;n++)
            {
                f.Clock.Advance(TimeSpan.FromMilliseconds(2100));var before=await Combat(c);var intent=CastIntent(before);
                if(n==0)await f.Fault(c,true);
                var cast=(await c.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();
                Check(cast.Accepted&&cast.State!.Gas==9-n,"interrupted ordinary cast debit");
                if(n==0)
                {
                    Check(!cast.Saved,"ordinary accepted cast exposes dirty checkpoint");
                    var retry=(await c.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();Check(retry.Accepted&&retry.WasReplay&&retry.State!.Gas==9&&!retry.Saved,"dirty retry does not debit or roll again");
                    await f.Fault(c,false);await Until(c,s=>s.Saved);Check((await Combat(c)).Gas==9,"checkpoint recovery preserves exact debit");
                    // Backward UTC only must neither extend the accepted cast nor
                    // create a non-monotone terminal history when owner leaves.
                    f.Clock.AdjustUtcOnly(TimeSpan.FromMilliseconds(-500));
                }
                Check((await c.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"leave accepted ordinary cast session");
                if(n==0)f.Clock.AdjustUtcOnly(TimeSpan.FromMilliseconds(500));
                f.Clock.Advance(TimeSpan.FromMilliseconds(1000));await TrainingHostFixture.Select(c,id);var after=await Combat(c);
                Check(after.Target!.Hp==120&&after.PendingCastId==""&&after.Events.Last().Kind=="Completed","logout interruption has no delayed main/child hit");
                BusinessStore.Validate(f.Host.Store.State);
            }
            var empty=await Combat(c);Check(empty.Gas==0&&empty.Target!.Hp==120,"finite resource depleted without fictitious refill");
            f.Clock.Advance(TimeSpan.FromMilliseconds(2100));await Reject(f,c,ActiveSkillOp.Cast,CastIntent(await Combat(c)),"active_gas_insufficient");
            var replay=(await c.Call(OrdinaryCombatOp.Learn,learn)).Json<OrdinaryCombatReply>();Check(replay.Accepted&&replay.WasReplay&&replay.State!.Combat!.Gas==0,"relearning replay never refills exhausted resource");
            BusinessStore.Validate(f.Host.Store.State);
        }
    }

    private static void ExportPrivateFixture(string save,AuthRequest auth,uint id,string stage,long ticks)
    {
        string? root=Environment.GetEnvironmentVariable("ORDINARY_COMBAT_QA_EXPORT");if(string.IsNullOrEmpty(root))return;
        string folder=Path.Combine(Path.GetFullPath(root),stage);if(Directory.Exists(folder))throw new InvalidOperationException("fresh private fixture required");
        CopySave(save,Path.Combine(folder,"save"));
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(folder,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        File.WriteAllText(Path.Combine(folder,"private-login.json"),JsonSerializer.Serialize(new{auth.Username,auth.Password,CharacterId=id,ClockTicks=ticks,Stage=stage}));
    }

}
