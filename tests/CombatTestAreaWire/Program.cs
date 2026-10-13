using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.Shared;

// Real Host TCP framing, authentication, selection, durable commands and writer fences.
// The only initial fixture change is a validated saved position beside the test NPC.
// Pure stream cases below are explicitly separate from the TCP integration checks.
if (args.Length != 3) throw new ArgumentException("SOURCE_ROOT MAPS_PACKAGE FRESH_OUTPUT_DIRECTORY");
string root=Path.GetFullPath(args[0]), maps=Path.GetFullPath(args[1]), output=Path.GetFullPath(args[2]);
if(Directory.Exists(output)||File.Exists(output))throw new IOException("fresh_output_required");
Directory.CreateDirectory(output);
var checks=new List<string>(); bool passed=false; string? failure=null;
void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks.Add(label);Console.WriteLine("PASS AREA_WIRE "+label);}
try
{
    QaEnvironment.Initialize(root);
    string save=Path.Combine(output,"private-save"), account="skillsynchost", password=Guid.NewGuid().ToString("N");
    uint cid;
    using(var store=QaEnvironment.OpenStore(save,true))
    {
        // Match production initialization before adding any account or actor.
        _ = new CombatTestService(store,true,(_,_)=>null,_=>null,()=>true);
        var credentials=PasswordCredentials.Create(password);
        store.State.Accounts.Add(account,new(){Username=account,Salt=credentials.Salt,PasswordHash=credentials.Hash});store.Save();
        string nonce=AdventureInitialPolicy.Digest("skill-sync-host-fixture");
        cid=store.CreateAdventurePlayer(account,AdventureInitialPolicy.CreationKey(account,nonce),nonce,
            AdventureInitialPolicy.RequestDigest("技能同步核验",1011,"male"),"技能同步核验",1011,"male",DateTimeOffset.UtcNow,(_,_)=>()=>{});
        Check(AdventureNavigation.TryQuantize(76,79,out var position)&&QaEnvironment.Maps.Contains(position),"fixture_npc_position_real_navigation");
        var p=store.State.AdventurePlayers[cid];p.Position=position;p.Revision++;
        var a=store.State.Gameplay.Actors[cid];a.X=position.ScriptX;a.Y=position.ScriptY;a.Revision++;
        store.Save();

    }
    var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
        AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),CombatTestEnabled:true,
        CombatTestMapRoot:Path.Combine(root,"server-business/Online/CombatTestMap/Resources"),CombatTestItemRoot:Path.Combine(root,"server-business/Online/CombatTestItems/Resources"));
    await using var host=new BusinessServer(options);await host.StartAsync();
    using var wire=await Wire.Connect(host.Port);
    var auth=await wire.Ask<AuthResult>(Op.AuthLogin,new AuthRequest{RequestId="login",Username=account,Password=password},Op.AuthResult);
    Check(auth.Success,"tcp_authenticated");
    Check((await wire.Ask<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{RequestId="select",CharacterId=cid},Op.Result)).Success,"tcp_selected");
    async Task<FactionTravelState> Ready(string prefix)
    {
        var s=(await wire.Ask<FactionTravelReply>(FactionTravelOp.StateRequest,new FactionTravelStateRequest{RequestId=prefix+"_state"},FactionTravelOp.Reply)).State!;
        var result=await wire.Ask<FactionTravelReply>(FactionTravelOp.Ready,new FactionTravelReadyRequest{RequestId=prefix+"_ready",
            Generation=s.Generation,MapLoadToken=s.MapLoadToken,MapEpoch=s.MapEpoch,MovementSession=s.MovementSession,GsMap=s.GsMap,ClientMap=s.ClientMap,
            ProfileId=s.ProfileId,ProfileRevision=s.ProfileRevision,ProfileSemanticSha256=s.ProfileSemanticSha256,NavigationSha256=s.NavigationSha256},FactionTravelOp.Reply);
        Check(result.Accepted,prefix+"_real_scene_ready");return result.State!;
    }
    var travel=await Ready("city");

    await wire.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,new CombatTestSkillSyncRequest{RequestId="skills",CatalogSha256=CombatTestCatalog.Sha256},CombatTestSkillSyncOp.Reply);
    int sequence=0;CombatTestActionRequest? last=null;
    async Task<CombatTestReply> Act(string action, Func<CombatTestActionRequest,CombatTestActionRequest>? configure=null,bool fail=false)
    {
        string id="area"+(++sequence);
        var state=CombatTestService.RequiresNpc(action)?
            (await wire.Ask<CombatTestReply>(CombatTestOp.Open,new CombatTestOpenRequest{RequestId=id+"open",MovementSession=travel.MovementSession},CombatTestOp.Reply)).State!:
            (await wire.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId=id+"state"},CombatTestOp.Reply)).State!;
        last=new(){RequestId=id,OperationId=sequence.ToString("x32"),Action=action,Generation=state.Generation,
            ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision,ExpectedTestRevision=state.Revision,
            MenuToken=state.MenuToken,MovementSession=travel.MovementSession,TargetMap=action=="travel-out"?105:action=="travel-return"?100:0};
        if(configure is not null)last=configure(last);
        if(fail)host.Store.BeforeReplace=()=>throw new IOException("controlled_area_save_failure");
        try{return await wire.Ask<CombatTestReply>(CombatTestOp.Command,last,CombatTestOp.Reply);}
        finally{host.Store.BeforeReplace=null;}
    }
    Check((await Act("level-60")).Accepted,"level60");Check((await Act("learn-all-skills")).Accepted,"learn_all");
    Check((await Act("grant-equipment")).Accepted,"equipment");Check((await Act("grant-potions")).Accepted,"potions");
    var granted=await Act("grant-appearance-weapons");Check(granted.Accepted,"appearance_weapons");
    var weapon=granted.State!.Items.First(i=>i.Genre==0&&i.WeaponType==11);
    Check((await Act("equip",q=>q with{ItemInstanceId=weapon.InstanceId,ItemGeneration=weapon.Generation,EquipmentSlot=2})).Accepted,"required_weapon_equipped");
    var learned=await wire.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,new CombatTestSkillSyncRequest{RequestId="learned",CatalogSha256=CombatTestCatalog.Sha256},CombatTestSkillSyncOp.Reply);
    var rows=CombatTestSkillSyncCodec.Decode(learned.Data,learned.Count);
    Check(rows.Single(r=>r.SkillId==2439) is{Executable:true,ExecutionKind:"test-proxy-circle-pulse",SourceClientSkillId:11392},"circle_capability_real_binary_codec");
    Check((await Act("travel-out")).Accepted,"travel_out");travel=await Ready("field");
    var beforeReply=await wire.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId="before"},CombatTestOp.Reply);
    var before=beforeReply.State!;
    var pos=host.Store.State.AdventurePlayers[cid].Position;
    var plan=QaEnvironment.Catalog.GetSpawnPlan(before.Combat!.DeploymentId);
    var primary=before.Combat.Monsters.Where(m=>m.Hp>0).First(m=>{
        var origin=plan.Single(p=>p.Id==m.EntityId).Position;
        return AdventureNavigation.Distance(CombatTestMapProfile.Project(pos),m.Position)<=6&&QaEnvironment.Catalog.Navigation.ContainsSegment(pos,origin)&&
            before.Combat.Monsters.Count(n=>n.Hp>0&&Math.Pow(n.Position.X-m.Position.X,2)+Math.Pow(n.Position.Z-m.Position.Z,2)<=36&&
                QaEnvironment.Catalog.Navigation.ContainsSegment(origin,plan.Single(p=>p.Id==n.EntityId).Position))>=3;
    });
    CombatTestActionRequest Cast(CombatTestActionRequest q)=>q with{SkillId=2439,SkillLevel=1,TargetId=primary.EntityId,
        TargetGeneration=primary.Generation,ExpectedTargetRevision=primary.Revision,CombatEpoch=before.Combat.Epoch};
    string beforeState=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);
    var failed=await Act("cast-skill",Cast,true);
    Check(!failed.Accepted&&!failed.Saved,"save_failure_unsaved");
    Check(JsonSerializer.Serialize(host.Store.State,BusinessStore.Json)==beforeState,"save_failure_all_three_targets_and_rng_resources_rollback");
    var success=await Act("cast-skill",Cast);Check(success.Accepted&&success.Saved&&!success.WasReplay,"area_durable_tcp_cast");
    var q=last!;var events=success.State!.Combat!.Events.Where(e=>e.OperationId==q.OperationId).ToArray();
    var hits=events.Where(e=>e.Kind is "AreaDamage" or "AreaMiss").ToArray();
    Check(hits.Length==3&&hits.Select(e=>e.TargetId).Distinct().Count()==3,"three_distinct_targets_one_cast");
    Check(events.Length<=6&&events[0].Kind=="Cast"&&events[^1].Kind=="Completed","tail8_preserves_complete_area_operation");
    Check(success.State.Mana==before.Mana-1&&success.State.Stamina==before.Stamina-1,"single_resource_cost");
    foreach(var h in hits){var m=success.State.Combat.Monsters.Single(m=>m.EntityId==h.TargetId);var old=before.Combat.Monsters.Single(m=>m.EntityId==h.TargetId);
        Check(m.Hp==h.HpAfter&&old.Hp==h.HpBefore&&m.Generation==h.TargetGeneration&&m.Revision==old.Revision+1,"saved_target_"+h.TargetId);}
    string committed=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);
    var replay=await wire.Ask<CombatTestReply>(CombatTestOp.Command,q,CombatTestOp.Reply);
    Check(replay.Accepted&&replay.Saved&&replay.WasReplay&&JsonSerializer.Serialize(host.Store.State,BusinessStore.Json)==committed,"duplicate_operation_no_second_damage");
    await Task.Delay(11200);
    var afterRespawn=await wire.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId="after_real_respawn"},CombatTestOp.Reply);
    before=afterRespawn.State!;primary=before.Combat!.Monsters.Single(m=>m.EntityId==primary.EntityId);
    Check(primary.Generation>q.TargetGeneration&&primary.Hp>0,"real_tcp_respawn_new_main_life");
    var rejectedOldLife=await Act("cast-skill",fresh=>Cast(fresh) with{TargetGeneration=q.TargetGeneration});
    Check(!rejectedOldLife.Accepted&&rejectedOldLife.Saved,"real_tcp_old_life_rejected_after_respawn");
    success=await Act("cast-skill",Cast);q=last!;
    Check(success.Accepted&&success.Saved,"real_tcp_second_area_after_respawn");
    events=success.State!.Combat!.Events.Where(e=>e.OperationId==q.OperationId).ToArray();hits=events.Where(e=>e.Kind is "AreaDamage" or "AreaMiss").ToArray();
    Check(hits.Length==3&&hits.All(e=>e.Kind=="AreaDamage"&&e.HpAfter==0),"real_tcp_three_simultaneous_lethal_results");
    Check(hits.Select(e=>e.TargetGeneration).Distinct().Count()==2,"real_tcp_batch_preserves_mixed_current_life_generations");
    Check(events.Length==5&&events[0].Kind=="Cast"&&events[^1].Kind=="Completed", "second_complete_area_batch_after_respawn_tail");
    committed=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);
    replay=await wire.Ask<CombatTestReply>(CombatTestOp.Command,q,CombatTestOp.Reply);
    Check(replay.Accepted&&replay.WasReplay&&JsonSerializer.Serialize(host.Store.State,BusinessStore.Json)==committed,"second_triple_lethal_replay_no_mutation");
    Check(wire.Frames.All(f=>f.Payload.Length<=FrameCodec.MaxPayload),"all_real_tcp_payloads_bounded");
    File.WriteAllText(Path.Combine(output,"before.json"),JsonSerializer.Serialize(before,WireJson.Options));
    File.WriteAllText(Path.Combine(output,"reply.json"),JsonSerializer.Serialize(success,WireJson.Options));
    File.WriteAllText(Path.Combine(output,"command.json"),JsonSerializer.Serialize(q,WireJson.Options));
    File.WriteAllText(Path.Combine(output,"skills.json"),JsonSerializer.Serialize(rows,WireJson.Options));
    var sourceSkills=CombatTestCatalog.Definitions.Select(source=>BusinessServer.DecorateCombatTestSkill(host.Store.State,cid,CombatTestCatalog.View(source,1),CombatTestCombatRules.Load(null))).Select(s=>new{skillId=s.SkillId,level=s.Level,maximumExecutableLevel=s.Level,supported=s.Executable,passive=s.Type==3,executionKind=s.ExecutionKind,weaponRequirementMask=s.WeaponRequirement,sourceClientSkillId=s.SourceClientSkillId??0}).ToArray();
    File.WriteAllText(Path.Combine(output,"learned-execution.json"),JsonSerializer.Serialize(sourceSkills,WireJson.Options));
    File.WriteAllText(Path.Combine(output,"wire.json"),JsonSerializer.Serialize(new{maximumPayload=wire.Frames.Max(f=>f.Payload.Length),maximumFrame=wire.Frames.Max(f=>f.Payload.Length)+4,events=events.Length,targets=hits.Length},new JsonSerializerOptions{WriteIndented=true}));
    passed=true;
}
catch(Exception e){failure=e.GetType().Name+":"+e.Message;throw;}
finally{File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{schema="combat-test-area-wire-v1",passed,failure,checks},new JsonSerializerOptions{WriteIndented=true}));}

