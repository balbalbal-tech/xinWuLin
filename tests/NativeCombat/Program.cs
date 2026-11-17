using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO.Compression;
using Jianxia2.Server;
using Jianxia2.Shared;

string root=Path.GetFullPath(args.FirstOrDefault()??".");
var tests=new (string Name,Func<Task> Run)[]{("source11017 real timing, native1087 population, authority and reaction priority",()=>NativeCombatTests.TimingAndAuthority(root)),("native1087 deaths, original respawn, generations and durable1202 claim",()=>NativeCombatTests.QuestKillsAndRestart(root)),("source navigation wall, same-map and player ownership",()=>NativeCombatTests.NavigationAndOwnership(root)),("native player death lock, relogin, revive generation and corpse lifetime",()=>NativeCombatTests.DeathAndCorpse(root)),("NEW configurable hit and defense rules",()=>NativeCombatTests.ConfiguredHitDefense(root)),("NEW independently configurable basic-skill cooldown",()=>NativeCombatTests.ConfigurableBasicCooldown(root)),("concurrent native killing impacts credit only one owner",()=>NativeCombatTests.ConcurrentKills(root))};
if(args.Length>1)tests=tests.Where(t=>t.Name.Contains(args[1],StringComparison.OrdinalIgnoreCase)).ToArray();
int failed=0;foreach(var t in tests){try{await t.Run();Console.WriteLine("PASS "+t.Name);}catch(Exception ex){failed++;Console.WriteLine("FAIL "+t.Name+": "+ex);}}
Console.WriteLine($"RESULT {tests.Length-failed}/{tests.Length} scenarios, {Check.Assertions} assertions");return failed==0?0:1;

