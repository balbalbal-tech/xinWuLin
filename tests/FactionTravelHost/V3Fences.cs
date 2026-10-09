using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;
internal sealed partial class TravelSuite
{
    private void Membership(HostFixture f,int map,string label)
    {
        var memberships=f.Host.Npc.WorldMemberships();
        Check(memberships.Count(w=>w.Actors.Contains(id))==1&&memberships.Single(w=>w.Actors.Contains(id)).Map==map,label+" exactly one correct held world membership");
    }
    private async Task LiveFences()
    {
        foreach(bool after in new[]{false,true})foreach(bool owner in new[]{false,true})
        {
            var f=New("live-fence-"+after+owner);await f.Host.StartAsync();byte[] before,afterBytes;long coldTime;
            await using(var w=await f.Login())
            {
                await Ready(w);await f.WalkNpc(w,FactionTravelContract.Guide);var request=await Open(w,FactionTravelContract.Guide);before=f.Disk;Membership(f,100,"before");
                await f.Gate(w,()=>{void Expire()=>f.Clock.Advance(owner?2*60*60*1000+1:30001);
                    if(after)f.Host.Store.AfterWholeTransitionReplace=Expire;else f.Host.Store.BeforeReplace=Expire;});
                var packet=await w.Call(FactionTravelOp.Commit,request);afterBytes=f.Disk;coldTime=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
                Check(after==f.Host.UnpublishedRecoveryRequired,"live owner/menu loss exact replacement boundary");
                Check(after?!before.SequenceEqual(afterBytes):before.SequenceEqual(afterBytes),"live fence replacement disk semantics");
                Membership(f,100,"failed transaction keeps live membership unpublished");
                if(after)Check(packet.Opcode==Op.Result&&packet.Json<ActionResult>().Error=="business_cold_reload_required","postreplace live fence only cold error");
                else
                {
                    var reply=packet.Json<FactionTravelReply>();Check(!reply.Accepted,"pre-replace live fence denied");
                    if(owner)Check(reply.State is null&&reply.Code=="not_selected","expired owner receives no actor state after rejected write");
                }
                f.Host.Store.BeforeReplace=null;f.Host.Store.AfterWholeTransitionReplace=null;
            }
            if(after)
            {
                bool refused=false;try{await f.DisposeAsync();}catch(Exception e)when(e is InvalidOperationException or AggregateException){refused=e.ToString().Contains("ordinary_unpublished_snapshot_shutdown");}
                Check(refused,"cold-required shutdown does not overwrite durable travel");
                await using var cold=New("live-fence-cold-"+owner,afterBytes,coldTime);await cold.Host.StartAsync();await using var w=await cold.Login();Membership(cold,204,"cold durable after owns destination");
            }
            else await f.DisposeAsync();
        }
        await using var healthy=New("membership-lifecycle");await healthy.Host.StartAsync();await using var first=await healthy.Login();await Ready(first);await healthy.WalkNpc(first,FactionTravelContract.Guide);
        var depart=await Open(first,FactionTravelContract.Guide);Check((await first.Call(FactionTravelOp.Commit,depart)).Json<FactionTravelReply>().Accepted,"membership real departure");Membership(healthy,204,"published departure");
        await using var away=await Resume(healthy,depart.OperationId);var s=await State(away);var returned=(await away.Call(FactionTravelOp.Commit,new FactionTravelCommitRequest{OperationId=Guid.NewGuid().ToString("N"),
            Action=FactionTravelContract.Return,Generation=s.Generation,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,MovementSession=s.MovementSession,MenuToken=s.MapLoadToken})).Json<FactionTravelReply>();
        Check(returned.Accepted,"membership real return");Membership(healthy,100,"published return");
        string ticket=healthy.Token;
        Check((await away.Call(Op.CharacterLeave,new EmptyRequest())).Json<ActionResult>().Success,"terminal explicit leave replies safely");Membership(healthy,100,"leave retains canonical membership");
        Check((await away.Call(Op.Logout,new EmptyRequest())).Json<ActionResult>().Success,"terminal logout replies safely and revokes ticket");
        await using var reconnect=await Wire.Connect(healthy.Host.Port);var revoked=(await reconnect.Call(Op.AuthResume,new ResumeRequest{Token=ticket})).Json<AuthResult>();
        Check(!revoked.Success&&revoked.Error=="invalid_session","logged out travel ticket cannot resume");
    }
}
