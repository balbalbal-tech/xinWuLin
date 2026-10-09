using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;
internal sealed partial class CompatSuite
{
    private partial async Task ExtraCases()
    {
        await Case("old-real-null-intent-byte-compatible",OldBytes);
        await Case("canonical-intent-version-and-body-binding",IntentDigest);
        await Case("default-off-original-story-shape",DefaultOff);
        await Case("live-Ready-menu-revision-cache-and-operation-boundaries",Boundaries);
        await Case("committed-wire-receipt-cold-observation-and-replay",ColdWireReplay);
        await Case("registered-Host-before-after-replace-fault",HostFaults);
        await Case("post-publication-owner-queued-retirement",PostPublicationOwner);
        await Case("registered-finish-preserves-real-return-budget",RegisteredReturnCapacity);
        await Case("real-request-cache-and-selection-identity",RequestCacheCases);
        await Case("client-cannot-supply-server-intent-binding",CallerCannotSupplyBinding);
        await Case("disabled-historical-owner-no-unsolicited2454",DefaultOffHistory);
        await Case("registered-live-menu-owner-before-after-replace",LiveMenuOwnerFences);
        await Case("new-and-cached-other-menu-retire-quest",OtherMenuRetirement);
        await Case("real-wrong-map-remote-and-moving-contact",RealContactAdmission);
        await Case("actual204-denied-dialogue-attempt-retires-menu",MapGateMenuRetirement);
        await Case("queued-publication-expires-at-final-write",QueuedPublicationExpiry);
        await Case("queued-publication-third-socket-ticket-revocation",QueuedPublicationTicketRevocation);
    }
    private Task OldBytes()
    {
        if(oldAway is null)throw new InvalidOperationException("old_v2_real_away_required");
        var files=Directory.GetFiles(oldAway,"*.json").Where(x=>!x.EndsWith("-manifest.json",StringComparison.Ordinal)).ToArray();Check(files.Length==2,"two actual old compatibility saves");
        foreach(string file in files)
        {
            byte[] bytes=File.ReadAllBytes(file);
            string expected=Path.GetFileName(file)=="after-F-A-F-35-36.json"?"d0dfafb95e536068c6c81adfb4bcaddc90d990b96e8ac825ce215e25e0a564c7":"de2bf5160d220443955184294c5d28d16a15a45019ce74cc83ded89f6a016063";
            Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant()==expected,"pinned actual v2 export bytes");
            var state=JsonSerializer.Deserialize<OnlineState>(bytes,BusinessStore.Json)!;
            Check(state.AdventurePlayers.Values.All(p=>p.Quest283?.Acceptance.Data.Request.HostIntentSha256 is null&&p.Quest283?.Completion?.Data.Request.HostIntentSha256 is null),"old request omitted field remains null");
            BusinessStore.Validate(state);Check(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json).SequenceEqual(bytes),"old whole canonical bytes unchanged");
            foreach(var p in state.AdventurePlayers.Values)foreach(var q in new[]{p.Quest283?.Acceptance,p.Quest283?.Completion}.OfType<StoredQuest283Receipt>())
                Check(Quest283Policy.ReceiptHash(q.Data)==q.Sha256,"old exact receipt digest unchanged");
            string dir=Path.Combine(temporary,"old-cold-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);File.WriteAllBytes(Path.Combine(dir,"business-world.json"),bytes);
            var mapsCatalog=new AdventureMapCatalog(AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz")),ShaolinTravelProfile.Load(Path.Combine(root,"server-business/Online/FactionTravel/Resources/shaolin-navigation.json.gz")));
            using(var cold=new BusinessStore(dir,Jianxia2.BusinessHost.WantedQuest.WantedLifecycleWorlds.Default.Append(204).ToHashSet(),mapsCatalog))
                Check(JsonSerializer.SerializeToUtf8Bytes(cold.State,BusinessStore.Json).SequenceEqual(bytes),"fresh cold reader preserves legacy whole bytes");
            Check(File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(bytes),"old cold read does not rewrite");
        }
        return Task.CompletedTask;
    }
    private Task IntentDigest()
    {
        var q=new Quest283CommitRequest{OperationId=new string('a',32),Action="accept",MenuToken=new string('b',64),Generation=1,ExpectedActorRevision=2,ExpectedPlayerRevision=3,ExpectedPositionRevision=3,MovementSession=new string('c',32),MapEpoch="initial"};
        string hash=Quest283HostSource.IntentHash(q);
        Check(hash=="33b61accd7e57e0bccc8262668be26bb901c15176ecb7b87d394dd4eae80538e","fixed canonical v1 digest vector");
        Check(hash==Quest283HostSource.IntentHash(q with{RequestId=new string('d',32)}),"RPC identity excluded from durable intent");
        foreach(var changed in new[]{q with{OperationId=new string('d',32)},q with{Action="finish"},q with{MenuToken=new string('d',64)},q with{Generation=2},q with{ExpectedActorRevision=3},q with{ExpectedPlayerRevision=4},q with{ExpectedPositionRevision=4},q with{MovementSession=new string('d',32)},q with{MapEpoch=new string('d',64)},q with{Version=2}})
            Check(hash!=Quest283HostSource.IntentHash(changed),"every canonical intent field bound");
        return Task.CompletedTask;
    }
    private async Task DefaultOff()
    {
        await using var f=new HostFixture(root,maps,Path.Combine(temporary,"default-off"),input,auth,id,now,enabled:false,questEnabled:false);
        await f.Host.StartAsync();await using var w=await f.Login();var s=await QuestState(w);Check(!s.Enabled&&s.Phase=="unaccepted"&&!s.Task.CanAccept,"default quest disabled projection");
        var reply=await w.Call(StarterStoryOp.StateRequest,new EmptyRequest());using var doc=JsonDocument.Parse(reply.Payload);var state=doc.RootElement.GetProperty("state");
        Check(!state.TryGetProperty("quest283",out _)&&state.GetProperty("task3359").GetInt64()==20&&state.GetProperty("tasks").GetArrayLength()==20,"old no283 starter wire shape is unchanged");
        var world=(await w.Call(AdventureOp.WorldRequest,new EmptyRequest())).Json<AdventureWorldState>();Check(world.GsMap==100,"old ordinary selected world remains readable");
    }
    private async Task<Quest283CommitRequest> OpenIntent(HostFixture f,Wire w,string npc=Quest283Contract.Yesou,string? rpc=null)
    {
        var s=await QuestState(w);var open=new Quest283OpenRequest{RequestId=rpc??Guid.NewGuid().ToString("N"),NpcKey=npc,Generation=s.Generation,
            ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,ExpectedPositionRevision=s.PositionRevision,MovementSession=s.MovementSession,MapEpoch=s.MapEpoch};
        var reply=(await w.Call(Quest283Op.Open,open)).Json<Quest283Reply>();Check(reply.Accepted&&reply.State?.Menu is not null,"real test menu opened "+reply.Code);
        var menu=reply.State!.Menu!;
        return new(){OperationId=Guid.NewGuid().ToString("N"),Action=menu.Action,MenuToken=menu.Token,Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,
            ExpectedPlayerRevision=s.PlayerRevision,ExpectedPositionRevision=s.PositionRevision,MovementSession=s.MovementSession,MapEpoch=s.MapEpoch};
    }
    private async Task Boundaries()
    {
        await using var f=New("boundaries");await f.Host.StartAsync();await using var w=await f.Login();var s=await QuestState(w);
        var denied=(await w.Call(Quest283Op.Open,new Quest283OpenRequest{NpcKey="yesou",Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,
            ExpectedPositionRevision=s.PositionRevision,MovementSession=s.MovementSession,MapEpoch=s.MapEpoch})).Json<Quest283Reply>();
        Check(!denied.Accepted&&denied.Code=="map_loading"&&denied.State?.Menu is null,"actual loading rejects menu before Ready");await Ready(w);await f.WalkNpc(w,"yesou");
        var intent=await OpenIntent(f,w);byte[] before=f.Disk;
        foreach(var bad in new[]{intent with{Generation=intent.Generation+1},intent with{ExpectedActorRevision=intent.ExpectedActorRevision+1},intent with{ExpectedPlayerRevision=intent.ExpectedPlayerRevision+1},intent with{ExpectedPositionRevision=intent.ExpectedPositionRevision+1},intent with{MovementSession=new string('a',32)},intent with{MapEpoch=new string('b',64)},intent with{MenuToken=new string('c',64)},intent with{Action="finish"}})
        {
            var r=(await w.Call(Quest283Op.Commit,bad)).Json<Quest283Reply>();Check(!r.Accepted&&r.OperationId==bad.OperationId&&r.State?.Menu is null&&f.Disk.SequenceEqual(before),"wire stale expectation or capability no mutation "+r.Code);
        }
        f.Clock.Advance(30000);var expired=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();Check(!expired.Accepted&&expired.Code=="quest283_menu_stale"&&f.Disk.SequenceEqual(before),"exact30s monotonic menu boundary");
        intent=await OpenIntent(f,w);var applied=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();Check(applied.Accepted&&!applied.WasReplay&&applied.State?.Phase=="accepted","real accept once");
        byte[] committed=f.Disk;var replay=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();Check(replay.Accepted&&replay.WasReplay&&f.Disk.SequenceEqual(committed),"same durable operation replays without second write");
        foreach(var changed in new[]{intent with{MenuToken=new string('d',64)},intent with{ExpectedPositionRevision=intent.ExpectedPositionRevision+1},intent with{MovementSession=new string('d',32)},intent with{MapEpoch=new string('e',64)},intent with{Action="finish"}})
        {
            var r=(await w.Call(Quest283Op.Commit,changed)).Json<Quest283Reply>();Check(!r.Accepted&&r.Code=="quest283_request_id_conflict"&&f.Disk.SequenceEqual(committed),"same operation different original intent denied "+r.Code);
        }
        var story=(await w.Call(StarterStoryOp.StateRequest,new EmptyRequest())).Json<StarterStoryReply>();Check(story.State is{} linked&&linked.Task3359==21&&Quest283StoryRules.Valid(linked),"raw3359=21 exact20 tasks bridge valid");
        var independent=await QuestState(w);Check(Quest283StoryRules.Matches(story.State!.Quest283!,independent),"independent283 and old story bridge same owner revisions receipts");
    }
    private async Task ColdWireReplay()
    {
        byte[] cold;long at;Quest283CommitRequest intent;
        await using(var f=New("wire-cold-before"))
        {
            await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,"yesou");intent=await OpenIntent(f,w);
            var reply=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();Check(reply.Accepted,"wire cold seed accepted");cold=f.Disk;at=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
        }
        await using var restarted=New("wire-cold-after",cold,at);await restarted.Host.StartAsync();await using var next=await restarted.Login();await Ready(next);
        var state=await QuestState(next);Check(state.AcceptanceOperationId==intent.OperationId&&state.Phase=="accepted"&&state.MovementSession!=intent.MovementSession,"cold new session observes committed old receipt without forging old authority");
        byte[] before=restarted.Disk;var replay=(await next.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();
        Check(replay.Accepted&&replay.WasReplay&&replay.State?.MovementSession==state.MovementSession&&restarted.Disk.SequenceEqual(before),"cold exact original intent only observational replay");
        var altered=(await next.Call(Quest283Op.Commit,intent with{MovementSession=state.MovementSession})).Json<Quest283Reply>();
        Check(!altered.Accepted&&altered.Code=="quest283_request_id_conflict"&&restarted.Disk.SequenceEqual(before),"new session cannot rewrite original committed intent");
    }
    private async Task HostFaults()
    {
        foreach(bool after in new[]{false,true})
        {
            var f=New("registered-fault-"+after);byte[]? durable=null;long at=0;Quest283CommitRequest intent=null!;
            try
            {
                await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,"yesou");intent=await OpenIntent(f,w);byte[] before=f.Disk;
                if(after)f.Host.Store.AfterWholeTransitionReplace=()=>throw new IOException("qa_after_replace");else f.Host.Store.BeforeReplace=()=>throw new IOException("qa_before_replace");
                var response=await w.Call(Quest283Op.Commit,intent);f.Host.Store.AfterWholeTransitionReplace=null;f.Host.Store.BeforeReplace=null;
                if(after)
                {
                    var result=response.Json<ActionResult>();Check(response.Opcode==Op.Result&&!result.Success&&result.Error=="business_cold_reload_required","registered after-replace global actor-free fatal");
                    Check(!f.Disk.SequenceEqual(before)&&f.Host.UnpublishedRecoveryRequired,"after replacement retained new durable bytes and sticky global latch");
                    var blocked=(await w.Call(Quest283Op.StateRequest,new Quest283StateRequest())).Json<ActionResult>();Check(blocked.Error=="business_cold_reload_required","state cannot leak stale memory after fatal");
                    durable=f.Disk;at=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
                }
                else
                {
                    var denied=response.Json<Quest283Reply>();Check(!denied.Accepted&&denied.Code=="quest283_save_failed"&&!denied.Saved&&f.Disk.SequenceEqual(before),"registered definite before-replace denial keeps old bytes");
                    var retry=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();Check(retry.Accepted&&retry.Saved,"new RPC ID may retry definite pre-replace failure");
                }
            }
            finally
            {
                if(f.Host.UnpublishedRecoveryRequired)
                {
                    bool refused=false;try{await f.DisposeAsync();}catch(Exception e)when(e is InvalidOperationException or AggregateException){refused=e.ToString().Contains("ordinary_unpublished_snapshot_shutdown",StringComparison.Ordinal);}
                    Check(refused,"fatal shutdown explicitly refuses stale-memory overwrite");
                }
                else await f.DisposeAsync();
            }
            if(after)
            {
                await using var cold=New("registered-fault-cold",durable,at);await cold.Host.StartAsync();await using var w=await cold.Login();await Ready(w);
                var state=await QuestState(w);Check(state.Phase=="accepted"&&state.AcceptanceOperationId==intent.OperationId,"fatal durable receipt recovered by fresh cold Host");
                byte[] before=cold.Disk;var reply=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();Check(reply.Accepted&&reply.WasReplay&&cold.Disk.SequenceEqual(before),"after-fault exact intent replay no duplicate acceptance");
            }
        }
    }
}
