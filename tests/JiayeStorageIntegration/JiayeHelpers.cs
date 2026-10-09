using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;

internal sealed partial class StarterTownSuite
{
    private readonly List<string> scenarios=[];
    private sealed record Checkpoint(string Save,AuthRequest Auth,uint Id,long Ticks,int Rabbit=2);
    private static async Task<OrdinaryCombatState> Lesson(TrainingHostWire c)=>(await c.Call(OrdinaryCombatOp.StateRequest,new EmptyRequest())).Json<OrdinaryCombatState>();
    private static async Task<ActiveSkillState> Combat(TrainingHostWire c)=>(await c.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
    private static async Task<NoviceHuntingState> Hunting(TrainingHostWire c)=>(await c.Call(NoviceHuntingOp.StateRequest,new EmptyRequest())).Json<NoviceHuntingReply>().State!;
    private static ActiveSkillCastRequest CastIntent(ActiveSkillState s,int skill,int? rabbit=null)
    {
        var target=rabbit is int r?s.RabbitTargets.Single(x=>x.EntityId==r):s.Target!;
        return new(){RequestId=Guid.NewGuid().ToString("N"),CasterGeneration=s.Generation,CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,
            SkillId=skill,SkillLevel=1,TargetId=target.EntityId,TargetGeneration=target.Generation,TargetRevision=target.Revision,
            RabbitTarget=target.RabbitTarget,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision};
    }
    private static OrdinaryCombatLearnRequest LearnIntent(OrdinaryCombatState s,int? skill)=>new(){RequestId=Guid.NewGuid().ToString("N"),LessonSkillId=skill,
        Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,
        ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision};
    private async Task<ActiveSkillState> Until(TrainingHostWire c,Func<ActiveSkillState,bool> condition,string label)
    {for(int i=0;i<240;i++){var s=await Combat(c);if(condition(s))return s;await Task.Delay(25);}throw new TimeoutException(label);}
    private static void CopySave(string from,string to)
    {Directory.CreateDirectory(to);foreach(var file in Directory.GetFiles(from))if(!file.EndsWith(".lock",StringComparison.Ordinal))File.Copy(file,Path.Combine(to,Path.GetFileName(file)));}
    private Checkpoint Capture(TrainingHostFixture f,AuthRequest auth,uint id,string name,int rabbit=2)
    {string path=Path.Combine(temporary,name);CopySave(f.Save,path);return new(path,auth,id,f.Clock.GetTimestamp(),rabbit);}
    private static void ExportClientCheckpoint(Checkpoint checkpoint)
    {
        string? configured=Environment.GetEnvironmentVariable("JIAYE_PRIVATE_FIXTURE_DIR");
        if(string.IsNullOrWhiteSpace(configured))return;
        string directory=Path.GetFullPath(configured);
        if(Directory.Exists(directory))throw new InvalidOperationException("fresh_private_fixture_required");
        Directory.CreateDirectory(directory);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(directory,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        CopySave(checkpoint.Save,Path.Combine(directory,"save"));
        string path=Path.Combine(directory,"profile.json");
        File.WriteAllText(path,JsonSerializer.Serialize(new{username=checkpoint.Auth.Username,password=checkpoint.Auth.Password,characterId=checkpoint.Id}));
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(path,UnixFileMode.UserRead|UnixFileMode.UserWrite);
        File.WriteAllText(Path.Combine(directory,"fixture.json"),JsonSerializer.Serialize(new{version=1,clockTicks=checkpoint.Ticks,
            provenance="Unchanged actual authenticated TCP273+35+279/live35 snapshot before learning36; practice target alive, gas9, untouched rabbit2.",originalGsExecuted=false}));
    }
    private async Task<OrdinaryCombatLearnRequest> OpenLesson(TrainingHostWire c,int? skill)
    {
        var s=await Lesson(c);var opened=(await c.Call(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=skill,Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision})).Json<OrdinaryCombatReply>();
        Check(opened.Accepted&&opened.State!.CanLearn,"real contact opens lesson "+skill+":"+opened.Code);return LearnIntent(opened.State!,skill);
    }
    private async Task LearnSecond(TrainingHostFixture f,TrainingHostWire c,uint id)
    {
        await WalkNpc(f,c,"martial-teacher");var intent=await OpenLesson(c,36);
        await Reject(f,c,OrdinaryCombatOp.Learn,intent with{RequestId=Guid.NewGuid().ToString("N"),ExpectedActorRevision=intent.ExpectedActorRevision-1},"ordinary_combat_revision_stale");
        await Reject(f,c,OrdinaryCombatOp.Learn,intent with{RequestId=Guid.NewGuid().ToString("N"),LearningToken=new string('f',64)},"ordinary_combat_contact_expired");
        await Reject(f,c,OrdinaryCombatOp.Learn,intent with{RequestId=Guid.NewGuid().ToString("N"),MovementSession=new string('f',32)},"ordinary_combat_contact_expired");
        var p=f.Host.Store.State.AdventurePlayers[id];var old=SecondCombatLessonPolicy.Copy(f.Host.Store.State.ActiveSkills[id]);
        var rewind=TimeSpan.FromMilliseconds(SecondCombatLessonPolicy.LatestRecordedTime(p,old)-f.Clock.GetUtcNow().ToUnixTimeMilliseconds()-1);
        f.Clock.AdjustUtcOnly(rewind);
        try{await Reject(f,c,OrdinaryCombatOp.Learn,intent with{RequestId=Guid.NewGuid().ToString("N")},"ordinary_combat_clock_regressed");}
        finally{f.Clock.AdjustUtcOnly(-rewind);}
        string resources=SecondCombatLessonPolicy.Hash(p.CombatResources),inventory=SecondCombatLessonPolicy.Hash(p.Inventory);long exp=p.Experience,cash=f.Host.Store.State.Gameplay.Actors[id].Economy!.Cash!.Value;
        var reply=(await c.Call(OrdinaryCombatOp.Learn,intent)).Json<OrdinaryCombatReply>();
        Check(reply.Accepted&&reply.Saved&&reply.State!.Learned.Select(x=>x.Id).SequenceEqual(new[]{35,36}),"genuine free second lesson saved:"+reply.Code);
        var owner=f.Host.Store.State.ActiveSkills[id];
        Check(owner.SecondLesson is not null&&SecondCombatLessonPolicy.Hash(owner.SecondLesson.PrefixOwner)==SecondCombatLessonPolicy.Hash(old),"exact immutable pre-lesson owner captured");
        Check(resources==SecondCombatLessonPolicy.Hash(p.CombatResources)&&inventory==SecondCombatLessonPolicy.Hash(p.Inventory)&&p.Experience==exp&&f.Host.Store.State.Gameplay.Actors[id].Economy!.Cash==cash,"second lesson never refills gas or charges native cost");
        Check(owner.LastCastSequence==old.LastCastSequence&&owner.InitialGas==old.InitialGas&&owner.CooldownUntilMs==old.CooldownUntilMs&&
            owner.Whole!.ProbabilitySeed==old.Whole!.ProbabilitySeed&&owner.Whole.ByteSeed==old.Whole.ByteSeed&&SecondCombatLessonPolicy.Hash(owner.Target)==SecondCombatLessonPolicy.Hash(old.Target),"same cast sequence cooldown RNG target initial gas");
        string live=f.StateJson();byte[] disk=File.ReadAllBytes(f.StoreFile);
        var replay=(await c.Call(OrdinaryCombatOp.Learn,intent)).Json<OrdinaryCombatReply>();
        Check(replay.Accepted&&replay.WasReplay&&f.StateJson()==live&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"second lesson duplicate exact replay no second grant");
        await Reject(f,c,OrdinaryCombatOp.Learn,intent with{RequestId=Guid.NewGuid().ToString("N")},"ordinary_combat_already_learned");
        BusinessStore.Validate(f.Host.Store.State);
    }
    private async Task RunOriginalJiayeSuite()
    {
        if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");Directory.CreateDirectory(report);Directory.CreateDirectory(temporary);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            SourceVectors();Console.WriteLine("PASS pinned GS36 source vectors");await JourneySecond();
            File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(new{passed=true,assertions,movements,movementTicks,committedHits,committedDeaths,scenarios,
                provenance="Real TCP ordinary creation, source261–279,273 deaths, original local GS35 lesson and NEW GS36 second lesson. No positive-state injection or RNG reset.",
                skillScope="36L1 only; root300ms/child600ms/shared2000ms clock are NEW, child179 logical only; native acquisition blocked.",originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine("PASS JiayeSecondLesson "+assertions);
        }
        finally{Directory.Delete(temporary,true);}
    }
    private async Task JourneySecond()
    {
        var auth=TrainingHostFixture.Credentials();string save=Path.Combine(temporary,"genuine");uint id;Checkpoint first,oldLive,second;long ticks;
        await using(var f=new TrainingHostFixture(root,maps,save))
        {
            await f.Host.StartAsync();await using var c=await f.Register(auth);var created=await TrainingHostFixture.Create(c,TrainingHostFixture.Intent("迦叶少侠"));
            Check(created.Accepted,"real ordinary creation");id=created.CharacterId;await TrainingHostFixture.Select(c,id);
            var state=await Lesson(c);await Reject(f,c,OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=36,Generation=state.Generation,MovementSession=state.MovementSession,PositionRevision=state.PositionRevision},"ordinary_combat_complete273_first");
            var story=await OrdinaryChain(f,c,"male");story=await Story(c,StarterStoryOp.Accept,Intent(story,273));Check(story.Accepted,"actual273 admission");
            foreach(int target in new[]{1,2,3}){await Walk(f,c,(await Training(c)).Targets.Single(x=>x.TargetId==target).Position,"273 target"+target);for(int n=0;n<3;n++)await Hit(f,c,target);}
            await WalkNpc(f,c,"martial-teacher");story=await Open(c,"martial-teacher");story=await Story(c,StarterStoryOp.Finish,Intent(story,273));Check(story.Accepted,"actual273 completion");
            state=await Lesson(c);await Reject(f,c,OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=36,Generation=state.Generation,MovementSession=state.MovementSession,PositionRevision=state.PositionRevision},"ordinary_combat_first_lesson_required");
            var firstIntent=await OpenLesson(c,null);var learned=(await c.Call(OrdinaryCombatOp.Learn,firstIntent)).Json<OrdinaryCombatReply>();
            Check(learned.Accepted&&learned.State!.Learned.Single()==new CombatLearnedSkill(35,1,1),"genuine original35 acquisition");
            first=Capture(f,auth,id,"first35");Console.WriteLine("PASS genuine273 and original35 acquisition");
            await Through279(f,c);await Walk(f,c,(await Hunting(c)).Targets.Single(x=>x.TargetId==10).Position,"v1 rabbit10");await Basic(f,c,10);
            await CastAndResolve(f,c,35,1); // Existing v2 history before the second lesson.
            await WalkNpc(f,c,"martial-teacher");oldLive=Capture(f,auth,id,"old-live35");ExportClientCheckpoint(oldLive);await LearnSecond(f,c,id);Console.WriteLine("PASS genuine old live35 to second36 learning");
            await Walk(f,c,(await Combat(c)).Target!.Position,"new36 practice");await CastAndResolve(f,c,36,null);
            bool childKill=false;
            for(int rabbit=2;rabbit<=5&&!childKill;rabbit++)
            {
                await Walk(f,c,(await Hunting(c)).Targets.Single(x=>x.TargetId==rabbit).Position,"new36 rabbit"+rabbit);
                if(rabbit==2){f.Clock.Advance(TimeSpan.FromMilliseconds(2100));await Task.Delay(125);second=Capture(f,auth,id,"second36",rabbit);await FaultBranches(second);Console.WriteLine("PASS 36 root/child replace fault branches");await LifecycleBranches(second);Console.WriteLine("PASS 36 connection/cold lifecycle branches");}
                var cast=await CastAndResolve(f,c,36,rabbit);childKill=cast.Slots.Single(x=>x.Slot==3).Impact?.Damage?.HpAfter==0;
                while((await Hunting(c)).Targets.Single(x=>x.TargetId==rabbit).Hp>0)await Basic(f,c,rabbit);
            }
            Check(childKill,"genuine unchanged RNG produces root35 plus child15 terminal within shared gas10");
            await CastAndResolve(f,c,35,6); // Exact old root49 behavior after new ownership.
            TamperCopies(f,id);BusinessStore.Validate(f.Host.Store.State);ticks=f.Clock.GetTimestamp();
            scenarios.Add("new36 after old live35: exact prefix replay, mixed35/36 practice and real rabbits, 300/600ms source/RNG, basic/skill exclusivity, no native costs");
        }
        await using(var cold=new TrainingHostFixture(root,maps,save,initialClockTicks:ticks))
        {await cold.Host.StartAsync();await using var c=await cold.Login(auth);await TrainingHostFixture.Select(c,id);Check((await Combat(c)).LearnedSkills?.Select(x=>x.Id).SequenceEqual(new[]{35,36})==true,"cold two-skill ownership");BusinessStore.Validate(cold.Host.Store.State);}
        await ZeroGasBranch(first);Console.WriteLine("PASS genuine zero-gas second learning");
        await BeforePromotionBranch(first);Console.WriteLine("PASS second learning before rabbit promotion");
        await LessonFaultBranches(oldLive);Console.WriteLine("PASS second lesson replace fault branches");
        await MatureHistoryBranch(oldLive);Console.WriteLine("PASS mature history and reciprocal provenance");
    }
    private async Task<StoredLuohanCast> CastAndResolve(TrainingHostFixture f,TrainingHostWire c,int skill,int? rabbit)
    {
        var active=await Combat(c);await Walk(f,c,rabbit is int r?(await Hunting(c)).Targets.Single(x=>x.TargetId==r).Position:active.Target!.Position,"cast "+skill);
        f.Clock.Advance(TimeSpan.FromMilliseconds(2100));await Task.Delay(125);active=await Combat(c);
        var owner=f.Host.Store.State.ActiveSkills[active.CharacterId];var q=rabbit is null?owner.Whole!.Profile:RabbitCombatPolicy.Profile;var target=rabbit is int rid?active.RabbitTargets.Single(x=>x.EntityId==rid):active.Target!;
        var row=PlayableSkillRegistry.Row(skill,1);var oracle=LuohanSource.Resolve(row,q,target.Hp,owner.Whole!.ProbabilitySeed);
        var sub=LuohanSubSelection.Resolve(PlayableSkillRegistry.Row(PlayableSkillRegistry.Child(skill),1),q,owner.Whole.ByteSeed);
        var childOracle=LuohanSource.Resolve(PlayableSkillRegistry.Row(sub.SelectedSkill,1),q,oracle.Damage?.HpAfter??target.Hp,oracle.SeedAfter);
        var intent=CastIntent(active,skill,rabbit);
        if(owner.SecondLesson is{} lesson)
        {
            var rewind=TimeSpan.FromMilliseconds(lesson.Receipt.LearnedUnixMs-f.Clock.GetUtcNow().ToUnixTimeMilliseconds()-1);
            f.Clock.AdjustUtcOnly(rewind);
            try{await Reject(f,c,ActiveSkillOp.Cast,intent with{RequestId=Guid.NewGuid().ToString("N")},"active_clock_regressed");}
            finally{f.Clock.AdjustUtcOnly(-rewind);}
        }
        await Reject(f,c,ActiveSkillOp.Cast,intent with{RequestId=Guid.NewGuid().ToString("N"),SkillId=179},"active_whole_skill_level_conflict");
        await Reject(f,c,ActiveSkillOp.Cast,intent with{RequestId=Guid.NewGuid().ToString("N"),SkillLevel=2},"active_whole_skill_level_conflict");
        var cast=(await c.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();Check(cast.Accepted&&cast.Saved&&cast.State!.Gas==active.Gas-1,"root single gas:"+skill+":"+cast.Code);
        var replay=(await c.Call(ActiveSkillOp.Cast,intent)).Json<ActiveSkillReply>();Check(replay.Accepted&&replay.WasReplay&&replay.State!.Gas==active.Gas-1,"cast exact replay no second debit");
        await Reject(f,c,ActiveSkillOp.Cast,CastIntent(await Combat(c),skill==35?36:35,rabbit),"ordinary_combat_cast_pending","active_cast_pending");
        if(rabbit is int local)await Reject(f,c,NoviceHuntingOp.Attack,BasicIntent(await Hunting(c),local),"active_cast_pending");
        int rootMs=skill==35?400:300,childMs=skill==35?900:600;string castId=cast.State!.PendingCastId;
        f.Clock.Advance(TimeSpan.FromMilliseconds(rootMs-1));await Task.Delay(125);Check(owner.Whole.Casts.Single(x=>x.CastId==castId).Slots[0].Status=="pending","root exact pre-deadline");
        f.Clock.Advance(TimeSpan.FromMilliseconds(1));await Until(c,s=>s.Events.Any(e=>e.CastId==castId&&e.StageSlot==1&&e.Kind is "Damage" or "Miss"),"root due");
        var current=f.Host.Store.State.ActiveSkills[active.CharacterId].Whole!.Casts.Single(x=>x.CastId==castId);Check(current.Slots[0].Impact==oracle,"exact root source+RNG trace");
        if(current.Status=="pending")
        {
            f.Clock.Advance(TimeSpan.FromMilliseconds(childMs-rootMs-1));await Task.Delay(125);Check(current.Slots[1].Status=="pending","child exact pre-deadline");
            f.Clock.Advance(TimeSpan.FromMilliseconds(1));await Until(c,s=>s.PendingCastId=="","child due");
            current=f.Host.Store.State.ActiveSkills[active.CharacterId].Whole!.Casts.Single(x=>x.CastId==castId);
            Check(current.Slots[1].Sub==sub&&current.Slots[1].Impact==childOracle,"exact child byte consumption+source RNG");
        }
        Check(current.Events.All(e=>e.RootSkillId==skill&&e.SourcePresentationId==(e.StageSkillId==skill?(skill==35?11069:11070):0)),"root presentation bridge, child logical only");
        Check(f.Host.Store.State.AdventurePlayers[active.CharacterId].CombatResources!.Gas==active.Gas-1,"child does not debit gas");
        var completed=await Combat(c);if((rabbit is int rr?completed.RabbitTargets.Single(x=>x.EntityId==rr).Hp:completed.Target!.Hp)>0)
            await Reject(f,c,ActiveSkillOp.Cast,CastIntent(completed,skill==35&&completed.LearnedSkills is not null?36:skill,rabbit),"active_cooldown");
        BusinessStore.Validate(f.Host.Store.State);return current;
    }
    private static NoviceHuntingAttackRequest BasicIntent(NoviceHuntingState s,int id)=>new(){RequestId=Guid.NewGuid().ToString("N"),Session=s.Session,ExpectedRevision=s.Revision,TargetId=id,TargetGeneration=1};
    private async Task Basic(TrainingHostFixture f,TrainingHostWire c,int id)
    {f.Clock.Advance(TimeSpan.FromMilliseconds(700));await Task.Delay(125);var before=await Hunting(c);var r=(await c.Call(NoviceHuntingOp.Attack,BasicIntent(before,id))).Json<NoviceHuntingReply>();Check(r.Accepted&&r.Saved,"real capped basic:"+r.Code);}
}
