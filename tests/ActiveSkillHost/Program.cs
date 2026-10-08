using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

if(args.Length is <3 or >4)throw new ArgumentException("usage: ActiveSkillHost.Tests ROOT MAPS FRESH_REPORT [prepare-visual], or ROOT MAPS CONFIG.json serve-visual-fault");
await new Suite(args).Run();
internal sealed class Suite(string[] args)
{
    private readonly string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),report=Path.GetFullPath(args[2]);
    private readonly string temp=Path.Combine(Path.GetTempPath(),"jianxia2-active35-"+Guid.NewGuid().ToString("N"));
    private int assertions;private readonly List<string> scenarios=[];
    private void Check(bool condition,string name){assertions++;if(!condition)throw new Exception("FAIL: "+name);}
    private ActiveHostFixture Fixture(string name,uint seed=1)=>new(root,maps,Path.Combine(temp,name),seed:seed);
    private async Task Test(string name,Func<Task> test){await test();scenarios.Add(name);Console.WriteLine("PASS "+name);}
    private static async Task<ActiveSkillState> View(ActiveHostWire c)=>(await c.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();
    private static ActiveSkillCastRequest Intent(ActiveSkillState s)=>new(){CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,
        CasterGeneration=s.Generation,TargetId=s.Target!.EntityId,TargetGeneration=s.Target.Generation,TargetRevision=s.Target.Revision,SkillId=35,SkillLevel=1};
    private static async Task<ActiveSkillReply> Cast(ActiveHostWire c,ActiveSkillCastRequest request)=>(await c.Call(ActiveSkillOp.Cast,request)).Json<ActiveSkillReply>();
    private static async Task Mutate(ActiveHostFixture f,ActiveHostWire c,Action action)
    {
        string id=Guid.NewGuid().ToString("N");f.Host.BeforeHandle=p=>{if(p.Opcode!=Op.Ping||p.Json<EmptyRequest>().RequestId!=id)return;f.Host.BeforeHandle=null;action();};
        await c.Call(Op.Ping,new EmptyRequest{RequestId=id});
    }
    private async Task<(ActiveHostWire Client,AuthRequest Auth,uint Id)> Fresh(ActiveHostFixture f,string name,bool qa=true,int initialGas=10)
    {
        var auth=ActiveHostFixture.Credentials();var c=await f.Register(auth);var created=await ActiveHostFixture.Create(c,ActiveHostFixture.Intent(name));
        Check(created.Accepted&&created.Saved,"real ordinary creation before explicit QA");
        await ActiveHostFixture.Select(c,created.CharacterId);
        if(qa)await Mutate(f,c,()=>f.Host.ActiveSkills!.PrepareIsolatedQa(created.CharacterId,initialGas));
        return(c,auth,created.CharacterId);
    }
    private async Task<ActiveSkillState> Until(ActiveHostWire c,Func<ActiveSkillState,bool> predicate)
    {
        for(int i=0;i<100;i++){var s=await View(c);if(predicate(s))return s;await Task.Delay(40);}
        throw new TimeoutException("production active scheduler did not reach expected state");
    }
    private static void AdvanceTo(ActiveHostFixture f,long milliseconds)
    {
        long now=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();if(milliseconds<now)throw new Exception("test clock cannot regress");
        f.Clock.Advance(TimeSpan.FromMilliseconds(milliseconds-now));
    }
    internal async Task Run()
    {
        if(args.Length==4&&args[3]=="serve-visual-fault"){await ServeVisualFault();return;}
        if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");Directory.CreateDirectory(report);Directory.CreateDirectory(temp);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temp,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        if(args.Length==4){if(args[3]!="prepare-visual")throw new ArgumentException("unknown mode");await PrepareVisual();return;}
        try
        {
            await Test("source-type1-gas-level1-vectors-and-overflow-boundary",Arithmetic);
            await Test("real-auth-normal-no-auto-school-and-host-input-fences",NormalAndGates);
            await Test("real-delayed-damage-distinct-hurt-fetter-stack-expiry-death-no-awards",Live);
            await Test("real-miss-and-gas-rejection-no-client-settlement",MissAndGas);
            await Test("real-failed-save-recovery-replay-cold-restart-and-tamper",Persistence);
            await Test("real-pending-cast-cold-restart-exactly-once",PendingRestart);
            await Test("isolated-qa-owner-cap-refuses-before-mutation",Capacity);
            File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(new{passed=true,assertions,scenarios,
                transport="Actual BusinessServer authenticated loopback TCP and production background scheduler",
                policy=ActiveSkillService.Policy,originalGsExecuted=false,fullSkillParity=false,privateStateRemoved=true},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine(JsonSerializer.Serialize(new{passed=true,assertions}));
        }
        finally{Directory.Delete(temp,true);}
    }
    private Task Arithmetic()
    {
        using var provenance=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"tests/ActiveSkillHost/SourceEvidence/provenance.json")));
        foreach(var item in provenance.RootElement.GetProperty("files").EnumerateArray())
        {
            byte[] bytes=File.ReadAllBytes(Path.Combine(root,"tests/ActiveSkillHost/SourceEvidence",item.GetProperty("file").GetString()!));
            Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==item.GetProperty("sha256").GetString(),"copied pinned source-vector manifest identity");
        }
        using var source=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"tests/ActiveSkillHost/SourceEvidence/golden-vectors.json")));
        foreach(var v in source.RootElement.GetProperty("defense").EnumerateArray())
        {
            var i=v.GetProperty("input");var e=v.GetProperty("expected");
            var d=ActiveSkillArithmetic.Defense(i.GetProperty("F").GetInt32(),i.GetProperty("T_slot_0x1a").GetInt32(),i.GetProperty("T_slot_0x9d").GetInt32(),i.GetProperty("A_slot_0xd1").GetInt32());
            Check(d.Fixed==e.GetProperty("fixed_component").GetInt32()&&d.Percent==e.GetProperty("percent_component").GetInt32()&&d.Total==e.GetProperty("total_defense").GetInt32()&&d.Applied==e.GetProperty("applied_defense").GetInt32()&&d.Residual==e.GetProperty("residual_before_later_modifiers").GetInt64(),"pinned independent Type1 "+v.GetProperty("name"));
        }
        foreach(var v in source.RootElement.GetProperty("gas").EnumerateArray())
        {
            var i=v.GetProperty("input");if(i.GetProperty("fifth_arg_skip").GetBoolean())continue;
            Check(ActiveSkillArithmetic.GasCost(i.GetProperty("resolved_cost_index_36").GetInt32(),i.GetProperty("A_slot_0x10e").GetInt32(),i.GetProperty("raw_cost_index_37").GetInt32(),i.GetProperty("gas").GetInt32())==v.GetProperty("expected").GetProperty("calculated_cost").GetInt32(),"pinned independent gas "+v.GetProperty("name"));
        }
        using var levels=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"tests/ActiveSkillHost/SourceEvidence/skill35-level-vectors.json")));
        var l1=levels.RootElement.EnumerateArray().Single(x=>x.GetProperty("skill_id").GetInt32()==35&&x.GetProperty("level").GetInt32()==1);
        var factors=l1.GetProperty("damage")[0].GetProperty("factors");Check(factors.GetProperty("damage_factor_x").GetInt32()==95&&factors.GetProperty("probability_factor_b").GetInt32()==20,"source main L1 coefficients");
        Check(l1.GetProperty("state")[0].GetProperty("factors").GetProperty("probability_factor_x").GetInt32()==25,"source main P25 never omitted");
        var damage=ActiveSkillArithmetic.ResolvePrimary(100,120,1);Check(damage.Factor==95&&damage.Defense==new Type1Defense(18,28,46,46,49)&&damage.Damage==49&&damage.HpAfter==71,"full admitted Type1 numeric vector");
        Check(ActiveSkillArithmetic.ResolvePrimary(100,22,1).Damage==22,"last damage capped at authoritative HP");
        Check(ActiveSkillArithmetic.ResolvePrimary(100,120,1,fixedSlot1a:5000,percentSlot9d:0).Damage==1,"fully defended source minimum1 preserved");
        bool overflow=false;try{ActiveSkillArithmetic.Defense(int.MaxValue,20,30,10);}catch(OverflowException){overflow=true;}Check(overflow,"source int32 intermediate overflow rejected");
        var p=AdventureInitialPolicy.Spawn;Check(ActiveSkillService.InRange(p,p with{XQ16=p.XQ16+144*AdventurePosition.Scale/32}),"nominal native boundary144 accepted");
        Check(!ActiveSkillService.InRange(p,p with{XQ16=p.XQ16+145*AdventurePosition.Scale/32})&&!ActiveSkillService.InRange(p,p with{Map=200}),"range145 and foreignmap rejected");
        return Task.CompletedTask;
    }
    private async Task NormalAndGates()
    {
        await using var f=Fixture("gates");await f.Host.StartAsync();var ordinary=await Fresh(f,"普通新手",false);await using var c=ordinary.Client;
        var normal=await View(c);Check(!normal.Enabled&&normal.Gas is null&&normal.SkillId==0&&normal.Hp==100,"ordinary actor receives no combat defaults");
        var player=f.Host.Store.State.AdventurePlayers[ordinary.Id];Check(player.Sect==0&&player.Route==0&&player.CombatResources is null&&f.Host.Store.State.Gameplay.Actors[ordinary.Id].Level==1,"ordinary school level resources unchanged");
        var rejected=await Cast(c,new(){CastSequence=1,ExpectedRevision=0,CasterGeneration=1,TargetId=3500000001,TargetGeneration=1,TargetRevision=1,SkillId=35,SkillLevel=1});Check(!rejected.Accepted&&rejected.Code=="active_profile_not_admitted","normal cannot mint GS35");
        await using var outsider=await ActiveHostWire.Connect(f.Host.Port);Check((await outsider.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActionResult>().Error=="authentication_required","active authentication enforced");
        var x=await Fresh(f,"罗汉拳围栏");await using var q=x.Client;var s=await View(q);var intent=Intent(s);
        Check((await c.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=x.Id})).Json<ActionResult>().Error=="character_not_owned","foreign account ownership enforced");
        foreach(var bad in new[]{intent with{TargetGeneration=2},intent with{TargetId=intent.TargetId+1},intent with{TargetRevision=2},intent with{CasterGeneration=2},intent with{ExpectedRevision=999},intent with{SkillId=177},intent with{SkillLevel=2}})
            Check(!(await Cast(q,bad)).Accepted,"unsupported intent refused without side effects");
        Check((await View(q)).Gas==10&&f.Host.Store.State.ActiveSkillWorld!.RandomSeed==1,"rejections consume neither resources nor randomness");
        string raw=JsonSerializer.Serialize(intent with{RequestId="forged"},new JsonSerializerOptions(JsonSerializerDefaults.Web));raw=raw[..^1]+",\"damage\":999,\"hpAfter\":0}";
        Check((await q.Raw(ActiveSkillOp.Cast,raw)).Json<ActionResult>().Error=="malformed_payload","client amounts/HP rejected by strict wire");
    }
    private async Task Live()
    {
        await using var f=Fixture("live");await f.Host.StartAsync();var x=await Fresh(f,"罗汉拳实打");await using var c=x.Client;
        long exp=f.Host.Store.State.AdventurePlayers[x.Id].Experience;long? cash=f.Host.Store.State.Gameplay.Actors[x.Id].Economy!.Cash;string tasks=JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[x.Id].Tasks);
        var before=await View(c);var intent=Intent(before) with{RequestId="first-live-cast"};var cast=await Cast(c,intent);
        Check(OnlineSnapshotCapacity.ActiveSkillReserveBytes(f.Host.Store.State)==ActiveSkillService.SnapshotReserveBytes,"shared capacity reserves pending impact and status cleanup");
        Check(cast.Accepted&&cast.Saved&&cast.State!.Gas==9&&cast.State.Target!.Hp==120&&cast.Events.Count==1&&cast.Events[0].Kind=="Cast","actual accepted Cast debits gas and leaves target HP before impact");
        var move=await ActiveHostFixture.State(c);var blocked=(await c.Call(AdventureMovementOp.Move,ActiveHostFixture.Move(move,ActiveHostFixture.Target("weapons")))).Json<AdventureMovementReply>();Check(!blocked.Accepted&&blocked.Code=="active_cast_pending","server blocks movement during pending primary cast");
        Check(!(await Cast(c,Intent(cast.State!))).Accepted,"overlapping primary cast refused");
        AdvanceTo(f,399);await Task.Delay(150);Check((await View(c)).Target!.Hp==120,"no early client/poll-time damage");
        AdvanceTo(f,400);var hit=await Until(c,s=>s.PendingCastId=="");
        Check(hit.Target!.Hp==71&&hit.Gas==9&&hit.Hp==100,"actual authoritative target damage leaves canonical player HP intact");
        Check(hit.Events.Select(e=>e.Kind).SequenceEqual(new[]{"Cast","Damage","Hurt","FetterApplied"}),"separate authenticated cast/damage/hurt/main-state103 event order");
        Check(hit.Target.FetterCount==1&&hit.Target.StateFlags==2&&hit.Target.FetterDeadlineMs==2400,"main P25 source-shaped refcount/bit/deadline");
        var cooldownIntent=Intent(hit) with{RequestId="denied-cooldown"};
        Check((await Cast(c,cooldownIntent)).Code=="active_cooldown","cooldown enforced after impact");
        var proof=f.Host.Store.State.ActiveSkills[x.Id].Casts[0];Check(proof.HitDraw==50&&proof.FactorDraw==23&&proof.DamageTrace!.CriticalDraw==12&&proof.FetterDraw==21,"dedicated NEW draw schedule is real persisted source LCG");
        var again=await Cast(c,intent);Check(again.Accepted&&again.WasReplay&&again.State!.Target!.Hp==71&&again.State.Gas==9,"same wire request replay no second HP or gas");
        AdvanceTo(f,1400);var deniedReplay=await Cast(c,cooldownIntent);
        Check(!deniedReplay.Accepted&&deniedReplay.WasReplay&&deniedReplay.Code=="active_cooldown"&&deniedReplay.State!.Gas==9,"cached cooldown refusal cannot turn into accepted cast after expiry");
        var second=await Cast(c,cooldownIntent with{RequestId="new-action-after-cooldown"});Check(second.Accepted,"second source primary accepted after NEW cooldown");
        var deniedAfterAccepted=await Cast(c,cooldownIntent);Check(!deniedAfterAccepted.Accepted&&deniedAfterAccepted.Code=="active_cooldown"&&deniedAfterAccepted.State!.Gas==8,"cached refusal remains refused even after another ID accepted same sequence");
        AdvanceTo(f,1800);var stacked=await Until(c,s=>s.PendingCastId=="");Check(stacked.Target!.Hp==22&&stacked.Target.FetterCount==2&&stacked.Target.FetterDeadlineMs==3800,"second main state stacks refcount and extends maxdeadline");
        AdvanceTo(f,2400);var partial=await Until(c,s=>s.Target!.FetterCount==1);Check(partial.Target!.StateFlags==2&&partial.Target.FetterDeadlineMs==3800,"first expiration retains remaining bit and deadline");
        AdvanceTo(f,3800);var expired=await Until(c,s=>s.Target!.FetterCount==0);Check(expired.Target!.StateFlags==0&&expired.Target.FetterDeadlineMs==0,"last expiration clears bit and deadline");
        var third=await Cast(c,Intent(expired));Check(third.Accepted,"third primary accepted");AdvanceTo(f,4200);var dead=await Until(c,s=>s.Target!.Lifecycle=="dead");
        var final=dead.Events.Where(e=>e.CastId==third.Events[0].CastId).ToArray();
        Check(final.Select(e=>e.Kind).SequenceEqual(new[]{"Cast","Damage","Hurt","Death"})&&final[1].Damage==22&&final[1].HpBefore==22&&final[^1].HpAfter==0,"distinct terminal Death only after exact HP cap and nonzero Hurt");
        Check(dead.Target!.Hp==0&&dead.Target.FetterCount==0&&dead.Gas==7,"death terminal authority and cleanup saved");
        Check(OnlineSnapshotCapacity.ActiveSkillReserveBytes(f.Host.Store.State)==0,"terminal encounter releases future capacity reservation");
        AdvanceTo(f,5600);Check((await Cast(c,Intent(dead))).Code=="active_target_dead","dead target cannot be struck again");
        Check(f.Host.Store.State.AdventurePlayers[x.Id].Experience==exp&&f.Host.Store.State.Gameplay.Actors[x.Id].Economy!.Cash==cash&&JsonSerializer.Serialize(f.Host.Store.State.AdventurePlayers[x.Id].Tasks)==tasks&&f.Host.Store.State.AdventurePlayers[x.Id].Inventory.Items.Count==0,"no original kill/quest/EXP/drop rewards fabricated");
        // Saturate bounded transport FIFO after the terminal encounter so clock
        // advancement respects actual host rate limits without changing status tests.
        for(int i=0;i<140;i++){if(i%30==0)f.Clock.Advance(TimeSpan.FromMilliseconds(1100));await c.Call(Op.Ping,new EmptyRequest());}
        var evicted=await Cast(c,intent with{RequestId="after-transport-fifo"});Check(evicted.WasReplay&&evicted.State!.Target!.Hp==0&&evicted.State.Gas==7,"durable accepted cast survives transport FIFO eviction without second damage");
        Check((await Cast(c,intent with{RequestId="conflicting-sequence",TargetId=intent.TargetId+1})).Code=="active_cast_sequence_conflict","durable sequence payload conflict rejected");
        File.WriteAllText(Path.Combine(report,"live-events.json"),JsonSerializer.Serialize(dead.Events,new JsonSerializerOptions{WriteIndented=true}));
    }
    private async Task MissAndGas()
    {
        await using var f=Fixture("miss",25);await f.Host.StartAsync();var x=await Fresh(f,"真正未命中",initialGas:1);await using var c=x.Client;
        var cast=await Cast(c,Intent(await View(c)));AdvanceTo(f,400);var miss=await Until(c,s=>s.PendingCastId=="");
        Check(cast.Accepted&&miss.Target!.Hp==120&&miss.Gas==0&&miss.Events.Select(e=>e.Kind).SequenceEqual(new[]{"Cast","Miss"}),"real hit draw miss has no Damage/Hurt/VFX/death");
        AdvanceTo(f,1400);var noGas=await Cast(c,Intent(miss));Check(!noGas.Accepted&&noGas.Code=="active_gas_insufficient"&&noGas.State!.NextCastSequence==2,"canonical gas admission rejects without sequence consumption");
    }
    private async Task Persistence()
    {
        string save=Path.Combine(temp,"persist");AuthRequest auth;uint id;ActiveSkillCastRequest intent;string saved;
        await using(var f=new ActiveHostFixture(root,maps,save,seed:1))
        {
            await f.Host.StartAsync();var x=await Fresh(f,"原子存档");auth=x.Auth;id=x.Id;await using var c=x.Client;
            byte[] disk=File.ReadAllBytes(f.StoreFile);intent=Intent(await View(c)) with{RequestId="save-fault-cast"};await f.Fault(c,true);
            var unsaved=await Cast(c,intent);Check(unsaved.Accepted&&!unsaved.Saved&&unsaved.State!.Gas==9&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"failed cast checkpoint retains exact memory prefix and prior disk");
            var retry=await Cast(c,intent);Check(retry.Accepted&&retry.WasReplay&&!retry.Saved&&retry.State!.Gas==9,"failed-save replay preserves accepted receipt without second charge");
            int cursor=c.Observed.Count;await f.Fault(c,false);var recovered=await c.ActiveChangedAfter(cursor,s=>s.Saved&&s.PendingCastId!="");Check(recovered.Gas==9&&recovered.Target!.Hp==120,"successful retry automatically publishes same saved pending cast");
            disk=File.ReadAllBytes(f.StoreFile);await f.Fault(c,true);AdvanceTo(f,400);var impact=await Until(c,s=>s.Target!.Hp==71&&!s.Saved);
            Check(impact.Events.Any(e=>e.Kind=="Hurt")&&File.ReadAllBytes(f.StoreFile).SequenceEqual(disk),"failed impact checkpoint is visibly unsaved and disk retains pending receipt");
            uint seed=f.Host.Store.State.ActiveSkillWorld!.RandomSeed;var impactReplay=await Cast(c,intent);Check(impactReplay.WasReplay&&!impactReplay.Saved&&impactReplay.State!.Target!.Hp==71&&f.Host.Store.State.ActiveSkillWorld.RandomSeed==seed,"unsaved impact replay does not reroll or subtract twice");
            cursor=c.Observed.Count;await f.Fault(c,false);var stable=await c.ActiveChangedAfter(cursor,s=>s.Saved&&s.Target!.Hp==71);Check(stable.Gas==9,"automatic impact save recovery with no state polling");
            saved=f.StateJson();
        }
        await using(var f=new ActiveHostFixture(root,maps,save,seed:99))
        {
            AdvanceTo(f,400);await f.Host.StartAsync();await using var c=await f.Login(auth);await ActiveHostFixture.Select(c,id);var s=await View(c);
            Check(s.Target!.Hp==71&&s.Gas==9&&s.Target.FetterCount==1&&s.Target.FetterDeadlineMs==2400,"cold restart restores canonical resources HP status and deadline");
            var replay=await Cast(c,intent with{RequestId="cold-replay"});Check(replay.WasReplay&&replay.State!.Target!.Hp==71&&replay.State.Gas==9,"persistent cast identity survives new session and restart");
        }
        var changes=new Action<OnlineState>[]
        {
            s=>s.ActiveSkills[id].Casts[0].DamageTrace=s.ActiveSkills[id].Casts[0].DamageTrace! with{CriticalChance=100},
            s=>s.ActiveSkills[id].Casts[0].DamageTrace=s.ActiveSkills[id].Casts[0].DamageTrace! with{SeriesFactor=99},
            s=>s.ActiveSkills[id].Casts[0].SeedAfter++,s=>s.ActiveSkills[id].Casts[0].HitDraw++,
            s=>s.ActiveSkills[id].Casts[0].CasterPosition=s.ActiveSkills[id].Casts[0].CasterPosition with{Map=200},
            s=>s.ActiveSkills[id].CooldownUntilMs++,s=>s.ActiveSkills[id].Casts[0].ImpactAtMs++,
            s=>s.ActiveSkills[id].Casts[0].Events.Reverse(),s=>s.ActiveSkills[id].Target.Hp=0,
            s=>s.ActiveSkills[id].Target.FetterCount=2,s=>s.ActiveSkillWorld!.Revision=long.MaxValue,
            s=>s.ActiveSkills[id].Revision=AdventureInitialPolicy.MaximumRevision,s=>s.ActiveSkills[id].Target.Revision=AdventureInitialPolicy.MaximumRevision,
            s=>s.AdventurePlayers[id].CombatResources!.Gas++,s=>s.ActiveSkills[id].Learned[35]=new(35,2,2)
        };
        foreach(var alter in changes)
        {
            var copy=JsonSerializer.Deserialize<OnlineState>(saved,BusinessStore.Json)!;alter(copy);bool rejected=false;
            try{BusinessStore.Validate(copy);}catch(InvalidDataException){rejected=true;}Check(rejected,"malformed persisted trace/random/generation/time/order/authority rejected");
        }
    }
    private async Task PendingRestart()
    {
        string save=Path.Combine(temp,"pending-restart");AuthRequest auth;uint id;ActiveSkillCastRequest intent;
        await using(var f=new ActiveHostFixture(root,maps,save,seed:1))
        {
            await f.Host.StartAsync();var x=await Fresh(f,"延时重启");auth=x.Auth;id=x.Id;await using var c=x.Client;
            intent=Intent(await View(c));var cast=await Cast(c,intent);Check(cast.Accepted&&cast.Saved&&cast.State!.Target!.Hp==120,"pending receipt saved before shutdown");
        }
        await using(var f=new ActiveHostFixture(root,maps,save,seed:55))
        {
            await f.Host.StartAsync();await using var c=await f.Login(auth);await ActiveHostFixture.Select(c,id);AdvanceTo(f,400);var hit=await Until(c,s=>s.PendingCastId=="");
            Check(hit.Target!.Hp==71&&hit.Gas==9&&hit.Events.Count(e=>e.Kind=="Damage")==1,"cold pending cast executes authoritative impact once");
            var again=await Cast(c,intent);Check(again.WasReplay&&again.State!.Target!.Hp==71,"restart replay cannot reschedule primary");
        }
    }
    private async Task Capacity()
    {
        await using var f=Fixture("capacity");await f.Host.StartAsync();
        for(int i=0;i<ActiveSkillService.MaximumQaOwners;i++)
        {var x=await Fresh(f,"有限宿主"+i);await x.Client.DisposeAsync();}
        var extra=await Fresh(f,"额外未授权档",false);await using var c=extra.Client;
        string before=f.StateJson();bool rejected=false;
        await Mutate(f,c,()=>{try{f.Host.ActiveSkills!.PrepareIsolatedQa(extra.Id);}catch(InvalidDataException e){rejected=e.Message=="active_qa_owner_capacity";}});
        Check(rejected&&f.StateJson()==before,"fifth QA owner rejected with no school resources registry or seed writes");
        Check(f.Host.Store.State.ActiveSkills.Count==4&&f.Host.Store.State.AdventurePlayers[extra.Id].CombatResources is null,"finite owner cap preserves ordinary extra character");
        Check(!OnlineSnapshotCapacity.CanAdmit(f.Host.Store.State,OnlineSnapshotCapacity.MaximumBytes),"shared capacity preflight refuses full-budget growth");
    }
    // Test process only: the actual production host and store remain unchanged.
    // No network message or ordinary production option can create this hook.
    private async Task ServeVisualFault()
    {
        using var config=JsonDocument.Parse(File.ReadAllBytes(report));
        string save=config.RootElement.GetProperty("saveDirectory").GetString()!;
        string faultFile=Path.GetFullPath(config.RootElement.GetProperty("faultFile").GetString()!);
        string stopFile=Path.GetFullPath(config.RootElement.GetProperty("stopFile").GetString()!);
        int port=config.RootElement.GetProperty("port").GetInt32();
        string resultFile=Path.GetFullPath(config.RootElement.GetProperty("reportFile").GetString()!);
        if(!File.Exists(Path.Combine(save,"business-world.json"))||File.Exists(stopFile))throw new InvalidDataException("active_fault_test_requires_prepared_live_save");
        var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,port,
            AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),
            ActiveSkillQaEnabled:true,ActiveSkillQaInitialSeed:1));
        bool castFailed=false,impactFailed=false;var failures=new List<string>();
        try
        {
            host.Store.BeforeReplace=()=>
            {
                if(!File.Exists(faultFile))return;
                bool pending=host.Store.State.ActiveSkills.Values.Any(s=>s.PendingCastId.Length!=0);
                bool impact=host.Store.State.ActiveSkills.Values.Any(s=>s.Casts.Any(c=>c.DamageTrace is{Damage:>0}));
                if(pending&&!castFailed){castFailed=true;failures.Add("first-accepted-cast-checkpoint");throw new IOException("active_visual_test_once_cast_failure");}
                if(impact&&!impactFailed){impactFailed=true;failures.Add("first-nonzero-impact-checkpoint");throw new IOException("active_visual_test_once_impact_failure");}
            };
            await host.StartAsync();Console.WriteLine(JsonSerializer.Serialize(new{ready=true,port=host.Port,policy=ActiveSkillService.Policy,testOnlyFaultHook=true}));
            while(!File.Exists(stopFile))await Task.Delay(100);
        }
        finally
        {
            host.Store.BeforeReplace=null;await host.DisposeAsync();
            string[] paths=["tests/ActiveSkillHost/Program.cs","server-business/Online/BusinessServer.ActiveSkills.cs",
                "server-business/Online/ActiveSkills/ActiveSkillService.cs","server-business/Online/ActiveSkills/ActiveSkillService.Persistence.cs"];
            var hashes=paths.ToDictionary(p=>p,p=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,p)))).ToLowerInvariant());
            Directory.CreateDirectory(Path.GetDirectoryName(resultFile)!);
            File.WriteAllText(resultFile,JsonSerializer.Serialize(new{testOnly=true,castFailureTriggered=castFailed,impactFailureTriggered=impactFailed,
                failureCount=failures.Count,failures,sourceHashes=hashes,hostAssemblySha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(BusinessServer).Assembly.Location))).ToLowerInvariant(),
                noProductionFaultOpcode=true,credentialsIncluded=false},new JsonSerializerOptions{WriteIndented=true}));
        }
    }
    private async Task PrepareVisual()
    {
        string save=Path.Combine(temp,"visual"),credentials=Path.Combine(temp,"visual-credentials.json");
        await using(var f=new ActiveHostFixture(root,maps,save,seed:1))
        {
            await f.Host.StartAsync();var x=await Fresh(f,"罗汉拳验收");await using var c=x.Client;
            File.WriteAllText(credentials,JsonSerializer.Serialize(new{username=x.Auth.Username,password=x.Auth.Password,characterId=x.Id}));
            if(!OperatingSystem.IsWindows())File.SetUnixFileMode(credentials,UnixFileMode.UserRead|UnixFileMode.UserWrite);
        }
        File.WriteAllText(Path.Combine(report,"visual-profile.json"),JsonSerializer.Serialize(new{saveDirectory=save,credentialsFile=credentials,policy=ActiveSkillService.Policy,seed=1,originalAcquisition=false,completedFullSkills=0}));
        Console.WriteLine(JsonSerializer.Serialize(new{prepared=true,report=Path.Combine(report,"visual-profile.json")}));
    }
}
