using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;

if(args.Length!=4)throw new ArgumentException("usage: HostUnpublishedRecovery ROOT MAPS_PAK PRIVATE_CHECKPOINTS FRESH_REPORT");
await new RecoverySuite(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]),Path.GetFullPath(args[2]),Path.GetFullPath(args[3])).Run();

internal sealed partial class RecoverySuite(string root,string maps,string checkpoints,string report)
{
    private readonly string temporary=Path.Combine(Path.GetTempPath(),"host-unpublished-tests-"+Guid.NewGuid().ToString("N"));
    private byte[] input=[];private AuthRequest auth=new();private uint id;private long now;private int checks;
    private readonly List<string> scenarios=[];
    private void Check(bool condition,string label){checks++;if(!condition)throw new InvalidOperationException("FAIL "+label);}
    private HostFixture New(string label,byte[]? bytes=null,long? time=null)=>new(root,maps,Path.Combine(temporary,label),bytes??input,auth,id,time??now);
    private async Task Scenario(string label,Func<Task> action){await action();scenarios.Add(label);Console.WriteLine("PASS "+label);}
    internal async Task Run()
    {
        if(File.Exists(report))throw new InvalidOperationException("fresh_report_required");
        using(var done=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Directory.GetParent(checkpoints)!.FullName,"male/fixture.json"))))
            Check(done.RootElement.GetProperty("ready").GetProperty("coldLoginVerified").GetBoolean()&&done.RootElement.GetProperty("ready").GetProperty("hostDisposed").GetBoolean(),"actual full earned journey completed");
        input=File.ReadAllBytes(Path.Combine(checkpoints,"earned282-level1.json"));
        using(var manifest=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(checkpoints,"earned282-level1-manifest.json"))))
        {Check(Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant()==manifest.RootElement.GetProperty("sha256").GetString(),"exact earned282 input digest");id=manifest.RootElement.GetProperty("characterId").GetUInt32();now=manifest.RootElement.GetProperty("unixMs").GetInt64();}
        using(var credentials=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Directory.GetParent(checkpoints)!.FullName,"male/auth.json"))))
            auth=new(){Username=credentials.RootElement.GetProperty("username").GetString()!,Password=credentials.RootElement.GetProperty("password").GetString()!};
        Directory.CreateDirectory(temporary);if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        try
        {
            string? focused=Environment.GetEnvironmentVariable("HOST_RECOVERY_FOCUSED_CASE");
            if(focused=="after-check")await Scenario("queued-after-optimistic-check-before-send-fault-suppressed",()=>Queued(true));
            else if(focused=="retained-retry")await Scenario("actual-gs35-gs36-normal-pre-and-post-replace",Lessons);
            else
            {
            await Scenario("whole-after-replace-reads-cache-mutations-safe-exit-cold",()=>Fault(false));
            await Scenario("second-after-replace-reads-cache-mutations-safe-exit-cold",()=>Fault(true));
            await Scenario("queued-pre-fault-state-frame-suppressed",()=>Queued(false));
            await Scenario("queued-after-optimistic-check-before-send-fault-suppressed",()=>Queued(true));
            await Scenario("ordinary-dirty-timer-retry-and-cached-denial-remain-live",OrdinaryDirty);
            await Scenario("actual-gs35-gs36-normal-pre-and-post-replace",Lessons);
            }
            File.WriteAllText(report,JsonSerializer.Serialize(new{passed=true,focusedCase=focused,checks,scenarios,
                input="exact verified private TCP-earned male282 L1 checkpoint; positive learning and growth use real transport/contact",
                genericFaults="explicit test-only prospective EXP/revision snapshot used solely to prove shared durable-state recovery boundaries",
                recovery="sticky host-lifetime gate; only minimal Ping, connection-only Logout/CharacterLeave; actual cold load required",
                queue="paused before socket write then faulted; already-written or in-flight network bytes cannot be recalled",
                path="frozen candidate compiled; feature disabled in TCP scenarios; global recovery takes precedence over local path reset",
                originalGsExecuted=false,quest283Registered=false},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine("PASS HostUnpublishedRecovery "+checks+" checks");
        }
        finally{Directory.Delete(temporary,true);}
    }
    private void Inject(HostFixture f,bool second)
    {
        var store=f.Host.Store;var proposal=JsonSerializer.Deserialize<OnlineState>(f.Live,BusinessStore.Json)!;
        // Explicit fault arrangement, not an earned reward fixture.
        proposal.AdventurePlayers[id].Experience+=10;proposal.AdventurePlayers[id].Revision++;proposal.Gameplay.Actors[id].Revision++;
        BusinessStore.Validate(proposal);string before=PreparedWholeTransition.Fingerprint(store.State);
        bool threw=false;
        try
        {
            if(second){store.AfterSecondLessonReplace=()=>throw new IOException("injected_after_second_replace");store.CommitSecondCombatLesson(proposal,()=>throw new InvalidOperationException("unexpected_publish"),()=>{});}
            else{store.AfterWholeTransitionReplace=()=>throw new IOException("injected_after_whole_replace");store.WritePreparedWholeTransition(proposal,before);}
        }
        catch(IOException){threw=true;}
        finally{store.AfterSecondLessonReplace=null;store.AfterWholeTransitionReplace=null;}
        Check(threw&&(second?store.SecondLessonUnpublished:store.WholeTransitionUnpublished),"actual replace fault marker retained");
    }
    private void ColdError(Packet packet,string label)
    {Check(packet.Opcode==Op.Result,label+" generic result");var result=packet.Json<ActionResult>();Check(!result.Success&&result.Error=="business_cold_reload_required",label+" requires cold reload");using var j=JsonDocument.Parse(packet.Payload);Check(!j.RootElement.TryGetProperty("state",out _)&&!j.RootElement.TryGetProperty("characters",out _),label+" no actor snapshot");}
    private async Task Fault(bool second)
    {
        var f=New(second?"second":"whole");await f.Host.StartAsync();byte[] after;string old;
        await using(var wire=await f.Login())
        {
            var cached=new EmptyRequest{RequestId="cached-before-fault"};Check((await wire.Call(BusinessOp.StateRequest,cached)).Opcode==BusinessOp.State,"baseline state cached");
            old=f.Live;byte[] before=f.Disk;long suppressed=f.Host.RecoverySuppressedTicks;
            await f.Gate(wire,()=>Inject(f,second));after=f.Disk;
            Check(f.Host.UnpublishedRecoveryRequired&&old==f.Live&&!before.SequenceEqual(after),"new disk old memory and sticky host");
            ColdError(await wire.Call(BusinessOp.StateRequest,cached),"cached read blocked");
            foreach(ushort op in new[]{AdventureOp.WorldRequest,AdventureMovementOp.StateRequest,OrdinaryGrowthOp.StateRequest,OrdinaryCombatOp.StateRequest,
                ActiveSkillOp.StateRequest,OrdinaryStorageOp.Open,StarterStoryOp.StateRequest,Op.CharacterList,Op.CharacterSelect,Op.AuthRegister,Op.AuthLogin,
                OrdinaryGrowthOp.Upgrade,OrdinaryCombatOp.Learn,StarterStoryOp.Accept,PathMovementOp.Negotiate})
                ColdError(await wire.Call(op,new EmptyRequest()),"opcode "+op);
            await f.Gate(wire,()=>Check(f.Host.SetPositionFromServer(id,100,1,1).Code=="business_cold_reload_required","trusted movement rejects before actor access"));
            await Task.Delay(260);Check(f.Host.RecoverySuppressedTicks>suppressed,"scheduler paused observable ticks");
            Check(f.Live==old&&f.Disk.SequenceEqual(after),"all rejected traffic and scheduler leave both sides untouched");
            await using(var newcomer=await Wire.Connect(f.Host.Port))ColdError(await newcomer.Call(Op.AuthLogin,auth),"new peer authentication denied");
            Check((await wire.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"safe connection leave");
            Check((await wire.Call(Op.Logout,new EmptyRequest())).Json<ActionResult>().Success,"safe connection logout");
            Check((await wire.Call(Op.Ping,new EmptyRequest())).Opcode==Op.Pong,"safe ping after logout");
        }
        await FaultDispose(f);Check(f.Live==old&&f.Disk.SequenceEqual(after),"disconnect and shutdown do not rewrite old memory");
        await using(var cold=New((second?"second":"whole")+"-cold",after))
        {await cold.Host.StartAsync();await using var w=await cold.Login();Check(!cold.Host.UnpublishedRecoveryRequired,"fresh cold host recovers");Check(cold.Host.Store.State.AdventurePlayers[id].Experience==JsonSerializer.Deserialize<OnlineState>(old,BusinessStore.Json)!.AdventurePlayers[id].Experience+10,"cold host owns exact durable after");Check((await w.Call(BusinessOp.StateRequest,new EmptyRequest())).Opcode==BusinessOp.State,"cold regular read restored");}
    }
    private async Task FaultDispose(HostFixture f)
    {bool refused=false;try{await f.DisposeAsync();}catch(Exception e)when(e is InvalidOperationException or AggregateException){refused=e.ToString().Contains("ordinary_unpublished_snapshot_shutdown",StringComparison.Ordinal);}Check(refused,"shutdown reports cold-required without checkpoint");}
    private async Task Queued(bool afterCheck)
    {
        var f=New(afterCheck?"queue-after-check":"queue");await f.Host.StartAsync();
        var paused=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using(var target=await f.Login())await using(var control=await f.Login(false))
        {
            async Task Pause(ushort op,CancellationToken ct){if(op!=BusinessOp.State)return;paused.TrySetResult();await release.Task.WaitAsync(ct);}
            if(afterCheck)f.Host.AfterOutboundCheckForTest=Pause;else f.Host.BeforeOutboundWriteForTest=Pause;
            try
            {
                await target.SendOnly(BusinessOp.StateRequest,new EmptyRequest{RequestId="queued-old-state"});await paused.Task.WaitAsync(TimeSpan.FromSeconds(5));
                await f.Gate(control,()=>Inject(f,false));release.TrySetResult();
                Check((await target.Call(Op.Ping,new EmptyRequest{RequestId="queue-drained"})).Opcode==Op.Pong,"queue drains to safe ping");
                Check(!target.Observed.Any(p=>p.Opcode==BusinessOp.State&&p.Json<BusinessActorState>().RequestId=="queued-old-state"),"queued old state discarded before network write");
            }
            finally{release.TrySetResult();f.Host.BeforeOutboundWriteForTest=null;f.Host.AfterOutboundCheckForTest=null;}
        }
        await FaultDispose(f);
    }
    private async Task OrdinaryDirty()
    {
        await using var f=New("dirty");await f.Host.StartAsync();await using var w=await f.Login();
        var s=(await w.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>().State!;
        var intent=new OrdinaryGrowthRequest{RequestId="dirty-upgrade-retry",Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision};
        await f.Gate(w,()=>f.Host.Store.BeforeReplace=()=>throw new IOException("injected_definite_pre_replace"));
        var denied=(await w.Call(OrdinaryGrowthOp.Upgrade,intent)).Json<OrdinaryGrowthReply>();
        Check(!denied.Accepted&&!denied.Saved&&!f.Host.UnpublishedRecoveryRequired,"definite pre-replace dirty is not fatal");
        await f.Gate(w,()=>f.Host.Store.BeforeReplace=null);
        var cached=(await w.Call(OrdinaryGrowthOp.Upgrade,intent)).Json<OrdinaryGrowthReply>();
        Check(!cached.Accepted&&cached.WasReplay&&!f.Host.UnpublishedRecoveryRequired,"existing cached denial semantics preserved");
        var accepted=(await w.Call(OrdinaryGrowthOp.Upgrade,intent with{RequestId="fresh-upgrade-after-definite-failure"})).Json<OrdinaryGrowthReply>();
        Check(accepted.Accepted&&accepted.Saved&&accepted.State!.Level==2,"fresh paid intent commits exactly once");
        await f.Gate(w,()=>f.Host.Store.BeforeReplace=()=>throw new IOException("timer_definite_pre_replace"));
        f.Clock.Advance(1100);await Task.Delay(260);
        var pending=(await w.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>();
        Check(!pending.Saved&&pending.State!.PendingTimer&&!f.Host.UnpublishedRecoveryRequired,"failed real timer retained as ordinary dirty");
        await f.Gate(w,()=>f.Host.Store.BeforeReplace=null);await Task.Delay(260);
        var ready=(await w.Call(OrdinaryGrowthOp.StateRequest,new EmptyRequest())).Json<OrdinaryGrowthReply>();
        Check(ready.Saved&&!ready.State!.PendingTimer&&!f.Host.UnpublishedRecoveryRequired,"actual scheduler finishes normal dirty recovery");
        Check(f.Host.Store.State.AdventurePlayers[id].OrdinaryGrowth!.Receipts.Count==1,"one actual upgrade receipt");
    }
}
