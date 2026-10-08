using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.SkillVisual;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// Real production authentication/controller/retained controls and TCP only.
// Input file points to an already earned273 disposable checkpoint. No profile edits.
public partial class BusinessMain
{
    internal async Task RunOrdinaryCombatLiveAcceptance()
    {
        string profilePath=OS.GetEnvironment("ORDINARY_COMBAT_PROFILE"),output=OS.GetEnvironment("ORDINARY_COMBAT_OUTPUT");
        if(profilePath.Length==0||output.Length==0)throw new InvalidOperationException("ordinary_combat_private_profile_and_output_required");
        using var document=JsonDocument.Parse(File.ReadAllText(profilePath));var root=document.RootElement;
        string Str(string name)=>root.EnumerateObject().Single(p=>p.Name.Equals(name,StringComparison.OrdinalIgnoreCase)).Value.GetString()!;
        string user=Str("username"),password=Str("password");uint character=root.EnumerateObject().Single(p=>p.Name.Equals("characterId",StringComparison.OrdinalIgnoreCase)).Value.GetUInt32();
        Directory.CreateDirectory(output);var checks=new List<string>();var events=new List<ActiveSkillEvent>();
        void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks.Add(label);GD.Print("PASS ORDINARY_COMBAT_LIVE "+label);}
        async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        async Task Until(Func<bool> predicate,string label,double seconds=75)
        {DateTime until=DateTime.UtcNow.AddSeconds(seconds);while(!predicate()){if(DateTime.UtcNow>until)throw new TimeoutException(label+"; notice="+_ui.AdventureNotice+"; ordinary="+_ordinaryCombatState?.Code+"; pending="+_pendingOrdinaryCombat?.Opcode);await Frames(1);}}
        IEnumerable<Node> Nodes(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Nodes));
        Button Find(string name)=>Nodes(_ui).OfType<Button>().Single(b=>b.Name==name&&b.IsVisibleInTree());
        async Task Press(string name)
        {
            var b=Find(name);Check(!b.Disabled,"control_enabled_"+name);var point=b.GetGlobalTransformWithCanvas()*(b.Size/2);
            Check(GetViewport().GetVisibleRect().HasPoint(point),"source_control_in_viewport_"+name);
            GetViewport().GuiReleaseFocus();GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);
            GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true,Position=point,GlobalPosition=point},true);await Frames(1);
            GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=point,GlobalPosition=point},true);await Frames();
        }
        async Task VisibleCooldown(string name)
        {
            Check(!_ui.ModalOpen&&HasOrdinaryCombatOwnership&&_ordinaryTargetSelected&&_adventure.ActiveSkillReady&&_pendingActiveSkill is null&&
                _activeSkillState is {Saved:true,Hp:>0,Target.Lifecycle:"alive",PendingCastId:""}&&_activeSkillState.Gas>=1,name+"_all_non_cooldown_gates_current_with_skill_form_closed");
            long remaining=_activeSkillCooldown.RemainingMs;
            if(remaining>0)Check(Find("OrdinaryCombatCast0").Disabled&&!_ui.OrdinaryCombatCastEnabled,name+"_visible_source_slot_disabled_during_cooldown");
            await Until(()=>_activeSkillCooldown.RemainingMs==0,name+"_bounded_cooldown_zero",remaining/1000d+2);
            await Frames(2);
            Check(CanSendActiveSkill(ActiveSkillOp.Cast)&&_ui.OrdinaryCombatCastEnabled&&!Find("OrdinaryCombatCast0").Disabled,
                name+"_visible_source_slot_reenabled_within_two_frames");
        }
        async Task Capture(string name)
        {
            if(DisplayServer.GetName()=="headless")return;
            await Frames();await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            var result=GetViewport().GetTexture().GetImage().SavePng(Path.Combine(output,name+".png"));if(result!=Error.Ok)throw new Exception("capture_failed");
        }
        async Task Login()
        {
            Authenticate(user,password,false);await Until(()=>_authenticated&&_ui.Page=="characters","authenticated");
            Send(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
            await Until(()=>_inAdventure&&_adventure.IsReady&&_adventureMovement is{Moving:false,Saved:true}&&_pendingAdventureMovement is null&&_ordinaryCombatState is not null,"ordinary_scene_and_state");
        }
        async Task SelectTarget()
        {
            await Until(()=>_adventure.ActiveSkillReady&&_activeSkillState is not null&&_pendingActiveSkill is null,"original_target_ready");
            var point=_adventure.OrdinaryActiveSkillScreenPoint??throw new Exception("missing_target_screen_point");
            GetViewport().GuiReleaseFocus();
            GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);
            GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true,Position=point,GlobalPosition=point},true);
            await Frames(1);
            GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=point,GlobalPosition=point},true);
            await Frames(2);
            Check(_ordinaryTargetSelected,"original_world_target_click_selects");
        }
        ActiveSkillEventObservedForQa=e=>events.Add(e);
        await Login();
        bool initiallyLearned=OrdinaryCombatEnvelope.Owned(_ordinaryCombatState);
        var beforeActor=_cachedBusinessState!;long experience=beforeActor.Adventure!.Experience;int hp=beforeActor.Adventure.Hp;var life=beforeActor.Skills.ToArray();long? cash=beforeActor.Cash;
        Check(_ordinaryCombatState!.Enabled,"ordinary_service_enabled");
        if(!initiallyLearned)
        {
            OpenOrdinarySkills();await Until(()=>_pendingOrdinaryCombat is null,"unlearned_basic_page");
            Check(!_ui.OrdinaryCombatCastEnabled&&!Nodes(_ui).OfType<Button>().Any(b=>b.Name=="OrdinaryCombatOwned35"&&b.IsVisibleInTree()),"before_lesson_no_combat_row_or_cast");await Capture("01-unlearned");_ui.CloseModal();
            await Until(()=>_pendingStarterStory is null&&_pendingOrdinaryCombat is null&&_pendingOrdinaryGrowth is null&&_pendingAdventureMovement is null,"teacher_approach_idle");
            ApproachStarterNpc("martial-teacher");
            await Until(()=>_starterStoryReply?.Menu is{NpcKey:"martial-teacher"}&&_pendingStarterStory is null,"actual_teacher_contact");
            await Press("OrdinaryCombatLessonOpen");
            await Until(()=>_ordinaryCombatState is{CanLearn:true,Saved:true}&&_pendingOrdinaryCombat is null,"actual_lesson_contact_token");await Capture("02-new-lesson");
            await Press("OrdinaryCombatLearn");
            await Until(()=>HasOrdinaryCombatOwnership&&_pendingOrdinaryCombat is null,"saved_learning_reply_and_world_handoff");
            Check(_ordinaryCombatState!.Learned.SequenceEqual(new[]{new CombatLearnedSkill(35,1,1)}),"only_GS35_L1_owned");
            Check(_ordinaryCombatState.CombatNamespace==OrdinaryCombatContract.Namespace,"new_training_namespace_explicit");
        }
        _ui.CloseModal();OpenOrdinarySkills();await Until(()=>_pendingOrdinaryCombat is null,"owned_journal_refresh");
        Check(Find("OrdinaryCombatOwned35").IsVisibleInTree(),"original_basic_page_shows_saved_owned_skill");await Capture("03-owned-basic");_ui.CloseModal();
        await Until(()=>_activeSkillState is {Enabled:true,IsolatedQaProfile:false,Saved:true}&&_pendingActiveSkill is null,"ordinary_active_snapshot");
        Check(_adventure.ActiveSkillMonster?.ModelPath==ActiveSkillMonsterAssets.Model&&_adventure.Player?.ModelPath==TrainingAssets.Model,"verified_original_male1_and_monster_assets");
        Check(_adventure.ActiveSkillMonster!.ResolveSourceSocket("$hit/0") is not null,"original_defender_hit_socket");
        Check(!_ordinaryTargetSelected&&!CanSendActiveSkill(ActiveSkillOp.Cast),"target_required_before_cast");
        var targetPosition=_activeSkillState!.Target!.Position;
        MoveAdventure(new Vec3(targetPosition.X+.6f,targetPosition.Y,targetPosition.Z));await Until(()=>_pendingAdventureMovement is null&&_adventureMovement is{Moving:false,Saved:true}&&HasOrdinaryCombatOwnership&&_activeSkillState is not null&&_pendingActiveSkill is null,"ordinary_click_move_and_state_rebind",150);
        Check(!_ordinaryTargetSelected,"movement_clears_target_selection");await SelectTarget();
        // A target press released over UI must not swallow the next ground click.
        var targetPoint=_adventure.OrdinaryActiveSkillScreenPoint!.Value;
        var skillButton=Find("OrdinaryCombatCast0");var uiPoint=skillButton.GetGlobalTransformWithCanvas()*(skillButton.Size/2);
        GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true,Position=targetPoint,GlobalPosition=targetPoint},true);
        GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=uiPoint,GlobalPosition=uiPoint},true);await Frames();
        Check(!_ordinaryTargetPressed,"release_over_source_UI_retires_target_gesture");
        var origin=_adventure.PlayerScreenPoint!.Value;
        var groundPoint=new[]{origin+new Vector2(120,60),origin+new Vector2(-120,60),origin+new Vector2(100,-70)}.First(point=>
            GetViewport().GetVisibleRect().HasPoint(point)&&!Jianxia2.Client.World.SourceClickGesture.IsPointerOverGui(GetViewport(),point)&&!_adventure.TryOrdinaryActiveSkillTarget(point)&&_adventure.TryDestination(point,out _));
        long movementBefore=_adventureSequence;
        GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true,Position=groundPoint,GlobalPosition=groundPoint},true);await Frames(1);
        GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=groundPoint,GlobalPosition=groundPoint},true);await Frames();
        Check(_adventureSequence>movementBefore,"fresh_ground_click_after_UI_release_is_not_swallowed");
        await Until(()=>_pendingAdventureMovement is null&&_adventureMovement is{Moving:false,Saved:true},"gesture_ground_movement_settled",150);
        MoveAdventure(new Vec3(targetPosition.X+.6f,targetPosition.Y,targetPosition.Z));await Until(()=>_pendingAdventureMovement is null&&_adventureMovement is{Moving:false,Saved:true}&&HasOrdinaryCombatOwnership&&_activeSkillState is not null&&_pendingActiveSkill is null,"return_from_gesture_check",150);
        await SelectTarget();targetPoint=_adventure.OrdinaryActiveSkillScreenPoint!.Value;
        GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true,Position=targetPoint,GlobalPosition=targetPoint},true);
        OpenOrdinarySkills();_ui.CloseModal();
        GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=targetPoint,GlobalPosition=targetPoint},true);await Frames();
        Check(!_ordinaryTargetPressed,"modal_open_close_between_target_down_up_retires_gesture");
        await Until(()=>_pendingOrdinaryCombat is null,"post_modal_state_read");await SelectTarget();
        // Send explicit cast then movement in the same input turn. The first
        // cast acknowledgment can arrive only after local movement retirement.
        await VisibleCooldown("interrupt_input_ready");
        int gasBeforeInterrupt=_activeSkillState!.Gas!.Value;long interruptedSequence=_activeSkillState.NextCastSequence;
        Find("OrdinaryCombatCast0").EmitSignal(Button.SignalName.Pressed);
        var position=_adventureMovement!.Position;MoveAdventure(new Vec3(position.X+.2f,position.Y,position.Z));
        Check(_activeSkillState is null&&!_ordinaryTargetSelected,"movement_retires_inflight_cast_ack_and_selection");
        await Until(()=>_pendingAdventureMovement is null&&_adventureMovement is{Moving:false,Saved:true}&&HasOrdinaryCombatOwnership&&_activeSkillState is not null&&_pendingActiveSkill is null,"interrupted_cast_world_rebind",150);
        Check(_activeSkillState!.NextCastSequence==interruptedSequence+1&&_activeSkillState.Gas==gasBeforeInterrupt-1,"interruption_preserves_single_server_debit");
        Check(_activeSkillState.PendingCastId.Length==0&&_activeSkillState.Events.Any(e=>e.Kind=="Interrupted"),"server_confirms_movement_interruption");
        Check(_adventure.ActiveSkillVisual!.ChantCount==0&&_adventure.ActiveSkillVisual.ImpactCount==0,"late_cast_and_snapshot_do_not_replay_retired_effects");
        await SelectTarget();
        Task? videoCapture=null;
        if(DisplayServer.GetName()!="headless"&&OS.GetEnvironment("ORDINARY_COMBAT_VIDEO")=="1")
        {
            _activeLiveOutput=output;_activeLiveTimingOnly=OS.GetEnvironment("ORDINARY_COMBAT_NATIVE_VIDEO")=="1";
            var capturePosition=DisplayServer.WindowGetPosition();var captureSize=DisplayServer.WindowGetSize();
            File.WriteAllText(Path.Combine(output,"capture-region.json"),JsonSerializer.Serialize(new{x=capturePosition.X,y=capturePosition.Y,width=captureSize.X,height=captureSize.Y,viewportOnly=true}));
            _activeLiveCapture=true;videoCapture=CaptureActiveSkillFrames();
            if(_activeLiveTimingOnly)await Until(()=>File.Exists(Path.Combine(output,"capture-started.json")),"native_viewport_video_started",15);
        }
        int firstEvent=events.Count;int gas=_activeSkillState!.Gas!.Value;long nextSequence=_activeSkillState.NextCastSequence;
        await VisibleCooldown("cast_control_ready");await Press("OrdinaryCombatCast0");
        for(int repeat=0;repeat<8;repeat++)CastActiveSkill();
        await Until(()=>_pendingActiveSkill is null&&_activeSkillState?.NextCastSequence==nextSequence+1,"matched_cast_reply_handoff");
        Check(events.Skip(firstEvent).Count(e=>e.Kind=="Cast")==1,"accepted_current_cast_plays_once");
        Check(_activeSkillState!.Gas==gas-1,"server_resource_debit_once");
        Check(_adventure.ActiveSkillVisual!.ChantCount>=1,"source_skill_sl_3011_m1_started");await Capture("04-accepted-cast");
        await Until(()=>_activeSkillState?.PendingCastId=="","server_cast_terminal");
        Check(events.Any(e=>e.Kind is "Damage" or "Miss"),"server_outcome_received");
        Check(events.Where(e=>e.Kind=="Damage").All(e=>events.Any(h=>h.Kind=="Hurt"&&h.ImpactId==e.ImpactId&&h.Damage==e.Damage)),"hurt_receipts_match_damage_without_double_subtraction");
        await Capture("05-server-outcome");
        for(int cast=0;cast<8&&_activeSkillState!.Target!.Hp>0&&_activeSkillState.Gas>0;cast++)
        {
            await SelectTarget();await VisibleCooldown("next_explicit_cooldown_ready");long sequence=_activeSkillState.NextCastSequence;
            await Press("OrdinaryCombatCast0");await Until(()=>_pendingActiveSkill is null&&_activeSkillState!.NextCastSequence==sequence+1&&_activeSkillState.PendingCastId=="","next_cast_resolved");
        }
        Check(_activeSkillState!.Target is{Hp:0,Lifecycle:"dead"}&&!_ui.OrdinaryCombatCastEnabled&&!_ordinaryTargetSelected,"server_death_disables_target_and_skill");
        Check(_adventure.ActiveSkillMonster!.Dead,"original_target_death_reconciled");
        Check(events.Any(e=>e.StageSkillId is 177 or 178&&e.Kind is "Damage" or "Miss"),"child_stage_has_actual_server_damage_or_miss_within_unchanged_range");
        await Capture("06-target-death");
        if(videoCapture is not null)
        {
            await ToSignal(GetTree().CreateTimer(1),SceneTreeTimer.SignalName.Timeout);_activeLiveCapture=false;await videoCapture;
            if(_activeLiveTimingOnly)
            {
                File.WriteAllText(Path.Combine(output,"capture-complete.json"),JsonSerializer.Serialize(new{utc=DateTimeOffset.UtcNow,gameplayComplete=true}));
                await Until(()=>File.Exists(Path.Combine(output,"capture-stopped.json")),"native_viewport_video_stopped_before_logout",15);
            }
        }
        int finalGas=_activeSkillState.Gas!.Value,finalEvents=events.Count;long finalSequence=_activeSkillState.NextCastSequence;
        Check(_cachedBusinessState!.Adventure!.Hp==hp&&_cachedBusinessState.Adventure.Experience==experience&&_cachedBusinessState.Cash==cash&&_cachedBusinessState.Skills.SequenceEqual(life),"ordinary_HP_EXperience_cash_and_life_skill_authorities_unchanged");
        Logout();await Until(()=>!_authenticated&&_ui.Page=="login"&&!_logoutPending,"logout_retirement");
        Check(_ordinaryCombatState is null&&_activeSkillState is null&&!_ordinaryTargetSelected,"logout_clears_ownership_and_presentation");await Login();
        await Until(()=>_activeSkillState is {Saved:true,Target.Lifecycle:"dead"}&&_pendingActiveSkill is null,"relogin_authoritative_dead_target");
        Check(_activeSkillState!.Gas==finalGas&&_activeSkillState.NextCastSequence==finalSequence,"relogin_preserves_gas_and_cast_sequence");
        Check(events.Count==finalEvents&&_adventure.ActiveSkillVisual!.ChantCount==0&&_adventure.ActiveSkillVisual.ImpactCount==0,"relogin_history_does_not_replay_casts_or_VFX");await Capture("07-relogin");
        File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,events,initiallyLearned,rendered=DisplayServer.GetName()!="headless",provenance="Actual ordinary server through production controller and retained controls. No injected packet, local resource grant, or direct profile edit."},new JsonSerializerOptions{WriteIndented=true}));
        GD.Print("ORDINARY_COMBAT_LIVE_PASS "+checks.Count);
    }
}