static class NativeCombatTests
{
    sealed record ForgedCastRequest:Versioned { public string SkillId {get;init;}="11017";public uint TargetId {get;init;}public uint TargetGeneration {get;init;}public int Damage {get;init;}=1000000;public long ImpactAtUnixMs {get;init;}=0;public uint CasterId {get;init;}=uint.MaxValue; }
    public static Fixture Fixture(string root,Func<NativeCombatRules,NativeCombatRules>? edit=null)
    {
        var f=new Fixture(FixtureRules());string config=Path.Combine(f.Root,"native-combat.json");var rules=WireJson.Decode<NativeCombatRules>(File.ReadAllBytes(Path.Combine(root,"server/data/native_combat_rules.json")));File.WriteAllBytes(config,WireJson.Encode(edit?.Invoke(rules)??rules));
        f.ConfigureOptions=o=>o with{UnityRuntime=true,UnityCombat=true,UnityDataDirectory=Path.Combine(root,"server/data"),CatalogPath=Path.Combine(root,"client/assets/maps/catalog.json"),NativeCombatRulesPath=config};return f;
    }
    static GameRules FixtureRules()=>new(){TickSeconds=.05f,MoveSpeed=30,MonsterSpawns=[]};
    static PlayerState Own(WorldSnapshot s)=>s.Players.Single(p=>p.Id==s.SelfId);
    static async Task<uint> Create(TcpPeer p,string account,string name){await p.Register(account);uint id=await p.Create(name);await p.Select(id);return id;}
    static async Task Login(TcpPeer p,string account,uint id){var a=(await p.Request(Op.AuthLogin,new AuthRequest{Username=account,Password=Jianxia2TestPassword})).Json<AuthResult>();Check.True(a.Success,"combat login");await p.Select(id);}
    const string Jianxia2TestPassword="LocalQa-Only-42!";
    static CastRequest Cast(MonsterState m)=>new(){SkillId="11017",TargetId=m.Id,TargetGeneration=m.Generation};
    static async Task Equip(TcpPeer p){var c=Own(await p.Fresh());Check.Success(await p.Action(Op.Equip,new EquipRequest{InstanceId=c.Inventory.Single().InstanceId}),"equip original戒刀");}
    static async Task Walk(TcpPeer p,Vec3 target){Check.Success(await p.Action(Op.Move,new MoveRequest{Target=target}),"authoritative source movement");await p.Fresh(s=>Own(s).Position==target&&!Own(s).Moving,10000);}
    static async Task WalkNpc(TcpPeer p,uint npc){var s=await p.Fresh();await Walk(p,s.Npcs.Single(n=>n.Id==npc).Position);}
    static async Task<MonsterState> WalkMonster(TcpPeer p,uint id)
    {
        var s=await p.Fresh();var m=s.Monsters.FirstOrDefault(m=>m.Id==id);
        if(m==null)throw new Exception("test monster not in nearest snapshot "+id);
        await Walk(p,m.Position);return (await p.Fresh()).Monsters.Single(m=>m.Id==id);
    }
    static QuestRequest Quest(uint id,string action,uint npc,string token="")=>new(){QuestId=id.ToString(),Action=action,NpcId=npc,DialogueToken=token};
    static async Task Accept1202(TcpPeer p)
    {
        await WalkNpc(p,13154);Check.Success(await p.Action(Op.Quest,Quest(1201,"accept",13154)),"accept1201");await WalkNpc(p,13420);
        var dialogue=(await p.Request(Op.Interact,new InteractRequest{NpcId=13420})).Json<NpcDialogue>();Check.Success(await p.Action(Op.Quest,Quest(1201,"talk",13420,dialogue.DialogueToken)),"finish original dialogue");Check.Success(await p.Action(Op.Quest,Quest(1201,"claim",13420)),"claim70 Exp");Check.Success(await p.Action(Op.Quest,Quest(1202,"accept",13420)),"accept1202");
    }
    public static async Task TimingAndAuthority(string root)
    {
        await using var f=Fixture(root);await f.Start();await using var p=await f.Peer();uint id=await Create(p,"native_combat_timing","CombatTiming");var start=await p.Fresh();
        Check.Equal(120,Own(start).Hp,"NEW player120HP");Check.Equal(10,Own(start).Attack,"NEW unarmed panel10");Check.Equal(0,Own(start).Mp,"source11017 costs no MP");
        Check.Equal(210,start.NativeCombat!.SourceMonsterSpawns,"all210 original spawns loaded");Check.Equal(201,start.NativeCombat.SourceRespawnEnabled,"source201 respawn flags");Check.True(start.NativeCombat.QuarantinedSpawnIds.Contains(13176),"original off-nav13176 quarantined");Check.True(start.Monsters.All(m=>m.Id!=13176),"no off-nav projection");
        Check.Equal(500,start.NativeCombat.BasicImpactMs,"source impact500ms");Check.Equal(1000,start.NativeCombat.BasicLockMs,"source total1000ms");Check.Equal(1f,start.NativeCombat.BasicRange,"source cast range1");
        var target=start.Monsters.Single(m=>m.Id==13155);Check.Equal(new Vec3(-38.242801666259766f,0,-20.400699615478516f),target.Position,"exact original monster position");Check.Equal((uint)1087,target.SourceEntryId,"original prototype1087");Check.Equal(6000,target.SourceRespawnMs,"original6000 respawn");Check.Equal(24000,target.SourceDeadDisappearMs,"original24000 corpse maximum");
        Check.Error(await p.Action(Op.Cast,Cast(target)),"weapon_required","11017 source weapon mask requires刀");await Equip(p);
        Check.Equal(30,Own(await p.Fresh()).Attack,"NEW midpoint rule applied to source20..40");Check.Error(await p.Action(Op.Cast,Cast(target)),"out_of_range","range server authority");
        Check.Error(await p.Action(Op.Cast,new CastRequest{SkillId="11017",TargetId=13176,TargetGeneration=1}),"target_quarantined_off_navigation","no attacks into quarantined original spawn");
        Check.Error(await p.Action(Op.Cast,new CastRequest{SkillId="213",TargetId=target.Id,TargetGeneration=target.Generation}),"native_skill_not_enabled","unrecovered213 rejected");
        Check.Error(await p.Action(Op.Cast,new CastRequest{SkillId="11017",TargetId=13154,TargetGeneration=1}),"invalid_target","neutral NPC cannot be attacked");
        target=await WalkMonster(p,target.Id);
        Check.Error(await p.Action(Op.Cast,Cast(target) with{TargetGeneration=0}),"target_generation_mismatch","generation required");
        Check.Success(await p.Action(Op.Cast,new ForgedCastRequest{TargetId=target.Id,TargetGeneration=target.Generation}),"begin source11017 with untrusted damage/time fields ignored");var begun=await p.Fresh(s=>s.NativeCombatEvents.Any(e=>e.Kind=="cast"&&e.ActorKind=="player"&&e.ActorId==id));var cast=begun.NativeCombatEvents.Last(e=>e.Kind=="cast"&&e.ActorKind=="player"&&e.ActorId==id);
        Check.Equal(500L,cast.ImpactAtUnixMs-cast.AtUnixMs,"exact scheduled impact");Check.Equal(1000L,cast.EndsAtUnixMs-cast.AtUnixMs,"exact scheduled action lock");Check.Equal("act_d1_m1",cast.Animation,"source body-specific cast action");Check.Equal((uint)11017,cast.SourceSpellId,"source spell identity");
        Check.Equal(90,begun.Monsters.Single(m=>m.Id==target.Id).Hp,"no instant damage at acceptance");Check.Equal(cast.Sequence,Own(begun).LastActionSequence,"action sequence linked");
        Check.Error(await p.Action(Op.Cast,Cast(target)),"action_locked","cannot spam during cast");Check.Error(await p.Action(Op.Move,new MoveRequest{Target=target.Position with{X=target.Position.X+.2f}}),"action_locked","nonmovable cast lock");
        var hit=await p.Fresh(s=>s.Monsters.Single(m=>m.Id==target.Id).Hp==60);var impact=hit.NativeCombatEvents.Single(e=>e.Kind=="hit"&&e.ActorKind=="player"&&e.TargetId==target.Id);
        Check.True(impact.AtUnixMs>=cast.ImpactAtUnixMs,"damage never before500ms");Check.True(impact.AtUnixMs-cast.ImpactAtUnixMs<250,"damage occurs within bounded actual tick");Check.True(hit.NativeCombatEvents.Select(e=>e.Sequence).SequenceEqual(hit.NativeCombatEvents.Select(e=>e.Sequence).Distinct().OrderBy(x=>x)),"combat events have strictly ordered unique sequences");Check.Equal("sfx_d_hit|1",impact.Effect,"original cast hit SFX mapping");Check.Equal(30,impact.Damage,"NEW midpoint damage");
        var hurt=hit.NativeCombatEvents.Last(e=>e.Kind=="hurt"&&e.ActorKind=="monster"&&e.ActorId==target.Id);Check.Equal("hit_196",hurt.Animation,"source monster hurt clip");Check.Equal(1000L,hurt.EndsAtUnixMs-hurt.AtUnixMs,"full source-length NEW hurt hold");
        var middle=await p.Fresh(s=>s.ServerUnixMs>=hurt.AtUnixMs+700);Check.Equal("hurt",middle.Monsters.Single(m=>m.Id==target.Id).LastAction,"hurt not overwritten by same-tick retaliation");Check.Equal(120,Own(middle).Hp,"no retaliation during hurt");
        var counter=await p.Fresh(s=>s.NativeCombatEvents.Any(e=>e.Kind=="cast"&&e.ActorKind=="monster"&&e.ActorId==target.Id),4000);var counterCast=counter.NativeCombatEvents.Last(e=>e.Kind=="cast"&&e.ActorKind=="monster"&&e.ActorId==target.Id);Check.True(counterCast.AtUnixMs>=hurt.EndsAtUnixMs,"retaliation starts only after hurt end");Check.Equal((uint)0,counterCast.SourceSpellId,"NEW retaliation does not claim recovered AI spell213");
        var damaged=await p.Fresh(s=>Own(s).Hp==117,4000);Check.Equal("hurt",Own(damaged).LastAction,"player hurt authority");Check.True(Own(damaged).ActionUntilUnixMs>damaged.ServerUnixMs,"full player hurt is held");
        await p.Fresh(s=>s.ServerUnixMs>=Own(s).ActionUntilUnixMs);Check.Success(await p.Action(Op.Move,new MoveRequest{Target=damaged.Npcs.Single(n=>n.Id==13154).Position}),"player can leave after full hurt");await p.Fresh(s=>!Own(s).Moving);
        Check.Equal(0,(await p.Fresh()).Loot.Count,"no fabricated loot");
    }
    public static async Task QuestKillsAndRestart(string root)
    {
        await using var f=Fixture(root);await f.Start();uint id;uint deadId=0;uint oldGeneration=0;long diedAt=0;
        await using(var p=await f.Peer())
        {
            id=await Create(p,"native_combat_quest","CombatQuest");await Equip(p);await Accept1202(p);
            var q=Own(await p.Fresh()).Quests.Single(q=>q.NativeQuestId==1202);Check.Equal("",q.BlockedReason,"1202 now uses authoritative combat host");Check.True(q.Conditions.Single().Supported,"kill condition supported by server host");
            foreach(uint monsterId in new uint[]{13155,13157,13156})
            {
                var m=await WalkMonster(p,monsterId);uint generation=m.Generation;
                for(int i=0;i<3;i++)
                {
                    await p.Fresh(s=>s.ServerUnixMs>=Own(s).ActionUntilUnixMs&&s.ServerUnixMs>=Own(s).CastReadyAtUnixMs);
                    Check.Success(await p.Action(Op.Cast,Cast(m)),"source attack for kill");await p.Fresh(s=>s.Monsters.Single(x=>x.Id==m.Id).Hp==90-(i+1)*30);
                }
                var killed=await p.Fresh();var corpse=killed.Monsters.Single(x=>x.Id==monsterId);Check.True(corpse.Dead,"server HP death");Check.Equal("death",corpse.LastAction,"death highest-priority action");
                var death=killed.NativeCombatEvents.Last(e=>e.Kind=="death"&&e.ActorKind=="monster"&&e.ActorId==monsterId);Check.Equal("die_283",death.Animation,"original death clip");Check.Equal(6000L,corpse.RespawnAtUnixMs-death.AtUnixMs,"source respawn anchored to death");
                Check.Error(await p.Action(Op.Cast,Cast(m)),"action_locked","player lock stays until source1000ms even killing hit");
                await p.Fresh(s=>s.ServerUnixMs>=Own(s).ActionUntilUnixMs);Check.Error(await p.Action(Op.Cast,Cast(m)),"target_dead","dead target rejected");
                deadId=monsterId;oldGeneration=generation;diedAt=death.AtUnixMs;
            }
            var completed=Own(await p.Fresh());Check.Equal(3,completed.Quests.Single(q=>q.NativeQuestId==1202).Progress,"exactly three server1087 deaths credited");Check.Equal(70L,completed.NativeExperience,"kills alone invent no Exp");
            // Repeated/fabricated client counts cannot grant another kill or bypass the verifier.
            Check.Error(await p.Action(Op.Quest,new QuestRequest{QuestId="1202",Action="kill",NpcId=13420}),"unknown_quest_action","no client kill API");
            await WalkNpc(p,13420);Check.Success(await p.Action(Op.Quest,Quest(1202,"claim",13420)),"original verifier rewards1202");Check.Equal(270L,Own(await p.Fresh()).NativeExperience,"original70+200 cheque total");Check.Error(await p.Action(Op.Quest,Quest(1202,"claim",13420)),"quest_already_claimed","no double1202 reward");
            var respawn=await p.Fresh(s=>s.Monsters.Any(m=>m.Id==deadId&&!m.Dead&&m.Generation>oldGeneration),10000);var next=respawn.Monsters.Single(m=>m.Id==deadId);Check.True(respawn.ServerUnixMs>=diedAt+6000,"real original respawn delay");Check.Equal(oldGeneration+1,next.Generation,"new life generation");Check.Equal(90,next.Hp,"NEW HP reset at original spawn");
            await Walk(p,next.Position);Check.Error(await p.Action(Op.Cast,Cast(next) with{TargetGeneration=oldGeneration}),"target_generation_mismatch","old target cannot damage new life");
            Check.Success(await p.Action(Op.Cast,Cast(next)),"cast before disconnect");Check.Success(await p.Action(Op.Logout,new EmptyRequest()),"disconnect equivalent before impact");await Task.Delay(650);await Login(p,"native_combat_quest",id);
            Check.Equal(90,(await p.Fresh()).Monsters.Single(m=>m.Id==next.Id).Hp,"unfinished cast cancelled on logout");
        }
        await f.Restart();await using(var p=await f.Peer())
        {
            await Login(p,"native_combat_quest",id);var s=await p.Fresh();Check.Equal(270L,Own(s).NativeExperience,"1202 reward survives restart");Check.True(Own(s).Quests.Single(q=>q.NativeQuestId==1202).Claimed,"1202 marker atomic across restart");Check.True(s.Monsters.Single(m=>m.Id==deadId).Generation>oldGeneration,"generation durable restart");
            await WalkNpc(p,13420);Check.Error(await p.Action(Op.Quest,Quest(1202,"claim",13420)),"quest_already_claimed","restart claim cannot duplicate200");Check.Equal("native_condition_8_unresolved",Own(await p.Fresh()).Quests.Single(q=>q.NativeQuestId==1203).BlockedReason,"1203 still unresolved");
        }        await f.Server.StopAsync();
        await Check.Throws<InvalidDataException>(()=>{_ = new GameServer(new(){UnityRuntime=true,UnityDataDirectory=Path.Combine(root,"server/data"),CatalogPath=Path.Combine(root,"client/assets/maps/catalog.json"),DataDirectory=Path.Combine(f.Root,"data")});return Task.CompletedTask;},"combat save cannot downgrade into1HP noncombat fixture");
    }
    public static async Task NavigationAndOwnership(string root)
    {
        // Explicit geometry fixture, served through real TCP: original source range is only1 unit,
        // and no shipped1087 spawn had a sampled opposite-side witness at that short range.
        // The production navigation and original spawn rows remain untouched.
        Vec3 monsterPoint=new(-38.242801666259766f,0,-20.400699615478516f);
        var wall=(Id:13155u,Point:monsterPoint with{X=monsterPoint.X+.8f});
        await using var f=Fixture(root);InstallWallFixture(f,root,monsterPoint);await f.Start();await using var p=await f.Peer();await Create(p,"native_wall","WallAuthority");await Equip(p);
        await using(var other=await f.Peer())
        {
            uint otherId=await Create(other,"native_owner","OtherOwnership");Check.Error(await p.Action(Op.Cast,new CastRequest{SkillId="11017",TargetId=otherId,TargetGeneration=1}),"invalid_target","another player is not an allowed native target");
            uint otherItem=Own(await other.Fresh()).Inventory.Single().InstanceId;Check.Error(await p.Action(Op.Equip,new EquipRequest{InstanceId=otherItem}),"item_not_equippable","foreign equipment never grants source attack");
        }
        Check.Success(await p.Action(Op.Travel,new TravelRequest{MapId=10025}),"source-map inspection travel");await p.Fresh(s=>s.MapId==10025);
        Check.Error(await p.Action(Op.Cast,new CastRequest{SkillId="11017",TargetId=13155,TargetGeneration=1}),"wrong_map","cannot hit original monster across maps");await Task.Delay(1100);Check.Success(await p.Action(Op.Travel,new TravelRequest{MapId=10001}),"return source combat map");await p.Fresh(s=>s.MapId==10001);
        await Walk(p,wall.Point);var m=(await p.Fresh()).Monsters.Single(m=>m.Id==wall.Id);Check.True(Vec3.Distance(Own(await p.Fresh()).Position,m.Position)<=1,"wall attack within source range");
        Check.Error(await p.Action(Op.Cast,Cast(m)),"line_of_sight_blocked","real TCP native-geometry fixture rejects wall attack within range");Check.Equal(90,(await p.Fresh()).Monsters.Single(x=>x.Id==m.Id).Hp,"wall denied damage");
    }
    static void InstallWallFixture(Fixture f,string root,Vec3 target)
    {
        string maps=Path.Combine(f.Root,"wall-assets/maps");Directory.CreateDirectory(maps);Directory.CreateDirectory(Path.Combine(maps,"../characters"));
        File.Copy(Path.Combine(root,"client/assets/characters/manifest.json"),Path.Combine(maps,"../characters/manifest.json"));
        var catalog=JsonNode.Parse(File.ReadAllText(Path.Combine(root,"client/assets/maps/catalog.json")))!;
        foreach(var entry in catalog["maps"]!.AsArray().Where(x=>x!["id"]!.GetValue<uint>() is 10001 or 10025))
        {
            string relative=entry!["path"]!.GetValue<string>()["res://assets/maps/".Length..];string dir=Path.GetDirectoryName(Path.Combine(maps,relative))!;Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(maps,relative),"{}");
            if(entry["id"]!.GetValue<uint>()==10025){File.Copy(Path.Combine(root,"client/assets/maps",Path.GetDirectoryName(relative)!,"navigation.json.gz"),Path.Combine(dir,"navigation.json.gz"));continue;}
            float left=target.X+.35f,right=target.X+.45f,bottom=target.Z-2,top=target.Z+2;
            float[] vertices=[-72,-51,left,-51,left,51,-72,51, right,-51,72,-51,72,51,right,51, left,top,right,top,right,51,left,51, left,-51,right,-51,right,bottom,left,bottom];
            var polygons=new[]{new{vertices=new[]{0,1,2,3}},new{vertices=new[]{4,5,6,7}},new{vertices=new[]{8,9,10,11}},new{vertices=new[]{12,13,14,15}}};
            float[][] portals=[[0,2,left,top,left,51],[2,1,right,top,right,51],[0,3,left,-51,left,bottom],[3,1,right,-51,right,bottom]];
            var data=new{fixture="explicit-thin-wall-only-not-original-geometry",navigation=new{kind="unity-native-navmesh-v16",vertices,polygons,portals,spawn=new[]{-21.231700897216797f,-29.521089553833008f}}};
            using var file=File.Create(Path.Combine(dir,"navigation.json.gz"));using var gzip=new GZipStream(file,CompressionLevel.Fastest);gzip.Write(WireJson.Encode(data));
        }
        string path=Path.Combine(maps,"catalog.json");File.WriteAllText(path,catalog.ToJsonString());var configure=f.ConfigureOptions!;f.ConfigureOptions=o=>configure(o) with{CatalogPath=path};
    }
    public static async Task DeathAndCorpse(string root)
    {
        await using(var f=Fixture(root,r=>r with{MonsterAttack=120}))
        {
            await f.Start();uint id;uint playerGeneration;
            await using(var p=await f.Peer())
            {
                id=await Create(p,"native_death","DeathAuthority");await Equip(p);var m=await WalkMonster(p,13155);playerGeneration=Own(await p.Fresh()).NativeGeneration;Check.Success(await p.Action(Op.Cast,Cast(m)),"provoke NEW lethal counter fixture");
                var dead=await p.Fresh(s=>Own(s).Dead,5000);var own=Own(dead);Check.Equal(0,own.Hp,"server player death");Check.Equal("death",own.LastAction,"death priority");var e=dead.NativeCombatEvents.Last(e=>e.Kind=="death"&&e.ActorKind=="player");Check.Equal("die_m1",e.Animation,"source player death clip");
                Check.Error(await p.Action(Op.Revive,new EmptyRequest()),"death_action_locked","cannot interrupt complete death clip");Check.Error(await p.Action(Op.Move,new MoveRequest{Target=own.Position}),"dead","dead cannot move");
                Check.Success(await p.Action(Op.Logout,new EmptyRequest()),"dead logout");await Login(p,"native_death",id);var relog=await p.Fresh();Check.True(Own(relog).Dead,"relog cannot heal dead player");Check.Equal(own.ActionUntilUnixMs,Own(relog).ActionUntilUnixMs,"death deadline persists relog");
                if(relog.ServerUnixMs<own.ActionUntilUnixMs)Check.Error(await p.Action(Op.Revive,new EmptyRequest()),"death_action_locked","relog cannot bypass death action");
                await p.Fresh(s=>s.ServerUnixMs>=Own(s).ActionUntilUnixMs);Check.Success(await p.Action(Op.Revive,new EmptyRequest()),"NEW birth revive after full death");
                var revived=Own(await p.Fresh());Check.Equal(120,revived.Hp,"NEW revive HP");Check.Equal(playerGeneration+1,revived.NativeGeneration,"new player life generation");Check.Equal(new Vec3(-21.231700897216797f,0,-29.521089553833008f),revived.Position,"source role birth on revive");
            }
            await f.Restart();await using(var p=await f.Peer()){await Login(p,"native_death",id);Check.Equal(playerGeneration+1,Own(await p.Fresh()).NativeGeneration,"player generation durable restart");}
        }
        // A no-respawn source row exercises the full original24000ms corpse field, across restart.
        await using(var f=Fixture(root))
        {
            await f.Start();uint id;long deadAt;uint corpseId=46383;
            using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"server/data/unity_monsters.json")));var spawn=doc.RootElement.GetProperty("monsters")[0].GetProperty("spawns").EnumerateArray().Single(x=>x.GetProperty("spawnId").GetUInt32()==corpseId);Vec3 pos=new(spawn.GetProperty("x").GetSingle(),0,spawn.GetProperty("z").GetSingle());
            await using(var p=await f.Peer())
            {
                id=await Create(p,"native_corpse","CorpseLifetime");await Equip(p);await Walk(p,pos);var m=(await p.Fresh()).Monsters.Single(x=>x.Id==corpseId);Check.True(!m.SourceRespawnEnabled,"original no-respawn flag");Check.Equal(6000,m.SourceRespawnMs,"prototype6000ms remains distinct from disabled spawn flag");
                for(int i=0;i<3;i++){await p.Fresh(s=>s.ServerUnixMs>=Own(s).ActionUntilUnixMs);Check.Success(await p.Action(Op.Cast,Cast(m)),"kill non-respawn source row");await p.Fresh(s=>s.Monsters.Single(x=>x.Id==corpseId).Hp==90-(i+1)*30);}
                var dead=await p.Fresh();deadAt=dead.NativeCombatEvents.Last(e=>e.Kind=="death"&&e.ActorKind=="monster"&&e.ActorId==corpseId).AtUnixMs;Check.Equal(0L,dead.Monsters.Single(m=>m.Id==corpseId).RespawnAtUnixMs,"nonrespawn schedules no new life");
            }
            await f.Restart();await using(var p=await f.Peer())
            {
                await Login(p,"native_corpse",id);var s=await p.Fresh();Check.True(s.Monsters.Single(m=>m.Id==corpseId).Dead,"nonrespawn corpse durable restart");
                await Task.Delay((int)Math.Max(0,deadAt+22000-DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
                var before=await p.Fresh(x=>x.ServerUnixMs>=deadAt+22000);Check.True(before.Monsters.Any(m=>m.Id==corpseId),"corpse remains for original24seconds");
                await Task.Delay((int)Math.Max(0,deadAt+24000-DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
                var after=await p.Fresh(x=>x.ServerUnixMs>=deadAt+24000&&!x.Monsters.Any(m=>m.Id==corpseId),2500);Check.True(after.ServerUnixMs>=deadAt+24000,"nonrespawn corpse hides only at source deadline");
            }
        }
    }
    public static async Task ConfiguredHitDefense(string root)
    {
        await using(var f=Fixture(root,r=>r with{PlayerHitPercent=0}))
        {
            await f.Start();await using var p=await f.Peer();await Create(p,"native_miss","MissConfig");await Equip(p);var m=await WalkMonster(p,13155);Check.Success(await p.Action(Op.Cast,Cast(m)),"NEW zero-hit config cast");var miss=await p.Fresh(s=>s.NativeCombatEvents.Any(e=>e.Kind=="miss"&&e.ActorKind=="player"));Check.Equal(90,miss.Monsters.Single(x=>x.Id==m.Id).Hp,"miss does no damage");Check.Equal(0,miss.Loot.Count,"miss creates no loot");
        }
        await using(var f=Fixture(root,r=>r with{MonsterDefense=7}))
        {
            await f.Start();await using var p=await f.Peer();await Create(p,"native_defense","DefenseConfig");await Equip(p);var m=await WalkMonster(p,13155);Check.Success(await p.Action(Op.Cast,Cast(m)),"NEW flat-defense config cast");var hit=await p.Fresh(s=>s.Monsters.Single(x=>x.Id==m.Id).Hp==67);Check.Equal(23,hit.NativeCombatEvents.Single(e=>e.Kind=="hit"&&e.ActorKind=="player").Damage,"NEW30 minus7 defense");
        }
        await using(var f=Fixture(root,r=>r with{HurtLockMs=999})){await Check.Throws<InvalidDataException>(()=>f.Start(),"config cannot truncate original1s hurt clip");}
    }
    public static async Task ConfigurableBasicCooldown(string root)
    {
        await using(var f=Fixture(root,r=>r with{NewPlayerBasicCooldownMs=1600}))
        {
            await f.Start();uint id;long readyAt;MonsterState target;
            await using(var p=await f.Peer())
            {
                id=await Create(p,"native_basic_cooldown","BasicCooldown");await Equip(p);target=await WalkMonster(p,13155);
                Check.Success(await p.Action(Op.Cast,Cast(target)),"custom1600ms NEW cooldown permits initial cast");
                var started=await p.Fresh(s=>s.NativeCombatEvents.Any(e=>e.Kind=="cast"&&e.ActorKind=="player"&&e.ActorId==id));
                var cast=started.NativeCombatEvents.Last(e=>e.Kind=="cast"&&e.ActorKind=="player"&&e.ActorId==id);
                readyAt=Own(started).CastReadyAtUnixMs;
                Check.Equal(cast.AtUnixMs+1600,readyAt,"player snapshot exposes configured NEW deadline");
                Check.Equal(cast.AtUnixMs+1000,Own(started).ActionUntilUnixMs,"source-length action lock remains independent");
                Check.Error(await p.Action(Op.Cast,Cast(target)),"action_locked","action lock wins while source cast action is playing");
                await p.Fresh(s=>s.ServerUnixMs>=Own(s).ActionUntilUnixMs);
                Check.Error(await p.Action(Op.Cast,Cast(target)),"cooldown","cooldown remains after the action lock ends");
            }
            await f.Restart();await using(var p=await f.Peer())
            {
                await Login(p,"native_basic_cooldown",id);var state=await p.Fresh();
                Check.Equal(readyAt,Own(state).CastReadyAtUnixMs,"configured cooldown deadline survives cold restart");
                if(state.ServerUnixMs<readyAt)Check.Error(await p.Action(Op.Cast,Cast(target)),"cooldown","relogin preserves remaining configured cooldown");
                await p.Fresh(s=>s.ServerUnixMs>=Own(s).CastReadyAtUnixMs&&s.ServerUnixMs>=Own(s).ActionUntilUnixMs,5000);
                Check.Success(await p.Action(Op.Cast,Cast(target)),"cast resumes when both independent gates expire");
            }
        }
        await using(var f=Fixture(root,r=>r with{NewPlayerBasicCooldownMs=500}))
        {
            await f.Start();await using var p=await f.Peer();await Create(p,"native_short_cooldown","ShortCooldown");await Equip(p);var target=await WalkMonster(p,13155);
            Check.Success(await p.Action(Op.Cast,Cast(target)),"custom500ms NEW cooldown permits initial cast");
            await p.Fresh(s=>Own(s).CastReadyAtUnixMs<=s.ServerUnixMs&&Own(s).ActionUntilUnixMs>s.ServerUnixMs,3000);
            Check.Error(await p.Action(Op.Cast,Cast(target)),"action_locked","short cooldown cannot bypass the source-length action lock");
            await p.Fresh(s=>s.ServerUnixMs>=Own(s).ActionUntilUnixMs,3000);
            Check.Success(await p.Action(Op.Cast,Cast(target)),"cast resumes at the later independent action-lock deadline");
        }
        await using(var f=Fixture(root,r=>r with{NewPlayerBasicCooldownMs=30001}))
            await Check.Throws<InvalidDataException>(()=>f.Start(),"NEW basic cooldown is bounded at startup");
    }
    public static async Task ConcurrentKills(string root)
    {
        await using var f=Fixture(root,r=>r with{MonsterMaxHp=30});await f.Start();await using var a=await f.Peer();await using var b=await f.Peer();
        await Create(a,"native_final_a","FinalOwnerA");await Equip(a);await Accept1202(a);
        await Create(b,"native_final_b","FinalOwnerB");await Equip(b);await Accept1202(b);
        var ma=await WalkMonster(a,13155);var mb=await WalkMonster(b,13155);
        var results=await Task.WhenAll(a.Action(Op.Cast,Cast(ma)),b.Action(Op.Cast,Cast(mb)));foreach(var r in results)Check.Success(r,"concurrent accepted casts");
        var sa=await a.Fresh(s=>s.Monsters.Single(m=>m.Id==13155).Dead);var sb=await b.Fresh(s=>s.Monsters.Single(m=>m.Id==13155).Dead);
        int progressA=Own(sa).Quests.Single(q=>q.NativeQuestId==1202).Progress,progressB=Own(sb).Quests.Single(q=>q.NativeQuestId==1202).Progress;
        Check.Equal(1,progressA+progressB,"single life awards exactly one final-blow owner");Check.True(progressA is 0 or 1&&progressB is 0 or 1,"client cannot claim another owner kill");
        Check.Equal(70L,Own(sa).NativeExperience,"no invented direct killExpA");Check.Equal(70L,Own(sb).NativeExperience,"no invented direct killExpB");
        Check.Equal(1,sa.NativeCombatEvents.Count(e=>e.Kind=="death"&&e.ActorKind=="monster"&&e.ActorId==13155),"one authoritative death event");
        Check.Equal(1,sa.NativeCombatEvents.Count(e=>e.Kind=="hit"&&e.ActorKind=="player"&&e.TargetId==13155),"second pending impact cannot damage dead life");
    }
}