internal sealed class Wire:IDisposable
{
    private readonly TcpClient client;private readonly NetworkStream stream;
    internal List<Packet> Frames{get;}=[];
    private Wire(TcpClient client){this.client=client;stream=client.GetStream();}
    internal static async Task<Wire> Connect(int port){var tcp=new TcpClient();await tcp.ConnectAsync("127.0.0.1",port);return new(tcp);}
    internal async Task Send<T>(ushort op,T request) where T:Versioned
    {await Task.Delay(25);await FrameCodec.WriteJsonAsync(stream,op,request);}
    internal async Task<T> Ask<T>(ushort op,Versioned request,ushort reply) where T:Versioned
    {
        // Preserve runtime DTO, rather than serializing only Versioned properties.
        await Task.Delay(25);await FrameCodec.WriteAsync(stream,op,JsonSerializer.SerializeToUtf8Bytes(request,request.GetType(),WireJson.Options));
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while(true)
        {
            var packet=await FrameCodec.ReadAsync(stream,timeout.Token)??throw new IOException("tcp_closed");Frames.Add(packet);
            if(packet.Opcode==reply&&packet.Json<Versioned>().RequestId==request.RequestId)return packet.Json<T>();
        }
    }
    internal async Task<ActionResult> AskRawResult(ushort op,string json)
    {
        await Task.Delay(25);await FrameCodec.WriteAsync(stream,op,System.Text.Encoding.UTF8.GetBytes(json));
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while(true)
        {
            var packet=await FrameCodec.ReadAsync(stream,timeout.Token)??throw new IOException("tcp_closed");Frames.Add(packet);
            if(packet.Opcode==Op.Result&&packet.Json<ActionResult>().RequestOpcode==op)return packet.Json<ActionResult>();
        }
    }
    internal async Task ReadUntilClosed()
    {
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while(await FrameCodec.ReadAsync(stream,timeout.Token) is{} packet)Frames.Add(packet);
    }
    public void Dispose(){stream.Dispose();client.Dispose();}
}
