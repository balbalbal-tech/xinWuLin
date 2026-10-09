using Godot;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // An isolated scripted transport verifies production senders. This is not a
    // registered Host and deliberately denies Commit; it awards no fixture state.
    private async Task RunQuest283SenderProbe(Action<bool,string> check, Action setup, Quest283State state,
        Quest283Menu menu, BusinessActorState actor, AdventureMovementState movement,
        AdventureWorldState world, FactionTravelState travel)
    {
        setup(); CloseStarterStory(false); _pending.Clear();
        var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start();
        try
        {
            var accept = listener.AcceptTcpClientAsync();
            check(await _connection.ConnectAsync("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port), "actual_sender_isolated_loopback_connected");
            using var peer = await accept;
            async Task<Packet> Read(ushort opcode)
            {
                using var limit = new CancellationTokenSource(5000);
                var packet = await FrameCodec.ReadAsync(peer.GetStream(), limit.Token) ?? throw new IOException("quest283_probe_peer_closed");
                check(packet.Opcode == opcode, "actual_sender_opcode_" + opcode); return packet;
            }
            async Task Deliver(ushort opcode, object value)
            {
                await FrameCodec.WriteJsonAsync(peer.GetStream(), opcode, value);
                ulong until = Time.GetTicksMsec() + 4000;
                while (_connection.Incoming.IsEmpty)
                { if (Time.GetTicksMsec() >= until) throw new TimeoutException("quest283_probe_receive"); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
                while (_connection.Incoming.TryDequeue(out var packet)) Handle(packet);
            }
            OpenQuest283Npc("yesou");
            var read = (await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            check(read.RequestId.Length == 32 && _pendingQuest283?.Request.RequestId == read.RequestId, "actual_state_sender_tracks_request");
            await Deliver(Quest283Op.Reply, new Quest283Reply { RequestId=read.RequestId, RequestOpcode=Quest283Op.StateRequest, Accepted=true, Saved=true, State=state });
            var opened = (await Read(Quest283Op.Open)).Json<Quest283OpenRequest>();
            check(_adventure.Player?.NpcFacingHeldForQa==true&&Math.Abs(Mathf.AngleDifference(_adventure.Player.NpcHeadingForQa,-Mathf.Pi/2))<.0001,
                "quest283_actual_open_dispatch_uses_integrated_native_npc_facing_once");
            _adventure.Player!.SetSourceHeading(45);float replyHeading=_adventure.Player.NpcHeadingForQa;

            check(opened.NpcKey == "yesou" && opened.Generation == state.Generation && opened.ExpectedActorRevision == state.ActorRevision &&
                opened.ExpectedPlayerRevision == state.PlayerRevision && opened.ExpectedPositionRevision == state.PositionRevision &&
                opened.MovementSession == state.MovementSession && opened.MapEpoch == state.MapEpoch, "actual_open_sender_uses_verified_owner_revisions");
            await Deliver(Quest283Op.Reply, new Quest283Reply { RequestId=opened.RequestId, RequestOpcode=Quest283Op.Open, Accepted=true, Saved=true, State=state with { Menu=menu } });
            check(_quest283PresentedMenu is not null && _pendingQuest283 is null, "actual_open_reply_owns_retained_task_menu");
            check(_adventure.Player!.NpcHeadingForQa==replyHeading,"quest283_open_reply_never_refaces_native_actor");

            var shown = _quest283PresentedMenu!; var task = _quest283State!.Task;
            _quest283State=_quest283State with { Menu=menu with { ExpiresUnixMs=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()-1 } };
            CommitQuest283(shown, task, false);
            check(_pendingQuest283 is null && !peer.GetStream().DataAvailable,"actual_expired_token_cannot_dispatch_commit");
            _quest283State=_quest283State with { Menu=menu };
            CommitQuest283(shown with { }, task, false);
            check(_pendingQuest283 is null && !peer.GetStream().DataAvailable,"copied_menu_callback_does_not_own_actual_commit");
            CommitQuest283(shown, task, false);
            var command = (await Read(Quest283Op.Commit)).Json<Quest283CommitRequest>();
            check(command.OperationId.Length == 32 && command.OperationId != command.RequestId && command.Action == "accept" && command.MenuToken == menu.Token &&
                command.Generation == state.Generation && command.ExpectedActorRevision == state.ActorRevision && command.ExpectedPlayerRevision == state.PlayerRevision &&
                command.ExpectedPositionRevision == state.PositionRevision && command.MovementSession == state.MovementSession && command.MapEpoch == state.MapEpoch,
                "actual_commit_sender_separates_rpc_and_durable_operation");
            check(_quest283SentCommits.TryGetValue(command.RequestId, out var sent) && sent.Request is Quest283CommitRequest saved && saved.OperationId == command.OperationId,
                "actual_commit_sender_retains_safety_identity_without_fixture_injection");
            CommitQuest283(shown, task, false);
            for (int i=0;i<3;i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            check(!peer.GetStream().DataAvailable && _pendingQuest283?.Request.RequestId == command.RequestId, "actual_double_commit_emits_no_second_request");
            await Deliver(Quest283Op.Reply, new Quest283Reply { RequestId=command.RequestId, RequestOpcode=Quest283Op.Commit, OperationId=command.OperationId,
                Accepted=false, Saved=true, Code="qa_isolated_no_mutation", State=state });
            check(_pendingQuest283 is null && _quest283PresentedMenu is null && _quest283State?.Phase == "unaccepted" &&
                _cachedBusinessState!.Revision == actor.Revision && _adventureWorld!.Self.Experience == world.Self.Experience,
                "scripted_commit_denial_never_awards_or_changes_authority");

            CommitQuest283(shown, task, false);
            for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            check(_pendingQuest283 is null&&!peer.GetStream().DataAvailable,"retired_actual_menu_callback_cannot_resubmit");

            // Explicit capacity fixture: one genuine sent record above plus 31
            // synthetic historical entries. The 33rd dispatch must not reach TCP.
            var issued=_quest283SentCommits[command.RequestId];
            while(_quest283SentCommits.Count<Quest283SafetyBudget)
            { string id=Guid.NewGuid().ToString("N");_quest283SentCommits[id]=issued with { Request=issued.Request with { RequestId=id } }; }
            check(_quest283SentCommits.Count==32&&!SendQuest283(Quest283Op.Commit,new Quest283CommitRequest())&&_pendingQuest283 is null&&!peer.GetStream().DataAvailable,
                "bounded_safety_ledger_rejects_33rd_write_without_sending_or_evicting");
            check(RequestQuest283State(),"full_safety_ledger_still_allows_authoritative_read");
            read=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            await Deliver(Quest283Op.Reply,new Quest283Reply { RequestId=read.RequestId,RequestOpcode=Quest283Op.StateRequest,Accepted=true,Saved=true,State=state });
            RetireQuest283();check(_quest283SentCommits.Count==0&&RequestQuest283State(),"owner_retirement_clears_ledger_and_allows_new_request");
            read=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            await Deliver(Quest283Op.Reply,new Quest283Reply { RequestId=read.RequestId,RequestOpcode=Quest283Op.StateRequest,Accepted=true,Saved=true,State=state });

            // One current Yesou-menu target gets one auxiliary read. It cannot
            // reopen a closed menu or be retried every frame after timeout.
            setup();CloseStarterStory(false);_pending.Clear();
            var yesouMenu=new StarterStoryMenu(menu.Token,1,1,10,"yesou","野叟",24849,1116,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000,[]);
            _starterStoryView="npc";_starterStoryReply=new(){Accepted=true,Saved=true,Menu=yesouMenu};_quest283RefreshWanted=true;
            ProcessQuest283();read=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            check(_quest283StarterRefreshRpc==read.RequestId,"current_yesou_menu_dispatches_one_auxiliary_read");
            await Deliver(Quest283Op.Reply,new Quest283Reply{RequestId=read.RequestId,RequestOpcode=Quest283Op.StateRequest,Accepted=true,Saved=true,State=state});
            _quest283RefreshWanted=true;for(int i=0;i<4;i++)ProcessQuest283();
            check(_pendingQuest283 is null&&!peer.GetStream().DataAvailable,"same_yesou_revision_target_never_retries_per_frame");
            _starterStoryReply=_starterStoryReply with{Menu=yesouMenu with{Session=new string('b',64)}};ProcessQuest283();
            read=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            CloseStarterStory(false);await Deliver(Quest283Op.Reply,new Quest283Reply{RequestId=read.RequestId,RequestOpcode=Quest283Op.StateRequest,Accepted=true,Saved=true,State=state});
            check(_starterStoryView==""&&_quest283View==""&&_pendingQuest283 is null,"late_yesou_auxiliary_reply_never_reopens_closed_menu");
            _starterStoryView="npc";_starterStoryReply=new(){Accepted=true,Saved=true,Menu=yesouMenu};_quest283RefreshWanted=true;
            ProcessQuest283();read=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            _pendingQuest283=_pendingQuest283! with{Sent=unchecked(Time.GetTicksMsec()-5000UL)};ProcessQuest283();_quest283RefreshWanted=true;ProcessQuest283();
            check(_pendingQuest283 is null&&!peer.GetStream().DataAvailable,"expired_yesou_read_same_target_stays_retired");
            CloseStarterStory(false);

            var accepted = state with { ActorRevision=100, PlayerRevision=100, Phase="accepted", AcceptanceOperationId=new string('2',32),
                AcceptanceReceiptSha256=new string('a',64), Task=state.Task with { Accepted=true, ObjectiveMet=true, CanAccept=false } };
            var story = Quest283ProbeStory(accepted);
            check(StarterStoryEnvelope.StateValid(story), "deferred_fixture_preserves_twenty_original_tasks_and_seventeen_receipts");
            void StorySetup()
            {
                setup(); CloseStarterStory(false); _pending.Clear(); _starterStoryReply=null; _quest283State=null;
                _cachedBusinessState=actor with { Revision=100, Adventure=actor.Adventure! with { Revision=100 } };
                _adventureWorld=world with { Self=world.Self with { Revision=100 } };
                _travelState=travel with { ActorRevision=100, PlayerRevision=100 };
            }
            StarterStoryReply StoryReply(string id) => new() { RequestId=id, RequestOpcode=StarterStoryOp.StateRequest, Enabled=true, Accepted=true, Saved=true,
                SwitchPolicy="new-explicit-starter261-282-enable-v1", State=story,
                InventoryContext=new(menu.Token,1,1,100,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000) };
            StorySetup(); OpenStarterInventory();
            var inventory = (await Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
            _pendingTravel=new(FactionTravelOp.StateRequest,new EmptyRequest(),_connectionGeneration,_authenticationGeneration,_travelEpoch,1,1,movement.Session,Time.GetTicksMsec());
            await Deliver(StarterStoryOp.Reply, StoryReply(inventory.RequestId));
            check(_quest283DeferredStory is not null && _quest283ReconcileRequest.Length == 0 && _pendingQuest283 is null && !peer.GetStream().DataAvailable,
                "old_story_waits_while_foreign_busy_without_consuming_read_attempt");
            _pendingTravel=null; ProcessQuest283();
            var corroboration = (await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            check(_quest283ReconcileRequest == inventory.RequestId, "deferred_story_records_only_actual_independent_read");
            await Deliver(Quest283Op.Reply, new Quest283Reply { RequestId=corroboration.RequestId, RequestOpcode=Quest283Op.StateRequest, Accepted=true, Saved=true, State=accepted });
            check(_pendingStarterStory is null && _starterStoryReply?.State?.Task3359 == 21 && _starterStoryReply.State.Tasks.Count == 20 &&
                _starterStoryReply.State.JournalRewards!.Receipts.Count == 17 && _starterStoryView == "inventory", "same_owner_revision_independent_state_releases_old_inventory");
            StorySetup();_quest283State=accepted;OpenStarterInventory();inventory=(await Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
            _pendingStarterStory=_pendingStarterStory! with { Sent=unchecked(Time.GetTicksMsec()-5000UL) };
            await Deliver(StarterStoryOp.Reply,StoryReply(inventory.RequestId));
            check(_pendingStarterStory is null&&_starterStoryReply is null&&_starterStoryView=="","cached_quest_fact_cannot_release_expired_old_story_owner");
            check(!peer.GetStream().DataAvailable,"cached_expired_story_emits_no_reconciliation_retry");
            StorySetup();_quest283State=accepted;OpenStarterInventory();inventory=(await Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
            await Deliver(StarterStoryOp.Reply,StoryReply(inventory.RequestId));
            check(_pendingStarterStory is null&&_starterStoryReply?.State?.Task3359==21&&_starterStoryView=="inventory"&&!peer.GetStream().DataAvailable,
                "new_story_owner_reuses_verified_cache_without_renewing_old_owner");
            StorySetup(); OpenStarterInventory(); inventory=(await Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
            await Deliver(StarterStoryOp.Reply, StoryReply(inventory.RequestId));
            corroboration=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            await Deliver(Quest283Op.Reply,new Quest283Reply { RequestId=corroboration.RequestId, RequestOpcode=Quest283Op.StateRequest, Accepted=true, Saved=true,
                State=accepted with { ActorRevision=101, PlayerRevision=101 } });
            check(_pendingStarterStory?.Id == inventory.RequestId && _starterStoryReply is null, "different_revision_cannot_join_old_story_to_new_quest_state");
            for (int i=0;i<4;i++) { ProcessQuest283(); await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame); }
            check(_pendingQuest283 is null && !peer.GetStream().DataAvailable, "mismatched_reconciliation_never_retries_sent_read");
            StorySetup(); OpenStarterInventory(); inventory=(await Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
            await Deliver(StarterStoryOp.Reply,StoryReply(inventory.RequestId));
            corroboration=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            _pendingStarterStory=_pendingStarterStory! with { Sent=unchecked(Time.GetTicksMsec()-5000UL) };
            await Deliver(Quest283Op.Reply,new Quest283Reply { RequestId=corroboration.RequestId, RequestOpcode=Quest283Op.StateRequest, Accepted=true, Saved=true, State=accepted });
            check(_pendingStarterStory is null && _starterStoryView == "" && _starterStoryReply is null, "expired_old_story_cannot_be_revived_by_fresh_independent_state");
            StorySetup(); OpenStarterInventory(); inventory=(await Read(StarterStoryOp.StateRequest)).Json<EmptyRequest>();
            await Deliver(StarterStoryOp.Reply,StoryReply(inventory.RequestId));
            corroboration=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            _cachedBusinessState=_cachedBusinessState! with { Generation=2 }; _adventureMovement=movement with { CharacterGeneration=2 };
            await Deliver(Quest283Op.Reply,new Quest283Reply { RequestId=corroboration.RequestId, RequestOpcode=Quest283Op.StateRequest, Accepted=true, Saved=true, State=accepted });
            check(_quest283State is null && _starterStoryReply is null, "old_generation_independent_reply_cannot_release_deferred_inventory");

            setup(); CloseStarterStory(false); _pending.Clear(); OpenQuest283Npc("yesou");
            read=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            await Deliver(Op.Result,new ActionResult { RequestId=read.RequestId,RequestOpcode=Quest283Op.StateRequest,Success=false,Error="operation_unavailable_in_business_profile" });
            for(int i=0;i<4;i++){ProcessQuest283();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
            check(_quest283Unavailable&&_pendingQuest283 is null&&!peer.GetStream().DataAvailable&&_ui.AdventureNotice.Contains("尚未提供"),"actual_unregistered_reply_is_explicit_and_has_no_retry");

            setup(); CloseStarterStory(false); _pending.Clear(); OpenQuest283Npc("yesou");
            read=(await Read(Quest283Op.StateRequest)).Json<Quest283StateRequest>();
            await Deliver(Quest283Op.Reply,new Quest283Reply { RequestId=read.RequestId,RequestOpcode=Quest283Op.StateRequest,Accepted=true,Saved=true,State=state });
            opened=(await Read(Quest283Op.Open)).Json<Quest283OpenRequest>();
            menu=menu with { ExpiresUnixMs=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()+30000 };
            await Deliver(Quest283Op.Reply,new Quest283Reply { RequestId=opened.RequestId,RequestOpcode=Quest283Op.Open,Accepted=true,Saved=true,State=state with { Menu=menu } });
            CommitQuest283(_quest283PresentedMenu!,_quest283State!.Task,false);
            command=(await Read(Quest283Op.Commit)).Json<Quest283CommitRequest>();
            var physical=_connection;CloseQuest283();
            check(_quest283SentCommits.ContainsKey(command.RequestId),"actual_sent_commit_safety_identity_survives_close");
            await Deliver(Op.Result,new ActionResult { RequestId=command.RequestId,RequestOpcode=Quest283Op.Commit,Success=false,Error="business_cold_reload_required" });
            check(!ReferenceEquals(physical,_connection)&&!_authenticated&&_quest283SentCommits.Count==0,"actual_sent_closed_commit_fatal_forces_cold_login_and_clears_safety_owner");

        }
        finally { _connection.Disconnect(false); listener.Stop(); CloseStarterStory(false); _pending.Clear(); setup(); }
    }

    private static StarterStoryState Quest283ProbeStory(Quest283State quest)
    {
        Dictionary<int,(string From,string To)> routes=new(){[261]=("yesou","yesou"),[262]=("yesou","weapons"),[263]=("weapons","weapons"),[264]=("weapons","mens-clothing"),[266]=("mens-clothing","accessories"),[268]=("accessories","medicine"),[269]=("medicine","general-store"),[270]=("general-store","yesou"),[271]=("yesou","city-guard"),[272]=("city-guard","martial-teacher"),[273]=("martial-teacher","martial-teacher"),[274]=("martial-teacher","martial-teacher"),[275]=("martial-teacher","restaurant"),[276]=("restaurant","escort"),[277]=("escort","yesou"),[278]=("yesou","storage"),[279]=("storage","storage"),[280]=("storage","baixiaosheng"),[281]=("baixiaosheng","yesou"),[282]=("yesou","yesou")};
        var tasks=routes.Select(r=>new StarterStoryTaskState(r.Key,"source-task",r.Value.From,r.Value.To,false,true,true,false,false,"","",[],[])).ToArray();
        var rewards=tasks.Where(t=>t.TaskId>=264).Select((t,i)=>new TaskJournalRewardReceipt(t.TaskId,i+1,TaskJournalReceiptRules.MaximumExperience(t.TaskId),TaskJournalReceiptRules.ExpectedCash(t.TaskId),TaskJournalReceiptRules.ExpectedItem(t.TaskId) is {} reward ? [new TaskJournalItemReceipt(i+1,1,reward.PrizeId,reward.Name,reward.Quantity)] : [])).ToArray();
        return new(1,1,100,1,0,0,30,0,1000,21,0,tasks,[],1,StarterStoryEnvelope.CityCatalog,"new-original-citytour264-272-unopened-rewards-v1",1,2)
        {
            Quest283=new(Quest283Contract.Policy,Quest283Contract.SourcePrizeSha256,1,1,100,100,quest.Phase,quest.AcceptanceOperationId,quest.AcceptanceReceiptSha256,"","",0),
            StarterTraining=new("starter-training-targets-v1","0df625e0d71249c1a7b31e66f4022482151bebd3e1dcb01cfbe42e200d4006f7",true,3,3,true,1),
            StarterTown=new("new-original-starter274-278-atomic-v1","86c437a2f7185f115e62953311ebc47412e60529925fb4cb74f6e2904cabe85a",true,[7001,7002],true,1,null),
            NoviceHunting=new("new-novice279-282-finite-hunting-v1","3862333bd45c21529acbd49ae43374566fee5c05f1d4409010484708798decc3",true,true),
            JournalRewards=new(1,1,100,rewards)
        };
    }
}
