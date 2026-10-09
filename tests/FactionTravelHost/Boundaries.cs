using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;
internal sealed partial class TravelSuite
{
    private async Task NegativeRequests()
    {
        await using var f=New("negative");await f.Host.StartAsync();await using var w=await f.Login();
        var initial=await State(w);string old=f.Live;
        var ready=new FactionTravelReadyRequest{Generation=initial.Generation,MapLoadToken=initial.MapLoadToken,MapEpoch=initial.MapEpoch,MovementSession=initial.MovementSession,
            GsMap=initial.GsMap,ClientMap=initial.ClientMap,ProfileId=initial.ProfileId,ProfileRevision=initial.ProfileRevision,ProfileSemanticSha256=initial.ProfileSemanticSha256,NavigationSha256=initial.NavigationSha256};
        foreach(var invalid in new[]{ready with{MapLoadToken=new string('0',64)},ready with{Generation=2},ready with{MapEpoch="bad"},ready with{MovementSession=new string('0',32)},
            ready with{GsMap=204},ready with{ClientMap=10007},ready with{ProfileId=AdventureMapCatalog.Shaolin.PolicyId},ready with{ProfileRevision=2},
            ready with{ProfileSemanticSha256=new string('0',64)},ready with{NavigationSha256=new string('0',64)}})
        {var denied=(await w.Call(FactionTravelOp.Ready,invalid)).Json<FactionTravelReply>();Check(!denied.Accepted&&denied.State!.Phase=="loading"&&f.Live==old,"wrong ready descriptor does not open writes");}
        await Ready(w);
        var s=await State(w);var remote=(await w.Call(FactionTravelOp.Open,new FactionTravelOpenRequest{NpcKey=FactionTravelContract.Guide,Generation=s.Generation,ExpectedPlayerRevision=s.PlayerRevision,MovementSession=s.MovementSession})).Json<FactionTravelReply>();
        Check(!remote.Accepted&&remote.Code=="not_in_range","remote guide denied by actual authority");
        await f.WalkNpc(w,FactionTravelContract.Guide);var q=await Open(w,FactionTravelContract.Guide);old=f.Live;
        foreach(var invalid in new[]{q with{Generation=2},q with{ExpectedActorRevision=q.ExpectedActorRevision-1},q with{ExpectedPlayerRevision=q.ExpectedPlayerRevision-1},
            q with{MovementSession=new string('0',32)},q with{MenuToken=new string('0',64)},q with{Action="teleport207"},q with{OperationId=""}})
        {var denied=(await w.Call(FactionTravelOp.Commit,invalid)).Json<FactionTravelReply>();Check(!denied.Accepted&&f.Live==old,"stale/forged commit rejected with no state write");}
        f.Clock.Advance(30001);var expired=(await w.Call(FactionTravelOp.Commit,q)).Json<FactionTravelReply>();Check(!expired.Accepted&&expired.Code=="menu_expired","real menu deadline enforced");
        q=await Open(w,FactionTravelContract.Guide);var committed=(await w.Call(FactionTravelOp.Commit,q)).Json<FactionTravelReply>();Check(committed.Accepted,"fresh valid menu after expiry");
        await using var away=await Resume(f,q.OperationId);string disk=Convert.ToHexString(f.Disk);var replay=(await away.Call(FactionTravelOp.Commit,q)).Json<FactionTravelReply>();
        Check(replay.Accepted&&replay.WasReplay&&replay.State!.GsMap==204&&Convert.ToHexString(f.Disk)==disk,"same durable request replay changes no state");
        var conflict=(await away.Call(FactionTravelOp.Commit,q with{Action=FactionTravelContract.Return})).Json<FactionTravelReply>();
        Check(!conflict.Accepted&&conflict.Code=="operation_conflict"&&Convert.ToHexString(f.Disk)==disk,"same operation different action conflict");
        await using(var foreign=await Wire.Connect(f.Host.Port))
        {
            var registered=(await foreign.Call(Op.AuthRegister,new AuthRequest{Username="travel_"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")})).Json<AuthResult>();
            Check(registered.Success,"separate actual test account registration");
            var created=(await foreign.Call(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="旅行权限校验",
                AppearanceId=AdventureInitialPolicy.AppearanceId,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version})).Json<AdventureCreateResult>();
            Check(created.Accepted,"separate real owned character");
            Check((await foreign.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId})).Json<ActionResult>().Success,"separate selected owner");
            var other=await State(foreign,q.OperationId);Check(other.CharacterId==created.CharacterId&&!other.QueriedOperationCommitted,"other owner cannot query this travel receipt");
            Check(!(await foreign.Call(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id})).Json<ActionResult>().Success,"other account cannot select traveling actor");
            var world=(await foreign.Call(AdventureOp.WorldRequest,new EmptyRequest())).Json<AdventureWorldState>();
            Check(world.GsMap==100&&world.Players.All(p=>p.CharacterId!=id),"two actual selected players in separate maps have separate visibility");
        }
        var current=await State(away);var recovery=new FactionTravelCommitRequest{OperationId=Guid.NewGuid().ToString("N"),Action=FactionTravelContract.Return,Generation=current.Generation,
            ExpectedActorRevision=current.ActorRevision,ExpectedPlayerRevision=current.PlayerRevision,MovementSession=current.MovementSession,MenuToken=current.MapLoadToken};
        Check((await away.Call(FactionTravelOp.Commit,recovery)).Json<FactionTravelReply>().Accepted,"load recovery returns");
        await using var home=await Resume(f,recovery.OperationId);var oldReplay=(await home.Call(FactionTravelOp.Commit,q)).Json<FactionTravelReply>();
        Check(oldReplay.Accepted&&oldReplay.WasReplay&&oldReplay.State!.GsMap==100&&!oldReplay.State.Away,"old departure cannot send returned player again");
        Check(f.Host.Store.State.AdventurePlayers[id].FactionTravel!.Receipts.Count==2,"replays retain exactly two receipts");
        bool missingProfile=false;string testDir=Path.Combine(temporary,"missing-profile");Directory.CreateDirectory(testDir);File.WriteAllBytes(Path.Combine(testDir,"business-world.json"),f.Disk);
        try{using var missing=new BusinessStore(testDir);}catch(InvalidDataException e){missingProfile=e.Message=="travel_profile_required_for_existing_history";}
        Check(missingProfile,"returned travel history cannot cold-load without verified map profile");
        void RejectCorrupt(Action<OnlineState> corrupt,string label)
        {
            var state=JsonSerializer.Deserialize<OnlineState>(f.Disk,BusinessStore.Json)!;corrupt(state);bool rejected=false;
            try{BusinessStore.Validate(state);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){rejected=true;}
            Check(rejected,label);
        }
        RejectCorrupt(state=>{state.AdventurePlayers[id].Position=state.AdventurePlayers[id].Position with{Map=204};},"cold mixed map/profile rejected");
        RejectCorrupt(state=>{state.AdventurePlayers[id].MovementProfileId=AdventureMapCatalog.Shaolin.PolicyId;},"cold wrong movement profile rejected");
        RejectCorrupt(state=>{var player=state.AdventurePlayers[id];player.FactionTravel=null;player.Position=ShaolinTravelProfile.Arrival;
            player.MovementProfileId=AdventureMapCatalog.Shaolin.PolicyId;player.MovementProfileRevision=1;state.Gameplay.Actors[id].Map=204;state.Gameplay.Actors[id].X=1501;state.Gameplay.Actors[id].Y=3328;},"cold204 without receipt rejected");
        RejectCorrupt(state=>{var journal=state.AdventurePlayers[id].FactionTravel!;var receipt=journal.Receipts[0];journal.Receipts[0]=receipt with{Sha256=new string('0',64)};},"receipt digest tamper rejected");
        RejectCorrupt(state=>{var journal=state.AdventurePlayers[id].FactionTravel!;var receipt=journal.Receipts[1];
            journal.Receipts[1]=FactionTravelPolicy.Receipt(receipt.Data with{AfterPosition=receipt.Data.AfterPosition with{XQ16=receipt.Data.AfterPosition.XQ16+1}});},"rehash cannot change exact departure return point");
        RejectCorrupt(state=>{var journal=state.AdventurePlayers[id].FactionTravel!;var receipt=journal.Receipts[0];
            journal.Receipts[0]=FactionTravelPolicy.Receipt(receipt.Data with{AfterSemanticSha256=new string('0',64)});},"rehash cannot change semantic profile");
        RejectCorrupt(state=>{state.Gameplay.Actors[id].X++;},"cold actor derived position mismatch rejected");

    }
    private async Task Queued()
    {
        await using var f=New("queued");await f.Host.StartAsync();await using var w=await f.Login();await Ready(w);await f.WalkNpc(w,FactionTravelContract.Guide);
        await using var control=await f.Login(false);var q=await Open(w,FactionTravelContract.Guide);var cached=new EmptyRequest{RequestId="old-cache"};
        Check((await w.Call(BusinessOp.StateRequest,cached)).Opcode==BusinessOp.State,"old state cache primed");
        var paused=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        f.Host.AfterOutboundCheckForTest=async(op,ct)=>{if(op!=BusinessOp.State)return;paused.TrySetResult();await release.Task.WaitAsync(ct);};
        try
        {
            await w.SendOnly(BusinessOp.StateRequest,new EmptyRequest{RequestId="queued-source"});await paused.Task.WaitAsync(TimeSpan.FromSeconds(5));
            await w.SendOnly(FactionTravelOp.Commit,q with{RequestId="travel-queue-commit"});bool done=false;
            for(int n=0;n<100&&!done;n++){await f.Gate(control,()=>done=FactionTravelPolicy.Away(f.Host.Store.State.AdventurePlayers[id]));if(!done)await Task.Delay(10);}
            Check(done,"actual queued travel commit reached durable publication");release.TrySetResult();
            var committed=(await w.Receive("travel-queue-commit")).Json<FactionTravelReply>();Check(committed.Accepted,"travel ACK survives terminal writer gate");
            Check(!w.Observed.Any(p=>p.Opcode==BusinessOp.State&&p.Json<BusinessActorState>().RequestId=="queued-source"),"old frame paused after optimistic check discarded before write starts");
            var replay=(await w.Call(BusinessOp.StateRequest,cached)).Json<ActionResult>();Check(!replay.Success&&replay.Error=="reconnect_required","old cached state blocked before cache dispatch");
            Check((await control.Call(Op.Ping,new EmptyRequest())).Opcode==Op.Pong&&!f.Host.UnpublishedRecoveryRequired,"other peer stays live after normal travel");
        }
        finally{release.TrySetResult();f.Host.AfterOutboundCheckForTest=null;}
    }
    private async Task Capacity()
    {
        await using var f=New("capacity");await f.Host.StartAsync();Wire current=await f.Login();
        try
        {
            await Ready(current);await f.WalkNpc(current,FactionTravelContract.Guide);string keep=Preserved(f.Host.Store.State,id);
            for(int trip=0;trip<32;trip++)
            {
                var depart=await Open(current,FactionTravelContract.Guide);var sent=(await current.Call(FactionTravelOp.Commit,depart)).Json<FactionTravelReply>();Check(sent.Accepted,"bounded actual departure "+trip);
                var next=await Resume(f,depart.OperationId);await current.DisposeAsync();current=next;
                var away=await State(current);Check(away.RecoveryReturnAllowed,"reserved return available "+trip);
                var request=new FactionTravelCommitRequest{OperationId=Guid.NewGuid().ToString("N"),Action=FactionTravelContract.Return,Generation=away.Generation,
                    ExpectedActorRevision=away.ActorRevision,ExpectedPlayerRevision=away.PlayerRevision,MovementSession=away.MovementSession,MenuToken=away.MapLoadToken};
                var returned=(await current.Call(FactionTravelOp.Commit,request)).Json<FactionTravelReply>();Check(returned.Accepted,"final reserved actual return "+trip);
                next=await Resume(f,request.OperationId);await current.DisposeAsync();current=next;await Ready(current);
            }
            var full=await Open(current,FactionTravelContract.Guide);var rejected=(await current.Call(FactionTravelOp.Commit,full)).Json<FactionTravelReply>();
            Check(!rejected.Accepted&&rejected.Code=="history_capacity","next departure denied before stranding at full64 receipt boundary");
            Check(f.Host.Store.State.AdventurePlayers[id].FactionTravel!.Receipts.Count==64&&f.Host.Store.State.AdventurePlayers[id].Position.Map==100,"64 receipt limit leaves actor home");
            Check(Preserved(f.Host.Store.State,id)==keep,"32 real rounds preserve all non-travel earned history");
        }
        finally{await current.DisposeAsync();}
    }
    private async Task Female()
    {
        uint oldId=id;byte[] created;long at;uint femaleId;
        await using(var f=New("female-create"))
        {
            await f.Host.StartAsync();await using var w=await f.Login(false);
            var result=(await w.Call(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="少林往返女侠",
                AppearanceId=AdventureInitialPolicy.FemaleAppearanceId,Gender="female",PolicyId=AdventureInitialPolicy.FemaleId,PolicyVersion=AdventureInitialPolicy.FemaleVersion})).Json<AdventureCreateResult>();
            Check(result.Accepted&&result.Saved,"actual ordinary female creation");femaleId=result.CharacterId;created=f.Disk;at=f.Clock.GetUtcNow().ToUnixTimeMilliseconds();
        }
        try{id=femaleId;await Happy("fresh-female",created,at);}finally{id=oldId;}
    }

}
