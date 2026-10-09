using System.Collections;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;
internal sealed partial class CompatSuite
{
    private async Task<Quest283OpenRequest> OpenRequest(Wire w)
    {
        var s=await QuestState(w);return new(){RequestId=Guid.NewGuid().ToString("N"),NpcKey="yesou",Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,
            ExpectedPlayerRevision=s.PlayerRevision,ExpectedPositionRevision=s.PositionRevision,MovementSession=s.MovementSession,MapEpoch=s.MapEpoch};
    }
    private async Task RequestCacheCases()
    {
        await using var f=New("request-cache");await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,"yesou");
        var open=await OpenRequest(w);var first=(await w.Call(Quest283Op.Open,open)).Json<Quest283Reply>();Check(first.Accepted,"cached open starts valid");
        var same=(await w.Call(Quest283Op.Open,open)).Json<Quest283Reply>();Check(same.Accepted&&same.State?.Menu?.Token==first.State!.Menu!.Token,"same RPC open reprojects same live menu without new token");
        f.Clock.Advance(30000);var expired=(await w.Call(Quest283Op.Open,open)).Json<Quest283Reply>();Check(!expired.Accepted&&expired.State?.Menu is null,"cached Open cannot resurrect expired capability");
        var intent=(await OpenIntent(f,w)) with{RequestId=Guid.NewGuid().ToString("N")};byte[] before=f.Disk;
        f.Host.Store.BeforeReplace=()=>throw new IOException("qa_cached_definite_failure");var failure=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();f.Host.Store.BeforeReplace=null;
        Check(!failure.Accepted&&failure.Code=="quest283_save_failed"&&f.Disk.SequenceEqual(before),"definite failed RPC cached without reward");
        var denied=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();Check(!denied.Accepted&&denied.Code==failure.Code&&f.Disk.SequenceEqual(before),"same failed RPC never silently retries changed condition");
        var fresh=intent with{RequestId=Guid.NewGuid().ToString("N")};var committed=(await w.Call(Quest283Op.Commit,fresh)).Json<Quest283Reply>();Check(committed.Accepted&&!committed.WasReplay,"new RPC exact durable operation may retry known pre-replace failure");
        byte[] after=f.Disk;var replay=(await w.Call(Quest283Op.Commit,fresh)).Json<Quest283Reply>();Check(replay.Accepted&&replay.WasReplay&&f.Disk.SequenceEqual(after),"cached successful commit reprojects canonical durable receipt");
        var conflict=(await w.Call(Quest283Op.Commit,fresh with{ExpectedPositionRevision=fresh.ExpectedPositionRevision+1})).Json<Quest283Reply>();
        Check(!conflict.Accepted&&conflict.Code=="request_id_payload_conflict"&&conflict.OperationId==fresh.OperationId&&conflict.State is null&&f.Disk.SequenceEqual(after),"transport same ID different body is actor-free conflict");
        var queried=await QuestState(w);await w.Call(Op.CharacterLeave,new EmptyRequest());
        var stale=(await w.Call(Quest283Op.Commit,fresh)).Json<Quest283Reply>();Check(!stale.Accepted&&stale.Code=="character_required"&&stale.State is null,"leave invalidates cached operation authority");
        Check((await w.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>().Success,"real reselect after leave");await Ready(w);
        var returned=await QuestState(w);Check(returned.MovementSession!=queried.MovementSession&&returned.AcceptanceOperationId==intent.OperationId,"new selection has new authority and same committed receipt");
        await using var other=await Wire.Connect(f.Host.Port);var anonymous=(await other.Call(Quest283Op.Commit,fresh)).Json<Quest283Reply>();
        Check(!anonymous.Accepted&&anonymous.State is null&&anonymous.OperationId==fresh.OperationId&&anonymous.Code=="authentication_required","anonymous request never observes owner state");
    }
    private async Task CallerCannotSupplyBinding()
    {
        await using var f=New("wire-cannot-supply-host-binding");await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,"yesou");
        var intent=await OpenIntent(f,w);byte[] before=f.Disk;
        foreach(string field in new[]{"hostIntentSha256","state","experience","sect","position"})
        {
            string rpc=Guid.NewGuid().ToString("N");var node=System.Text.Json.Nodes.JsonNode.Parse(WireJson.Encode((object)(intent with{RequestId=rpc})))!.AsObject();
            node[field]=new string('a',64);await w.SendRaw(Quest283Op.Commit,System.Text.Encoding.UTF8.GetBytes(node.ToJsonString()));
            var denied=(await w.Receive(rpc)).Json<Quest283Reply>();Check(!denied.Accepted&&denied.Code=="malformed_payload"&&denied.State is null&&denied.OperationId==intent.OperationId&&f.Disk.SequenceEqual(before),"client cannot supply host binding or canonical field "+field);
        }
        var accepted=(await w.Call(Quest283Op.Commit,intent)).Json<Quest283Reply>();Check(accepted.Accepted,"original validated intent still commits after rejected extra fields");
        var actual=f.Host.Store.State.AdventurePlayers[id].Quest283!.Acceptance.Data.Request;
        Check(actual.RequestId==intent.OperationId&&actual.Generation==intent.Generation&&actual.ExpectedActorRevision==intent.ExpectedActorRevision&&actual.ExpectedPlayerRevision==intent.ExpectedPlayerRevision&&
            actual.HostIntentSha256==Quest283HostSource.IntentHash(intent),"Host-bound digest and exact validated core committed together");
        string saved=System.Text.Encoding.UTF8.GetString(f.Disk);Check(!saved.Contains(intent.MenuToken,StringComparison.Ordinal)&&!saved.Contains(intent.MovementSession,StringComparison.Ordinal),"wire menu and movement capabilities are not persisted in quest receipt");
    }
    private async Task DefaultOffHistory()
    {
        byte[] seed=earnedStates["A-F-35-36/A"];var state=JsonSerializer.Deserialize<OnlineState>(seed,BusinessStore.Json)!;long at=state.AdventurePlayers[id].Quest283!.Acceptance.Data.UnixMs+1000;
        await using var f=new HostFixture(root,maps,Path.Combine(temporary,"default-off-history"),seed,auth,id,at,questEnabled:false);await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);
        var s=await QuestState(w);Check(!s.Enabled&&s.Phase=="accepted"&&s.AcceptanceOperationId==state.AdventurePlayers[id].Quest283!.Acceptance.Data.Request.RequestId,"disabled historical query retains receipt identity");
        int start=w.Observed.Count;await Learn(f,w,35,expectChanged:false);await w.Call(Op.Ping,new EmptyRequest());
        Check(!w.Observed.Skip(start).Any(p=>p.Opcode==Quest283Op.Changed),"default disabled283 does not add unsolicited2454 even for old historical owner");
    }
    private async Task LiveMenuOwnerFences()
    {
        foreach(bool after in new[]{false,true})foreach(bool owner in new[]{false,true})
        {
            var f=New("registered-live-fence-"+after+owner);Quest283CommitRequest intent=null!;byte[]? durable=null;long at=0;
            try
            {
                await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,"yesou");intent=await OpenIntent(f,w);byte[] before=f.Disk;
                void Expire()=>f.Clock.Advance(owner?2*60*60*1000+1:30000);
                if(after)f.Host.Store.AfterWholeTransitionReplace=Expire;else f.Host.Store.BeforeReplace=Expire;
                var response=await w.Call(Quest283Op.Commit,intent);f.Host.Store.BeforeReplace=null;f.Host.Store.AfterWholeTransitionReplace=null;
                Check(f.Host.UnpublishedRecoveryRequired==after,"live menu or owner loss has exact durable boundary");
                if(after)
                {
                    Check(response.Opcode==Op.Result&&response.Json<ActionResult>().Error=="business_cold_reload_required","after-replace revoked context is global cold failure");
                    Check(!f.Disk.SequenceEqual(before),"after-replace new bytes retained for cold recovery");durable=f.Disk;at=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
                }
                else
                {
                    var denied=response.Json<Quest283Reply>();Check(!denied.Accepted&&f.Disk.SequenceEqual(before),"before-replace revoked context cannot commit");
                    if(owner)Check(denied.Code=="not_selected"&&denied.State is null,"expired owner gets no player fields after denied transaction");
                }
            }
            finally
            {
                if(f.Host.UnpublishedRecoveryRequired)
                {bool refused=false;try{await f.DisposeAsync();}catch(Exception e)when(e is InvalidOperationException or AggregateException){refused=e.ToString().Contains("ordinary_unpublished_snapshot_shutdown",StringComparison.Ordinal);}Check(refused,"fence fault shutdown cannot overwrite disk");}
                else await f.DisposeAsync();
            }
            if(after)
            {
                await using var cold=New("registered-live-fence-cold-"+owner,durable,at);await cold.Host.StartAsync();await using var w=await cold.Login();await Ready(w);
                var s=await QuestState(w);Check(s.Phase=="accepted"&&s.AcceptanceOperationId==intent.OperationId,"cold authoritative receipt survives after-replace loss");
            }
        }
    }
}
