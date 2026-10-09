using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;

if(args.Length!=4)throw new ArgumentException("usage: FactionTravelHost ROOT MAPS PRIVATE_EARNED_CHECKPOINTS FRESH_REPORT");
await new TravelSuite(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]),Path.GetFullPath(args[2]),Path.GetFullPath(args[3])).Run();
internal sealed partial class TravelSuite(string root,string maps,string checkpoints,string report)
{
    private readonly string temporary=Path.Combine(Path.GetTempPath(),"faction-travel-"+Guid.NewGuid().ToString("N"));
    private AuthRequest auth=new();private int checks;private uint id;private byte[] input=[];private long now;
    private readonly List<string> scenarios=[];
    private readonly List<string> inputLabels=[];
    private bool quest283Registered;
    private void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("FAIL "+name);}
    private async Task Scenario(string name,Func<Task> action){await action();scenarios.Add(name);Console.WriteLine("PASS "+name);}
    private HostFixture New(string label,byte[]? bytes=null,long? time=null,bool enabled=true,bool quest283Enabled=false)=>new(root,maps,Path.Combine(temporary,label),bytes??input,auth,id,time??now,enabled,quest283Enabled:quest283Enabled);
    private static string Preserved(OnlineState s,uint id)
    {
        var p=s.AdventurePlayers[id];var a=s.Gameplay.Actors[id];
        return FactionTravelPolicy.Hash(new{p.CreatedUtc,p.PolicyId,p.PolicyVersion,p.PolicySha256,p.AppearanceId,p.Gender,p.Experience,p.Sect,p.Route,p.Hp,p.MaxHp,
            p.Inventory,p.Tasks,p.OrdinaryGrowth,p.OrdinaryCrafting,p.OrdinaryProgression,p.OrdinaryStorage,p.HeadgearUse,p.CityTour,p.StarterTraining,p.StarterTown,p.Quest283,
            p.NoviceHunting,p.CombatResources,a.Level,a.Potential,a.Economy,a.Skills,Active=s.ActiveSkills.GetValueOrDefault(id)});
    }
    private static async Task<FactionTravelState> State(Wire w,string operation="")=>
        (await w.Call(FactionTravelOp.StateRequest,new FactionTravelStateRequest{OperationId=operation})).Json<FactionTravelReply>().State!;
    private async Task<FactionTravelState> Ready(Wire w)
    {
        var s=await State(w);Check(s.Phase=="loading","new selection requires actual map load acknowledgment");
        var r=(await w.Call(FactionTravelOp.Ready,new FactionTravelReadyRequest{Generation=s.Generation,MapLoadToken=s.MapLoadToken,MapEpoch=s.MapEpoch,
            MovementSession=s.MovementSession,GsMap=s.GsMap,ClientMap=s.ClientMap,ProfileId=s.ProfileId,ProfileRevision=s.ProfileRevision,
            ProfileSemanticSha256=s.ProfileSemanticSha256,NavigationSha256=s.NavigationSha256})).Json<FactionTravelReply>();
        Check(r.Accepted&&r.State!.Phase=="ready","matching descriptor ready");return r.State!;
    }
    private async Task<FactionTravelCommitRequest> Open(Wire w,string key)
    {
        var s=await State(w);var menu=(await w.Call(FactionTravelOp.Open,new FactionTravelOpenRequest{NpcKey=key,Generation=s.Generation,
            ExpectedPlayerRevision=s.PlayerRevision,MovementSession=s.MovementSession})).Json<FactionTravelReply>();
        Check(menu.Accepted&&menu.State!.Menu is not null,"actual travel NPC menu "+key+":"+menu.Code);s=menu.State!;
        return new(){OperationId=Guid.NewGuid().ToString("N"),Action=s.Menu!.Action,Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,
            ExpectedPlayerRevision=s.PlayerRevision,MovementSession=s.MovementSession,MenuToken=s.Menu.Token};
    }
    private async Task<Wire> Resume(HostFixture f,string operation)
    {
        var w=await Wire.Connect(f.Host.Port);var authReply=(await w.Call(Op.AuthResume,new ResumeRequest{Token=f.Token})).Json<AuthResult>();
        Check(authReply.Success,"fresh physical connection uses existing in-memory ticket");
        Check((await w.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>().Success,"fresh selection safely retires old peer");
        var state=await State(w,operation);Check(state.QueriedOperationCommitted&&state.QueriedOperationId==operation,"lost ACK operation is discoverable without resubmit");return w;
    }
    internal async Task Run()
    {
        if(File.Exists(report))throw new InvalidOperationException("fresh_report_required");
        using(var credentials=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Directory.GetParent(checkpoints)!.FullName,"male/auth.json"))))
            auth=new(){Username=credentials.RootElement.GetProperty("username").GetString()!,Password=credentials.RootElement.GetProperty("password").GetString()!};
        Directory.CreateDirectory(temporary);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            foreach(string label in new[]{"earned282-level1","earned-level9","earned-level10"})
            {
                input=File.ReadAllBytes(Path.Combine(checkpoints,label+".json"));
                using var meta=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(checkpoints,label+"-manifest.json")));
                Check(Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant()==meta.RootElement.GetProperty("sha256").GetString(),"genuine earned input digest "+label);
                id=meta.RootElement.GetProperty("characterId").GetUInt32();now=meta.RootElement.GetProperty("unixMs").GetInt64();
                inputLabels.Add(label);
                string? focused=Environment.GetEnvironmentVariable("TRAVEL_V3_CASE");
                quest283Registered=focused=="xuanming-presence";
                if(focused is not null)
                {
                    if(focused=="controls")await Scenario("v3-204-basic-session-replies",SessionReplies);
                    else if(focused=="trusted")await Scenario("v3-defaultoff-old-trusted-wanted204",Trusted204);
                    else if(focused=="cold-position")await Scenario("v3-equal-revision-cold-position-relations",ColdRelations);
                    else if(focused=="xuanming-presence")await Scenario("xuanming-presence-roundtrip",()=>Happy(label,quest283Enabled:true));
                    else if(focused=="post-publication-expiry")await Scenario("v4-post-publication-expiry-retires-old-peer",PostPublicationExpiry);
                    else throw new ArgumentException("unknown focused case");
                    break;
                }
                await Scenario(label+"-actual-tcp-roundtrip-cold",()=>Happy(label));
                if(label=="earned282-level1")
                {
                    await Scenario("feature-off-old-map-contract",Disabled);
                    await Scenario("v3-204-basic-session-replies",SessionReplies);
                    await Scenario("v3-defaultoff-old-trusted-wanted204",Trusted204);
                    await Scenario("v3-equal-revision-cold-position-relations",ColdRelations);
                    await Scenario("v3-membership-and-live-fence-boundaries",LiveFences);
                    await Scenario("v3-byte-and-revision-boundaries",ByteAndRevisionCapacity);
                    await Scenario("v4-post-publication-expiry-retires-old-peer",PostPublicationExpiry);
                    await Scenario("actual-new-female-character-roundtrip",Female);
                    await Scenario("ready-menu-owner-replay-negative-boundaries",NegativeRequests);
                    await Scenario("queued-old-frame-and-cache-travel-terminal",Queued);
                    await Scenario("bounded-real-32-roundtrips-reserve-final-return",Capacity);
                    await Scenario("real-gs35-gs36-retained-prefix-roundtrip",Learned);
                    await Scenario("departure-before-replace-rollback",()=>Fault(false,false));
                    await Scenario("departure-after-replace-cold-required",()=>Fault(true,false));
                    await Scenario("value-equal-clone-before-replace-rejected",()=>Fault(false,true));
                    await Scenario("value-equal-clone-after-replace-cold-required",()=>Fault(true,true));
                    await Scenario("return-before-replace-rollback",()=>Fault(false,false,true));
                    await Scenario("return-after-replace-cold-required",()=>Fault(true,false,true));
                    await Scenario("return-value-equal-clone-before-replace",()=>Fault(false,true,true));
                    await Scenario("return-value-equal-clone-after-replace",()=>Fault(true,true,true));
                }
            }
            File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,checks,scenarios,
                inputs=new{checkpointLabels=inputLabels.ToArray(),provenance="private actual TCP-earned inputs verified against their manifests; source35/36 learning only if listed in scenarios"},
                focusedCase=Environment.GetEnvironmentVariable("TRAVEL_V3_CASE"),
                movement="real wire Move; production movement Tick under host gate with monotonic test clock, real navigation and saves; no coordinate setter",
                mapRule="original guide GS204/(1501,3328)/FightState1; published NEW coordinate profile; NEW return to exact departure Q16/fight state",
                originalGsExecuted=false,quest283Registered,guiTested=false},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine("PASS FactionTravelHost "+checks+" checks");
        }
        finally{Directory.Delete(temporary,true);}
    }
    private async Task Happy(string label,byte[]? source=null,long? time=null,bool quest283Enabled=false)
    {
        byte[] returned;long finalTime;string preserved;
        await using(var f=New(label,source,time,quest283Enabled:quest283Enabled))
        {
            await f.Host.StartAsync();await using var old=await f.Login();
            var initial=await State(old);Check(initial.GsMap==100&&initial.ClientMap==10025&&!initial.Away,"initial exact source map");
            Check(!(await old.Call(AdventureMovementOp.Move,new EmptyRequest())).Json<ActionResult>().Success,"loading blocks malformed movement before mutation");
            await Ready(old);await f.WalkNpc(old,FactionTravelContract.Guide);
            var origin=f.Host.Store.State.AdventurePlayers[id].Position;int fight=f.Host.Store.State.Gameplay.Actors[id].Travel!.FightState;
            preserved=Preserved(f.Host.Store.State,id);var depart=await Open(old,FactionTravelContract.Guide);
            var reply=(await old.Call(FactionTravelOp.Commit,depart)).Json<FactionTravelReply>();
            Check(reply.Accepted&&reply.Saved&&reply.State is{GsMap:204,ClientMap:10007,Phase:"reconnect",RecoveryReturnAllowed:false},"atomic departure reconnect descriptor:"+reply.Code);
            Check(!f.Host.UnpublishedRecoveryRequired,"healthy travel does not latch host fatal");
            Check(Preserved(f.Host.Store.State,id)==preserved,"departure preserves all earned/skill/inventory fields");
            var terminal=(await old.Call(BusinessOp.StateRequest,new EmptyRequest())).Json<ActionResult>();Check(!terminal.Success&&terminal.Error=="reconnect_required","old peer has no current actor read");
            await using var away=await Resume(f,depart.OperationId);
            var loading=await State(away);Check(loading.RecoveryReturnAllowed&&loading.Away&&loading.Phase=="loading","fresh away selection supports explicit load-failure return");
            await Ready(away);await CheckXuanmingWorld(away,"arrival_far");await f.WalkNpc(away,FactionTravelContract.XuanCi);
            var world=(await away.Call(AdventureOp.WorldRequest,new EmptyRequest())).Json<AdventureWorldState>();
            Check(world.Npcs.Count==3&&world.Npcs.Single(n=>n.Key==FactionTravelContract.XuanCi).InteractionImplemented==quest283Enabled,"real Xuanci contact has exact283 enabled flag");
            Check(world.Npcs.Single(n=>n.Key==FactionTravelContract.XuanCi).CanContact,"actual nav arrival touches Xuanci");
            Check(!(await away.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActionResult>().Success,"Shaolin capability does not publish Quanzhou targets");
            await CheckXuanmingNearAndDenied(f,away,quest283Enabled);
            await f.WalkNpc(away,FactionTravelContract.JingYuan);var back=await Open(away,FactionTravelContract.JingYuan);
            var returnedReply=(await away.Call(FactionTravelOp.Commit,back)).Json<FactionTravelReply>();Check(returnedReply.Accepted,"actual JingYuan NEW return commits:"+returnedReply.Code);
            await using var home=await Resume(f,back.OperationId);await Ready(home);
            Check(f.Host.Store.State.AdventurePlayers[id].Position==origin&&f.Host.Store.State.Gameplay.Actors[id].Travel!.FightState==fight,"exact departure Q16/fight restored");
            Check(Preserved(f.Host.Store.State,id)==preserved,"both legs preserve all earned and learned history");
            var oldOperation=await State(home,depart.OperationId);Check(oldOperation.GsMap==100&&oldOperation.QueriedOperationCommitted&&oldOperation.QueriedOperationAction==FactionTravelContract.Depart,"old departure query reports receipt with current home map");
            var missing=await State(home,Guid.NewGuid().ToString("N"));Check(!missing.QueriedOperationCommitted&&missing.GsMap==100,"missing operation does not manufacture receipt");
            Check(f.Host.Store.State.AdventurePlayers[id].FactionTravel!.Receipts.Count==2,"exactly two durable operations");
            returned=f.Disk;finalTime=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
        }
        await using var cold=New(label+"-cold",returned,finalTime);await cold.Host.StartAsync();await using var login=await cold.Login();await Ready(login);
        Check(Preserved(cold.Host.Store.State,id)==preserved,"actual cold Host preserves old task/growth/skills");
    }
    private async Task Disabled()
    {
        await using var f=New("disabled",enabled:false);await f.Host.StartAsync();await using var w=await f.Login();var state=await State(w);
        Check(!state.Enabled&&state.Phase=="disabled"&&state.GsMap==100&&state.MovementSession.Length==32&&state.MapLoadToken=="","feature off complete disabled descriptor");
        Check((await w.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Opcode==OrdinaryGrowthOp.Reply,"old ordinary protocol stays available");
    }
    private async Task Learned()
    {
        byte[] learned;long learnedAt;
        await using(var f=New("learned"))
        {
            await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,"martial-teacher");
            foreach(int skill in new[]{35,36})
            {
                var state=(await w.Call(OrdinaryCombatOp.StateRequest,new EmptyRequest())).Json<OrdinaryCombatState>();
                var open=(await w.Call(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=skill==35?null:skill,Generation=state.Generation,MovementSession=state.MovementSession,PositionRevision=state.PositionRevision})).Json<OrdinaryCombatReply>();
                Check(open.Accepted,"actual lesson menu "+skill+":"+open.Code);var s=open.State!;
                var result=(await w.Call(OrdinaryCombatOp.Learn,new OrdinaryCombatLearnRequest{LessonSkillId=skill==35?null:skill,Generation=s.Generation,MovementSession=s.MovementSession,
                    PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision})).Json<OrdinaryCombatReply>();
                Check(result.Accepted&&result.Saved,"actual earned lesson "+skill+":"+result.Code);
            }
            var combat=(await w.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();await f.Walk(w,combat.Target!.Position);
            combat=(await w.Call(ActiveSkillOp.StateRequest,new EmptyRequest())).Json<ActiveSkillState>();var target=combat.Target!;
            var cast=(await w.Call(ActiveSkillOp.Cast,new ActiveSkillCastRequest{CasterGeneration=combat.Generation,CastSequence=combat.NextCastSequence,ExpectedRevision=combat.Revision,
                SkillId=36,SkillLevel=1,TargetId=target.EntityId,TargetGeneration=target.Generation,TargetRevision=target.Revision,MovementSession=combat.MovementSession,PositionRevision=combat.PositionRevision})).Json<ActiveSkillReply>();
            Check(cast.Accepted&&cast.Saved,"real learned36 cast before travel");
            var pending=await State(w);var blocked=(await w.Call(FactionTravelOp.Open,new FactionTravelOpenRequest{NpcKey=FactionTravelContract.Guide,Generation=pending.Generation,
                ExpectedPlayerRevision=pending.PlayerRevision,MovementSession=pending.MovementSession})).Json<FactionTravelReply>();
            Check(!blocked.Accepted&&blocked.Code=="busy","pending real cast prevents departure without cancellation");
            for(int n=0;n<8&&!f.Host.ActiveSkills!.TravelIdle(id);n++){f.Clock.Advance(1000);await Task.Delay(220);}
            Check(f.Host.ActiveSkills!.TravelIdle(id),"real cast and fetter scheduler settles before departure");
            learned=f.Disk;learnedAt=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
        }
        await Happy("gs35-gs36",learned,learnedAt);
    }
    private async Task Fault(bool after,bool clone,bool returnLeg=false)
    {
        var f=New("fault-"+after+clone+returnLeg);await f.Host.StartAsync();byte[]? durable=null;
        Wire active=await f.Login();
        try
        {
            await Ready(active);await f.WalkNpc(active,FactionTravelContract.Guide);var request=await Open(active,FactionTravelContract.Guide);
            if(returnLeg)
            {
                Check((await active.Call(FactionTravelOp.Commit,request)).Json<FactionTravelReply>().Accepted,"return fault preparation real departure");
                var resumed=await Resume(f,request.OperationId);await active.DisposeAsync();active=resumed;
                var away=await State(active);request=new(){OperationId=Guid.NewGuid().ToString("N"),Action=FactionTravelContract.Return,Generation=away.Generation,
                    ExpectedActorRevision=away.ActorRevision,ExpectedPlayerRevision=away.PlayerRevision,MovementSession=away.MovementSession,MenuToken=away.MapLoadToken};
            }
            var w=active;var before=f.Disk;
            await f.Gate(w,()=>
            {
                void Fail(){if(clone){var state=f.Host.Store.State;state.AdventurePlayers[id]=JsonSerializer.Deserialize<StoredAdventurePlayer>(JsonSerializer.Serialize(state.AdventurePlayers[id],BusinessStore.Json),BusinessStore.Json)!;}else throw new IOException("injected_travel_replace_boundary");}
                if(after)f.Host.Store.AfterWholeTransitionReplace=Fail;else f.Host.Store.BeforeReplace=Fail;
            });
            var packet=await w.Call(FactionTravelOp.Commit,request);
            Check(after==f.Host.UnpublishedRecoveryRequired,"exact fault stage global gate");
            Check(after?!before.SequenceEqual(f.Disk):before.SequenceEqual(f.Disk),"exact before/after disk replacement distinction");
            if(after){Check(packet.Opcode==Op.Result&&packet.Json<ActionResult>().Error=="business_cold_reload_required","postreplace only actor-free cold error");durable=f.Disk;}
            else Check(!packet.Json<FactionTravelReply>().Accepted,"pre-replace definite rejection");
            f.Host.Store.BeforeReplace=null;f.Host.Store.AfterWholeTransitionReplace=null;
        }
        finally{await active.DisposeAsync();}
        if(after)
        {
            bool coldRequired=false;try{await f.DisposeAsync();}catch(Exception e)when(e is InvalidOperationException or AggregateException){coldRequired=e.ToString().Contains("ordinary_unpublished_snapshot_shutdown");}
            Check(coldRequired,"fault shutdown preserves durable travel");
            await using var cold=New("fault-cold-"+clone+returnLeg,durable,f.Clock.GetUtcNow().ToUnixTimeMilliseconds(),enabled:false);await cold.Host.StartAsync();await using var w=await cold.Login();
            var s=await State(w);
            if(returnLeg){Check(!s.Away&&!s.Enabled&&s.GsMap==100&&s.Phase=="disabled","cold after failed return publication owns durable home state");return;}
            Check(s.Away&&s.RecoveryReturnAllowed&&s.Enabled,"cold away history allows return even when new departures disabled");
            var recovery=(await w.Call(FactionTravelOp.Commit,new FactionTravelCommitRequest{OperationId=Guid.NewGuid().ToString("N"),Action=FactionTravelContract.Return,
                Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,MovementSession=s.MovementSession,MenuToken=s.MapLoadToken})).Json<FactionTravelReply>();
            Check(recovery.Accepted&&recovery.State!.GsMap==100,"explicit loading recovery returns exact source without fake NPC contact");
        }
        else await f.DisposeAsync();
    }
}
