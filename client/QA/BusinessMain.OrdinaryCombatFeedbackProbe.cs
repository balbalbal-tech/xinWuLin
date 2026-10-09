using Godot;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;

// Explicit isolated wire fixtures pass through real FrameCodec, GameConnection,
// BusinessMain.Handle and production ownership checks. This is not a game server,
// authentication test, original GS execution, mouse test, or visual screenshot.
public partial class BusinessMain
{
    internal async Task RunOrdinaryCombatFeedbackProbe()
    {
        const bool native=true;
        SetProcess(false);_ui.PrepareOrdinaryCombatLifeProbeUi();
        int checks=0; long worldSequence=0;bool rebuildHud=true;
        void Check(bool ok,string name)
        {if(!ok)throw new InvalidOperationException(name);checks++;GD.Print("PASS SKILL_FEEDBACK "+name);}
        async Task Until(Func<bool> ready,string name)
        {
            var deadline=DateTime.UtcNow.AddSeconds(120);
            while(!ready())
            {if(DateTime.UtcNow>deadline)throw new TimeoutException(name);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        }
        using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
        TcpClient? peer=null;
        async Task Connect()
        {
            var accept=listener.AcceptTcpClientAsync();
            Check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"isolated_real_tcp_connected");
            peer?.Dispose();peer=await accept;peer.NoDelay=true;
        }
        async Task Ingress(ushort opcode,Versioned value)
        {
            await FrameCodec.WriteJsonAsync(peer!.GetStream(),opcode,(object)value);
            await Until(()=>!_connection.Incoming.IsEmpty,"fixture_arrives_through_real_reader");
            while(_connection.Incoming.TryDequeue(out var packet))Handle(packet);
        }
        ActiveSkillState Snapshot(long revision=1,int hp=100,int generation=1,string? session=null)=>new()
        {
            CharacterId=7,Generation=generation,Revision=1,PlayerRevision=revision,Enabled=true,Saved=true,
            CompatibilityPolicy=OrdinaryCombatContract.Policy,Provenance="isolated ordinary combat lifecycle fixture",
            Hp=hp,MaxHp=100,Gas=10,MaxGas=10,SkillId=35,SkillLevel=1,NextCastSequence=1,
            MovementSession=session??new('a',32),PositionRevision=revision,CasterPosition=new(125.556f,0,52.4006f),
            LearnedSkills=[new(35,1,1),new(36,1,1)],
            Target=new(3500000001,1,1,10001,120,120,"alive",new(126.1f,0,52.4006f),0,0,0)
        };
        OrdinaryCombatState Ownership(ActiveSkillState skill)=>new()
        {
            CharacterId=skill.CharacterId,Generation=skill.Generation,ActorRevision=2,PlayerRevision=skill.PlayerRevision,
            Enabled=true,Saved=true,PolicyId=OrdinaryCombatContract.Policy,CombatNamespace=OrdinaryCombatContract.Namespace,
            MovementSession=skill.MovementSession,PositionRevision=skill.PositionRevision,Learned=[new(35,1,1),new(36,1,1)],Combat=skill
        };
        AdventureWorldState World(long revision,int hp,long? position=null)=>new()
        {
            CharacterId=7,CharacterGeneration=_cachedBusinessState!.Generation,Sequence=++worldSequence,
            PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,
            GsMap=100,ClientMap=10025,MapName="泉州",Saved=true,
            Self=_cachedBusinessState.Adventure! with{Revision=revision,Hp=hp},
            Movement=_adventureMovement! with{PositionRevision=position??revision},Npcs=[]
        };
        async Task Setup(int generation=1,string? session=null)
        {
            CloseActiveSkills();RetireOrdinaryCombat();RetireAdventureWorld();RetireOrdinaryGrowth();
            _pending.Clear();_pendingAdventureMovement=null;_pendingStarterStory=null;_pendingStarterTraining=null;_pendingNoviceHunting=null;
            _selected=7;_authenticated=true;_leaving=false;_inAdventure=true;
            var skill=Snapshot(generation:generation,session:session);
            var player=new AdventurePlayerSummary{CharacterId=7,CharacterGeneration=generation,Revision=1,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,
                PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new('b',64)};
            _cachedBusinessState=new(){CharacterId=7,Generation=generation,GsMap=100,Revision=2,Level=1,Name="战斗生命周期隔离验证",Saved=true,Adventure=player};
            _adventureMovement=new(){CharacterId=7,CharacterGeneration=generation,PositionRevision=1,Session=skill.MovementSession,
                PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,NavigationSha256=AdventureEnvelope.NavigationHash,GsMap=100,ClientMap=10025,
                XQ16=1607L*65536,YQ16=2970L*65536,Position=skill.CasterPosition,Destination=skill.CasterPosition,Saved=true,Speed=4};
            _travelState=new(){CharacterId=7,Generation=generation,PlayerRevision=1,ActorRevision=2,Enabled=false,Saved=true,Phase="disabled",GsMap=100,ClientMap=10025,
                ProfileId=AdventureEnvelope.MovementPolicy,ProfileRevision=1,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256,
                NavigationSha256=AdventureEnvelope.NavigationHash,MovementSession=skill.MovementSession,MapEpoch="initial"};
            if(rebuildHud){_ui.ShowAdventureWorld(_cachedBusinessState);rebuildHud=false;}
            OrdinaryGrowthActorObserved(_cachedBusinessState);
            _ordinaryCombatState=Ownership(skill);_ordinaryCombatFresh=true;_ordinaryCombatNeedsRefresh=false;_ordinaryCombatNextRead=ulong.MaxValue;
            _ui.ObserveOrdinaryCombat(_ordinaryCombatState);
            if(native)
            {
                _adventure.Apply(_cachedBusinessState,_adventureMovement,_authenticationGeneration,"initial");
                await Until(()=>_adventure.Phase!="loading","native_source_scene_ready");
                Check(_adventure.IsReady&&_adventure.Player?.SourceMeshCount>0,"actual_original_player_and_quanzhou_loaded");
            }
            await Ingress(AdventureOp.World,World(1,100) with{RequestId=WorldRequest()});
            _activeSkillOpen=_ordinaryActiveSkill=true;
            string id=Arm(ActiveSkillOp.StateRequest);
            await Ingress(ActiveSkillOp.State,skill with{RequestId=id});
            Check(_activeSkillState is {Hp:100}&&_pendingActiveSkill is null,"live_baseline_ingress_admitted");
            if(native)Check(_adventure.ActiveSkillReady&&_adventure.ActiveSkillVisual!.ChantCount==0,"native_baseline_no_historical_chant");
            _ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();
        }
        string WorldRequest()
        {
            string id=Guid.NewGuid().ToString("N");
            _pending[id]=new(AdventureOp.WorldRequest,_connectionGeneration,_authenticationGeneration,_selected);
            TrackAdventureWorldRequest(id,AdventureOp.WorldRequest);return id;
        }
        string Arm(ushort opcode,int skill=35)
        {
            string id=Guid.NewGuid().ToString("N");_activeRequestedSkill=skill;
            _pending[id]=new(opcode,_connectionGeneration,_authenticationGeneration,_selected);TrackActiveSkillRequest(id,opcode);return id;
        }
        async Task<Packet> Outgoing()
        {using var stop=new CancellationTokenSource(5000);return await FrameCodec.ReadAsync(peer!.GetStream(),stop.Token)??throw new Exception("loopback_closed");}
        static IEnumerable<Node> Nodes(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Nodes));
        Control Slot(int skill)=>Nodes(_ui).OfType<Control>().Single(n=>n.Name==(skill==35?"OrdinaryCombatSourceSlot":"OrdinaryCombatSourceSlot36"));
        Button Button(int skill)=>Nodes(Slot(skill)).OfType<Button>().First();
        string Text(int skill)=>Button(skill).TooltipText;
        string Cd(int skill)=>SourcePrefabView.ChildComponent<Label>(Slot(skill),"$CDTime")!.Text;
        SourcePrefabImage Mask(int skill)=>SourcePrefabView.ChildComponent<SourcePrefabImage>(Slot(skill),"$SpellCD")!;
        Control MaskNode(int skill)=>SourcePrefabView.ChildNamed(Slot(skill),"$SpellCD")!;
        void DisabledBoth(string cause,string label)
        {
            foreach(int skill in new[]{35,36})Check(Button(skill).Disabled&&Text(skill).Contains(cause),label+"_"+skill);
        }
        async Task NextFrame()
        {await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);ProcessActiveSkillCooldown();}
        async Task ActiveCooldownRetirement(string retirement)
        {
            if(retirement is not("close" or "null-observe" or "death"))throw new ArgumentException("unknown_retirement_case");
            await Setup();
            var cooling=_activeSkillState! with{RequestId="",Revision=_activeSkillState.Revision+1,ServerTimeMs=1000,CooldownUntilMs=9000};
            Check(ActiveSkillEnvelope.Valid(cooling),retirement+"_active_cooldown_fixture_valid");
            await Ingress(ActiveSkillOp.Changed,cooling);
            Check(_activeSkillState?.Revision==cooling.Revision&&_activeSkillCooldown.HasSnapshot,retirement+"_active_cooldown_received_through_tcp");
            long before=_activeSkillCooldown.RemainingMs;
            float fill35=Mask(35).Fill,fill36=Mask(36).Fill;
            foreach(int skill in new[]{35,36})
                Check(before>0&&Cd(skill).Length>0&&MaskNode(skill).Visible&&Mask(skill).Fill>0&&Button(skill).Disabled,
                    retirement+"_active_cooldown_hud_nonzero_before_retirement_"+skill);
            await ToSignal(GetTree().CreateTimer(.12),SceneTreeTimer.SignalName.Timeout);ProcessActiveSkillCooldown();
            long after=_activeSkillCooldown.RemainingMs;
            Check(after>0&&after<before&&Mask(35).Fill>0&&Mask(35).Fill<fill35&&Mask(36).Fill>0&&Mask(36).Fill<fill36,
                retirement+"_active_cooldown_actually_progresses_before_retirement");
            var old35=Button(35);var old36=Button(36);int ui35=0,ui36=0;
            Action on35=()=>ui35++;Action<int> on36=_=>ui36++;
            _ui.OrdinaryCombatCastRequested+=on35;_ui.OrdinaryCombatSkillCastRequested+=on36;
            try
            {
                if(retirement=="close")CloseActiveSkills();
                else if(retirement=="null-observe")_ui.ObserveOrdinaryCombat(null);
                else await Ingress(AdventureOp.World,World(2,0));
                // No frame or timer is awaited between retirement and these
                // checks. These are the actual old source nodes and signals.
                foreach(int skill in new[]{35,36})
                    Check(Cd(skill)==""&&Mask(skill).Fill==0&&!MaskNode(skill).Visible&&Button(skill).Disabled,
                        retirement+"_active_cooldown_clears_hud_same_frame_"+skill);
                Check(!_ui.OrdinaryCombatCastEnabled,retirement+"_active_cooldown_retires_local_cast_gate_same_frame");
                if(retirement is "null-observe" or "death")
                    Check(!Slot(35).Visible&&!Slot(36).Visible,retirement+"_active_cooldown_hides_retired_slots_same_frame");
                old35.EmitSignal(BaseButton.SignalName.Pressed);old36.EmitSignal(BaseButton.SignalName.Pressed);
                Check(ui35==0&&ui36==0&&!peer!.GetStream().DataAvailable,
                    retirement+"_active_cooldown_old_raw_signals_emit_no_intents_or_packets_same_frame");
                if(retirement=="close")await CaptureSkillFeedbackGui("05-close-cleared",35,"重新同步");
                // Observe(null) deliberately changes only the UI. Do not run
                // the controller refresh here: it still owns a live snapshot.
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Check(ui35==0&&ui36==0&&!peer!.GetStream().DataAvailable,
                    retirement+"_active_cooldown_old_raw_signals_queue_no_later_packets");
            }
            finally{_ui.OrdinaryCombatCastRequested-=on35;_ui.OrdinaryCombatSkillCastRequested-=on36;}
        }
        async Task GuiWalkthrough()
        {
            await Setup();
            Check(!Button(35).Disabled&&!Button(36).Disabled,"gui_fresh_authority_owns_both_skills");
            Button(36).EmitSignal(BaseButton.SignalName.Pressed);
            var packet=await Outgoing();var cast=packet.Json<ActiveSkillCastRequest>();
            Check(packet.Opcode==ActiveSkillOp.Cast&&cast.SkillId==36,"gui_real_tcp_explicit36_intent");
            DisabledBoth("等待服务器确认","gui_pending_same_frame");
            await NextFrame();DisabledBoth("等待服务器确认","gui_pending_next_frame");
            await CaptureSkillFeedbackGui("01-pending",35,"等待服务器确认");
            var cooling=_activeSkillState! with{RequestId="",Revision=2,ServerTimeMs=1000,CooldownUntilMs=9000};
            await Ingress(ActiveSkillOp.Reply,new ActiveSkillReply{RequestId=cast.RequestId,RequestOpcode=ActiveSkillOp.Cast,Accepted=false,Code="active_cooldown",State=cooling,Saved=true});
            await NextFrame();DisabledBoth("武功共用冷却中","gui_nonzero_cooldown");
            Check(Cd(35).Length>0&&Cd(36).Length>0&&Mask(35).Fill>0&&Mask(36).Fill>0,"gui_both_original_cd_masks_nonzero");
            await CaptureSkillFeedbackGui("02-shared-cooldown",35,"武功共用冷却中");
            await Until(()=>_activeSkillCooldown.RemainingMs==0,"gui_real_monotonic_expiry");ProcessActiveSkillCooldown();
            Check(!peer!.GetStream().DataAvailable,"gui_cd_expiry_never_queues_cast");
            await Ingress(ActiveSkillOp.Changed,cooling with{Revision=3,ServerTimeMs=9000,Gas=0});
            await NextFrame();DisabledBoth("怒气不足","gui_authoritative_zero_gas");
            await CaptureSkillFeedbackGui("03-zero-gas",35,"怒气不足");
            CloseActiveSkills();_activeSkillOpen=_ordinaryActiveSkill=true;
            string legacy=Arm(ActiveSkillOp.StateRequest);
            await Ingress(ActiveSkillOp.State,Snapshot() with{RequestId=legacy,LearnedSkills=null});
            _ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();
            Check(!Button(35).Disabled&&Button(36).Disabled&&Text(36).Contains("等待迦叶腿服务器授权同步"),"gui_tcp_legacy35_does_not_authorize36");
            await CaptureSkillFeedbackGui("04-no-36-authority",36,"等待迦叶腿服务器授权同步");
            await ActiveCooldownRetirement("close");
            CompleteSkillFeedbackGuiCapture();
            GD.Print($"SKILL_FEEDBACK_GUI_PASS checks={checks} captures=5 realTcp=true syntheticAuthority=true actualDisplay=true mouseClickAcceptance=false");
        }
        try
        {
            await Connect();
            if(SkillFeedbackGuiCaptureEnabled){await GuiWalkthrough();return;}
            string retirement=OS.GetEnvironment("SKILL_FEEDBACK_CASE");
            if(retirement.Length>0)
            {
                await ActiveCooldownRetirement(retirement);
                GD.Print($"SKILL_FEEDBACK_RETIREMENT_PASS case={retirement} checks={checks} native=true realTcp=true syntheticAuthority=true rendered=false");
                return;
            }
            await Setup();
            Check(!Button(35).Disabled&&!Button(36).Disabled,"fresh_current_authority_enables_each_owned_skill");
            Check(Text(35).Contains("罗汉拳1级")&&Text(36).Contains("迦叶腿1级"),"source_slots_keep_individual_skill_names");
            int gas=_activeSkillState!.Gas!.Value;long sequence=_activeSkillState.NextCastSequence;
            Button(36).EmitSignal(BaseButton.SignalName.Pressed);
            var sent=await Outgoing();var request=sent.Json<ActiveSkillCastRequest>();
            Check(sent.Opcode==ActiveSkillOp.Cast&&request.SkillId==36,"explicit_original_slot_sends_correct_skill_once");
            DisabledBoth("等待服务器确认","pending_same_frame_has_reason");
            await NextFrame();DisabledBoth("等待服务器确认","pending_next_frame_keeps_reason");
            for(int i=0;i<5;i++){Button(35).EmitSignal(BaseButton.SignalName.Pressed);Button(36).EmitSignal(BaseButton.SignalName.Pressed);ProcessActiveSkillCooldown();}
            await NextFrame();Check(!peer!.GetStream().DataAvailable&&_activeSkillState.Gas==gas&&_activeSkillState.NextCastSequence==sequence,"disabled_clicks_no_queued_intent_request_or_local_debit");
            var cooling=_activeSkillState with{RequestId="",Revision=2,ServerTimeMs=1000,CooldownUntilMs=2000};
            Check(ActiveSkillEnvelope.Valid(cooling),"synthetic_refused_authority_fixture_valid");
            await Ingress(ActiveSkillOp.Reply,new ActiveSkillReply{RequestId=request.RequestId,RequestOpcode=ActiveSkillOp.Cast,Accepted=false,Code="active_cooldown",State=cooling,Saved=true});
            DisabledBoth("武功共用冷却中","refusal_cooldown_same_frame");await NextFrame();DisabledBoth("武功共用冷却中","cooldown_next_frame_reason");
            long before=_activeSkillCooldown.RemainingMs;
            await ToSignal(GetTree().CreateTimer(.08),SceneTreeTimer.SignalName.Timeout);ProcessActiveSkillCooldown();
            long after=_activeSkillCooldown.RemainingMs;Check(after<before&&after>0,"existing_monotonic_clock_advances_without_request");
            Check(Cd(35)==Cd(36)&&Cd(35).Length>0,"both_authored_cd_labels_show_same_projection");
            Check(SourcePrefabView.ChildComponent<SourcePrefabImage>(Slot(35),"$SpellCD")!.Fill>0,"authored_cd_mask_retained");
            await Ingress(ActiveSkillOp.Changed,cooling);Check(_activeSkillCooldown.RemainingMs<=after,"duplicate_authority_does_not_restart_projection");
            await Until(()=>_activeSkillCooldown.RemainingMs==0,"existing_projection_expiry");ProcessActiveSkillCooldown();
            Check(!Button(35).Disabled&&!Button(36).Disabled&&Cd(35)==""&&Cd(36)=="","expiry_opens_only_current_explicit_input");
            Check(!peer.GetStream().DataAvailable&&_activeSkillState.Gas==gas,"expiry_does_not_send_or_spend");
            var empty=cooling with{Revision=3,ServerTimeMs=2000,Gas=0};await Ingress(ActiveSkillOp.Changed,empty);
            DisabledBoth("怒气不足","authoritative_empty_resource_same_frame");await NextFrame();DisabledBoth("怒气不足","empty_resource_next_frame");
            await Ingress(ActiveSkillOp.Changed,cooling);DisabledBoth("怒气不足","older_rich_snapshot_cannot_restore_resource_feedback");
            Check(_activeSkillState.Gas==0&&!peer.GetStream().DataAvailable,"feedback_never_replenishes_or_polls_resource");
            await Setup();_ordinaryTargetSelected=false;RefreshOrdinaryCombatCast();DisabledBoth("请点击练习目标选中","no_target_selected_reason");
            _ordinaryTargetSelected=true;
            var dead=_activeSkillState! with{RequestId="",Revision=2,Target=_activeSkillState.Target! with{Revision=2,Hp=0,Lifecycle="dead"}};
            await Ingress(ActiveSkillOp.Changed,dead);DisabledBoth("目标已击倒","dead_target_not_caster_reason");Check(!_ordinaryTargetSelected&&!OrdinaryCombatDeathBlocked,"dead_target_clears_selection_only");
            await Setup();var gone=_activeSkillState! with{RequestId="",Revision=2,Target=_activeSkillState.Target! with{Revision=2,Lifecycle="despawned"}};
            await Ingress(ActiveSkillOp.Changed,gone);DisabledBoth("目标已离场","despawned_target_reason");
            await Setup();_ordinaryRabbitSelection=new(ActiveSkillEnvelope.RabbitPolicy,"owned-novice-rabbit",7,1,1,1,1,100,10025);RefreshOrdinaryCombatCast();
            DisabledBoth("当前目标已失效","absent_typed_target_reason");Check(!Text(35).Contains("练习目标 120/120"),"missing_rabbit_does_not_fall_back_to_training_target");
            await Setup();CloseActiveSkills();_activeSkillOpen=_ordinaryActiveSkill=true;
            string legacyRequest=Arm(ActiveSkillOp.StateRequest);
            await Ingress(ActiveSkillOp.State,Snapshot() with{RequestId=legacyRequest,LearnedSkills=null});
            _ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();
            Check(!Button(35).Disabled&&Button(36).Disabled&&Text(36).Contains("等待迦叶腿服务器授权同步"),"legacy35_snapshot_does_not_imply36_authority");
            Button(36).EmitSignal(BaseButton.SignalName.Pressed);await NextFrame();Check(!peer.GetStream().DataAvailable,"missing36_authority_does_not_emit35_or36_intent");
            await Setup();_ui.ShowOrdinarySkills();RefreshOrdinaryCombatCast();DisabledBoth("请先关闭当前窗口","modal_block_has_specific_reason");_ui.CloseModal();
            RefreshOrdinaryCombatCast();Check(!Button(35).Disabled,"closing_modal_rechecks_current_gate");
            int ui35=0,ui36=0;_ui.OrdinaryCombatCastRequested+=()=>ui35++;_ui.OrdinaryCombatSkillCastRequested+=_=>ui36++;
            CloseActiveSkills();DisabledBoth("重新同步","close_retires_both_buttons_same_frame");Check(Cd(35)==""&&Cd(36)=="","close_removes_old_countdown");
            Button(35).EmitSignal(BaseButton.SignalName.Pressed);Button(36).EmitSignal(BaseButton.SignalName.Pressed);
            Check(ui35==0&&ui36==0&&!peer.GetStream().DataAvailable,"closed_buttons_raw_signals_do_not_emit_ui_intents_or_packets");
            await Setup();_ui.ObserveOrdinaryCombat(null);
            Check(Button(35).Disabled&&Button(36).Disabled&&!Slot(35).Visible&&!Slot(36).Visible&&!_ui.OrdinaryCombatCastEnabled,"owner_retirement_disables_hidden_buttons_same_frame");
            Button(35).EmitSignal(BaseButton.SignalName.Pressed);Button(36).EmitSignal(BaseButton.SignalName.Pressed);
            Check(ui35==0&&ui36==0&&!peer.GetStream().DataAvailable,"hidden_retired_buttons_raw_signals_do_not_emit_intents_or_packets");
            await Setup();
            // Keep two old Nodes alive through a same-frame HUD replacement.
            // Their callbacks must not act with the new slot's authority.
            var old35=Button(35);var old36=Button(36);
            _ui.ShowAdventureWorld(_cachedBusinessState!);_ui.ObserveOrdinaryCombat(_ordinaryCombatState);RefreshOrdinaryCombatCast();
            Check(!Button(35).Disabled&&!ReferenceEquals(old35,Button(35)),"new_hud_receives_current_authority");
            old35.EmitSignal(BaseButton.SignalName.Pressed);old36.EmitSignal(BaseButton.SignalName.Pressed);
            Check(ui35==0&&ui36==0&&!peer.GetStream().DataAvailable,"retained_old_hud_nodes_cannot_borrow_new_slot_authority");
            string lateId=Arm(ActiveSkillOp.StateRequest);var late=_activeSkillState!;
            await Ingress(AdventureOp.World,World(2,0));DisabledBoth("角色已倒地","death_feedback_same_frame");
            await NextFrame();ProcessOrdinaryCombat();DisabledBoth("角色已倒地","death_feedback_next_frame");
            Check(_activeSkillState is null&&Cd(35)==""&&Cd(36)=="","death_removes_old_state_and_countdown");
            await Ingress(ActiveSkillOp.State,late with{RequestId=lateId});await Ingress(ActiveSkillOp.Changed,late with{RequestId=""});
            await Ingress(AdventureOp.World,World(2,100));ProcessOrdinaryCombat();DisabledBoth("角色已倒地","late_packets_and_same_revision_alive_do_not_revive_feedback");
            await Ingress(AdventureOp.World,World(3,1));
            Check(!OrdinaryCombatDeathBlocked&&Button(35).Disabled&&Button(36).Disabled,"newer_alive_world_still_requires_fresh_skill_authority");
            _ordinaryCombatNextRead=0;RequestOrdinaryCombatState();var ownerRequest=(await Outgoing()).Json<EmptyRequest>();
            var revived=Snapshot(3,hp:1);await Ingress(OrdinaryCombatOp.State,Ownership(revived) with{RequestId=ownerRequest.RequestId});
            var freshRequest=(await Outgoing()).Json<EmptyRequest>();
            await Ingress(ActiveSkillOp.State,late with{RequestId=lateId});Check(_pendingActiveSkill?.Id==freshRequest.RequestId&&Button(35).Disabled,"old_reply_cannot_consume_revived_pending_or_enable");
            await Ingress(ActiveSkillOp.State,revived with{RequestId=freshRequest.RequestId});DisabledBoth("请点击练习目标选中","revival_requires_new_target_selection");
            _ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();Check(!Button(35).Disabled&&!Button(36).Disabled,"fresh_revived_selection_restores_both_skills");
            await Setup();late=_activeSkillState!;lateId=Arm(ActiveSkillOp.StateRequest);InvalidateOrdinaryCombat();
            Check(Button(35).Disabled&&Button(36).Disabled&&Cd(35)==""&&!Slot(35).Visible,"map_context_invalidation_retires_hud_immediately");
            await Ingress(ActiveSkillOp.State,late with{RequestId=lateId});Check(_activeSkillState is null&&Button(35).Disabled,"late_map_reply_cannot_restore_hud");
            await Setup();late=_activeSkillState!;lateId=Arm(ActiveSkillOp.StateRequest);RetireConnection();rebuildHud=true;
            Check(!_ui.OrdinaryCombatCastEnabled&&_activeSkillState is null&&!_activeSkillCooldown.HasSnapshot,"connection_retirement_clears_feedback_authority");
            await Connect();await Setup(session:new('d',32));var current=_activeSkillState;
            await Ingress(ActiveSkillOp.State,late with{RequestId=lateId});await Ingress(ActiveSkillOp.Changed,late with{RequestId=""});
            Check(ReferenceEquals(current,_activeSkillState)&&!Button(35).Disabled&&!Button(36).Disabled,"reconnect_rejects_old_owner_packets_and_uses_fresh_authority");
            foreach(string retired in new[]{"close","null-observe","death"})await ActiveCooldownRetirement(retired);
            CompleteSkillFeedbackGuiCapture();
            GD.Print($"SKILL_FEEDBACK_PASS checks={checks} native=true realTcp=true gameServer=false syntheticAuthority=true rendered=false");
        }
        finally{peer?.Dispose();_connection.Disconnect(false);}
    }
}
