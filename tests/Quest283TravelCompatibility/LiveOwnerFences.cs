using System.Collections;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Quest283Transactions;
using Jianxia2.Shared;
internal sealed partial class CompatSuite
{
    private async Task LiveOwnerFences()
    {
        foreach(var action in new[]{Quest283Action.Accept,Quest283Action.Finish})
        foreach(bool after in new[]{false,true})foreach(bool expires in new[]{false,true})
        {
            var source=earnedStates["35-36-A-F/"+(action==Quest283Action.Accept?"BeforeA":"BeforeF")];var state=System.Text.Json.JsonSerializer.Deserialize<OnlineState>(source,BusinessStore.Json)!;
            long stamp=Quest283SkillCompatibility.LatestCompatibleTime(state,id)+1000;
            var f=New("live-fence-"+action+after+expires,source,stamp);await f.Host.StartAsync();byte[] durable;long coldTime;Quest283Request request=null!;
            await using(var w=await f.Login())
            {
                await Ready(w);byte[] before=f.Disk;string retained=Hash(f.Host.Store.State.ActiveSkills);Quest283Result result=null!;
                string ping=Guid.NewGuid().ToString("N");
                f.Host.BeforeHandle=packet=>
                {
                    if(packet.Opcode!=Op.Ping||packet.Json<EmptyRequest>().RequestId!=ping)return;f.Host.BeforeHandle=null;
                    var p=f.Host.Store.State.AdventurePlayers[id];var actor=f.Host.Store.State.Gameplay.Actors[id];var owner=f.Host.CaptureWholeHostSession(id)!;
                    void Revoke()
                    {
                        if(expires)f.Clock.Advance(2*60*60*1000+1);
                        else {var selections=(IDictionary)Field(f.Host,"_travelSelections");var selected=selections[owner.PeerId]!;selected.GetType().GetField("Ready",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public)!.SetValue(selected,false);}
                    }
                    if(after)f.Host.Store.AfterWholeTransitionReplace=Revoke;else f.Host.Store.BeforeReplace=Revoke;
                    request=new(Guid.NewGuid().ToString("N"),p.CharacterGeneration,actor.Revision,p.Revision);
                    result=Transaction(f).Apply(new(id,p.CharacterGeneration,auth.Username,owner.PeerId),action,request);
                    f.Host.Store.BeforeReplace=null;f.Host.Store.AfterWholeTransitionReplace=null;
                };
                var reply=await w.Call(Op.Ping,new EmptyRequest{RequestId=ping});durable=f.Disk;coldTime=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
                Check(!result.Accepted&&Hash(f.Host.Store.State.ActiveSkills)==retained,"actual owner/Ready loss denies without rewriting learned history");
                Check(after==f.Host.UnpublishedRecoveryRequired&&(after?!durable.SequenceEqual(before):durable.SequenceEqual(before)),"real live fence exact durable boundary "+action+after+expires);
                if(after)
                {
                    Check(reply.Opcode==Op.Pong,"fault still permits documented actor-free Ping");
                    var denied=await w.Call(BusinessOp.StateRequest,new EmptyRequest());
                    Check(denied.Opcode==Op.Result&&denied.Json<ActionResult>().Error=="business_cold_reload_required","whole Host denies new actor-state read after internal283 durable fault");
                }
            }
            if(after)
            {
                bool refused=false;try{await f.DisposeAsync();}catch(Exception e)when(e is InvalidOperationException or AggregateException){refused=e.ToString().Contains("ordinary_unpublished_snapshot_shutdown");}Check(refused,"fault shutdown refuses old-memory save");
                await using var cold=New("live-fence-cold-"+action+expires,durable,coldTime);await cold.Host.StartAsync();await using var w=await cold.Login();await Ready(w);
                var replay=await Quest(cold,w,action,request);Check(replay.Result.Accepted&&replay.Result.WasReplay,"cold after-fence replay preserves exactly one quest receipt");
            }
            else await f.DisposeAsync();
        }
    }
}
