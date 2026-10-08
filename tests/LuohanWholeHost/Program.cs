using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

if(args.Length is <3 or >4)throw new ArgumentException("usage: LuohanWholeHost.Tests ROOT MAPS FRESH_REPORT");
await new WholeSuite(args).Run();
internal sealed class WholeSuite(string[] args)
{
    private readonly string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),report=Path.GetFullPath(args[2]);
    private readonly string temp=Path.Combine(Path.GetTempPath(),"jianxia2-whole35-"+Guid.NewGuid().ToString("N"));
    private int assertions;private readonly List<string> scenarios=[];
    private void Check(bool okay,string name){assertions++;if(!okay)throw new Exception("FAIL "+name);}
    private static async Task Mutate(ActiveHostFixture f,ActiveHostWire c,Action action)
    {
        string request=Guid.NewGuid().ToString("N");f.Host.BeforeHandle=p=>{if(p.Opcode!=Op.Ping||p.Json<EmptyRequest>().RequestId!=request)return;f.Host.BeforeHandle=null;action();};
        await c.Call(Op.Ping,new EmptyRequest{RequestId=request});
    }
    private static async Task<ActiveSkillState> View(ActiveHostWire c)=>(await c.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
    private static ActiveSkillCastRequest Intent(ActiveSkillState s)=>new(){CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,CasterGeneration=s.Generation,
        TargetId=s.Target!.EntityId,TargetGeneration=s.Target.Generation,TargetRevision=s.Target.Revision,SkillId=35,SkillLevel=s.SkillLevel};
    private static async Task<ActiveSkillReply> Cast(ActiveHostWire c,ActiveSkillCastRequest r)=>(await c.Call(ActiveSkillOp.Cast,r)).Json<ActiveSkillReply>();
    private static void Advance(ActiveHostFixture f,long at){long now=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();if(at>now)f.Clock.Advance(TimeSpan.FromMilliseconds(at-now));}
    private async Task<ActiveSkillState> Until(ActiveHostWire c,Func<ActiveSkillState,bool> predicate)
    {for(int n=0;n<120;n++){var s=await View(c);if(predicate(s))return s;await Task.Delay(25);}throw new TimeoutException("whole production scheduler");}
    private async Task<(ActiveHostWire Client,AuthRequest Auth,uint Id)> Fresh(ActiveHostFixture f,int level=7,LuohanQaProfile? q=null,uint probability=1,uint bytes=0x010d07)
    {
        var auth=ActiveHostFixture.Credentials();var c=await f.Register(auth);var created=await ActiveHostFixture.Create(c,ActiveHostFixture.Intent("罗汉全链"+(f.Host.Store.State.Characters.Count+1)));
        Check(created.Accepted,"ordinary authenticated creation");await ActiveHostFixture.Select(c,created.CharacterId);
        await Mutate(f,c,()=>f.Host.ActiveSkills!.PrepareWholeQa(created.CharacterId,level,q??new(),probability,bytes));
        return(c,auth,created.CharacterId);
    }
    private async Task Test(string name,Func<Task> action){await action();scenarios.Add(name);Console.WriteLine("PASS "+name);}
    internal async Task Run()
    {
        if(Directory.Exists(report))throw new InvalidOperationException("fresh report required");Directory.CreateDirectory(report);Directory.CreateDirectory(temp);
        if(args.Length==4){await PrepareVisual(args[3]);return;}
        try
        {
            await Test("all21-source-rows-learning-vectors-and-two-independent-rngs",Source);
            await Test("all7-levels-whole-authenticated-cast-and-idempotent-terminal",SevenLevels);
            await Test("child178-replaces177-no-fallback-usear0-state103-z0",Replacement);
            await Test("live-current-level-dispatch-l1-l2-modifiers-and-missing-object-fallback",CurrentLevel);
            await Test("movement-explicit-owner-target-death-despawn-map-and-logout-cleanup",Interruptions);
            await Test("save-failure-no-reroll-cold-restart-replay-and-tamper",Persistence);
            await Test("gas-preflight-and-configurable-clock-cleanup",ClockAndGas);
            await Test("revision-time-and-learning-profile-admission-preflight",AdmissionBounds);
            await Test("full32-cast-free-gas-long-status-round-and-wire-domain",StatusCapacity);
            await Test("external-terminal-events-push-without-state-polling",PushOnly);
            await Test("four-owner-protected-expiry-capacity-and-serialization-bound",CapacityProof);
            await Test("idle-lifecycle-reservation-and-push-before-first-cast",IdleLifecycle);
            File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(new{passed=true,assertions,scenarios,policy=LuohanWholePolicy.Id,
                originalGsExecuted=false,originalFullyCompletedSkills=0,transport="authenticated BusinessServer loopback TCP, production scheduler, canonical store",privateStateRemoved=true},new JsonSerializerOptions{WriteIndented=true}));
        }
        finally{Directory.Delete(temp,true);}
        Console.WriteLine(JsonSerializer.Serialize(new{passed=true,assertions}));
    }
    private Task Source()
    {
        using var json=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"tests/ActiveSkillHost/SourceEvidence/skill35-level-vectors.json")));
        foreach(var v in json.RootElement.EnumerateArray())
        {
            int skill=v.GetProperty("skill_id").GetInt32(),level=v.GetProperty("level").GetInt32();var actual=LuohanSource.Row(skill,level);
            Check(actual.DamageVector==v.GetProperty("damage")[0].GetProperty("serialized_source_result").GetString(),$"source{skill}L{level} damage");
            Check(actual.StateVector==v.GetProperty("state")[0].GetProperty("serialized_source_result").GetString(),$"source{skill}L{level} state");
            if(skill==177){Check(actual.SubProbability==v.GetProperty("base").GetProperty("skill_sub_skill1_probability").GetInt32(),"Sub base source");Check(actual.SubFactor==v.GetProperty("base").GetProperty("skill_sub_skill1_factor").GetInt32(),"Sub factor source");}
            if(skill==35){Check(actual.BurstRaw==v.GetProperty("base").GetProperty("skill_burst_time").GetInt32()&&actual.NextWaitRaw==v.GetProperty("base").GetProperty("skill_nextskill_wait_time").GetInt32(),"raw source timing kept distinct");Check(actual.MissileCount==v.GetProperty("missile").GetProperty("skill_missle_num").GetInt32(),"source main impact count");}
        }
        Check(LuohanSource.LearningLevels.SequenceEqual(new[]{12,15,18,21,24,27,30}),"proven learning thresholds");
        Check(LuohanSource.LearningExperience.SequenceEqual(new[]{1500,1500,2700,5100,8700,13500,19500}),"proven exp costs");
        foreach(uint state in new uint[]{0,0xffffff,0x010d07,0x7f80ff,0xff00ff,0x00ff80})
        {
            int a=(int)(state&255);if(a>=128)a-=256;int b=(int)(state>>8&255),c=(int)(state>>16&255);
            int expected=(((a*b+50)*c+b)%256+256)%256%100;var actual=LuohanSubSelection.Draw(state);
            Check(actual.Draw==expected&&((actual.Seed>>16)&255)==(c==255?1:c+1),"independent signed-byte and255 wrap vector");
        }
        foreach(var v in new[]{(Seed:0x010000u,P:8,Order:50,First:0,Second:(int?)50,Next:0x040000u,Selected:177),
            (Seed:0x020000u,P:100,Order:0,First:50,Second:(int?)null,Next:0x040000u,Selected:178),
            (Seed:0x010000u,P:100,Order:50,First:0,Second:(int?)50,Next:0x040000u,Selected:178),
            (Seed:0xff0000u,P:8,Order:6,First:50,Second:(int?)0,Next:0x030000u,Selected:177),
            (Seed:0x010180u,P:25,Order:79,First:1,Second:(int?)23,Next:0x040180u,Selected:178)})
        {
            var r=LuohanSubSelection.Resolve(LuohanSource.Row(177,1),new(){SubAdd105=v.P},v.Seed);
            Check(r.OrderDraw==v.Order&&r.FirstDraw==v.First&&r.SecondDraw==v.Second&&r.SeedAfter==v.Next&&r.SelectedSkill==v.Selected,"retained independent pre-reset byte RNG vector (report not restored)");
        }
        var low=LuohanSubSelection.Resolve(LuohanSource.Row(177,1),new(){SubAdd105=100},0x010d07);
        Check(low.Probability==100&&low.SelectedSkill==178,"L1 base0 explicit modifier can trigger");
        var clamp=LuohanSubSelection.Probability(LuohanSource.Row(177,7),new(){SubAttribute9f=-1000,SubAdd105=100,SubAddE3=4,SubRecordSigned16=-100,SubByteBonus=2});Check(clamp==0,"all explicit modifier terms signed and clamped");
        for(uint seed=0;seed<256;seed++)
        {
            var p0=LuohanSubSelection.Resolve(LuohanSource.Row(177,1),new(),0x010d00|seed);
            Check(p0.SecondDraw is not null&&p0.SelectedSkill==177,"P0 and P2 consume branch draws");
        }
        return Task.CompletedTask;
    }
    private async Task SevenLevels()
    {
        for(int level=1;level<=7;level++)
        {
            await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"levels"+level));await f.Host.StartAsync();var x=await Fresh(f,level);await using var c=x.Client;
            await using var unauth=await ActiveHostWire.Connect(f.Host.Port);Check((await unauth.Call(ActiveSkillOp.Cast,Intent(await View(c)))).Json<ActionResult>().Error=="authentication_required","whole requires authentication");
            var request=Intent(await View(c));var accepted=await Cast(c,request);Check(accepted.Accepted&&accepted.Events.Count==1&&accepted.Events[0].Kind=="Cast"&&accepted.State!.Gas==9,"one accepted cast and one gas debit");
            var owner=f.Host.Store.State.ActiveSkills[x.Id];var cast=owner.Whole!.Casts.Single();Advance(f,cast.Slots[^1].DueMs);
            var done=await Until(c,s=>s.PendingCastId=="");Check(done.Events.Count(e=>e.Kind=="Completed")==1,"one completion");
            Check(cast.Slots.Count==(level<5?2:3)&&cast.Slots.Count(s=>s.Sub is not null)==1,"source main slots and one Sub selection");
            Check(cast.Slots[^1].StageSkill is 177 or 178&&cast.Slots[^1].Status=="resolved","exactly one resolved child");
            int hp=done.Target!.Hp;uint prob=owner.Whole.ProbabilitySeed,bytes=owner.Whole.ByteSeed;long eventId=done.LastEventId;
            var replay=await Cast(c,request with{RequestId=Guid.NewGuid().ToString("N")});Check(replay.WasReplay&&replay.Accepted&&replay.State!.Gas==9&&replay.State.Target!.Hp==hp&&replay.State.LastEventId==eventId,"fresh transport duplicate is durable intent replay");
            Check(owner.Whole.ProbabilitySeed==prob&&owner.Whole.ByteSeed==bytes,"duplicate no RNG draws");
            await Mutate(f,c,()=>ActiveSkillService.Validate(f.Host.Store.State));
            Advance(f,cast.Slots[^1].DueMs+2500);await Until(c,s=>s.Target!.FetterCount==0);await Mutate(f,c,()=>ActiveSkillService.Validate(f.Host.Store.State));
        }
    }
    private async Task Replacement()
    {
        for(int level=1;level<=7;level++)foreach(bool admit in new[]{true,false})
        {
            await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"replacement"+level+admit));await f.Host.StartAsync();var x=await Fresh(f,level,new(){SubAdd105=100,Admit178=admit,Dodge=10000});await using var c=x.Client;
            var r=await Cast(c,Intent(await View(c)));var cast=f.Host.Store.State.ActiveSkills[x.Id].Whole!.Casts.Single();Advance(f,cast.Slots[^1].DueMs);var done=await Until(c,s=>s.PendingCastId=="");var child=cast.Slots[^1];
            Check(child.StageSkill==178&&cast.Slots.All(s=>s.StageSkill!=177),"selected178 replaces177");
            if(admit)
            {Check(child.Impact is{HitRate:null,HitDraw:null,Damage:not null},"178 UseAR0 consumes no hit roll");Check(done.Events.Any(e=>e.StageSkillId==178&&e.Kind=="FetterApplied"),"178 Z0 state103 admitted by explicit NEW handler policy");Check(done.Events.Where(e=>e.StageSkillId==178).All(e=>e.SourcePresentationId==0),"child visuals never forged");}
            else Check(child.Impact is null&&child.Status=="rejected"&&cast.TerminalReason=="child_target_rejected"&&done.Events.All(e=>e.StageSkillId!=177),"178 target rejection has no fallback and no impact draws");
            await Mutate(f,c,()=>ActiveSkillService.Validate(f.Host.Store.State));
        }
    }
    private async Task CurrentLevel()
    {
        foreach(bool available in new[]{true,false})
        {
            await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"current"+available));await f.Host.StartAsync();var x=await Fresh(f,1,new(){SubAdd105=100,Child178Available=available});await using var c=x.Client;
            await Cast(c,Intent(await View(c)));var owner=f.Host.Store.State.ActiveSkills[x.Id];var cast=owner.Whole!.Casts.Single();
            await Mutate(f,c,()=>{owner.Learned[35]=new(35,2,2);f.Host.Store.State.Gameplay.Actors[x.Id].Level=15;f.Host.Store.Save();});Advance(f,cast.Slots[^1].DueMs);await Until(c,s=>s.PendingCastId=="");
            Check(cast.Slots[0].DispatchLevel==1&&cast.Slots[^1].DispatchLevel==2,"child reads supplied current level at dispatch");
            Check(cast.Slots[^1].StageSkill==(available?178:177)&&cast.Slots[^1].Sub!.Probability==100,"L2 modifier and absent-selected-object fallback");
            await Mutate(f,c,()=>ActiveSkillService.Validate(f.Host.Store.State));
        }
    }
    private async Task Interruptions()
    {
        foreach(string reason in new[]{"movement","explicit_interrupt","owner_dead","external_target_death","target_despawned","map_changed","logout"})
        {
            await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"interrupt-"+reason));await f.Host.StartAsync();var x=await Fresh(f);await using var c=x.Client;
            await Cast(c,Intent(await View(c)));var owner=f.Host.Store.State.ActiveSkills[x.Id];var cast=owner.Whole!.Casts.Single();
            if(reason=="logout")await c.Call(Op.Logout,new EmptyRequest());
            else if(reason=="movement")
            {
                var move=await ActiveHostFixture.State(c);var target=move.Position with{X=move.Position.X+1};
                var r=(await c.Call(AdventureMovementOp.Move,ActiveHostFixture.Move(move,target))).Json<AdventureMovementReply>();Check(r.Accepted,"real movement may interrupt NEW whole cast");
            }
            else await Mutate(f,c,()=>{
                if(reason=="explicit_interrupt")f.Host.ActiveSkills!.InterruptWhole(x.Id,reason);
                if(reason=="owner_dead")f.Host.Store.State.AdventurePlayers[x.Id].Hp=0;
                if(reason=="map_changed")f.Host.ActiveSkills!.InterruptWhole(x.Id,"map_changed");
                if(reason=="external_target_death")f.Host.ActiveSkills!.NotifyWholeTargetUnavailable(x.Id,true);
                if(reason=="target_despawned")f.Host.ActiveSkills!.NotifyWholeTargetUnavailable(x.Id,false);
                f.Host.ActiveSkills!.Tick();});
            Check(cast.Status=="completed"&&cast.TerminalReason==reason&&cast.Events.Count(e=>e.Kind=="Completed")==1,"exact cancellation "+reason);
            Check(cast.Slots.All(s=>s.Status=="cancelled"&&s.Sub is null&&s.Impact is null)&&owner.Whole.ProbabilitySeed==owner.Whole.InitialProbabilitySeed&&owner.Whole.ByteSeed==owner.Whole.InitialByteSeed,"cancel before due avoids every RNG");
            Check(f.Host.Store.State.AdventurePlayers[x.Id].CombatResources!.Gas==9,"NEW no refund once admitted");
            ActiveSkillService.Validate(f.Host.Store.State);
        }
        // Target death from actual authoritative damage terminates without child draw.
        await using var lethal=new ActiveHostFixture(root,maps,Path.Combine(temp,"lethal"));await lethal.Host.StartAsync();var y=await Fresh(lethal,7,new(){TargetMaxHp=1});await using var d=y.Client;
        await Cast(d,Intent(await View(d)));var receipt=lethal.Host.Store.State.ActiveSkills[y.Id].Whole!.Casts.Single();Advance(lethal,receipt.Slots[0].DueMs);var death=await Until(d,s=>s.Target!.Hp==0);
        Check(receipt.TerminalReason=="target_dead"&&receipt.Slots[^1].Sub is null&&death.Events.Count(e=>e.Kind=="Death")==1,"real HP death exactly once no child/sub draw");
    }
    private async Task Persistence()
    {
        string save=Path.Combine(temp,"persist");AuthRequest auth;uint id;ActiveSkillCastRequest intent;long due;uint byteAfterFirst;int hpAfterFirst;
        await using(var f=new ActiveHostFixture(root,maps,save))
        {
            await f.Host.StartAsync();var x=await Fresh(f,7,new(){Clock=new(){CancelOnLogout=false},SubAdd105=100});auth=x.Auth;id=x.Id;await using var c=x.Client;
            intent=Intent(await View(c));await f.Fault(c,true);var accepted=await Cast(c,intent);
            Check(accepted.Accepted&&!accepted.Saved&&accepted.State!.Gas==9,"failed acceptance save keeps exact commitment");
            var w=f.Host.Store.State.ActiveSkills[id].Whole!;var cast=w.Casts.Single();uint initial=w.ProbabilitySeed;
            var duplicate=await Cast(c,intent with{RequestId=Guid.NewGuid().ToString("N")});Check(duplicate.WasReplay&&!duplicate.Saved&&w.ProbabilitySeed==initial&&w.ByteSeed==w.InitialByteSeed,"unsaved duplicate no gas or draws");
            await f.Fault(c,false);await Until(c,s=>s.Saved);await f.Fault(c,true);
            Advance(f,cast.Slots[0].DueMs);var impact=await Until(c,s=>s.Events.Any(e=>e.Kind=="Damage"));
            Check(!impact.Saved,"failed impact checkpoint published unsaved");uint p=w.ProbabilitySeed,b=w.ByteSeed;int hp=impact.Target!.Hp;
            await Cast(c,intent with{RequestId=Guid.NewGuid().ToString("N")});Check(w.ProbabilitySeed==p&&w.ByteSeed==b&&f.Host.Store.State.ActiveSkills[id].Target.Hp==hp,"impact retry never rerolls");
            await f.Fault(c,false);await Until(c,s=>s.Saved);hpAfterFirst=hp;byteAfterFirst=b;due=cast.Slots[^1].DueMs;
            ActiveSkillService.Validate(f.Host.Store.State);
        }
        await using(var f=new ActiveHostFixture(root,maps,save))
        {
            await f.Host.StartAsync();await using var c=await f.Login(auth);await ActiveHostFixture.Select(c,id);var pending=await View(c);
            Check(pending.PendingCastId!=""&&pending.Target!.Hp==hpAfterFirst&&pending.Gas==9,"cold restart keeps progressed pending cast");
            var w=f.Host.Store.State.ActiveSkills[id].Whole!;Check(w.ByteSeed==byteAfterFirst,"cold restart preserved unconsumed child RNG");Advance(f,due);
            var done=await Until(c,s=>s.PendingCastId=="");Check(w.Casts.Single().Slots.Count(s=>s.Sub is not null)==1&&done.Events.Count(e=>e.Kind=="Completed")==1,"cold remainder has one Sub and completion");
            var r=await Cast(c,intent with{RequestId=Guid.NewGuid().ToString("N")});Check(r.WasReplay&&r.State!.LastEventId==done.LastEventId,"cold durable replay");
            ActiveSkillService.Validate(f.Host.Store.State);
            string valid=JsonSerializer.Serialize(f.Host.Store.State,BusinessStore.Json);
            Action<OnlineState>[] mutations=[
                s=>s.ActiveSkills[id].Whole!.Casts[0].Slots[^1].Sub=s.ActiveSkills[id].Whole!.Casts[0].Slots[^1].Sub! with{FirstDraw=99},
                s=>s.ActiveSkills[id].Whole!.ByteSeed++,
                s=>s.ActiveSkills[id].Whole!.ProbabilitySeed++,
                s=>s.ActiveSkills[id].Whole!.Casts[0].Slots[0].DueMs++,
                s=>s.ActiveSkills[id].Whole!.Casts[0].GasAfter++,
                s=>s.ActiveSkills[id].Whole!.Casts[0].Slots[^1].StageSkill=177,
                s=>s.ActiveSkills[id].Whole!.Casts[0].Slots[0].Source=s.ActiveSkills[id].Whole!.Casts[0].Slots[0].Source! with{DamageX=999},
                s=>s.ActiveSkills[id].Target.Hp++,
                s=>s.ActiveSkills[id].Whole!.Casts[0].Events.Add(s.ActiveSkills[id].Whole!.Casts[0].Events.Last(e=>e.Kind=="Completed")),
                s=>s.AdventurePlayers[id].CombatResources!.Gas++,
                s=>{var t=s.ActiveSkills[id].Target;t.Fetters.Clear();t.FetterCount=0;t.StateFlags=0;t.FetterDeadlineMs=0;},
                s=>MirrorEvent(s.ActiveSkills[id],"FetterApplied",e=>e with{FetterCount=96}),
                s=>MirrorEvent(s.ActiveSkills[id],"Completed",e=>e with{FetterDeadlineMs=e.FetterDeadlineMs+1}),
                s=>MirrorEvent(s.ActiveSkills[id],"Completed",e=>e with{StageSkillId=178,SourcePresentationId=0})
            ];
            foreach(var mutate in mutations){var bad=JsonSerializer.Deserialize<OnlineState>(valid,BusinessStore.Json)!;mutate(bad);bool refused=false;try{ActiveSkillService.Validate(bad);}catch(InvalidDataException){refused=true;}Check(refused,"cold tampered whole receipt rejected");}
            Advance(f,due+2000);await Until(c,s=>s.Target!.FetterCount==0);var expired=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(f.Host.Store.State,BusinessStore.Json),BusinessStore.Json)!;
            MirrorEvent(expired.ActiveSkills[id],"FetterExpired",e=>e with{StateFlags=2,FetterDeadlineMs=e.FetterDeadlineMs+123});bool rejected=false;
            try{ActiveSkillService.Validate(expired);}catch(InvalidDataException){rejected=true;}Check(rejected,"mirrored expired status metadata rejected by global replay");
        }
    }
    private async Task ClockAndGas()
    {
        await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"clock"));await f.Host.StartAsync();
        var profile=new LuohanQaProfile{GasPercent=100,GasReduction=1,Clock=new(){FirstImpactMs=100,MainSpacingMs=100,ChildOneMainMs=350,ChildTwoMainMs=400,CooldownMs=500,FetterMs=50},SubAdd105=100};
        var x=await Fresh(f,7,profile);await using var c=x.Client;var initial=await View(c);
        var accepted=await Cast(c,Intent(initial));Check(accepted.Accepted&&accepted.State!.Gas==0,"declared percent gas formula evaluated once from before value");
        var cast=f.Host.Store.State.ActiveSkills[x.Id].Whole!.Casts.Single();Check(cast.Slots.Select(s=>s.DueMs-cast.AcceptedMs).SequenceEqual(new long[]{100,200,400}),"named configurable NEW deadlines");
        Advance(f,cast.Slots[^1].DueMs);var done=await Until(c,s=>s.PendingCastId=="");Advance(f,cast.Slots[^1].DueMs+50);await Until(c,s=>s.Target!.FetterCount==0);ActiveSkillService.Validate(f.Host.Store.State);
        await using var empty=new ActiveHostFixture(root,maps,Path.Combine(temp,"nogas"));await empty.Host.StartAsync();var y=await Fresh(empty,1);await using var d=y.Client;
        await Mutate(empty,d,()=>{var s=empty.Host.Store.State;s.ActiveSkills[y.Id].InitialGas=0;s.AdventurePlayers[y.Id].CombatResources!.Gas=0;empty.Host.Store.Save();});
        var no=await Cast(d,Intent(await View(d)));var w=empty.Host.Store.State.ActiveSkills[y.Id].Whole!;
        Check(!no.Accepted&&no.Code=="active_gas_insufficient"&&w.Casts.Count==0&&w.ProbabilitySeed==w.InitialProbabilitySeed&&w.ByteSeed==w.InitialByteSeed,"insufficient gas rejects before either RNG");
    }
    private async Task AdmissionBounds()
    {
        await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"bounds"));await f.Host.StartAsync();var x=await Fresh(f);await using var c=x.Client;
        var state=f.Host.Store.State;var owner=state.ActiveSkills[x.Id];var p=state.AdventurePlayers[x.Id];var a=state.Gameplay.Actors[x.Id];
        foreach(string key in new[]{"owner","target","player","actor","world"})
        {
            long old=key switch{"owner"=>owner.Revision,"target"=>owner.Target.Revision,"player"=>p.Revision,"actor"=>a.Revision,_=>state.ActiveSkillWorld!.Revision};
            await Mutate(f,c,()=>{switch(key){case "owner":owner.Revision=AdventureInitialPolicy.MaximumRevision-1;break;case "target":owner.Target.Revision=AdventureInitialPolicy.MaximumRevision-1;break;case "player":p.Revision=AdventureInitialPolicy.MaximumRevision-1;break;case "actor":a.Revision=AdventureInitialPolicy.MaximumRevision-1;break;default:state.ActiveSkillWorld!.Revision=999999999;break;}});
            var r=await Cast(c,Intent(await View(c)));Check(!r.Accepted&&r.Code=="active_revision_capacity"&&p.CombatResources!.Gas==10&&owner.Whole!.Casts.Count==0,"preflight before mutation "+key);
            await Mutate(f,c,()=>{switch(key){case "owner":owner.Revision=old;break;case "target":owner.Target.Revision=old;break;case "player":p.Revision=old;break;case "actor":a.Revision=old;break;default:state.ActiveSkillWorld!.Revision=old;break;}});
        }
        await Mutate(f,c,()=>a.Level=12);var low=await Cast(c,Intent(await View(c)));Check(!low.Accepted&&low.Code=="active_learning_level_profile_changed","L7 QA cannot silently pass L1 level threshold");await Mutate(f,c,()=>a.Level=30);
        var lastIntent=Intent(await View(c));ActiveSkillReply? late=null;
        await Mutate(f,c,()=>{var start=f.Clock.GetUtcNow();f.Clock.Advance(DateTimeOffset.MaxValue-start);try{late=f.Host.ActiveSkills!.Cast(x.Id,lastIntent);}finally{f.Clock.Advance(start-DateTimeOffset.MaxValue);}});
        Check(late is not null&&!late.Accepted&&late.Code=="active_time_capacity"&&p.CombatResources!.Gas==10&&owner.Whole!.Casts.Count==0,"time capacity rejected before gas or seed writes");
    }
    private async Task PrepareVisual(string mode)
    {
        if(mode is not("prepare-visual-177" or "prepare-visual-178"))throw new ArgumentException("visual mode");
        int branch=mode.EndsWith("178",StringComparison.Ordinal)?178:177;
        string save=Path.Combine(temp,"visual"),credentials=Path.Combine(temp,"visual-credentials.json");
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temp,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        await using(var f=new ActiveHostFixture(root,maps,save))
        {
            await f.Host.StartAsync();var x=await Fresh(f,7,new(){TargetMaxHp=420,SubAdd105=branch==178?100:0,SubRecordSigned16=branch==177?-100:0});await using var c=x.Client;
            File.WriteAllText(credentials,JsonSerializer.Serialize(new{username=x.Auth.Username,password=x.Auth.Password,characterId=x.Id}));
            if(!OperatingSystem.IsWindows())File.SetUnixFileMode(credentials,UnixFileMode.UserRead|UnixFileMode.UserWrite);
        }
        string pointer=Path.Combine(report,"visual-profile.json");File.WriteAllText(pointer,JsonSerializer.Serialize(new{saveDirectory=save,credentialsFile=credentials,policy=LuohanWholePolicy.Id,seed=1,branch,originalAcquisition=false,completedFullSkills=0}));
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(pointer,UnixFileMode.UserRead|UnixFileMode.UserWrite);
        Console.WriteLine(JsonSerializer.Serialize(new{prepared=true,report=pointer}));
    }
    private static ActiveSkillState PublicState(ActiveSkillState source)
    {
        string MapCast(string value)=>value.Length==0?"":$"35-400-1-{value.Split('-')[^1]}";
        var events=source.Events.Select(e=>e with{CasterId=400,CasterGeneration=1,TargetId=3500000400,TargetGeneration=1,
            CastId=MapCast(e.CastId),ImpactId=e.ImpactId.Length==0?"":$"{MapCast(e.CastId)}:{e.StageSlot}"}).ToArray();
        return source with{CharacterId=400,Generation=1,Events=events,PendingCastId=MapCast(source.PendingCastId),Target=source.Target! with{EntityId=3500000400,Generation=1}};
    }
    private async Task StatusCapacity()
    {
        await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"status-capacity"));await f.Host.StartAsync();
        var x=await Fresh(f,7,new(){Attack=1,TargetMaxHp=10000,GasReduction=1,SubAdd105=100,Clock=new(){FetterMs=60000,CancelOnLogout=false}});await using var c=x.Client;
        ActiveSkillState? final=null;
        for(int n=0;n<32;n++)
        {
            var before=await View(c);Advance(f,before.CooldownUntilMs);before=await View(c);var r=await Cast(c,Intent(before));Check(r.Accepted,"status full-round admission "+n+" "+r.Code);Check(WireJson.Encode(r).Length<=FrameCodec.MaxPayload,"whole Reply fits existing wire frame");
            var cast=f.Host.Store.State.ActiveSkills[x.Id].Whole!.Casts[^1];
            if(n==31)
            {
                Advance(f,cast.Slots[0].DueMs);var progressed=await Until(c,s=>s.Events.Any(e=>e.CastId==cast.CastId&&e.StageSlot==1));
                Check(progressed.PendingCastId==cast.CastId&&progressed.Events.Count<=32&&progressed.Target!.FetterCount>32,"late-round pending prefix survives bounded history");
                await c.Call(Op.Logout,new EmptyRequest());await using var resumed=await f.Login(x.Auth);await ActiveHostFixture.Select(resumed,x.Id);var pending=await View(resumed);
                Check(pending.PendingCastId==cast.CastId&&pending.Events.Where(e=>e.CastId==cast.CastId).SequenceEqual(cast.Events),"real relogin retains complete Cast and progressed pending prefix");
                File.WriteAllBytes(Path.Combine(report,"pending-high-fetter-wire-state.json"),WireJson.Encode(PublicState(pending)));
                Advance(f,cast.Slots[^1].DueMs);final=await Until(resumed,s=>s.PendingCastId=="");
                Check(cast.Events.Count(e=>e.Kind=="Completed")==1&&cast.Slots.Count(s=>s.Sub is not null)==1,"relogin future child one draw group and one completion");
                var longest=f.Host.Store.State.ActiveSkills[x.Id].Whole!.Casts.OrderByDescending(z=>z.Events.Count).First();long lastEvent=final.LastEventId;int hp=final.Target!.Hp;
                var replay=await Cast(resumed,longest.Intent with{RequestId=Guid.NewGuid().ToString("N")});
                Check(replay.Accepted&&replay.WasReplay&&replay.Events.SequenceEqual(longest.Events)&&replay.State!.Target!.Hp==hp&&replay.State.LastEventId==lastEvent&&WireJson.Encode(replay).Length<=FrameCodec.MaxPayload,"earlier longest receipt replay and State fit one original-size frame without mutation");
                var blocked=await Cast(resumed,Intent(final));Check(!blocked.Accepted&&blocked.Code=="active_round_cast_capacity","finite32 receipt limit enforced before mutation");
                Check(resumed.Observed.Where(p=>p.Opcode==ActiveSkillOp.Changed).All(p=>p.Payload.Length<=FrameCodec.MaxPayload),"actual Changed packet bounds");
            }
            else{Advance(f,cast.Slots[^1].DueMs);final=await Until(c,s=>s.PendingCastId=="");}
        }
        Check(final!.Target!.FetterCount>32&&final.Target.FetterCount<=96&&final.Gas==10,"legitimate greater-than32 status snapshot with no repeated gas");
        File.WriteAllBytes(Path.Combine(report,"high-fetter-wire-state.json"),WireJson.Encode(PublicState(final)));
        ActiveSkillService.Validate(f.Host.Store.State);
    }
    private static void MirrorEvent(StoredActiveSkillOwner owner,string kind,Func<ActiveSkillEvent,ActiveSkillEvent> edit)
    {
        var cast=owner.Whole!.Casts.First(c=>c.Events.Any(e=>e.Kind==kind));int index=cast.Events.FindIndex(e=>e.Kind==kind);var original=cast.Events[index];var changed=edit(original);cast.Events[index]=changed;
        int retained=owner.Events.FindIndex(e=>e.EventId==original.EventId);if(retained>=0)owner.Events[retained]=changed;
    }
    private async Task PushOnly()
    {
        foreach(string reason in new[]{"explicit_interrupt","external_target_death","target_despawned"})foreach(bool fail in new[]{false,true})
        {
            await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"push-"+reason+fail));await f.Host.StartAsync();var x=await Fresh(f);await using var c=x.Client;
            await Cast(c,Intent(await View(c)));int cursor=c.Observed.Count;
            try{
            if(fail)await f.Fault(c,true);
            await Mutate(f,c,()=>{if(reason=="explicit_interrupt")f.Host.ActiveSkills!.InterruptWhole(x.Id,reason);else f.Host.ActiveSkills!.NotifyWholeTargetUnavailable(x.Id,reason=="external_target_death");});
            var pushed=await c.ActiveChangedAfter(cursor,s=>s.PendingCastId==""&&s.Events.Any(e=>e.Kind=="Completed"&&e.TerminalReason==reason));
            Check(pushed.Saved!=fail&&pushed.Events.Count(e=>e.Kind=="Completed")==1,"push-only terminal notification "+reason+" failure="+fail);
            if(fail){int recovery=c.Observed.Count;await f.Fault(c,false);var saved=await c.ActiveChangedAfter(recovery,s=>s.Saved);Check(saved.LastEventId==pushed.LastEventId,"push-only recovery preserves terminal cursor");}
            Check(f.Host.Store.State.ActiveSkills[x.Id].Whole!.Casts.Single().Slots.All(s=>s.Sub is null&&s.Impact is null),"notification retries never settle cancelled slots");
            }finally{f.Host.Store.BeforeReplace=null;f.Host.ActiveSkills!.Checkpoint();}
        }
    }
    private async Task IdleLifecycle()
    {
        await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"idle-lifecycle"));await f.Host.StartAsync();var x=await Fresh(f);await using var c=x.Client;
        var state=f.Host.Store.State;long activeBefore=OnlineSnapshotCapacity.ActiveSkillSegmentProtectedBytes(state),worldBefore=OnlineSnapshotCapacity.ProtectedBytes(state);
        Check(OnlineSnapshotCapacity.ActiveSkillReserveBytes(state)==2048,"idle target owns both lifecycle reservations before first cast");
        foreach(bool death in new[]{true,false})
        {
            int cursor=c.Observed.Count;await Mutate(f,c,()=>f.Host.ActiveSkills!.NotifyWholeTargetUnavailable(x.Id,death));
            var pushed=await c.ActiveChangedAfter(cursor,s=>s.Target!.Lifecycle==(death?"dead":"despawned"));
            long activeAfter=OnlineSnapshotCapacity.ActiveSkillSegmentProtectedBytes(state),worldAfter=OnlineSnapshotCapacity.ProtectedBytes(state);
            Check(pushed.Events.Count==0&&pushed.LastEventId==0&&pushed.PendingCastId==""&&pushed.Saved,"idle lifecycle pushes state without inventing a cast event");
            Check(activeAfter<=activeBefore&&worldAfter<=worldBefore&&OnlineSnapshotCapacity.ActiveSkillReserveBytes(state)==(death?1024:0),"idle lifecycle consumes its reserved bytes at either exact cap");
            activeBefore=activeAfter;worldBefore=worldAfter;ActiveSkillService.Validate(state);
        }
    }
    private async Task CapacityProof()
    {
        // Actual deepest stored event indentation is14 spaces;16 is a strict
        // overestimate. Numeric widths below exceed the admitted finite domain.
        var worst=new ActiveSkillEvent(long.MaxValue,"35-4294967295-2147483647-32","FetterExpired",35,178,7,11069,uint.MaxValue,int.MaxValue,uint.MaxValue,int.MaxValue,
            long.MaxValue,"interrupted",long.MaxValue,int.MaxValue,int.MaxValue,int.MaxValue,int.MaxValue,int.MaxValue,96,2,long.MaxValue,LuohanWholePolicy.Id)
            {ImpactId="35-4294967295-2147483647-32:3",StageSlot=3,TerminalReason="external_target_death"};
        string serialized=JsonSerializer.Serialize(worst,BusinessStore.Json);int worstBytes=System.Text.Encoding.UTF8.GetByteCount(serialized)+16*(serialized.Count(c=>c=='\n')+1)+20;
        Check(worstBytes<1536,"indented stored event maximum conservative bound");
        // At most96 existing expiry events plus18 remaining slot/state/terminal
        // events (including new state expiries), each possibly stored twice.
        int futureBound=114*2*1536+16*1024;
        Check(futureBound<ActiveSkillService.WholeSnapshotReserveBytes&&96*ActiveSkillService.WholeEventReserveBytes+ActiveSkillService.PendingWholeReserve(3)+2048<ActiveSkillService.WholeSnapshotReserveBytes,"384KiB maximum covers all remaining work and lifecycle");
        await using var f=new ActiveHostFixture(root,maps,Path.Combine(temp,"capacity-proof"));await f.Host.StartAsync();var clients=new List<ActiveHostWire>();
        try
        {
            for(int n=0;n<4;n++)
            {
                var x=await Fresh(f,7,new(){Attack=1,TargetMaxHp=10000,GasReduction=1,SubAdd105=100,Clock=new(){FetterMs=60000}});clients.Add(x.Client);
                Check((await Cast(x.Client,Intent(await View(x.Client)))).Accepted,"each of4 QA owners admits one reserved whole commitment");
            }
            Check(OnlineSnapshotCapacity.ActiveSkillReserveBytes(f.Host.Store.State)==4L*(ActiveSkillService.PendingWholeReserve(3)+2048),"all4 pending-work reservations included globally");
            long activeProtected=OnlineSnapshotCapacity.ActiveSkillSegmentProtectedBytes(f.Host.Store.State),worldProtected=OnlineSnapshotCapacity.ProtectedBytes(f.Host.Store.State);
            Check(!OnlineSnapshotCapacity.CanAdmitActiveSkill(f.Host.Store.State,checked((int)(2*1024*1024-activeProtected+1))),"aggregate2MiB admission preserves all remaining owners");
            Check(!OnlineSnapshotCapacity.CanAdmit(f.Host.Store.State,checked((int)(8*1024*1024-worldProtected+1))),"shared8MiB admission preserves same commitments");
            int before=OnlineSnapshotCapacity.Bytes(f.Host.Store.State);
            Advance(f,400);foreach(var c in clients)await Until(c,s=>s.Events.Any(e=>e.Kind=="FetterApplied"));
            Advance(f,1400);foreach(var c in clients)await Until(c,s=>s.PendingCastId=="");
            long beforeActivePartial=OnlineSnapshotCapacity.ActiveSkillSegmentProtectedBytes(f.Host.Store.State),beforeWorldPartial=OnlineSnapshotCapacity.ProtectedBytes(f.Host.Store.State);
            int beforeLive=f.Host.Store.State.ActiveSkills.Values.Sum(s=>s.Target.FetterCount);
            Advance(f,60400);foreach(var c in clients)await Until(c,s=>s.Events.Any(e=>e.Kind=="FetterExpired"));
            int afterLive=f.Host.Store.State.ActiveSkills.Values.Sum(s=>s.Target.FetterCount);
            long afterActivePartial=OnlineSnapshotCapacity.ActiveSkillSegmentProtectedBytes(f.Host.Store.State),afterWorldPartial=OnlineSnapshotCapacity.ProtectedBytes(f.Host.Store.State);
            Check(afterLive>0&&afterLive<beforeLive&&afterActivePartial<=beforeActivePartial&&afterWorldPartial<=beforeWorldPartial,"partial expiry spends reservations while other statuses remain live");
            // Place unchanged unrelated occupancy at each exact cap using the
            // measured before/after protected byte counts, without adding fake
            // production fields. This algebra is the same predicate used by both
            // live admissions and cold validation.
            long activeBallast=2*1024*1024-beforeActivePartial,worldBallast=8*1024*1024-beforeWorldPartial;
            Check(activeBallast+afterActivePartial<=2*1024*1024&&worldBallast+afterWorldPartial<=8*1024*1024,"partial checkpoint remains admissible with unrelated occupancy filling both exact caps");
            string coldPath=Path.Combine(temp,"capacity-partial-cold");Directory.CreateDirectory(coldPath);File.Copy(f.StoreFile,Path.Combine(coldPath,"business-world.json"));
            await using(var cold=new ActiveHostFixture(root,maps,coldPath))
                Check(cold.Host.Store.State.ActiveSkills.Values.Sum(s=>s.Target.FetterCount)==afterLive,"real cold store opens partially-expired snapshot with remaining work");
            Advance(f,61400);foreach(var c in clients)await Until(c,s=>s.Target!.FetterCount==0);
            Check(OnlineSnapshotCapacity.Bytes(f.Host.Store.State)-before<4L*futureBound&&OnlineSnapshotCapacity.ActiveSkillReserveBytes(f.Host.Store.State)==4*2048,"4-owner settlement and expiry releases combat reservations, keeps bounded target lifecycle");
            ActiveSkillService.Validate(f.Host.Store.State);
            File.WriteAllText(Path.Combine(report,"capacity-proof.json"),JsonSerializer.Serialize(new{worstIndentedEventBytes=worstBytes,eventUpperBound=1536,
                maximumExistingFetterExpiries=96,maximumOtherFutureEvents=18,maximumStoredCopies=2,nonEventAllowance=16*1024,futureBoundBytes=futureBound,
                maximumWholeOwnerReserve=ActiveSkillService.WholeSnapshotReserveBytes,perLiveFetterReserve=ActiveSkillService.WholeEventReserveBytes,perPendingSlotReserve=ActiveSkillService.WholeSlotReserveBytes,pendingTerminalReserve=ActiveSkillService.WholeTerminalReserveBytes,simultaneousOwners=4,activeProtected,worldProtected,beforeLive,afterLive,beforeActivePartial,afterActivePartial,beforeWorldPartial,afterWorldPartial,activeBallast,worldBallast,nearCapTest="exact-cap algebra using measured persisted bytes; ballast is not a production field",actualNetGrowth=OnlineSnapshotCapacity.Bytes(f.Host.Store.State)-before},new JsonSerializerOptions{WriteIndented=true}));
        }
        finally{foreach(var c in clients)await c.DisposeAsync();}
    }
}
