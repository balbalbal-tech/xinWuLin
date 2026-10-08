using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// QA-only input driver: production authentication, controller, original retained
// controls and real viewport mouse down/up. No skill signal or cast method calls,
// synthetic packets, saved-state edits, resource grants, seed changes or actor IDs.
public partial class BusinessMain
{
    private string _liveRabbitOutput="";
    private readonly List<string> _liveRabbitChecks=[];
    private readonly List<object> _liveRabbitTimeline=[];
    internal async Task RunLiveRabbitAcceptance()
    {
        _liveRabbitOutput=OS.GetEnvironment("LIVE_RABBIT_OUTPUT");
        string profile=OS.GetEnvironment("LIVE_RABBIT_PROFILE");
        if(_liveRabbitOutput.Length==0||profile.Length==0)throw new InvalidOperationException("live_rabbit_private_fixture_required");
        Directory.CreateDirectory(_liveRabbitOutput);
        using var auth=JsonDocument.Parse(File.ReadAllText(profile));
        JsonElement Auth(string name)=>auth.RootElement.EnumerateObject().Single(p=>p.Name.Equals(name,StringComparison.OrdinalIgnoreCase)).Value;
        string username=Auth("username").GetString()!,password=Auth("password").GetString()!;
        uint character=Auth("characterId").GetUInt32();int mainId=Auth("targetId").GetInt32();
        int actualFirstEmitterAnchorSamples=0;var impactSource=LuohanSourceData.Load();var firstEmitterIds=new[]{impactSource.Layers[1].Id,impactSource.Layers[2].Id};
        bool logicalCanonicalRootHpOne=false,renderedCanonicalRootHpOne=false;var events=new List<ActiveSkillEvent>();var replies=new List<(ushort Opcode,bool Accepted,bool Replay,long Revision)>();
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);_liveRabbitChecks.Add(name);GD.Print("PASS LIVE_RABBIT_NATIVE "+name);}
        void Save(string name,object data)=>File.WriteAllText(Path.Combine(_liveRabbitOutput,name),JsonSerializer.Serialize(data,new JsonSerializerOptions{WriteIndented=true}));
        async Task Frames(int n=2){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        async Task Until(Func<bool> condition,string name,double seconds=90)
        {var deadline=DateTime.UtcNow.AddSeconds(seconds);while(!condition()){if(DateTime.UtcNow>deadline)throw new TimeoutException(name+"; notice="+_ui.AdventureNotice+"; active="+_activeSkillState?.Code+"; pending="+_pendingActiveSkill?.Opcode+"; rabbit="+_pendingNoviceHunting?.Opcode);await Frames(1);}}
        async Task Pause(double seconds)=>await ToSignal(GetTree().CreateTimer(seconds),SceneTreeTimer.SignalName.Timeout);
        IEnumerable<Node> Nodes(Node node)=>new[]{node}.Concat(node.GetChildren().SelectMany(Nodes));
        Label RabbitLabel(int id)=>Nodes(_adventure).OfType<Label>().Single(l=>l.Name=="StarterTargetStatus"+id);
        Button FindButton(string name)=>Nodes(_ui).OfType<Button>().Single(b=>b.Name==name&&b.IsVisibleInTree());
        void Down(Vector2 p,bool twice=false)=>GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true,DoubleClick=twice,Position=p,GlobalPosition=p},true);
        void Up(Vector2 p)=>GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=p,GlobalPosition=p},true);
        void Motion(Vector2 p)=>GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p,ButtonMask=MouseButtonMask.Left},true);
        async Task Click(Vector2 point,string reason)
        {
            Check(GetViewport().GetVisibleRect().HasPoint(point),"viewport_point_"+reason);
            _liveRabbitTimeline.Add(new{utc=DateTimeOffset.UtcNow,kind="mouse-gesture",reason,x=point.X,y=point.Y});
            GetViewport().GuiReleaseFocus();Motion(point);Down(point);await Frames(1);Up(point);await Frames();
        }
        async Task Press(string name)
        {var button=FindButton(name);Check(!button.Disabled,"retained_control_enabled_"+name);await Click(button.GetGlobalTransformWithCanvas()*(button.Size/2),name);}
        async Task SendKey(Key key)
        {GetViewport().PushInput(new InputEventKey{Pressed=true,Keycode=key},true);await Frames(1);GetViewport().PushInput(new InputEventKey{Pressed=false,Keycode=key},true);await Frames();}
        async Task Capture(string name)
        {if(DisplayServer.GetName()=="headless")return;await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);using var image=GetViewport().GetTexture().GetImage();Check(image.SavePng(Path.Combine(_liveRabbitOutput,name+".png"))==Error.Ok,"captured_"+name);}
        ActiveSkillTarget Target(int id)=>_activeSkillState!.RabbitTargets.Single(t=>t.EntityId==id);
        Vector2 RabbitPoint(int id)=>_adventure.NoviceHuntingScreenPoint(id)??throw new InvalidOperationException("rabbit_screen_point_missing");
        string Stamp()=>JsonSerializer.Serialize(new{active=_activeSkillState?.Revision,player=_activeSkillState?.PlayerRevision,gas=_activeSkillState?.Gas,sequence=_activeSkillState?.NextCastSequence,eventId=_activeSkillState?.LastEventId,targets=_activeSkillState?.RabbitTargets.Select(t=>new{t.EntityId,t.Hp,t.Revision,t.Lifecycle}),movement=_adventureSequence,hunt=_rabbitTrainingState?.Revision,requests=replies.Count(r=>r.Opcode is NoviceHuntingOp.Attack or NoviceHuntingOp.Pickup),events=events.Count});
        async Task Stable()
        {await Until(()=>_adventureMovement is{Moving:false,Saved:true}&&_pendingAdventureMovement is null&&HasOrdinaryCombatOwnership&&_activeSkillState is{Saved:true,PendingCastId:""}&&_pendingActiveSkill is null&&_pendingNoviceHunting is null&&_pendingStarterStory is null&&_rabbitTrainingState?.Revision==_activeSkillState.PlayerRevision&&_activeSkillState.Target?.FetterCount==0&&_activeSkillState.RabbitTargets.All(t=>t.FetterCount==0),"all_current_authorities_and_statuses_settled");await Frames();}
        async Task Login()
        {Authenticate(username,password,false);await Until(()=>_authenticated&&_ui.Page=="characters","real_login");Send(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});await Until(()=>_inAdventure&&_adventure.IsReady&&_rabbitTrainingState is{Adopted:true}&&_activeSkillState?.RabbitTargets.Count==10,"real_world_and_ten_admitted_rabbits");await Stable();}
        async Task Approach(int id)
        {
            var target=_rabbitTrainingState!.Targets.Single(t=>t.TargetId==id).Position;
            var destinations=new[]{new Vec3(target.X+.65f,target.Y,target.Z),new Vec3(target.X-.65f,target.Y,target.Z),new Vec3(target.X,target.Y,target.Z+.65f),new Vec3(target.X,target.Y,target.Z-.65f)};
            var point=destinations.Select(p=>_adventure.ScreenPoint(p)).OfType<Vector2>().First(p=>GetViewport().GetVisibleRect().HasPoint(p)&&!SourceClickGesture.IsPointerOverGui(GetViewport(),p)&&!_adventure.TryNoviceHuntingTarget(p,out _)&&!_adventure.TryOrdinaryActiveSkillTarget(p)&&_adventure.TryDestination(p,out _));
            long sequence=_adventureSequence;await Click(point,"ground_approach_rabbit_"+id);
            Check(_adventureSequence>sequence,"real_ground_movement_intent_"+id);await Stable();
            Check(Vec3.Distance(_adventureMovement!.Position,target)<=1.5,"canonical_attack_range_"+id);
        }
        async Task Select(int id)
        {
            string before=Stamp();ulong actor=_adventure.NoviceHuntingActors[id].GetInstanceId();
            await Click(RabbitPoint(id),"select_rabbit_"+id);
            Check(_ordinaryTargetSelected&&_ordinaryRabbitSelection?.LocalId==id,"first_rabbit_click_selects_only_"+id);
            Check(Stamp()==before,"selection_has_no_server_mutation_or_other_intent_"+id);
            Check(RabbitLabel(id).Modulate==Colors.Gold&&RabbitLabel(id).Text.Contains("已选中"),"visible_gold_rabbit_selection_"+id);
            Check(_adventure.ActiveSkillMonster?.GetInstanceId()==actor,"exact_existing_rabbit_actor_borrowed_"+id);
            Check(_adventure.ActiveSkillVisual?.ImpactPlacement.Id==LuohanImpactPlacement.RabbitId,"explicit_NEW_rabbit_hit_anchor_placement_"+id);
        }
        async Task CaptureRabbitFrames()
        {
            var start=DateTimeOffset.UtcNow;int index=0;
            while(_activeLiveCapture&&IsInsideTree())
            {
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                var utc=DateTimeOffset.UtcNow;string label=RabbitLabel(mainId).Text;
                var shownRabbit=_adventure.NoviceHuntingActors[mainId];var hitSocket=shownRabbit.ResolveSourceSocket("$hit/0")!;
                var sampled=Nodes(shownRabbit).OfType<LuohanMeshImpact>().Where(fx=>!fx.Finished&&fx.Placement.Id==LuohanImpactPlacement.RabbitId).SelectMany(fx=>fx.Samples()).Where(sample=>sample.Visible).ToArray();
                var firstPair=sampled.Where(sample=>firstEmitterIds.Contains(sample.Layer)).ToArray();
                if(firstPair.Any(sample=>sample.Position.DistanceTo(hitSocket.GlobalPosition)>.00001f))throw new InvalidOperationException("live_original_first_emitter_not_on_actual_rabbit_socket");
                actualFirstEmitterAnchorSamples+=firstPair.Length;
                var liveEmitters=sampled.Select(sample=>new{sample.Layer,sample.Particle,world=sample.Position.ToString(),distanceToRealSocket=sample.Position.DistanceTo(hitSocket.GlobalPosition)}).ToArray();
                int? hp=_activeSkillState?.RabbitTargets.SingleOrDefault(t=>t.EntityId==mainId)?.Hp;
                bool rootHpOne=hp==1&&label.Contains("气血 1/50");
                if(rootHpOne&&!renderedCanonicalRootHpOne)
                {using var frame=GetViewport().GetTexture().GetImage();Check(frame.SavePng(Path.Combine(_liveRabbitOutput,"05a-rendered-root-hp1.png"))==Error.Ok,"captured_actual_root_HP1_frame");renderedCanonicalRootHpOne=true;}
                _activeLiveFrames.Add(new{frameIndex=index++,seconds=(utc-start).TotalSeconds,wallSeconds=(utc-start).TotalSeconds,wallUtc=utc,timingOnly=true,imagesCaptured=false,playerClip=_adventure.Player?.CurrentClip,targetClip=_adventure.ActiveSkillMonster?.CurrentClip,impacts=_adventure.ActiveSkillVisual?.ImpactCount,eventId=_activeSkillState?.LastEventId,canonicalRabbitHp=hp,visibleRabbitLabel=label,rootHpOne,realSocketWorld=hitSocket.GlobalPosition.ToString(),liveEmitters});
                Save("frame-times.json",_activeLiveFrames);
            }
        }
        ActiveSkillObservedForQa=s=>{string label=_adventure.NoviceHuntingActors.ContainsKey(mainId)?RabbitLabel(mainId).Text:"";if(s.RabbitTargets.SingleOrDefault(t=>t.EntityId==mainId)?.Hp==1&&label.Contains("气血 1/50"))logicalCanonicalRootHpOne=true;_liveRabbitTimeline.Add(new{utc=DateTimeOffset.UtcNow,kind="active-state",visibleMainRabbitLabel=label,playerClip=_adventure.Player?.CurrentClip,targetClip=_adventure.ActiveSkillMonster?.CurrentClip,s.Revision,s.PlayerRevision,s.PositionRevision,s.Gas,s.NextCastSequence,s.LastEventId,s.PendingCastId,targets=s.RabbitTargets.Select(t=>new{t.EntityId,t.Hp,t.Revision,t.Lifecycle})});Save("timeline.json",_liveRabbitTimeline);};
        ActiveSkillEventObservedForQa=e=>{events.Add(e);_liveRabbitTimeline.Add(new{utc=DateTimeOffset.UtcNow,kind="live-event",e});Save("validated-live-events.json",events);};
        NoviceHuntingObservedForQa=r=>{replies.Add((r.RequestOpcode,r.Accepted,r.WasReplay,r.State?.Revision??0));_liveRabbitTimeline.Add(new{utc=DateTimeOffset.UtcNow,kind="hunting-reply",r.RequestOpcode,r.Accepted,r.WasReplay,r.Code,revision=r.State?.Revision,targets=r.State?.Targets});};
        await Login();await Pause(.5);await Stable();
        Check(_activeSkillState is{Enabled:true,IsolatedQaProfile:false,Gas:>0}&&OrdinaryCombatEnvelope.Owned(_ordinaryCombatState),"genuinely_owned_finite_GS35_L1");
        Check(Target(mainId).Hp==50,"genuine_checkpoint_full_HP_rabbit");
        Check(_adventure.Player?.ModelPath==TrainingAssets.Model,"original_male1_model");
        Save("initial-authority.json",new{character,mainId,_activeSkillState!.Revision,_activeSkillState.PlayerRevision,_activeSkillState.Gas,_activeSkillState.NextCastSequence,_activeSkillState.Target,rabbits=_activeSkillState.RabbitTargets});
        await SendKey(Key.F5);await Until(()=>_ui.OrdinarySkillsOpen&&_pendingOrdinaryCombat is null,"original_skill_journal_open");
        Check(FindButton("OrdinaryCombatOwned35").IsVisibleInTree(),"retained_skill_journal_saved_GS35");await Capture("01-owned-skill-journal");await SendKey(Key.Escape);await Stable();
        int basicId=_rabbitTrainingState!.Targets.Where(t=>t.TargetId!=mainId&&t.Hp>10).OrderBy(t=>Vec3.Distance(t.Position,_adventureMovement!.Position)).First().TargetId;
        await Approach(basicId);await Select(basicId);
        var point=RabbitPoint(basicId);string unchanged=Stamp();
        Down(point);Motion(point+new Vector2(45,0));Motion(point);Up(point);await Frames();Check(Stamp()==unchanged&&!_ordinaryTargetPressed,"drag_return_cannot_attack");
        Down(point);Down(point);Up(point);await Frames();Check(Stamp()==unchanged&&!_ordinaryTargetPressed,"repeated_down_cannot_attack");
        Down(point,true);Up(point);await Frames();Check(Stamp()==unchanged&&!_ordinaryTargetPressed,"double_gesture_cannot_attack");
        var slot=FindButton("OrdinaryCombatCast0");var slotPoint=slot.GetGlobalTransformWithCanvas()*(slot.Size/2);
        Down(point);Up(slotPoint);await Frames();Check(Stamp()==unchanged&&!_ordinaryTargetPressed,"release_over_original_UI_retires_gesture");
        Down(point);await SendKey(Key.F5);await SendKey(Key.Escape);Up(point);await Frames();await Stable();Check(Stamp()==unchanged&&!_ordinaryTargetPressed,"modal_open_close_retires_held_gesture");
        int basicHp=Target(basicId).Hp;long basicRevision=_activeSkillState!.PlayerRevision,basicOwner=_activeSkillState.Revision;int basicEffects=_adventure.NoviceHuntingHitEffects;
        await Click(RabbitPoint(basicId),"separate_basic_attack");
        await Until(()=>_activeSkillState?.RabbitTargets.SingleOrDefault(t=>t.EntityId==basicId)?.Hp==basicHp-10&&_pendingNoviceHunting is null,"actual_basic_then_active_projection");await Stable();
        Check(_activeSkillState!.PlayerRevision==basicRevision+1&&_activeSkillState.Revision==basicOwner,"legacy_basic_reread_exact_plus_one_authority");
        Check(_adventure.NoviceHuntingHitEffects==basicEffects+1,"basic_original_attack_and_hurt_once");
        Check(replies.Count(r=>r.Opcode==NoviceHuntingOp.Attack&&r.Accepted&&!r.Replay)==1,"single_later_gesture_single_basic_request");await Capture("02-basic-attack");
        if(!_ordinaryTargetSelected||_ordinaryRabbitSelection?.LocalId!=basicId)await Select(basicId);
        Check(ReferenceEquals(_adventure.ActiveSkillMonster,_adventure.NoviceHuntingActors[basicId]),"borrowed_actor_current_before_retirement_probe");
        var borrowed=_adventure.NoviceHuntingActors[basicId];_adventure.ClearActiveSkill();await Frames();
        Check(GodotObject.IsInstanceValid(borrowed)&&!borrowed.IsQueuedForDeletion()&&_adventure.NoviceHuntingActors[basicId]==borrowed,"adapter_retirement_never_frees_borrowed_rabbit");
        Check(_adventure.PrepareActiveSkill(_activeSkillState!,null),"practice_adapter_interleave");_adventure.SyncActiveSkillSnapshot(_activeSkillState!,true);
        Check(_adventure.ActiveSkillMonster?.ModelPath==ActiveSkillMonsterAssets.Model&&GodotObject.IsInstanceValid(borrowed),"practice_interleave_preserves_real_rabbit");
        Check(_adventure.PrepareActiveSkill(_activeSkillState!,_ordinaryRabbitSelection),"borrowed_adapter_rebind");_adventure.SyncActiveSkillSnapshot(_activeSkillState!,true);
        Check(_adventure.ActiveSkillVisual!.ChantCount==0&&_adventure.ActiveSkillVisual.ImpactCount==0,"adapter_rebind_has_no_historical_effects");
        // Real selection-only interleave. The retained practice body point is
        // above the rabbit10 feet even though both source anchors are (68,76).
        await Stable();string switchStamp=Stamp();ulong originalRabbitInstance=borrowed.GetInstanceId();
        var practicePoint=_adventure.OrdinaryActiveSkillScreenPoint??throw new InvalidOperationException("retained_practice_body_point_missing");
        Check(GetViewport().GetVisibleRect().HasPoint(practicePoint)&&!SourceClickGesture.IsPointerOverGui(GetViewport(),practicePoint)&&_adventure.TryOrdinaryActiveSkillTarget(practicePoint)&&!_adventure.TryNoviceHuntingTarget(practicePoint,out _),"visible_practice_body_point_is_disjoint_from_rabbit10");
        await Click(practicePoint,"retained_practice_selection_only");
        Check(_ordinaryTargetSelected&&_ordinaryRabbitSelection is null&&_adventure.ActiveSkillMonster?.ModelPath==ActiveSkillMonsterAssets.Model&&_adventure.ActiveSkillMonster.EntityId==_activeSkillState!.Target!.EntityId,"viewport_selection_binds_exact_retained_practice_owner");
        Check(Stamp()==switchStamp&&GodotObject.IsInstanceValid(borrowed)&&borrowed.GetInstanceId()==originalRabbitInstance&&!borrowed.IsQueuedForDeletion(),"practice_selection_has_no_server_mutation_and_preserves_rabbit");
        await Select(basicId);
        Check(_adventure.ActiveSkillMonster?.GetInstanceId()==originalRabbitInstance&&Stamp()==switchStamp,"viewport_switch_returns_to_exact_original_rabbit_without_damage_or_gas");
        await Approach(mainId);Check(Target(mainId).Hp==50,"full_HP_skill_rabbit_unmodified_by_basic");
        Task? capture=null;
        if(DisplayServer.GetName()!="headless"&&OS.GetEnvironment("LIVE_RABBIT_NATIVE_VIDEO")=="1")
        {
            var position=DisplayServer.WindowGetPosition();var size=DisplayServer.WindowGetSize();
            Save("capture-region.json",new{x=position.X,y=position.Y,width=size.X,height=size.Y,viewportOnly=true});
            _activeLiveOutput=_liveRabbitOutput;_activeLiveTimingOnly=true;_activeLiveCapture=true;capture=CaptureRabbitFrames();
            await Until(()=>File.Exists(Path.Combine(_liveRabbitOutput,"capture-started.json")),"native_video_first_frame",20);
        }
        await Pause(.7);await Select(mainId);await Capture("03-selected-full-rabbit");await Pause(.8);
        var mainActor=_adventure.NoviceHuntingActors[mainId];var socket=mainActor.ResolveSourceSocket("$hit/0")??throw new InvalidOperationException("original_socket_missing");
        Check(socket.Position.DistanceTo(new Vector3(0,.0076f,-.0255f))<.00001f&&socket.Basis.IsEqualApprox(Basis.Identity),"loaded_original_rabbit_hit0_local_translation_and_unit_basis");
        Save("visual-bindings.json",new{actorInstance=mainActor.GetInstanceId(),mainActor.EntityId,mainActor.ModelPath,borrowed=ReferenceEquals(mainActor,_adventure.ActiveSkillMonster),socketPath=socket.GetPath().ToString(),local=socket.Position.ToString(),global=socket.GlobalPosition.ToString(),placement=_adventure.ActiveSkillVisual!.ImpactPlacement.Id});
        int gasBefore=_activeSkillState!.Gas!.Value,castBefore=events.Count(e=>e.Kind=="Cast");long firstSequence=_activeSkillState.NextCastSequence;
        await Until(()=>CanSendActiveSkill(ActiveSkillOp.Cast),"original_slot_cast_ready");await Press("OrdinaryCombatCast0");
        await Until(()=>_pendingActiveSkill is null&&_activeSkillState?.NextCastSequence==firstSequence+1,"real_cast_acceptance");
        Check(_activeSkillState!.Gas==gasBefore-1&&events.Count(e=>e.Kind=="Cast")==castBefore+1,"original_slot_one_cast_one_gas");
        Check(_adventure.ActiveSkillVisual!.ChantCount==1,"original_Luohan_chant_once");
        Check(_activeSkillState.PendingCastId.Length>0,"held_gesture_starts_during_live_cast");
        long heldMovement=_adventureSequence;int heldReplies=replies.Count;point=RabbitPoint(mainId);Down(point);await Capture("04-accepted-cast");
        await Until(()=>_activeSkillState?.PendingCastId=="","real_root_child_terminal");Up(point);await Frames();
        Check(!_ordinaryTargetPressed&&_adventureSequence==heldMovement&&replies.Skip(heldReplies).All(r=>r.Opcode is not(NoviceHuntingOp.Attack or NoviceHuntingOp.Pickup)),"pending_cast_or_target_death_retires_held_gesture");
        var rootHit=events.LastOrDefault(e=>e.Kind=="Damage"&&e.StageSkillId==35&&e.RabbitTarget?.LocalId==mainId);
        Check(rootHit is{Damage:49,HpAfter:1},"genuine_source_root49_leaves_HP1");
        Check(logicalCanonicalRootHpOne,"live_label_matches_canonical_root_HP1");
        Check(DisplayServer.GetName()=="headless"||actualFirstEmitterAnchorSamples>0,"actual_rendered_first_emitter_origins_match_real_rabbit_socket");
        Check(DisplayServer.GetName()=="headless"||renderedCanonicalRootHpOne,"actual_post_draw_frame_displays_canonical_root_HP1");
        var accepted=events.Single(e=>e.Kind=="Cast"&&e.CastId==rootHit!.CastId);
        Check(rootHit!.ServerTimeMs-accepted.ServerTimeMs>=400,"source_root_receipt_not_before_400ms");
        Check(events.Where(e=>e.CastId==accepted.CastId&&e.StageSkillId is 177 or 178&&e.Kind is "Damage" or "Miss").All(e=>e.ServerTimeMs-accepted.ServerTimeMs>=900),"source_child_receipts_not_before_900ms");
        await Capture("05-authoritative-outcome");
        if(Target(mainId).Hp>0)
        {
            await Stable();await Pause(.8);int hp=Target(mainId).Hp;point=RabbitPoint(mainId);
            _liveRabbitTimeline.Add(new{utc=DateTimeOffset.UtcNow,kind="mouse-gesture",reason="separate_capped_basic_after_source_root",x=point.X,y=point.Y});
            Down(point);await Frames(1);Up(point);Check(_pendingNoviceHunting is{Opcode:NoviceHuntingOp.Attack},"capped_basic_request_owned_before_response");
            long beforeHeldDeathMovement=_adventureSequence;Down(point);
            await Until(()=>_activeSkillState?.RabbitTargets.SingleOrDefault(t=>t.EntityId==mainId)?.Hp==0&&_pendingNoviceHunting is null,"canonical_capped_basic_death");Up(point);await Frames();
            Check(hp==1,"live_basic_death_capped_at_one_remaining_HP");
            Check(!_ordinaryTargetPressed&&_adventureSequence==beforeHeldDeathMovement&&_pendingNoviceHunting is null,"target_dies_between_mouse_down_up_without_pickup_or_move");
        }
        await Stable();Check(Target(mainId) is{Hp:0,Lifecycle:"dead"}&&mainActor.Dead&&mainActor.CurrentClip=="death","canonical_dead_rabbit_and_original_death_pose");
        Check(events.Any(e=>e.Kind=="Hurt"&&e.RabbitTarget?.LocalId==mainId),"real_server_hurt_event_rendered");
        Check(_adventure.ActiveSkillVisual!.ImpactCount==events.Count(e=>e.Kind=="Hurt"&&e.StageSkillId==35&&e.RabbitTarget?.LocalId==mainId),"only_original_root_impact_VFX");
        Check(events.Where(e=>e.StageSkillId is 177 or 178).All(e=>e.SourcePresentationId==0),"child_stages_remain_logical_only");
        Check(!_rabbitTrainingState!.Targets.Single(t=>t.TargetId==mainId).PickedUp&&!_rabbitTrainingState.QuestCompleted,"death_never_auto_pickup_or_turnin");
        await Pause(1.1);await Capture("06-original-rabbit-death");
        var loot=_rabbitTrainingState.Targets.Single(t=>t.TargetId==mainId);
        if(loot.LootAvailable)
        {await Click(RabbitPoint(mainId),"explicit_dead_rabbit_pickup");await Until(()=>_rabbitTrainingState!.Targets.Single(t=>t.TargetId==mainId).PickedUp,"real_persisted_tail_pickup");await Stable();Check(replies.Count(r=>r.Opcode==NoviceHuntingOp.Pickup&&r.Accepted&&!r.Replay)==1,"explicit_pickup_exactly_once");await Capture("07-explicit-tail-pickup");}
        await Pause(1);
        if(capture is not null)
        {_activeLiveCapture=false;await capture;Save("capture-complete.json",new{utc=DateTimeOffset.UtcNow,gameplayComplete=true});await Until(()=>File.Exists(Path.Combine(_liveRabbitOutput,"capture-stopped.json")),"capture_closed_before_logout",20);}
        // The first hit above was genuinely pre-promotion v1 and required a
        // state reread. Now separately verify the v2 direct active handoff.
        await Stable();await Select(basicId);
        long promotedPlayer=_activeSkillState!.PlayerRevision,promotedOwner=_activeSkillState.Revision,promotedEpoch=_activeSkillEpoch;
        await Click(RabbitPoint(basicId),"post_promotion_basic_direct_handoff");
        await Until(()=>_activeSkillState?.RabbitTargets.SingleOrDefault(t=>t.EntityId==basicId)?.Hp==basicHp-20&&_pendingNoviceHunting is null,"promoted_basic_active_projection");await Stable();
        Check(_activeSkillState!.PlayerRevision==promotedPlayer+1&&_activeSkillState.Revision==promotedOwner&&_activeSkillEpoch==promotedEpoch&&_ordinaryTargetSelected&&_ordinaryRabbitSelection?.LocalId==basicId,"promoted_basic_direct_plus_one_preserves_selection_and_epoch");
        Check(_adventure.NoviceHuntingHitEffects>=basicEffects+2,"both_v1_and_v2_basic_animations_rendered");await Capture("07b-promoted-basic-handoff");
        int finalGas=_activeSkillState!.Gas!.Value;long finalSequence=_activeSkillState.NextCastSequence;int finalEvents=events.Count;
        // A real old-session held gesture must not execute against replacement actors.
        int survivor=_rabbitTrainingState.Targets.First(t=>t.Hp>0).TargetId;Down(RabbitPoint(survivor));
        Logout();await Until(()=>!_authenticated&&!_logoutPending&&_ui.Page=="login","real_logout");await Login();
        Up(RabbitPoint(survivor));await Frames();
        Check(!_ordinaryTargetSelected&&!_ordinaryTargetPressed,"old_session_release_cannot_select_or_attack");
        Check(_activeSkillState!.Gas==finalGas&&_activeSkillState.NextCastSequence==finalSequence&&Target(mainId).Hp==0,"relogin_durable_gas_sequence_and_rabbit_death");
        Check(events.Count==finalEvents&&_adventure.ActiveSkillVisual!.ChantCount==0&&_adventure.ActiveSkillVisual.ImpactCount==0,"relogin_no_historical_action_or_VFX");
        Check(_adventure.NoviceHuntingActors[mainId].Dead,"relogin_reconciles_original_terminal_rabbit_pose");await Capture("08-relogin-no-replay");
        Save("timeline.json",_liveRabbitTimeline);Save("validated-live-events.json",events);
        Save("report.json",new{passed=true,count=_liveRabbitChecks.Count,checks=_liveRabbitChecks,rendered=DisplayServer.GetName()!="headless",mainId,basicId,events,finalGas,finalSequence,impactPlacement=LuohanImpactPlacement.RabbitId,actualFirstEmitterAnchorSamples,originalGsExecuted=false,scope="Genuine native scene, production authentication/controller and viewport mouse gestures. Source35 root and logical children; no synthetic outcomes or save edits. Fixture provenance is separately bound by runner."});
        GD.Print("LIVE_RABBIT_NATIVE_PASS "+_liveRabbitChecks.Count);
    }
    internal void WriteLiveRabbitFailure(Exception error)
    {
        _activeLiveCapture=false;if(_liveRabbitOutput.Length==0)return;
        File.WriteAllText(Path.Combine(_liveRabbitOutput,"report.json"),JsonSerializer.Serialize(new{passed=false,error=error.ToString(),checks=_liveRabbitChecks,timeline=_liveRabbitTimeline},new JsonSerializerOptions{WriteIndented=true}));
    }
}
