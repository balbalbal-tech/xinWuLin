using Godot;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Explicit synthetic authority permutations over one actually sent loopback
    // Commit. This is not a real registered Host, save, reward, or live outcome.
    private async Task RunQuest283CommitBarrierProbe(Action<bool,string> check, Action setup,
        Quest283State source, BusinessActorState actor, AdventureMovementState movement, AdventureWorldState world)
    {
        var listener = new TcpListener(IPAddress.Loopback,0); listener.Start();
        const long beforeRevision=2757, afterRevision=2758;
        actor=actor with { Saved=true,Revision=beforeRevision,Adventure=actor.Adventure! with { Revision=beforeRevision,Experience=2930 } };
        world=world with { Self=world.Self with { Revision=beforeRevision,Experience=2930 } };
        var originalObserver = _quest283FlowForQa;
        var flow = new List<Quest283FlowObservation>();
        _quest283FlowForQa = flow.Add;
        TcpClient? peer = null;
        try
        {
            var accepting = listener.AcceptTcpClientAsync();
            check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"commit_barrier_isolated_transport_connected");
            peer = await accepting;
            var before = source with { ActorRevision=beforeRevision,PlayerRevision=beforeRevision,PositionRevision=beforeRevision,Experience=2930 };
            var origin = movement with { PositionRevision=beforeRevision };
            async Task<Packet> Read(ushort opcode)
            {
                using var timeout = new CancellationTokenSource(5000);
                var packet = await FrameCodec.ReadAsync(peer!.GetStream(),timeout.Token) ?? throw new IOException("commit_barrier_peer_closed");
                check(packet.Opcode==opcode,"commit_barrier_actual_sender_"+opcode); return packet;
            }
            async Task<Quest283Reply> Begin()
            {
                if (!_connection.Connected)
                {
                    peer?.Dispose(); var reconnect = listener.AcceptTcpClientAsync();
                    check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"commit_barrier_reconnected_after_safety_failure");
                    peer = await reconnect;
                }
                setup(); CloseStarterStory(false); _pending.Clear(); _pendingAdventureWorld=null;
                _cachedBusinessState=actor;
                _quest283State=before; _adventureMovement=origin; _adventureWorld=world with { Movement=origin };
                if (!_adventure.ReadyFor(origin,_authenticationGeneration,"initial"))
                {
                    _adventure.Apply(actor,origin,_authenticationGeneration,"initial"); _adventure.ApplyWorld(_adventureWorld);
                    ulong readyBy=Time.GetTicksMsec()+120000;
                    while(!_adventure.ReadyFor(origin,_authenticationGeneration,"initial"))
                    {
                        if(_adventure.Phase=="failed"||Time.GetTicksMsec()>readyBy)throw new InvalidOperationException("commit_barrier_reloaded_native_scene");
                        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                    }
                }
                _quest283View="npc"; _quest283IntentDeadline=0; flow.Clear();
                var command = new Quest283CommitRequest { OperationId=Guid.NewGuid().ToString("N"),Action=Quest283Contract.Accept,
                    Generation=1,ExpectedActorRevision=beforeRevision,ExpectedPlayerRevision=beforeRevision,ExpectedPositionRevision=beforeRevision,
                    MovementSession=origin.Session,MapEpoch="initial",MenuToken=new('a',64) };
                check(SendQuest283(Quest283Op.Commit,command,Quest283Contract.Yesou),"commit_barrier_fixture_actually_sends_commit");
                var issued=(await Read(Quest283Op.Commit)).Json<Quest283CommitRequest>();
                check(_pendingQuest283?.Request.RequestId==issued.RequestId&&_quest283SentCommits.ContainsKey(issued.RequestId),
                    "commit_barrier_fixture_tracks_only_actual_sent_identity");
                return new() { RequestId=issued.RequestId,RequestOpcode=Quest283Op.Commit,OperationId=issued.OperationId,
                    Accepted=true,Saved=true,State=before with { ActorRevision=afterRevision,PlayerRevision=afterRevision,PositionRevision=afterRevision,
                        Phase="accepted",AcceptanceOperationId=issued.OperationId,AcceptanceReceiptSha256=new('a',64),
                        Task=before.Task with { Accepted=true,CanAccept=false,ObjectiveMet=true } } };
            }
            void Reply(Quest283Reply reply)=>Handle(new(Quest283Op.Reply,WireJson.Encode(reply)));
            void Actor()=>_cachedBusinessState=actor with { Revision=afterRevision,Adventure=actor.Adventure! with { Revision=afterRevision } };
            void Movement()=>_adventureMovement=origin with { PositionRevision=afterRevision };
            void World()
            {
                _adventureMovement=origin with { PositionRevision=afterRevision };
                _adventureWorld=world with { Sequence=2,Self=world.Self with { Revision=afterRevision },Movement=_adventureMovement };
            }
            async Task Success(string label)
            {
                GD.Print("COMMIT_BARRIER_ORDER "+label+" "+System.Text.Json.JsonSerializer.Serialize(flow));
                check(_pendingQuest283 is null&&_quest283State?.Phase=="accepted"&&
                    flow.Count(e=>e.Kind=="consumed"&&e.Opcode==Quest283Op.Commit)==1&&
                    flow.Count(e=>e.Kind=="ui_success"&&e.Opcode==Quest283Op.Commit)==1,
                    "commit_barrier_exact_authority_consumes_once_"+label);
                // Existing post-success refreshes happen only AFTER consumption.
                await Read(BusinessOp.StateRequest); await Read(AdventureOp.WorldRequest);
                check(!flow.Any(e=>e.Kind=="sent"&&e.Opcode==Quest283Op.StateRequest),"commit_barrier_no2450_workaround_"+label);
            }
            // This order selector only makes each old-production failure the
            // first assertion of its own red run. Both variants always execute.
            var failureKinds=OS.GetEnvironment("QUEST283_HELD_FAILURE_FIRST")=="result" ? new[]{"result","reply"} : new[]{"reply","result"};
            foreach(string kind in failureKinds)
            {
                var reply=await Begin(); Reply(reply); var pending=_pendingQuest283!;
                ulong sent=pending.Sent, deadline=_quest283IntentDeadline;
                if(kind=="reply") Reply(reply with { Accepted=false,Saved=false,State=null,Code="quest283_menu_expired" });
                else Handle(new(Op.Result,WireJson.Encode(new ActionResult { RequestId=reply.RequestId,RequestOpcode=Quest283Op.Commit,
                    Success=false,Error="quest283_menu_expired" })));
                check(ReferenceEquals(pending,_pendingQuest283)&&_pending.ContainsKey(reply.RequestId)&&
                    _pendingQuest283!.Sent==sent&&_quest283IntentDeadline==deadline&&
                    _quest283State?.Phase=="unaccepted"&&!flow.Any(e=>e.Kind is "consumed" or "ui_success" or "closed"),
                    "commit_barrier_held_success_survives_ordinary_"+kind+"_without_owner_renewal");
                // World-first verifies the held original survives until BOTH facts.
                World();Quest283MovementObserved();check(_pendingQuest283 is not null,"commit_barrier_conflict_still_waits_actor_"+kind);
                Actor();Quest283MovementObserved();await Success("held-negative-"+kind);
                check(_quest283State?.AcceptanceReceiptSha256==new string('a',64),"commit_barrier_conflict_keeps_first_receipt_"+kind);
            }
            foreach(string order in new[]{"RAW","RWA","ARW","AWR","WRA","WAR","MRWA","MRAW","AMRW","RAMW"})
            {
                var reply=await Begin();
                for(int i=0;i<order.Length;i++)
                {
                    switch(order[i]) { case 'R':Reply(reply);break;case 'A':Actor();break;case 'W':World();break;case 'M':Movement();break; }
                    Quest283MovementObserved();
                    if(i<order.Length-1)check(_pendingQuest283 is not null&&_quest283State?.Phase=="unaccepted"&&
                        !flow.Any(e=>e.Kind=="ui_success"),"commit_barrier_partial_order_cannot_ack_"+order+"_"+i);
                }
                await Success(order);
                Reply(reply);Quest283MovementObserved();
                check(flow.Count(e=>e.Kind=="ui_success")==1&&_pendingQuest283 is null,"commit_barrier_duplicate_after_success_stays_retired_"+order);
            }
            {
                var reply=await Begin();Reply(reply);var pending=_pendingQuest283;ulong sent=pending!.Sent;
                Reply(reply);Reply(reply with { State=reply.State! with { AcceptanceReceiptSha256=new('b',64) } });
                check(ReferenceEquals(pending,_pendingQuest283)&&_pendingQuest283!.Sent==sent&&
                    flow.Count(e=>e.Kind=="duplicate_held_commit")==1&&flow.Any(e=>e.Kind=="rejected_held_commit_conflict"),
                    "commit_barrier_duplicates_cannot_replace_reply_or_renew_owner");
                Actor();World();Quest283MovementObserved();await Success("held-duplicate");
                check(_quest283State?.AcceptanceReceiptSha256==new string('a',64),"commit_barrier_first_exact_reply_is_retained");
            }
            foreach(string reason in new[]{"unknown-id","wrong-operation","actor-plus2","player-plus2","experience","replay"})
            {
                var reply=await Begin();var bad=reason switch {
                    "unknown-id"=>reply with { RequestId=Guid.NewGuid().ToString("N") },
                    "wrong-operation"=>reply with { OperationId=Guid.NewGuid().ToString("N") },
                    "actor-plus2"=>reply with { State=reply.State! with { ActorRevision=afterRevision+1 } },
                    "player-plus2"=>reply with { State=reply.State! with { PlayerRevision=afterRevision+1,PositionRevision=afterRevision+1 } },
                    "experience"=>reply with { State=reply.State! with { Experience=500 } },
                    _=>reply with { WasReplay=true } };
                Reply(bad);
                check(!flow.Any(e=>e.Kind=="held_commit_for_exact_authority")&&_pendingQuest283 is not null&&_quest283State?.Phase=="unaccepted",
                    "commit_barrier_rejects_unproved_reply_"+reason);
                Reply(reply);Actor();World();Quest283MovementObserved();await Success(reason);
            }
            foreach(string kind in new[]{"reply","result"})
            foreach(string code in new[]{"quest283_cold_reload_required","not_selected"})
            {
                var reply=await Begin();Reply(reply);var connection=_connection;
                if(kind=="reply") Reply(reply with { Accepted=false,Saved=true,State=null,Code=code });
                else Handle(new(Op.Result,WireJson.Encode(new ActionResult { RequestId=reply.RequestId,RequestOpcode=Quest283Op.Commit,
                    Success=false,Error=code })));
                check(!ReferenceEquals(connection,_connection)&&!_authenticated&&_selected==0&&_pendingQuest283 is null&&
                    _quest283SentCommits.Count==0&&!flow.Any(e=>e.Kind=="ui_success"),
                    "commit_barrier_held_success_never_masks_safety_"+kind+"_"+code);
            }
            foreach(bool replyFirst in new[]{false,true})
            foreach(string reason in new[]{"close","connection","authentication","selection","generation","map-epoch","new-intent","position","sequence",
                "moving","death","actor-plus2","world-plus2","actor-wrong-experience","world-wrong-experience","actor-position","actor-unsaved","deadline"})
            {
                var reply=await Begin();if(replyFirst)Reply(reply);
                switch(reason)
                {
                    case "close":CloseQuest283();break;case "connection":_connectionGeneration++;break;
                    case "authentication":_authenticationGeneration++;break;case "selection":_selected=2;break;
                    case "generation":_cachedBusinessState=actor with { Generation=2 };break;
                    case "map-epoch":_travelState=_travelState! with { MapEpoch=new('e',64) };break;
                    case "new-intent":_quest283Epoch++;break;
                    case "position":_adventureMovement=origin with { Position=origin.Position with { X=origin.Position.X+1 } };break;
                    case "sequence":_adventureMovement=origin with { LastSequence=origin.LastSequence+1 };break;
                    case "moving":_adventureMovement=origin with { Moving=true };break;
                    case "death":_adventureWorld=_adventureWorld! with { Self=world.Self with { Hp=0 } };break;
                    case "actor-plus2":_cachedBusinessState=actor with { Revision=afterRevision+1,Adventure=actor.Adventure! with { Revision=afterRevision+1 } };break;
                    case "world-plus2":_adventureWorld=_adventureWorld! with { Self=world.Self with { Revision=afterRevision+1 } };break;
                    case "actor-wrong-experience":Actor();_cachedBusinessState=_cachedBusinessState! with { Adventure=_cachedBusinessState.Adventure! with { Experience=1 } };break;
                    case "world-wrong-experience":World();_adventureWorld=_adventureWorld! with { Self=_adventureWorld.Self with { Experience=1 } };break;
                    case "actor-position":_cachedBusinessState=actor with { X=actor.X+1 };break;
                    case "actor-unsaved":_cachedBusinessState=actor with { Saved=false };break;
                    case "deadline":_quest283IntentDeadline=Time.GetTicksMsec();break;
                }
                Quest283MovementObserved();Reply(reply);
                check(_pendingQuest283 is null&&_quest283State?.Phase=="unaccepted"&&
                    !flow.Any(e=>e.Kind=="ui_success"),"commit_barrier_retires_without_gain_"+reason+"_"+replyFirst);
            }
        }
        finally
        {
            _quest283FlowForQa=originalObserver;_connection.Disconnect(false);peer?.Dispose();listener.Stop();
            CloseStarterStory(false);_pending.Clear();setup();
            // ReadyFor proves scene binding, not the latest position revision.
            // The safety cases reloaded native2757 while Setup restores the
            // next fixture's controller3. Restore its view facts even if ready.
            _adventure.Apply(_cachedBusinessState!,movement,_authenticationGeneration,"initial");_adventure.ApplyWorld(_adventureWorld!);
            if(!_adventure.ReadyFor(movement,_authenticationGeneration,"initial"))
            {
                ulong readyBy=Time.GetTicksMsec()+120000;
                while(!_adventure.ReadyFor(movement,_authenticationGeneration,"initial"))
                {
                    if(_adventure.Phase=="failed"||Time.GetTicksMsec()>readyBy)throw new InvalidOperationException("commit_barrier_restored_native_scene");
                    await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
            }
        }
    }
}
