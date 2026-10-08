using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatSkills;
using Jianxia2.Server.GS.PassiveRegeneration1228;
using Jianxia2.Shared;

if(args.Length is <3 or >4)throw new ArgumentException("usage: CombatSkillHost.Tests root verified-maps fresh-report [prepare-visual]");
await new Suite(args).Run();

internal sealed class Suite(string[] args)
{
    private readonly string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),report=Path.GetFullPath(args[2]);
    private readonly string temp=Path.Combine(Path.GetTempPath(),"combat1228-host-"+Guid.NewGuid().ToString("N"));
    private readonly List<string> passed=[];
    private int assertions;
    private void Check(bool condition,string name){assertions++;if(!condition)throw new Exception("combat1228_assert:"+name);}
    private async Task Test(string name,Func<Task> action){await action();passed.Add(name);Console.WriteLine("PASS "+name);}
    private CombatHostFixture Fixture(string name)=>new(root,maps,Path.Combine(temp,name));
    private static async Task<CombatSkillState> View(CombatHostWire c)=>(await c.Call(CombatSkillOp.StateRequest,new EmptyRequest())).Json<CombatSkillState>();
    private static async Task<CombatSkillReply> Command(CombatHostWire c,ushort op,CombatSkillState s,string? request=null)=>(await c.Call(op,new CombatSkillRequest{ExpectedRevision=s.Revision,RequestId=request??""})).Json<CombatSkillReply>();
    private async Task Mutate(CombatHostFixture f,CombatHostWire c,Action action)
    {
        string request=Guid.NewGuid().ToString("N");
        f.Host.BeforeHandle=p=>{if(p.Opcode==Op.Ping&&p.Json<EmptyRequest>().RequestId==request){action();f.Host.BeforeHandle=null;}};
        await c.Call(Op.Ping,new EmptyRequest{RequestId=request});
    }
    private async Task<(CombatHostWire Client,AuthRequest Auth,uint Id)> Fresh(CombatHostFixture f,string name,bool qa=true,int prereq=1223)
    {
        var auth=CombatHostFixture.Credentials();var c=await f.Register(auth);
        var created=await CombatHostFixture.Create(c,CombatHostFixture.Intent(name));Check(created.Accepted,"real Adventure creation");
        await CombatHostFixture.Select(c,created.CharacterId);
        if(qa)await Mutate(f,c,()=>f.Host.CombatSkills!.PrepareIsolatedQa(created.CharacterId,prereq,53,5000000,5000000));
        return(c,auth,created.CharacterId);
    }
    private async Task<CombatSkillState> Frame(CombatHostFixture f,CombatHostWire c,int target)
    {
        long ms=((target-1L)*1000+17)/18;
        long now=f.Clock.GetTimestamp()/TimeSpan.TicksPerMillisecond;
        if(ms>now)f.Clock.Advance(TimeSpan.FromMilliseconds(ms-now));
        for(int n=0;n<80;n++)
        {
            var s=await View(c);if(s.SharedFrame>=target){Check(s.SharedFrame==target,"ordered accepted frame "+target);return s;}
            await Task.Delay(100);
        }
        throw new Exception("real_scheduler_frame_timeout");
    }
    private static uint Draws(uint seed,int n){for(int i=0;i<n;i++)seed=unchecked(seed*0xf25U+0x7385U);return seed;}
    internal async Task Run()
    {
        if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");Directory.CreateDirectory(report);Directory.CreateDirectory(temp);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temp,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        if(args.Length==4&&args[3]=="prepare-visual"){await PrepareVisual();return;}
        try
        {
            await Test("source-teacher-all-eight-levels-and-zero-not-nil",TeacherVectors);
            await Test("normal-character-no-auto-school-or-combat-skill",Normal);
            await Test("real-two-actor-shared-frame-rng-hp-and-source-order",SharedWorld);
            await Test("real-learning-gates-auth-revision-and-native-rejection-prefix",Gates);
            await Test("real-save-failure-replay-and-cold-restart-ownership",Persistence);
            await Test("positive-negative-inhibition-suspend-resume-remove-late-clamp",Lifecycle);
            await Test("mid-write-failure-retains-prefix-and-blocks-all-checkpoint-routes",IncompleteHpSlice);
            int legacyHostAssertions=assertions;
            await Test("automatic-saved-recovery-push-at-full-hp-without-state-polling",SavedRecoveryPush);
            await Test("foreign-producer-dirty-barrier-retains-recovery-and-nested-saved",ForeignSavedBarrier);
            await Test("cold-record-consistency-and-legitimate-receiver-rejection-prefix",ColdRecordConsistency);
            await Test("actual-walking-survives-passive180-and-strict-hp-revision-handoff",MovingRegeneration);
            File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(new{passed=true,assertions,legacyHostAssertions,targetedAssertions=assertions-legacyHostAssertions,scenarios=passed,
                transport="Real production loopback TCP; normal authenticated creation followed by explicitly isolated QA setup",
                scheduler="Actual background LifecycleLoop consuming reviewed KCoreServerShell shared accepted frames; test TimeProvider only advances the clock",
                provenance=CombatSkillService.QaProvenance,originalGsExecuted=false,completedSkills=0,privateStateRemoved=true},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine(JsonSerializer.Serialize(new{passed=true,assertions}));
        }
        finally{Directory.Delete(temp,true);}
    }
    private Task TeacherVectors()
    {
        long[] costs=[90000,90000,114000,162000,234000,330000,450000,594000];int[] thresholds=[40,41,43,45,47,49,51,53];
        for(int i=0;i<8;i++){Check(CombatTeacher1228.ExperienceCost(i)==costs[i],"source cost "+i);Check(CombatTeacher1228.RequiredLevel(i+1)==thresholds[i],"source threshold "+i);Check(costs[i]/2==new long[]{45000,45000,57000,81000,117000,165000,225000,297000}[i],"source cash "+i);}
        Check(CombatTeacher1228.ExperienceCost(0)!=2100000000,"Lua numeric0 is truthy and not nil");
        var teacher=new CombatTeacher1228(Path.Combine(root,"server-business/Online/CombatSkills/Resources/teacher"));
        var state=new OnlineState();state.AdventurePlayers.Add(1,new(){Sect=10,Route=30,Experience=5000000});
        state.Gameplay.Actors.Add(1,new(){Level=53,Economy=new(){Cash=5000000}});
        var skills=new StoredCombatSkills();skills.Learned.Add(1228,new(1228,1,2));
        var effective=teacher.Quote(state,1,skills);Check(effective.NextLevel==3&&effective.ExperienceCost==114000&&effective.RequiredPlayerLevel==43,"teacher uses actual effective2 rather than base1");
        skills.Learned[1228]=new(1228,7,8);Check(teacher.Quote(state,1,skills).Code=="combat_skill_at_maximum","effective8 stops menu despite base7");
        skills.Learned.Clear();skills.Learned[1223]=new(1223,1,0);Check(teacher.Quote(state,1,skills).Code=="teacher_prerequisite1223_or1224_required","prerequisite uses effective0 not base1");
        foreach(string malformed in new[]{"{\"Origin\":0,\"Evidence\":\"not a zero observation\"}","{\"Value\":0,\"Evidence\":\"not original provenance\"}","{\"Value\":0,\"Origin\":0}","{\"Value\":0,\"Value\":1,\"Origin\":0,\"Evidence\":\"duplicate\"}"})
        {
            bool rejected=false;try{_ = JsonSerializer.Deserialize<Known<int>>(malformed,BusinessStore.Json);}catch(JsonException){rejected=true;}
            Check(rejected,"saved native evidence never defaults a missing/duplicate field");
        }
        return Task.CompletedTask;
    }
    private async Task Normal()
    {
        await using var f=Fixture("normal");await f.Host.StartAsync();var fresh=await Fresh(f,"普通新客",false);await using var c=fresh.Client;
        var s=await View(c);Check(!s.Enabled&&!s.IsolatedQaProfile&&s.Learned.Count==0,"ordinary no combat owner");
        Check(!System.Text.Encoding.UTF8.GetString(WireJson.Encode(s)).Contains("globalRandomSeed",StringComparison.Ordinal),"ordinary player never receives global RNG seed");
        Check(s.Sect==0&&s.Route==0&&s.PlayerLevel==1&&s.Hp==100,"normal initial values preserved");
        var rejected=await Command(c,CombatSkillOp.LearnOrUpgrade,s);Check(!rejected.Accepted&&rejected.Code=="combat_profile_not_admitted","ordinary no teacher bypass");
        Check(f.Host.Store.State.Gameplay.Actors[fresh.Id].Skills.Count==0,"life skills remain separate and empty");
        await using var stranger=await CombatHostWire.Connect(f.Host.Port);
        var unauth=await stranger.Call(CombatSkillOp.StateRequest,new EmptyRequest());Check(unauth.Json<ActionResult>().Error=="authentication_required","unauth read rejected");
        var other=CombatHostFixture.Credentials();await using var otherClient=await f.Register(other);
        Check((await otherClient.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=fresh.Id})).Json<ActionResult>().Error=="character_not_owned","cross-account select rejected");
    }
    private async Task SharedWorld()
    {
        await using var f=Fixture("shared");await f.Host.StartAsync();var one=await Fresh(f,"蝶恋花甲");await using var a=one.Client;
        var two=await Fresh(f,"蝶恋花乙",prereq:1224);await using var b=two.Client;
        var before=await Frame(f,a,179);uint seed=before.GlobalRandomSeed;
        var first=await Command(a,CombatSkillOp.LearnOrUpgrade,before);Check(first.Accepted&&first.Saved,"real first source learning");
        Check(first.State!.GlobalRandomSeed==Draws(seed,3),"all3 native probability draws consumed");
        Check(first.State.Hp==10&&first.State.SharedFrame==179,"learn neither heals nor resets global phase");
        Check(first.State.Experience==4910000&&first.State.Cash==4955000,"actual source first costs");
        Check(first.State.Learned.Single(x=>x.Id==1228).BaseLevel==1&&first.State.PointContribution==25&&first.State.PercentContribution==1,"real registry and one record");
        var second=await Command(b,CombatSkillOp.LearnOrUpgrade,await View(b));Check(second.Accepted,"OR1224 source prerequisite accepted");
        Check(second.State!.GlobalRandomSeed==Draws(seed,6),"both actors share one LCG");
        var healed=await Frame(f,a,180);var healedB=await View(b);
        Check(healed.Hp==36&&healedB.Hp==36&&healed.LastHealFrame==180&&healedB.LastHealFrame==180,"same global180 heals both actual actors");
        var world=await CombatHostFixture.World(a);Check(world.Self.Hp==36&&world.Players.Single(x=>x.CharacterId==two.Id).Hp==36,"actual AdventureWorld carries authoritative HP");
        var later=await Frame(f,a,181);Check(later.Hp==36&&later.LastHealFrame==180,"next frame no duplicate");
        string[] order=f.Host.Store.State.CombatSkills[one.Id].LastOperationOrder.ToArray();
        Check(order[0]=="ModifyExp"&&order[1]=="Pay"&&order[2]=="LearnSkill:insert-learned","teacher source prefix order");
        Check(Array.IndexOf(order,"callback:PlayerIndex")<Array.IndexOf(order,"callback:script-identity"),"PlayerIndex before independent script identity");
        Check(f.Host.Store.State.Gameplay.Actors[one.Id].Skills.Count==0,"combat learning did not use life-skill dictionary");
        Check(f.Host.Store.State.CombatSkills[one.Id].CantRestoreLife.Origin==InputOrigin.OriginalSourceEstablished,"actual fresh constructor native scalar provenance");
        Check(f.Host.Store.State.CombatSkills[one.Id].Native.KindAt15c!.Origin==InputOrigin.OracleFixture,"QA native kind remains fixture");
    }
    private async Task Gates()
    {
        await using var f=Fixture("gates");await f.Host.StartAsync();var x=await Fresh(f,"条件校验");await using var c=x.Client;
        async Task Reject(string code,Action alter,Action restore)
        {
            await Mutate(f,c,alter);var s=await View(c);long exp=s.Experience;long? cash=s.Cash;uint seed=s.GlobalRandomSeed;
            var r=await Command(c,CombatSkillOp.LearnOrUpgrade,s);Check(!r.Accepted&&r.Code==code,code);Check(r.State!.Experience==exp&&r.State.Cash==cash&&r.State.GlobalRandomSeed==seed,"rejection leaves costs and RNG "+code);
            await Mutate(f,c,restore);
        }
        var p=f.Host.Store.State.AdventurePlayers[x.Id];var actor=f.Host.Store.State.Gameplay.Actors[x.Id];var skills=f.Host.Store.State.CombatSkills[x.Id];
        await Reject("teacher_faction10_route30_required",()=>p.Sect=0,()=>p.Sect=10);
        await Reject("teacher_player_level_insufficient",()=>actor.Level=39,()=>actor.Level=53);
        await Reject("teacher_experience_insufficient",()=>p.Experience=89999,()=>p.Experience=5000000);
        await Reject("teacher_prerequisite1223_or1224_required",()=>skills.Learned.Clear(),()=>skills.Learned[1223]=new(1223,1,1));
        await Reject("teacher_cash_insufficient",()=>actor.Economy!.Cash=44999,()=>actor.Economy!.Cash=5000000);
        var state=await View(c);var fake=await c.Raw(CombatSkillOp.LearnOrUpgrade,$"{{\"version\":1,\"requestId\":\"injected\",\"expectedRevision\":{state.Revision},\"hp\":100,\"learned\":true}}");
        Check(fake.Json<ActionResult>().Error=="malformed_payload","client authority injection rejected");
        var first=await Command(c,CombatSkillOp.LearnOrUpgrade,state);Check(first.Accepted,"prereq and sufficient level accepted");
        var stale=await Command(c,CombatSkillOp.LearnOrUpgrade,state);Check(!stale.Accepted&&stale.Code=="combat_revision_conflict","stale learning rejected");
        await Mutate(f,c,()=>skills.Native=skills.Native with{KindAt15c=CombatSkillProfiles.Fixture(11,"Explicit negative QA native receiver rejection")});
        var before=await View(c);var rejectedReceiver=await Command(c,CombatSkillOp.LearnOrUpgrade,before);
        Check(rejectedReceiver.Accepted&&rejectedReceiver.State!.Learned.Single(k=>k.Id==1228).BaseLevel==2,"native setter retains learned update after receiver reject");
        Check(!rejectedReceiver.State!.PassiveActive&&rejectedReceiver.State.PointContribution==0,"setter removes old record before rejecting receiver");
        Check(rejectedReceiver.State.Experience==before.Experience-90000&&rejectedReceiver.State.Cash==before.Cash-45000,"source costs retained on native receiver reject");
        Check(rejectedReceiver.State.GlobalRandomSeed==before.GlobalRandomSeed,"kind11 rejects before global draw");
        Check(skills.LastOperationOrder.IndexOf("setter:remove-old-record-before-receiver")<skills.LastOperationOrder.IndexOf("trigger:reset"),"setter remove precedes dispatch");
        Check(skills.LastOperationOrder.Contains("callback:script-identity"),"native rejected outer effect still runs empty callback");
        await Mutate(f,c,()=>skills.Native=skills.Native with{KindAt15c=CombatSkillProfiles.Fixture(1,"Restore ordinary QA kind")});
        for(int level=3;level<=8;level++)
        {
            var s=await View(c);var result=await Command(c,CombatSkillOp.LearnOrUpgrade,s);Check(result.Accepted,"source upgrade to "+level);
            Check(result.State!.Learned.Single(k=>k.Id==1228).BaseLevel==level&&result.State.PointContribution==25*level,"one replaced record level "+level);
            Check(result.State.Experience==s.Experience-CombatTeacher1228.ExperienceCost(level-1),"source upgrade cost level "+level);
        }
        var maximum=await Command(c,CombatSkillOp.LearnOrUpgrade,await View(c));Check(!maximum.Accepted&&maximum.Code=="combat_skill_at_maximum","teacher max8 no charge");
    }
    private async Task Persistence()
    {
        string save=Path.Combine(temp,"persist");AuthRequest auth;uint id;CombatSkillState saved;
        await using(var f=new CombatHostFixture(root,maps,save))
        {
            await f.Host.StartAsync();var x=await Fresh(f,"重登校验");auth=x.Auth;id=x.Id;await using var c=x.Client;
            var s=await View(c);byte[] disk=File.ReadAllBytes(f.StoreFile);await f.Fault(c,true);
            var command=new CombatSkillRequest{ExpectedRevision=s.Revision,RequestId="source-learn-once"};
            var failure=(await c.Call(CombatSkillOp.LearnOrUpgrade,command)).Json<CombatSkillReply>();
            Check(failure.Accepted&&!failure.Saved&&failure.State!.Learned.Any(x=>x.Id==1228),"source ordered effects retained in memory on save failure");
            Check(disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"failed atomic replace preserves prior durable state");
            var replay=(await c.Call(CombatSkillOp.LearnOrUpgrade,command)).Json<CombatSkillReply>();Check(replay.State!.Experience==failure.State!.Experience,"transport replay never charges twice");
            await f.Fault(c,false);
            for(int i=0;i<50;i++){saved=await View(c);if(saved.Saved)break;await Task.Delay(100);}
            saved=await View(c);Check(saved.Saved&&saved.PointContribution==25,"real dirty checkpoint recovered once");
            await c.Call(Op.CharacterLeave,new EmptyRequest());
            f.Clock.Advance(TimeSpan.FromMilliseconds(9945));
            for(int i=0;i<50&&f.Host.Store.State.CombatSkillWorld!.SharedFrame<180;i++)await Task.Delay(100);
            Check(f.Host.Store.State.CombatSkillWorld!.SharedFrame==180&&f.Host.Store.State.AdventurePlayers[id].Hp==saved.Hp,"logout keeps global frames running but never heals offline owner");
            await CombatHostFixture.Select(c,id);
            var relog=await View(c);Check(relog.PointContribution==25&&relog.GlobalRandomSeed==saved.GlobalRandomSeed,"transport reselect no refresh or RNG");
            Check(relog.SharedFrame==180&&relog.Hp==saved.Hp,"relogin does not replay missed180 or reset global phase");
            var nextHeal=await Frame(f,c,360);Check(nextHeal.Hp==saved.Hp+26&&nextHeal.LastHealFrame==360,"relogin rejoins next actual shared360 heal");
            saved=nextHeal;
        }
        await using(var reopened=new CombatHostFixture(root,maps,save))
        {
            await reopened.Host.StartAsync();await using var c=await reopened.Login(auth);await CombatHostFixture.Select(c,id);
            var loaded=await View(c);Check(loaded.PointContribution==25&&loaded.PercentContribution==1&&loaded.Learned.Any(x=>x.Id==1228),"cold load learned and record exactly once");
            Check(loaded.GlobalRandomSeed==saved.GlobalRandomSeed&&loaded.Hp==saved.Hp&&loaded.Experience==saved.Experience,"cold load no RNG or extra costs/heal");
            var old=(await c.Call(CombatSkillOp.LearnOrUpgrade,new CombatSkillRequest{ExpectedRevision=2,RequestId="source-learn-once"})).Json<CombatSkillReply>();
            Check(!old.Accepted&&old.Code=="combat_revision_conflict","cold old intent cannot charge twice");
            var remove=await Command(c,CombatSkillOp.Remove,loaded);Check(remove.Accepted&&remove.State!.PointContribution==0,"cold owned remove works");
        }
    }
    private async Task Lifecycle()
    {
        await using var f=Fixture("lifecycle");await f.Host.StartAsync();var x=await Fresh(f,"被动恢复");await using var c=x.Client;
        var learn=await Command(c,CombatSkillOp.LearnOrUpgrade,await View(c));Check(learn.Accepted,"learn lifecycle profile");
        var stored=f.Host.Store.State.CombatSkills[x.Id];var p=f.Host.Store.State.AdventurePlayers[x.Id];
        await Mutate(f,c,()=>stored.CantRestoreLife=CombatSkillProfiles.Fixture(-1,"Explicit negative C6 inhibition QA"));
        Check((await Frame(f,c,180)).Hp==10,"negative C6 inhibits");
        await Mutate(f,c,()=>stored.CantRestoreLife=CombatSkillProfiles.Fixture(1,"Explicit positive C6 inhibition QA"));
        Check((await Frame(f,c,360)).Hp==10,"positive C6 inhibits");
        await Mutate(f,c,()=>stored.CantRestoreLife=CombatSkillProfiles.Fixture(0,"Explicit QA clear of inhibition; no source-origin relabel"));
        var suspended=await Command(c,CombatSkillOp.Suspend,await View(c));Check(suspended.Accepted&&!suspended.State!.PassiveActive&&suspended.State.PointContribution==0,"suspend subtracts once");
        var twice=await Command(c,CombatSkillOp.Suspend,suspended.State!);Check(twice.State!.PointContribution==0,"second suspend idempotent aggregate");
        Check((await Frame(f,c,540)).Hp==10,"suspended stops heal");
        var resumed=await Command(c,CombatSkillOp.Resume,await View(c));var resumedAgain=await Command(c,CombatSkillOp.Resume,resumed.State!);
        Check(resumedAgain.State!.PointContribution==25&&resumedAgain.State.PercentContribution==1,"resume exactly once");
        List<string> writes=[];
        await Mutate(f,c,()=>{p.Hp=95;f.Host.CombatSkills!.BeforePortEffect=effect=>{if(effect.StartsWith("hp:",StringComparison.Ordinal))writes.Add(effect+":"+p.Hp);};});
        var clamped=await Frame(f,c,720);Check(clamped.Hp==100,"late max clamp actual HP");
        Check(writes.SequenceEqual(new[]{"hp:point_slot62:95","hp:percent_slot64:120","hp:shared_late_max_clamp:121"}),"actual source point then percent then late clamp writes");
        await Mutate(f,c,()=>{f.Host.CombatSkills!.BeforePortEffect=null;p.Hp=10;});
        var removed=await Command(c,CombatSkillOp.Remove,await View(c));Check(removed.Accepted&&!removed.State!.Learned.Any(x=>x.Id==1228)&&removed.State.PointContribution==0,"remove actual learned ownership and contribution");
        Check((await Frame(f,c,900)).Hp==10,"removed skill never heals future frame");
        await Mutate(f,c,()=>p.Hp=0);var zero=await Command(c,CombatSkillOp.LearnOrUpgrade,await View(c));Check(!zero.Accepted&&zero.Code=="combat_hp_zero_death_path_unclosed","HP0 cannot enter unclosed revival");
        await Mutate(f,c,()=>p.Hp=10);
    }
    private async Task PrepareVisual()
    {
        // Private random credentials and isolated save; never emit them in the
        // report or terminal. The parent may point the client at this test host.
        string save=Path.Combine(temp,"visual");
        await using(var f=new CombatHostFixture(root,maps,save))
        {
            await f.Host.StartAsync();var x=await Fresh(f,"蝶恋花验收");await using var c=x.Client;
            File.WriteAllText(Path.Combine(temp,"visual-credentials.json"),JsonSerializer.Serialize(new{username=x.Auth.Username,password=x.Auth.Password,characterId=x.Id}));
            if(!OperatingSystem.IsWindows())File.SetUnixFileMode(Path.Combine(temp,"visual-credentials.json"),UnixFileMode.UserRead|UnixFileMode.UserWrite);
        }
        File.WriteAllText(Path.Combine(report,"visual-profile.json"),JsonSerializer.Serialize(new{saveDirectory=save,credentialsFile=Path.Combine(temp,"visual-credentials.json"),profile=CombatSkillService.QaProfile,completedSkills=0}));
        Console.WriteLine(JsonSerializer.Serialize(new{prepared=true,report=Path.Combine(report,"visual-profile.json")}));
    }
    private async Task IncompleteHpSlice()
    {
        var f=Fixture("incomplete");bool disposed=false;
        try
        {
            await f.Host.StartAsync();var x=await Fresh(f,"写入前缀");await using var c=x.Client;
            Check((await Command(c,CombatSkillOp.LearnOrUpgrade,await View(c))).Accepted,"failure profile actually learned");
            await Mutate(f,c,()=>
            {
                f.Host.Store.State.AdventurePlayers[x.Id].Hp=95;f.Host.Store.Save();
                f.Host.CombatSkills!.BeforePortEffect=step=>{if(step=="hp:percent_slot64")throw new InvalidOperationException("qa_mid_hp_write_fault");};
            });
            byte[] disk=File.ReadAllBytes(f.StoreFile);f.Clock.Advance(TimeSpan.FromMilliseconds(9945));
            bool failed=false;
            try{await f.Host.WaitForBackgroundExit().WaitAsync(TimeSpan.FromSeconds(8));}
            catch(Exception e)when(e is not TimeoutException){failed=e.ToString().Contains("qa_mid_hp_write_fault",StringComparison.Ordinal);}
            Check(failed,"production background scheduler reports exact port fault");
            Check(f.Host.CombatSkills!.Faulted&&!f.Host.CombatSkills.IsSaved,"incomplete slice freezes admission");
            Check(f.Host.Store.State.AdventurePlayers[x.Id].Hp==120,"completed fixed-HP write remains in memory before percent/clamp failure");
            bool blocked=false;try{f.Host.Store.Save();}catch(InvalidOperationException e){blocked=e.Message=="combat_incomplete_slice_checkpoint_forbidden";}
            Check(blocked&&disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"store guard refuses prefix checkpoint through any service");
            try{await f.DisposeAsync();}catch(Exception){failed=true;}finally{disposed=true;}
            Check(disk.SequenceEqual(File.ReadAllBytes(f.StoreFile)),"shutdown does not accidentally persist incomplete HP prefix");
        }
        finally{if(!disposed)try{await f.DisposeAsync();}catch(Exception){}}
    }
    private async Task SavedRecoveryPush()
    {
        await using var f=Fixture("recovery-push");await f.Host.StartAsync();var x=await Fresh(f,"自动保存恢复");await using var c=x.Client;
        await Mutate(f,c,()=>{f.Host.Store.State.AdventurePlayers[x.Id].Hp=100;f.Host.Store.Save();});
        var current=await View(c);
        foreach(ushort operation in new[]{CombatSkillOp.LearnOrUpgrade,CombatSkillOp.Suspend,CombatSkillOp.Resume,CombatSkillOp.Remove})
        {
            await f.Fault(c,true);
            var failed=await Command(c,operation,current);
            Check(failed.Accepted&&!failed.Saved&&failed.State!.Hp==100,"full-HP command retains completed unsaved slice "+operation);
            int cursor=c.Observed.Count;await f.Fault(c,false);
            // No View call or other skill/movement command triggers recovery.
            // The normal lifecycle's early Checkpoint must retain and publish
            // Saved=true even though this clock and HP never advance.
            current=await c.CombatChangedAfter(cursor,s=>s.Saved&&s.Revision==failed.State!.Revision);
            Check(current.RequestId.Length==0&&current.Hp==100&&current.LastHealFrame==0,"unsolicited recovery does not manufacture HP change "+operation);
            Check(current.PlayerRevision==failed.State!.PlayerRevision&&current.Revision==failed.State.Revision,"Saved-only recovery keeps exact revisions "+operation);
        }
        Check(!current.Learned.Any(s=>s.Id==1228)&&current.PointContribution==0,"remove recovery publishes actual empty ownership");
    }
    private async Task ColdRecordConsistency()
    {
        AuthRequest auth;uint id;JsonObject active,suspended,rejected;
        await using(var f=Fixture("cold-source"))
        {
            await f.Host.StartAsync();var x=await Fresh(f,"冷档一致性");auth=x.Auth;id=x.Id;await using var c=x.Client;
            var learned=await Command(c,CombatSkillOp.LearnOrUpgrade,await View(c));Check(learned.Accepted,"cold-check source owner actually learned");
            active=JsonNode.Parse(File.ReadAllBytes(f.StoreFile))!.AsObject();
            var paused=await Command(c,CombatSkillOp.Suspend,learned.State!);Check(paused.Accepted,"actual suspended source checkpoint");
            suspended=JsonNode.Parse(File.ReadAllBytes(f.StoreFile))!.AsObject();
            var resumed=await Command(c,CombatSkillOp.Resume,paused.State!);Check(resumed.Accepted,"source resume before reject prefix");
            await Mutate(f,c,()=>
            {
                var s=f.Host.Store.State.CombatSkills[id];s.Native=s.Native with{KindAt15c=CombatSkillProfiles.Fixture(11,"Explicit cold-reload native rejection test")};
            });
            var prefix=await Command(c,CombatSkillOp.LearnOrUpgrade,resumed.State!);
            Check(prefix.Accepted&&prefix.State!.Learned.Single(s=>s.Id==1228).BaseLevel==2&&!prefix.State.PassiveActive,"legitimate paid setter rejection prefix produced by actual TCP");
            rejected=JsonNode.Parse(File.ReadAllBytes(f.StoreFile))!.AsObject();
        }
        JsonObject Owner(JsonObject document)=>document["CombatSkills"]![id.ToString()]!["Owner"]!["State"]!.AsObject();
        string Save(string name,JsonObject document)
        {string dir=Path.Combine(temp,name);Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"business-world.json"),document.ToJsonString());return dir;}
        void RejectCold(string name,Action<JsonObject> corrupt)
        {
            var document=active.DeepClone().AsObject();corrupt(Owner(document));string path=Save(name,document);bool denied=false;
            try{var unexpected=new CombatHostFixture(root,maps,path);unexpected.Host.Store.Dispose();}
            catch(Exception e)when(e is InvalidDataException or Unsupported1228Input){denied=true;}
            Check(denied,"cold validation rejects "+name);
        }
        RejectCold("cold-record8-learned1",owner=>
        {
            owner["Record"]!["Level"]=8;owner["Record"]!["Values"]!["Point"]=200;owner["Record"]!["Values"]!["Percent"]=3;
            owner["Aggregate"]!["Point"]=200;owner["Aggregate"]!["Percent"]=3;
        });
        RejectCold("cold-enabled-inactive",owner=>{owner["Record"]!["Active"]=false;owner["Aggregate"]!["Point"]=0;owner["Aggregate"]!["Percent"]=0;});
        RejectCold("cold-disabled-active",owner=>owner["EffectsEnabled"]=false);
        foreach(var (name,document,level,isActive) in new[]{("cold-valid-active",active,1,true),("cold-valid-suspended",suspended,1,false),("cold-valid-rejection",rejected,2,false)})
        {
            await using var f=new CombatHostFixture(root,maps,Save(name,document));await f.Host.StartAsync();await using var c=await f.Login(auth);await CombatHostFixture.Select(c,id);
            var loaded=await View(c);
            Check(loaded.Learned.Single(s=>s.Id==1228).EffectiveLevel==level&&loaded.PassiveActive==isActive,"cold authentic login preserves "+name);
            Check(loaded.PointContribution==(isActive?25:0),"cold load never reapplies "+name);
            if(name=="cold-valid-rejection")Check(f.Host.Store.State.CombatSkills[id].Owner.State.Record is null,"native rejection learned-without-record remains accepted");
        }
    }
    private async Task ForeignSavedBarrier()
    {
        await using var f=Fixture("foreign-saved-barrier");await f.Host.StartAsync();var x=await Fresh(f,"共享保存边界");await using var c=x.Client;
        await Mutate(f,c,()=>{f.Host.Store.State.AdventurePlayers[x.Id].Hp=100;f.Host.Store.Save();});
        var initial=await View(c);await f.Fault(c,true);
        var failed=await Command(c,CombatSkillOp.LearnOrUpgrade,initial);
        Check(failed.Accepted&&!failed.Saved&&failed.State!.Saved==false,"initial unsaved outer and nested state agree");
        int successfulSaves=0;var foreignBecameDirty=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        int cursor=c.Observed.Count;
        await Mutate(f,c,()=>
        {
            f.Host.Store.BeforeReplace=()=>
            {
                // First write is the early combat checkpoint. The second is
                // the clock-only combat checkpoint after the normal global
                // admission barrier. Make another REAL producer dirty here.
                if(++successfulSaves!=2)return;
                f.Host.Store.BeforeReplace=null;
                f.Host.Npc.BeforeSave=()=>throw new IOException("qa_foreign_producer_save_pending");
                bool refused=!f.Host.Npc.Checkpoint();foreignBecameDirty.TrySetResult(refused);
            };
            f.Clock.Advance(TimeSpan.FromMilliseconds(100));
        });
        Check(await foreignBecameDirty.Task.WaitAsync(TimeSpan.FromSeconds(8)),"foreign producer actually dirties after early combat recovery");
        var denied=await Command(c,CombatSkillOp.Remove,failed.State!);
        Check(!denied.Accepted&&denied.Code=="combat_other_source_save_pending","global dirty barrier still denies further command");
        Check(!denied.Saved&&denied.State!.Saved==false,"outer and nested reply both reflect foreign dirty barrier");
        // Clearing the existing fault hook with Ping does not read or invoke a
        // skill. The scheduler must retry the foreign producer, then deliver
        // the retained combat Saved=true notification at the same revisions.
        await Mutate(f,c,()=>f.Host.Npc.BeforeSave=null);
        var recovered=await c.CombatChangedAfter(cursor,s=>s.Saved&&s.Revision==failed.State!.Revision);
        Check(recovered.Hp==100&&recovered.PlayerRevision==failed.State!.PlayerRevision,"retained notification survives foreign barrier without HP/revision change");
        Check(recovered.Learned.Any(s=>s.Id==1228)&&recovered.PassiveActive,"foreign-blocked remove never changed ownership");
    }
    private async Task MovingRegeneration()
    {
        await using var f=Fixture("moving-hp");await f.Host.StartAsync();var x=await Fresh(f,"行走恢复");await using var c=x.Client;
        Check((await Command(c,CombatSkillOp.LearnOrUpgrade,await View(c))).Accepted,"walking actor actually learns");
        await Frame(f,c,179);var initial=await CombatHostFixture.State(c);
        var walking=(await c.Call(AdventureMovementOp.Move,CombatHostFixture.Move(initial,CombatHostFixture.Target("weapons")))).Json<AdventureMovementReply>();
        Check(walking.Accepted&&walking.State!.Moving,"actual server route started");
        var healed=await Frame(f,c,180);var stillWalking=await CombatHostFixture.State(c);
        Check(healed.Hp==36&&stillWalking.Moving&&stillWalking.Code.Length==0,"actual180 HP revision preserves moving route");
        var next=await f.Step(c,stillWalking);
        Check(next.Moving&&next.Code.Length==0&&(next.XQ16!=stillWalking.XQ16||next.YQ16!=stillWalking.YQ16),"production movement advances after regeneration without authority_changed");
        var wrongGeneration=(await c.Call(AdventureMovementOp.Move,CombatHostFixture.Move(next,CombatHostFixture.Target("yesou")) with{CharacterGeneration=next.CharacterGeneration+1})).Json<AdventureMovementReply>();
        Check(!wrongGeneration.Accepted&&wrongGeneration.Code=="movement_context_mismatch","wire generation checks remain active");
        await c.Call(AdventureMovementOp.Stop,CombatHostFixture.Stop(next));

        // Focused negative tests for the trusted in-lock handoff, using a
        // separate cloned state and explicit local owner token. No TCP reply
        // or live route is synthesized by these guard checks.
        var clone=JsonSerializer.Deserialize<OnlineState>(f.StateJson(),BusinessStore.Json)!;var p=clone.AdventurePlayers[x.Id];
        var clock=new CombatHostClock();var movement=new AdventureMovementService(clone,f.Navigation,()=>{},_=>null,clock);
        var bound=movement.Bind(x.Id,77);var intent=CombatHostFixture.Move(bound,CombatHostFixture.Target("weapons"));
        Check(movement.Move(x.Id,77,intent).Accepted,"guard fixture has a real planned route");
        long beforeRevision=p.Revision;int beforeHp=p.Hp;var position=p.Position;p.Revision++;p.Hp++;
        Check(!movement.ObserveHpRevision(x.Id,78,p.CharacterGeneration,beforeRevision,p.Revision,position,beforeHp,p.Hp),"wrong owner cannot adopt HP revision");
        Check(!movement.ObserveHpRevision(x.Id,77,p.CharacterGeneration+1,beforeRevision,p.Revision,position,beforeHp,p.Hp),"wrong generation cannot adopt HP revision");
        Check(!movement.ObserveHpRevision(x.Id,77,p.CharacterGeneration,beforeRevision,p.Revision,position with{XQ16=position.XQ16+1},beforeHp,p.Hp),"different position cannot adopt HP revision");
        Check(!movement.ObserveHpRevision(x.Id,77,p.CharacterGeneration,beforeRevision-1,p.Revision,position,beforeHp,p.Hp),"stale previous revision cannot be skipped");
        Check(!movement.ObserveHpRevision(x.Id,77,p.CharacterGeneration,beforeRevision,p.Revision+1,position,beforeHp,p.Hp),"uncommitted new revision cannot be adopted");
        Check(!movement.ObserveHpRevision(x.Id,77,p.CharacterGeneration,beforeRevision,p.Revision,position,beforeHp,p.Hp+1),"different actual HP cannot adopt revision");
        Check(movement.ObserveHpRevision(x.Id,77,p.CharacterGeneration,beforeRevision,p.Revision,position,beforeHp,p.Hp)&&movement.State(x.Id,77)!.Moving,"only exact HP commit advances expected revision");
        p.Revision++;clock.Advance(TimeSpan.FromMilliseconds(100));movement.Tick(new HashSet<uint>{x.Id});
        Check(movement.State(x.Id,77)!.Code=="movement_authority_changed","unrelated revision still retires path");
    }
}
