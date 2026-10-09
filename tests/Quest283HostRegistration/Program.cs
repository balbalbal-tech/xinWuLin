using System.Collections;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;
if(args.Length is <4 or >5)throw new ArgumentException("ROOT MAPS PRIVATE_CHECKPOINTS FRESH_REPORT [PRIVATE_COMPLETED_AWAY]");
await new CompatSuite(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]),Path.GetFullPath(args[2]),Path.GetFullPath(args[3]),args.Length>=5?Path.GetFullPath(args[4]):null).Run();
internal sealed partial class CompatSuite(string root,string maps,string checkpoints,string report,string? oldAway)
{
    private readonly string temporary=Path.Combine(Path.GetTempPath(),"quest283-compat-"+Guid.NewGuid().ToString("N"));
    private readonly string sharedExport=Path.Combine(Path.GetTempPath(),"quest283-compat-shared-"+Guid.NewGuid().ToString("N"));
    private readonly Dictionary<string,byte[]> earnedStates=[];
    private AuthRequest auth=new();private uint id;private byte[] input=[];private long now;private int checks;private readonly List<string> scenarios=[];
    private void Check(bool condition,string label){checks++;if(!condition)throw new InvalidOperationException("FAIL "+label);}
    private async Task Case(string label,Func<Task> work){await work();scenarios.Add(label);Console.WriteLine("PASS "+label);}
    private HostFixture New(string label,byte[]? data=null,long? at=null){var f=new HostFixture(root,maps,Path.Combine(temporary,label),data??input,auth,id,at??now);f.Clock.BeforeUtcRead=null;return f;}
    private static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json))).ToLowerInvariant();
    private void Load(string label)
    {
        input=File.ReadAllBytes(Path.Combine(checkpoints,label+".json"));using var meta=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(checkpoints,label+"-manifest.json")));
        Check(Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant()==meta.RootElement.GetProperty("sha256").GetString(),"genuine fixture digest "+label);
        id=meta.RootElement.GetProperty("characterId").GetUInt32();now=meta.RootElement.GetProperty("unixMs").GetInt64();
    }
    internal async Task Run()
    {
        if(File.Exists(report))throw new InvalidOperationException("fresh_report_required");Directory.CreateDirectory(temporary);
        if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        using(var a=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Directory.GetParent(checkpoints)!.FullName,"male/auth.json"))))auth=new(){Username=a.RootElement.GetProperty("username").GetString()!,Password=a.RootElement.GetProperty("password").GetString()!};
        try
        {
            Load("earned282-level1");
            if(Environment.GetEnvironmentVariable("QUEST283_HOST_FOCUSED")=="post-publication-owner")
            {
                await Case("post-publication-owner-queued-retirement",PostPublicationOwner);
                File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,checks,scenarios}));Console.WriteLine("PASS Quest283HostOwner "+checks+" checks");return;
            }
            if(Environment.GetEnvironmentVariable("QUEST283_HOST_FOCUSED")=="writer-revocation")
            {
                await Case("queued-publication-third-socket-ticket-revocation",QueuedPublicationTicketRevocation);
                File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,checks,scenarios}));Console.WriteLine("PASS Quest283HostRevocation "+checks+" checks");return;
            }
            if(Environment.GetEnvironmentVariable("QUEST283_HOST_FOCUSED")=="other-menu")
            {
                await Case("new-and-cached-other-menu-retire-quest",OtherMenuRetirement);
                File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,checks,scenarios}));Console.WriteLine("PASS Quest283HostMenu "+checks+" checks");return;
            }
            if(Environment.GetEnvironmentVariable("QUEST283_HOST_FOCUSED") is "map-menu" or "writer-expiry")
            {
                await Case("focused-v3",Environment.GetEnvironmentVariable("QUEST283_HOST_FOCUSED")=="map-menu"?MapGateMenuRetirement:QueuedPublicationExpiry);
                File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,checks,scenarios}));Console.WriteLine("PASS Quest283HostV3 "+checks+" checks");return;
            }
            foreach(var order in new[]{new[]{"A","F","35","36"},new[]{"A","35","F","36"},new[]{"A","35","36","F"},new[]{"35","A","F","36"},new[]{"35","A","36","F"},new[]{"35","36","A","F"}})
                await Case("actual-learning-and-quest-order-"+string.Join('-',order),()=>Sequence(order));
            foreach(string label in new[]{"earned-level9","earned-level10"}){Load(label);await Case(label+"-actual-shaolin-atomic-return",()=>Sequence(["A","F"]));}
            Load("earned282-level1");
            await ExtraCases();
            File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,checks,scenarios,hostQuestRegistered=true,questCalls="actual2450-2454 TCP; production Host owner, Ready and real navigation contact",movement="real TCP plus production Tick under monotonic test clock; no coordinate setter",source="genuine earned282 input and actual ordinary35/36 learning; no fabricated growth/skill/quest history"},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine("PASS Quest283HostRegistration "+checks+" checks");
            Console.WriteLine("PRIVATE_AWAY_EXPORT "+sharedExport);
        }
        finally{Directory.Delete(temporary,true);}
    }
    private partial Task ExtraCases();
    private static async Task<FactionTravelState> State(Wire w,string operation="")=>(await w.Call(FactionTravelOp.StateRequest,new FactionTravelStateRequest{OperationId=operation})).Json<FactionTravelReply>().State!;
    private async Task Ready(Wire w)
    {
        var s=await State(w);var r=(await w.Call(FactionTravelOp.Ready,new FactionTravelReadyRequest{Generation=s.Generation,MapLoadToken=s.MapLoadToken,MapEpoch=s.MapEpoch,MovementSession=s.MovementSession,
            GsMap=s.GsMap,ClientMap=s.ClientMap,ProfileId=s.ProfileId,ProfileRevision=s.ProfileRevision,ProfileSemanticSha256=s.ProfileSemanticSha256,NavigationSha256=s.NavigationSha256})).Json<FactionTravelReply>();
        Check(r.Accepted&&r.Saved&&r.State?.Phase=="ready","actual Ready");
    }
    private async Task<Wire> Travel(HostFixture f,Wire w,bool depart)
    {
        string key=depart?FactionTravelContract.Guide:FactionTravelContract.JingYuan;await f.WalkNpc(w,key);var s=await State(w);
        var menu=(await w.Call(FactionTravelOp.Open,new FactionTravelOpenRequest{NpcKey=key,Generation=s.Generation,ExpectedPlayerRevision=s.PlayerRevision,MovementSession=s.MovementSession})).Json<FactionTravelReply>();
        Check(menu.Accepted,"real travel menu "+key+":"+menu.Code);s=menu.State!;string op=Guid.NewGuid().ToString("N");
        var moved=(await w.Call(FactionTravelOp.Commit,new FactionTravelCommitRequest{OperationId=op,Action=s.Menu!.Action,Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,MovementSession=s.MovementSession,MenuToken=s.Menu.Token})).Json<FactionTravelReply>();
        Check(moved.Accepted&&moved.Saved,"real durable travel "+key+":"+moved.Code);
        await w.DisposeAsync();var next=await Wire.Connect(f.Host.Port);Check((await next.Call(Op.AuthResume,new ResumeRequest{Token=f.Token})).Json<AuthResult>().Success,"actual resume");
        Check((await next.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>().Success,"actual reselect");await Ready(next);
        Check((await State(next,op)).QueriedOperationCommitted,"travel receipt discoverable");return next;
    }
    private async Task Learn(HostFixture f,Wire w,int skill,bool expectChanged=true)
    {
        await f.WalkNpc(w,"martial-teacher");var s=(await w.Call(OrdinaryCombatOp.StateRequest,new EmptyRequest())).Json<OrdinaryCombatState>();
        var menu=(await w.Call(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=skill==35?null:skill,Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision})).Json<OrdinaryCombatReply>();
        Check(menu.Accepted,"real learning menu "+skill+":"+menu.Code);s=menu.State!;
        var learned=(await w.Call(OrdinaryCombatOp.Learn,new OrdinaryCombatLearnRequest{LessonSkillId=skill==35?null:skill,Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision})).Json<OrdinaryCombatReply>();
        Check(learned.Accepted&&learned.Saved,"real learned "+skill+":"+learned.Code);
        if(f.Host.Store.State.AdventurePlayers[id].Quest283 is not null)
        {
            var current=await QuestState(w);var story=(await w.Call(StarterStoryOp.StateRequest,new EmptyRequest())).Json<StarterStoryReply>();
            Check(story.State is{} view&&Quest283StoryRules.Valid(view)&&Quest283StoryRules.Matches(view.Quest283!,current),"after learning current old-story bridge and independent283 agree");
            if(expectChanged)Check(w.Observed.Any(packet=>packet.Opcode==Quest283Op.Changed&&packet.Json<Quest283Changed>().State.PlayerRevision==current.PlayerRevision),"learning emitted same-revision283 Changed");
        }
    }
    private static object Field(object value,string name)=>value.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(value)!;
    private static bool OtherSourcesSaved(HostFixture f)=>(bool)typeof(BusinessServer).GetMethod("TravelSourcesSaved",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(f.Host,null)!;
    private readonly Dictionary<string,Quest283CommitRequest> questIntents=[];
    private async Task<Quest283State> QuestState(Wire w)
    {
        var r=(await w.Call(Quest283Op.StateRequest,new Quest283StateRequest())).Json<Quest283Reply>();
        Check(r.Accepted&&r.State is not null,"real quest State "+r.Code);return r.State!;
    }
    private async Task<(Quest283Result Result,Quest283Request Request)> Quest(HostFixture f,Wire w,Quest283Action action,Quest283Request? request=null)
    {
        var p=f.Host.Store.State.AdventurePlayers[id];var actor=f.Host.Store.State.Gameplay.Actors[id];long beforeRevision=p.Revision,beforeActor=actor.Revision;
        string skills=Hash(f.Host.Store.State.ActiveSkills),growth=Hash(p.OrdinaryGrowth),travel=Hash(p.FactionTravel);
        Quest283CommitRequest intent;
        if(request is not null)intent=questIntents[request.RequestId];
        else
        {
            var state=await QuestState(w);string npc=action==Quest283Action.Accept?Quest283Contract.Yesou:Quest283Contract.XuanCi;
            var opened=(await w.Call(Quest283Op.Open,new Quest283OpenRequest{NpcKey=npc,Generation=state.Generation,ExpectedActorRevision=state.ActorRevision,
                ExpectedPlayerRevision=state.PlayerRevision,ExpectedPositionRevision=state.PositionRevision,MovementSession=state.MovementSession,MapEpoch=state.MapEpoch})).Json<Quest283Reply>();
            Check(opened.Accepted&&opened.State?.Menu is not null,"actual283 Open "+npc+":"+opened.Code);state=opened.State!;
            intent=new(){OperationId=Guid.NewGuid().ToString("N"),Action=action==Quest283Action.Accept?Quest283Contract.Accept:Quest283Contract.Finish,MenuToken=state.Menu!.Token,
                Generation=state.Generation,ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision,ExpectedPositionRevision=state.PositionRevision,
                MovementSession=state.MovementSession,MapEpoch=state.MapEpoch};questIntents[intent.OperationId]=intent;
        }
        var reply=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();
        Check(reply.OperationId==intent.OperationId&&reply.State is not null,"commit operation echoed with current state");
        var used=new Quest283Request(intent.OperationId,intent.Generation,intent.ExpectedActorRevision,intent.ExpectedPlayerRevision){HostIntentSha256=Quest283HostSource.IntentHash(intent)};
        Check(Hash(f.Host.Store.State.ActiveSkills)==skills&&Hash(p.OrdinaryGrowth)==growth&&Hash(p.FactionTravel)==travel,"wire quest retains all skill/growth/travel bytes");
        if(reply.Accepted&&!reply.WasReplay)Check(p.Revision==beforeRevision+1&&actor.Revision==beforeActor+1,"wire quest one actor/player revision");
        return(new(reply.Accepted,reply.Saved,reply.Code,reply.WasReplay),used);
    }
    private async Task Sequence(string[] order)
    {
        byte[] cold;long at;await using(var f=New("order-"+string.Join('-',order)))
        {
            await f.Host.StartAsync();Wire w=await f.Login();
            try
            {
                await Ready(w);Quest283Request? finish=null;
                foreach(string step in order)
                {
                    if(step is "35" or "36")
                    {if(f.Host.Store.State.AdventurePlayers[id].Position.Map==204)w=await Travel(f,w,false);await Learn(f,w,int.Parse(step));}
                    else
                    {
                        if(step=="F"){w=await Travel(f,w,true);await f.WalkNpc(w,FactionTravelContract.XuanCi);}
                        else await f.WalkNpc(w,"yesou");
                        earnedStates[string.Join('-',order)+"/Before"+step]=f.Disk;
                        var q=await Quest(f,w,step=="A"?Quest283Action.Accept:Quest283Action.Finish);
                        Check(q.Result.Accepted&&q.Result.Saved,"actual-map wire quest "+step+":"+q.Result.Code);if(step=="F")finish=q.Request;
                        BusinessStore.Validate(f.Host.Store.State);
                    }
                    earnedStates[string.Join('-',order)+"/"+step]=f.Disk;
                    if(step=="F"&&order.Length==4&&(order[0]=="A"&&order[1]=="F"||order[0]=="35"&&order[1]=="36"))
                    {
                        Directory.CreateDirectory(sharedExport);if(!OperatingSystem.IsWindows())File.SetUnixFileMode(sharedExport,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
                        string name="after-F-"+string.Join('-',order),file=Path.Combine(sharedExport,name+".json");byte[] bytes=f.Disk;File.WriteAllBytes(file,bytes);
                        string meta=Path.Combine(sharedExport,name+"-manifest.json");File.WriteAllText(meta,JsonSerializer.Serialize(new{sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),characterId=id,unixMs=f.Clock.GetUtcNow().ToUnixTimeMilliseconds(),baseline="d922f310b4164b2a8e97ba84bfe9db4936822ae1",source="genuine earned282 + actual TCP guide/204 Ready/Xuanci navigation + real2452 Host transaction; exact committed bytes still Away"}));
                        if(!OperatingSystem.IsWindows()){File.SetUnixFileMode(file,UnixFileMode.UserRead|UnixFileMode.UserWrite);File.SetUnixFileMode(meta,UnixFileMode.UserRead|UnixFileMode.UserWrite);}
                    }
                }
                if(f.Host.Store.State.AdventurePlayers[id].Position.Map==204)w=await Travel(f,w,false);
                var replay=await Quest(f,w,Quest283Action.Finish,finish);Check(replay.Result.Accepted&&replay.Result.WasReplay,"finish replay after genuine return never rewards twice");
                var p=f.Host.Store.State.AdventurePlayers[id];Check(p.Sect==1&&p.Route==0&&f.Host.Store.State.Gameplay.Actors[id].Travel!.FightState==0,"faction completion and original return fight preserved");
                cold=f.Disk;at=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
            }
            finally{await w.DisposeAsync();}
        }
        await using var restarted=New("cold-"+string.Join('-',order),cold,at);await restarted.Host.StartAsync();await using var login=await restarted.Login();await Ready(login);
        Check(restarted.Host.Store.State.AdventurePlayers[id].Quest283?.Completion is not null,"actual cold store retains complete quest and skills");
    }
}
