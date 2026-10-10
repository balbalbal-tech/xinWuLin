using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
using Jianxia2.Client.SkillVisual;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// NEW actual controller/connection/retained-control acceptance. No synthetic
// packet injection, profile mutation, direct command sender, or fixture setters.
public partial class BusinessMain
{
    internal async Task RunCombatTestC2FxLiveProbe()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_C2_FX_LIVE_OUTPUT"),hostOutput=OS.GetEnvironment("COMBAT_TEST_LIVE_HOST_OUTPUT");
        var checks=new List<string>();var operations=new List<object>();string phase="initializing";string? error=null;int exit=1;
        object? producer=null;uint owner=0;int generation=0;bool nativeTown=false,nativeField=false,returned=false,loggedOut=false;
        int damage=0;bool missed=false;
        var fxObservations=new List<object>();var explicitActions=new List<CombatTestActionRequest>();
        int fxWatchingSkill=0;
        var fxAudioWitnesses=new Dictionary<ulong,(AudioStreamPlayer Player,ulong Owner,int Skill,ulong AddedAt,double Length,Action Finished)>();
        var fxAudioFinishedAt=new Dictionary<ulong,ulong>();
        void ObserveAddedFxNode(Node node)
        {
            if(fxWatchingSkill is not(35 or 36)||node is not AudioStreamPlayer sound||_adventure?.QaVisualAdapter is not{} adapter)return;
            bool belongs=false;for(Node? parent=node.GetParent();parent is not null;parent=parent.GetParent())if(ReferenceEquals(parent,adapter)){belongs=true;break;}
            if(!belongs)return;
            // Production AddChild(sound) runs before sound.Play(). This timestamp
            // is conservative and the handler is installed without waiting a frame.
            ulong started=Time.GetTicksUsec(),id=sound.GetInstanceId();
            Action finished=()=>fxAudioFinishedAt[id]=Time.GetTicksUsec();
            fxAudioWitnesses.Add(id,(sound,adapter.GetInstanceId(),fxWatchingSkill,started,sound.Stream?.GetLength()??0,finished));
            sound.Finished+=finished;
        }
        GetTree().NodeAdded+=ObserveAddedFxNode;
        var inputDiagnostics=new List<object>();var inputGestures=new List<object>();long diagnosticItem=0;ulong lastInputDiagnostic=0;string? inputDiagnosticFailure=null;
        int diagnosticAttempt=0;bool diagnosticDownStarted=false;
        void Check(bool value,string label){if(!value){phase=label;throw new InvalidOperationException(label);}checks.Add(label);GD.Print("PASS COMBAT_TEST_C2_FX_LIVE "+label);}
        async Task Frames(int count=1){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        async Task Until(Func<bool> condition,string label,double seconds=30)
        {
            phase=label;ulong start=Time.GetTicksMsec();
            while(!condition()){if(Time.GetTicksMsec()-start>=seconds*1000)throw new TimeoutException(label);await Frames();}
        }
        IEnumerable<Node> Nodes(Node node)
        {
            if(!GodotObject.IsInstanceValid(node)||node.IsQueuedForDeletion())yield break;
            yield return node;foreach(var child in node.GetChildren())foreach(var nested in Nodes(child))yield return nested;
        }
        Button[] NamedButtons(string name)=>Nodes(_ui).OfType<Button>().Where(b=>b.Name==name&&b.IsVisibleInTree()).ToArray();
        T Named<T>(string name) where T:Control=>Nodes(_ui).OfType<T>().Single(c=>c.Name==name&&c.IsVisibleInTree());
        bool ButtonsReady(string name)=>NamedButtons(name).Any(b=>!b.Disabled);
        void ObserveCommand(CombatTestActionRequest q)
        {
            explicitActions.Add(q);
            operations.Add(new{q.Action,q.OperationId,q.ExpectedActorRevision,q.ExpectedPlayerRevision,q.ExpectedTestRevision,q.TargetMap,q.SkillId,q.SkillLevel,q.TargetId,q.TargetGeneration,q.ExpectedTargetRevision,q.ItemInstanceId,q.ItemGeneration,q.EquipmentSlot});
            File.WriteAllText(Path.Combine(output,"operation-fences.json"),JsonSerializer.Serialize(operations,new JsonSerializerOptions{WriteIndented=true}));
        }
        bool FreshCombatReadWindow()=>_pendingCombatTest is null&&_combatTestNextRead>Time.GetTicksMsec()+150;
        void RecordInput(string moment,string label,Button[] candidates,bool? suppliedGate)
        {
            if(inputDiagnostics.Count>=128||output.Length==0)return;
            bool current=CombatTestSnapshotCurrent(out _);
            inputDiagnostics.Add(new
            {
                moment,label,ticks=Time.GetTicksMsec(),pointerAttempt=diagnosticAttempt,downStarted=diagnosticDownStarted,suppliedGate,snapshotCurrent=current,
                pendingOpcode=_combatTestRequest is{} pending?(int?)pending.Opcode:null,
                pendingTest=_pendingCombatTest is not null,foreignMutation=CombatTestForeignMutation,
                gameplayReady=AdventureGameplayReady,movementSaved=_adventureMovement?.Saved==true,movementMoving=_adventureMovement?.Moving==true,
                ownerMatches=_authenticated&&_selected!=0&&_cachedBusinessState?.CharacterId==_selected&&
                    _combatTestState is{} stateOwner&&stateOwner.CharacterId==_selected&&stateOwner.Generation==_cachedBusinessState?.Generation,
                freshReadWindow=FreshCombatReadWindow(),nextReadInMs=(long)_combatTestNextRead-(long)Time.GetTicksMsec(),
                candidates=candidates.Take(8).Select(b=>new{name=b.Name.ToString(),visible=b.IsVisibleInTree(),disabled=b.Disabled}).ToArray(),
                item=diagnosticItem>0?_ui.C2LiveBagDiagnostics(diagnosticItem):null
            });
        }
        void FlushInputDiagnostics()
        {
            if(output.Length==0)return;
            File.WriteAllText(Path.Combine(output,"input-candidate-diagnostics.json"),JsonSerializer.Serialize(inputDiagnostics,new JsonSerializerOptions{WriteIndented=true}));
            File.WriteAllText(Path.Combine(output,"input-gesture-counts.json"),JsonSerializer.Serialize(inputGestures,new JsonSerializerOptions{WriteIndented=true}));
        }
        async Task<Button> HoverButton(Func<Button[]> candidates,string label,Func<bool>? gate=null,ulong? sharedDeadline=null)
        {
            ulong hoverDeadline=sharedDeadline??(Time.GetTicksMsec()+8000);
            async Task HoverFrame(int count=1)
            {
                for(int i=0;i<count;i++)
                {
                    if(Time.GetTicksMsec()>=hoverDeadline)throw new TimeoutException(label+"_hover_deadline");
                    await Frames();
                }
            }
            while(Time.GetTicksMsec()<hoverDeadline)
            {
            phase=label+"_enabled";
            while(!candidates().Any(b=>!b.Disabled&&b.IsVisibleInTree())||!(gate?.Invoke()??true))
            {
                if(Time.GetTicksMsec()-lastInputDiagnostic>=250)
                {lastInputDiagnostic=Time.GetTicksMsec();RecordInput("waiting_for_enabled_candidate",label,candidates(),gate?.Invoke());}
                await HoverFrame();
            }
            foreach(var b in candidates().Where(b=>!b.Disabled&&b.IsVisibleInTree()).Reverse())
            {
                for(Node? ancestor=b.GetParent();ancestor is not null;ancestor=ancestor.GetParent())
                {
                    if(ancestor is not SourceScrollRegion scroll)continue;
                    int wheels=0;
                    while(true)
                    {
                        Vector2 local=scroll.GetGlobalTransformWithCanvas().AffineInverse()*(b.GetGlobalTransformWithCanvas()*(b.Size/2));
                        if(new Rect2(Vector2.Zero,scroll.Size).Grow(-2).HasPoint(local))break;
                        if(++wheels>64)throw new InvalidOperationException(label+"_scroll_not_reachable");
                        Vector2 wheelPoint=scroll.GetGlobalTransformWithCanvas()*(scroll.Size/2);
                        GetViewport().GuiReleaseFocus();
                        using(var move=new InputEventMouseMotion{Position=wheelPoint,GlobalPosition=wheelPoint})GetViewport().PushInput(move,true);
                        var direction=local.Y<0?MouseButton.WheelUp:MouseButton.WheelDown;
                        using(var down=new InputEventMouseButton{Position=wheelPoint,GlobalPosition=wheelPoint,ButtonIndex=direction,Pressed=true})GetViewport().PushInput(down,true);
                        using(var up=new InputEventMouseButton{Position=wheelPoint,GlobalPosition=wheelPoint,ButtonIndex=direction,Pressed=false})GetViewport().PushInput(up,true);
                        await HoverFrame(2);
                    }
                }
                Vector2 point=b.GetGlobalTransformWithCanvas()*(b.Size/2);
                if(!GetViewport().GetVisibleRect().HasPoint(point))continue;
                GetViewport().GuiReleaseFocus();
                using(var move=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(move,true);
                await HoverFrame();
                if(GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&!b.Disabled&&(gate?.Invoke()??true)&&ReferenceEquals(GetViewport().GuiGetHoveredControl(),b))
                {RecordInput("actual_hover_receiver",label,candidates(),gate?.Invoke());return b;}
            }
            await HoverFrame();
            }
            throw new InvalidOperationException(label+"_no_real_gui_hit");
        }
        async Task<CombatTestActionRequest?> Pointer(Button b,Vector2 point,string label,Func<bool>? beforeDown=null,Action? observeDown=null)
        {
            if(beforeDown is not null&&!beforeDown())return null;
            bool enabled=GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&b.IsVisibleInTree()&&!b.Disabled;
            bool inside=GetViewport().GetVisibleRect().HasPoint(point);
            if(!enabled||!inside)
            {
                if(beforeDown is not null)return null;
                Check(enabled,label+"_enabled_native_control");Check(inside,label+"_inside_viewport");
            }
            ulong identity=b.GetInstanceId();Transform2D transform=b.GetGlobalTransformWithCanvas();Vector2 size=b.Size;int pressed=0;
            void Count()=>pressed++;b.Pressed+=Count;
            CombatTestActionRequest? dispatched=null;
            try
            {
                GetViewport().GuiReleaseFocus();
                using(var move=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(move,true);
                using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})
                {
                    // The final read-only pre-down gate has no await, logging or
                    // diagnostic serialization before the first physical edge.
                    if(beforeDown is not null&&!beforeDown())return null;
                    observeDown?.Invoke();GetViewport().PushInput(down,true);
                }
                await Frames();
                bool sameControl=GodotObject.IsInstanceValid(b)&&!b.IsQueuedForDeletion()&&b.GetInstanceId()==identity&&b.GetGlobalTransformWithCanvas()==transform&&b.Size==size;
                if(!sameControl)Check(false,label+"_same_control_across_held_frame");
                using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
                if(_combatTestRequest?.Request is CombatTestActionRequest sent){dispatched=sent;ObserveCommand(sent);}
                Check(enabled,label+"_enabled_native_control");Check(inside,label+"_inside_viewport");
                Check(sameControl,label+"_same_control_across_held_frame");
                Check(pressed==1,label+"_one_actual_pressed");
            }
            finally{if(GodotObject.IsInstanceValid(b))b.Pressed-=Count;}
            await Frames(2);return dispatched;
        }
        async Task<(Button Button,CombatTestActionRequest? Request)> ClickCandidates(Func<Button[]> candidates,string label,Func<bool>? gate=null)
        {
            ulong deadline=Time.GetTicksMsec()+8000,started=Time.GetTicksMsec();int attempts=0,physicalDowns=0;
            diagnosticAttempt=0;diagnosticDownStarted=false;
            long downWindowMs=0,downElapsedMs=-1;bool returned=false;
            try
            {
                while(Time.GetTicksMsec()<deadline)
                {
                    attempts++;diagnosticAttempt=attempts;
                    var button=await HoverButton(candidates,label,gate,deadline);
                    bool finalGateObserved=false;
                    bool Current()
                    {
                        finalGateObserved=Time.GetTicksMsec()<deadline&&GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&
                            button.IsVisibleInTree()&&!button.Disabled&&candidates().Contains(button)&&(gate?.Invoke()??true);
                        return finalGateObserved;
                    }
                    var request=await Pointer(button,button.GetGlobalTransformWithCanvas()*(button.Size/2),label,Current,()=>
                    {physicalDowns++;diagnosticDownStarted=true;downWindowMs=(long)_combatTestNextRead-(long)Time.GetTicksMsec();downElapsedMs=(long)(Time.GetTicksMsec()-started);});
                    if(physicalDowns>0)
                    {
                        // A null command after an actual click is not a reason
                        // to click again. The caller owns its normal failure.
                        Check(physicalDowns==1,label+"_exactly_one_physical_down");
                        Check(finalGateObserved,label+"_before_down_gate");returned=true;return(button,request);
                    }
                    RecordInput("known_unsent_pre_down_window_closed",label,candidates(),gate?.Invoke());
                    await Frames();
                }
                throw new TimeoutException(label+"_shared_pointer_deadline");
            }
            finally
            {
                if(inputGestures.Count<128)inputGestures.Add(new{label,attempts,physicalDownCount=physicalDowns,downStarted=physicalDowns>0,
                    downWindowMs,downElapsedMs,returned,elapsedMs=Time.GetTicksMsec()-started,deadlineMs=8000});
            }
        }
        async Task<CombatTestActionRequest?> Click(string name,Func<bool>? gate=null)
        {var result=await ClickCandidates(()=>NamedButtons(name),name,gate);return result.Request;}
        async Task KeyInput(Key key)
        {
            GetViewport().GuiReleaseFocus();
            using(var down=new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true})GetViewport().PushInput(down,true);
            using(var up=new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false})GetViewport().PushInput(up,true);
            await Frames(2);
        }
        bool StableOwner(int map)=>_authenticated&&_selected==owner&&_cachedBusinessState?.Generation==generation&&
            _adventureMovement is{Saved:true,Moving:false} movement&&movement.GsMap==map&&_pendingAdventureMovement is null&&
            AdventureGameplayReady&&_combatTestSaved&&_combatTestState?.Map==map&&CombatTestSnapshotCurrent(out _);
        async Task<CombatTestActionRequest> NpcAction(string action)
        {
            await Until(()=>StableOwner(100)&&CombatTestContactCurrent&&_pendingCombatTest is null&&_ui.CombatTestNpcOpen&&
                ReferenceEquals(_ui.C1LiveNpcSnapshot,_combatTestState)&&ButtonsReady("CombatTestNpc_"+action),action+"_current_visible_menu",60);
            var before=_combatTestState!;var q=await Click("CombatTestNpc_"+action,()=>StableOwner(100)&&CombatTestContactCurrent&&FreshCombatReadWindow()&&ReferenceEquals(_ui.C1LiveNpcSnapshot,_combatTestState))??throw new InvalidOperationException(action+"_command_not_sent");
            Check(q is not null&&q.Action==action&&q.ExpectedTestRevision==before.Revision,action+"_single_explicit_command");
            if(action!="travel-out")
            {
                await Until(()=>_pendingCombatTest is null&&_combatTestSaved&&_combatTestState is{} current&&current.Revision>q!.ExpectedTestRevision&&
                    current.ActorRevision>q.ExpectedActorRevision&&current.PlayerRevision>q.ExpectedPlayerRevision,action+"_saved_canonical_result",8);
                Check(_authenticated&&_combatTestState!.Map==100,action+"_saved_same_owner_town");
            }
            return q!;
        }
        async Task<CombatTestActionRequest> ItemAction(CombatTestItemSnapshot item,string action)
        {
            diagnosticItem=item.InstanceId;
            await Until(()=>StableOwner(105)&&FreshCombatReadWindow()&&_ui.CombatTestItemsOpen&&
                ReferenceEquals(_ui.C2LiveItemsSnapshot,_combatTestState),"item_menu_current_"+action,8);
            Check(_ui.C2LiveBagItemReceivers(item.InstanceId).Length==1,"one_current_original_90_by_90_receiver_"+action);
            string itemLabel="CombatTestBagItem_"+item.InstanceId;
            bool ItemGate()=>StableOwner(105)&&FreshCombatReadWindow()&&ReferenceEquals(_ui.C2LiveItemsSnapshot,_combatTestState);
            RecordInput("before_item_hover",itemLabel,_ui.C2LiveBagItemAliases(item.InstanceId),ItemGate());
            var selected=await ClickCandidates(()=>_ui.C2LiveBagItemReceivers(item.InstanceId),itemLabel,ItemGate);
            Check(_ui.C2LiveBagItemAliases(item.InstanceId).Contains(selected.Button)&&_ui.C2LiveIsDirectBagReceiver(selected.Button),"original_receiver_still_bound_to_current_item_"+action);
            Check(_ui.C2LiveItemTipOpen,"original_item_tip_is_visible_"+action);
            var q=await Click("CombatTestItemAction_"+item.InstanceId,()=>StableOwner(105)&&FreshCombatReadWindow()&&
                ReferenceEquals(_ui.C2LiveItemsSnapshot,_combatTestState))??throw new InvalidOperationException("item_command_not_sent");
            Check(q.Action==action&&q.ItemInstanceId==item.InstanceId&&q.ItemGeneration==item.Generation&&q.EquipmentSlot==(action=="equip"?item.AllowedEquipmentSlot:0),"single_original_item_action_"+action);
            await Until(()=>_pendingCombatTest is null&&_combatTestSaved&&_combatTestState is{} saved&&
                saved.ActorRevision>q.ExpectedActorRevision&&saved.PlayerRevision>q.ExpectedPlayerRevision&&saved.Revision>q.ExpectedTestRevision,"saved_item_result_"+action,8);
            Check(!_ui.C2LiveItemTipOpen,"saved_item_action_retires_original_tip_"+action);
            FlushInputDiagnostics();
            diagnosticItem=0;
            return q;
        }
        async Task CloseItemBag(string label)
        {
            uint character=_selected;int map=_adventureMovement!.GsMap;string session=_adventureMovement.Session;
            Check(_ui.CombatTestItemsOpen,"original_item_bag_current_"+label);
            GetViewport().GuiReleaseFocus();
            using(var down=new InputEventKey{Keycode=Key.Escape,PhysicalKeycode=Key.Escape,Pressed=true})GetViewport().PushInput(down,true);
            Check(GetViewport().IsInputHandled(),"item_bag_escape_handled_"+label);
            using(var up=new InputEventKey{Keycode=Key.Escape,PhysicalKeycode=Key.Escape,Pressed=false})GetViewport().PushInput(up,true);
            await Frames(2);
            Check(!_ui.CombatTestItemsOpen&&!_ui.C2LiveItemTipOpen&&!_ui.ModalOpen,"original_item_bag_and_tip_closed_"+label);
            Check(_selected==character&&_adventureMovement.GsMap==map&&_adventureMovement.Session==session,"item_bag_escape_keeps_owner_map_session_"+label);
        }
        async Task OpenTestNpc()
        {
            await Until(()=>StableOwner(100)&&!_ui.ModalOpen&&_pendingStarterStory is null&&!NpcApproachMutationBusy&&FreshCombatReadWindow(),"npc_pointer_production_gates_ready");
            var npc=_adventureWorld!.Npcs.Single(n=>n.Key==CombatTestContract.NpcKey);
            Vector2 npcPoint=_adventure.ScreenPoint(npc.Position)??throw new InvalidOperationException("npc_projection_missing");
            Check(_adventure.TryStarterNpc(npcPoint,out string key)&&key==CombatTestContract.NpcKey&&!SourceClickGesture.IsPointerOverGui(GetViewport(),npcPoint),"real_test_npc_projection_and_hit");
            GetViewport().GuiReleaseFocus();
            using(var move=new InputEventMouseMotion{Position=npcPoint,GlobalPosition=npcPoint})GetViewport().PushInput(move,true);
            using(var down=new InputEventMouseButton{Position=npcPoint,GlobalPosition=npcPoint,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})GetViewport().PushInput(down,true);
            await Frames();
            using(var up=new InputEventMouseButton{Position=npcPoint,GlobalPosition=npcPoint,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
            Check(_combatTestRequest?.Opcode==CombatTestOp.Open||_npcApproach is not null,"single_world_pointer_enters_normal_npc_controller");
            await Until(()=>_ui.CombatTestNpcOpen&&_combatTestSaved&&_pendingCombatTest is null,"actual_npc_menu_open",30);
        }
        async Task GroundClick(Vector2 point,string label)
        {
            Check(GetViewport().GetVisibleRect().HasPoint(point)&&!SourceClickGesture.IsPointerOverGui(GetViewport(),point),label+"_world_point_not_gui");
            GetViewport().GuiReleaseFocus();
            using(var move=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(move,true);
            using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})GetViewport().PushInput(down,true);
            await Frames();
            using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
            await Frames();
        }
        (int Chant,int Impact,int Hurt,int Death,int CasterDeath,int Sound) VisualCounts()
        {
            var adapter=_adventure.QaVisualAdapter;
            return adapter is null||!GodotObject.IsInstanceValid(adapter)?(0,0,0,0,0,0):
                (adapter.ChantCount,adapter.ImpactCount,adapter.HurtCount,adapter.DeathCount,adapter.CasterDeathRetireCount,adapter.HitSoundCount);
        }
        async Task NoReplayOnPoll(string label)
        {
            var before=VisualCounts();var last=_adventure.LastCombatTestVisualResult;
            long eventId=_combatTestState!.Combat!.LastEventId;ulong nextRead=_combatTestNextRead;
            await Until(()=>StableOwner(105)&&_pendingCombatTest is null&&_combatTestNextRead>nextRead,label+"_new_real_saved_poll",8);
            Check(VisualCounts()==before&&ReferenceEquals(last,_adventure.LastCombatTestVisualResult)&&
                _adventure.QaVisualWatermark==eventId,label+"_retained_events_never_replayed");
        }
        async Task<CombatTestActionRequest> ReturnForFx(string label)
        {
            var oldAdapter=_adventure.QaVisualAdapter;var oldPlayer=_adventure.Player;
            await Until(()=>CanReturnCombatTest(out _)&&ButtonsReady("CombatTestReturn"),label+"_return_control_current");
            var q=await Click("CombatTestReturn",()=>CanReturnCombatTest(out _)&&FreshCombatReadWindow())??throw new InvalidOperationException(label+"_return_not_sent");
            Check(q is{Action:"travel-return",TargetMap:100},label+"_one_explicit_return");
            await Until(()=>StableOwner(100),label+"_town_native_ready",90);await Frames(2);
            Check(_travelState!.MapEpoch==MapEpoch(q.OperationId)&&_combatTestState!.Hp==_combatTestState.MaxHp&&
                _combatTestState.Mana==_combatTestState.MaxMana,label+"_saved_epoch_and_refill");
            Check((oldAdapter is null||!GodotObject.IsInstanceValid(oldAdapter))&&(oldPlayer is null||!GodotObject.IsInstanceValid(oldPlayer))&&
                _adventure.QaVisualAdapter is null&&_adventure.LastCombatTestVisualResult is null,label+"_old_native_visual_owners_freed");
            return q;
        }
        async Task<CombatTestActionRequest> ClickOriginalHud(int skillId,string label)
        {
            ulong deadline=Time.GetTicksMsec()+8000,started=Time.GetTicksMsec();int attempts=0,physicalDowns=0;bool returned=false;
            long downElapsedMs=-1,downWindowMs=0;
            try
            {
                while(Time.GetTicksMsec()<deadline)
                {
                    attempts++;
                    if(!CanCastCombatTestSkill(skillId,1,out _)||!FreshCombatReadWindow()){await Frames();continue;}
                    var root=_ui.SkillUiProbeRootButton(0);var aliases=_ui.SkillUiProbeAliases(0);
                    if(root.Disabled){await Frames();continue;}
                    var points=new[]{new Vector2(.5f,.02f),new Vector2(.5f,.98f),new Vector2(.02f,.5f),new Vector2(.98f,.5f)}
                        .Select(v=>root.GetGlobalTransformWithCanvas()*(root.Size*v)).Where(p=>GetViewport().GetVisibleRect().HasPoint(p)&&
                            aliases.Where(a=>!ReferenceEquals(a,root)&&a.IsVisibleInTree()).All(a=>!new Rect2(Vector2.Zero,a.Size).HasPoint(a.GetGlobalTransformWithCanvas().AffineInverse()*p))).ToArray();
                    if(points.Length==0)throw new InvalidOperationException(label+"_uncovered_original_hud_point_missing");
                    var point=points[0];GetViewport().GuiReleaseFocus();
                    using(var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(motion,true);
                    await Frames();
                    bool Current()=>Time.GetTicksMsec()<deadline&&GodotObject.IsInstanceValid(root)&&!root.IsQueuedForDeletion()&&
                        root.IsVisibleInTree()&&!root.Disabled&&ReferenceEquals(root,_ui.SkillUiProbeRootButton(0))&&
                        ReferenceEquals(GetViewport().GuiGetHoveredControl(),root)&&CanCastCombatTestSkill(skillId,1,out _)&&FreshCombatReadWindow();
                    if(!Current())continue;
                    var request=await Pointer(root,point,label,Current,()=>
                    {physicalDowns++;downElapsedMs=(long)(Time.GetTicksMsec()-started);downWindowMs=(long)_combatTestNextRead-(long)Time.GetTicksMsec();});
                    if(physicalDowns==0)continue;
                    Check(physicalDowns==1,label+"_exactly_one_physical_down");
                    // Once a physical click happened, a null dispatch is failure,
                    // never a retry. A real Miss also completes this single intent.
                    returned=true;return request??throw new InvalidOperationException(label+"_command_not_sent");
                }
                throw new TimeoutException(label+"_shared_pointer_deadline");
            }
            finally
            {
                if(inputGestures.Count<128)inputGestures.Add(new{label,attempts,physicalDownCount=physicalDowns,downStarted=physicalDowns>0,
                    downElapsedMs,downWindowMs,returned,elapsedMs=Time.GetTicksMsec()-started,deadlineMs=8000});
            }
        }
        async Task<object> ObserveNaturalFx(int skillId,long targetId,bool hurt,bool casterDead,string label)
        {
            var caster=_adventure.Player!;var target=_adventure.QaVisualTarget(targetId);
            var adapter=_adventure.QaVisualAdapter??throw new InvalidOperationException(label+"_native_adapter_missing");
            var sampler35=Nodes(caster).OfType<LuohanSourceAnimation>().SingleOrDefault(a=>!a.Finished);
            var sampler36=Nodes(caster).OfType<JiayeSourceAnimation>().SingleOrDefault(a=>!a.Finished);
            var impact35=Nodes(target).OfType<LuohanMeshImpact>().SingleOrDefault(a=>!a.Finished);
            var impact36=Nodes(target).OfType<JiayeMeshImpact>().SingleOrDefault(a=>!a.Finished);
            int tracks=skillId==35?sampler35?.BoundTrackCount??0:sampler36?.BoundTrackCount??0;
            string clip=skillId==35?LuohanSourceData.ClipName:JiayeSourceData.ClipName;
            Check(casterDead?sampler35 is null&&sampler36 is null:tracks==123&&caster.CurrentClip==clip,label+"_observed_real_original_sampler_or_exact_death_retirement");
            Check(hurt?(skillId==35?impact35 is{AllocatedParticleCount:8}&&impact35.GetParent()==target.ResolveSourceSocket("$hit/0"):
                impact36 is{AllocatedParticleCount:>0}&&impact36.GetParent()==target.ResolveSourceSocket("$hit/1")):
                impact35 is null&&impact36 is null,label+"_observed_actual_source_mesh_impact_socket_or_miss");
            var soundRows=fxAudioWitnesses.Where(p=>p.Value.Owner==adapter.GetInstanceId()&&p.Value.Skill==skillId).ToArray();
            var sounds=soundRows.Select(p=>p.Value.Player).ToArray();
            int SoundFinished()=>soundRows.Count(p=>fxAudioFinishedAt.ContainsKey(p.Key));
            Check(soundRows.Length==(hurt?1:0)&&soundRows.All(p=>p.Value.Length>0&&
                (fxAudioFinishedAt.ContainsKey(p.Key)||GodotObject.IsInstanceValid(p.Value.Player)&&p.Value.Player.Playing)),label+"_observed_real_sound_node_only_for_server_hurt");
            double soundLength=soundRows.Select(p=>p.Value.Length).DefaultIfEmpty(0).Max(),audioBudget=soundLength+.05;
            double initialSamplerAge=skillId==35?sampler35?.Age??0:sampler36?.Age??0;
            double initialImpactAge=skillId==35?impact35?.Age??0:impact36?.Age??0;
            object? firstPose=skillId==35?sampler35?.ReadBoundPose("Bip001"):sampler36?.ReadBoundPose("Bip001");
            bool poseChanged=false,audioBudgetChecked=!hurt;double maxProcessDelta=GetProcessDeltaTime();ulong started=Time.GetTicksUsec();
            bool SamplerFinished()=>skillId==35?sampler35?.Finished??true:sampler36?.Finished??true;
            bool ImpactFinished()=>skillId==35?impact35?.Finished??true:impact36?.Finished??true;
            try
            {
                while(!SamplerFinished()||!ImpactFinished()||SoundFinished()!=sounds.Length||adapter.ActiveVisualCount!=0||!audioBudgetChecked)
                {
                    double wall=(Time.GetTicksUsec()-started)/1_000_000d;
                    if(hurt&&!audioBudgetChecked)
                    {
                        bool elapsed=soundRows.All(p=>(Time.GetTicksUsec()-p.Value.AddedAt)/1_000_000d>=p.Value.Length+.05);
                        if(elapsed)
                        {
                            Check(soundRows.All(p=>fxAudioFinishedAt.TryGetValue(p.Key,out ulong ended)&&
                                (ended-p.Value.AddedAt)/1_000_000d<=p.Value.Length+.05),label+"_original_audio_finished_from_pre_play_origin_in_unchanged_wall_budget");
                            audioBudgetChecked=true;
                        }
                    }
                    // Hang guard only. Success below still requires the original
                    // process-clock endpoint and per-frame overshoot bound.
                    if(wall>=8)throw new TimeoutException(label+"_natural_native_retirement_hang");
                    if(!SamplerFinished())
                    {
                        var node=skillId==35?(GodotObject?)sampler35:sampler36;
                        if(node is not null&&GodotObject.IsInstanceValid(node))
                        {
                            object? pose=skillId==35?sampler35!.ReadBoundPose("Bip001"):sampler36!.ReadBoundPose("Bip001");
                            poseChanged|=firstPose is not null&&pose is not null&&!Equals(firstPose,pose);
                        }
                    }
                    maxProcessDelta=Math.Max(maxProcessDelta,GetProcessDeltaTime());
                    await Frames();
                }
                double samplerAge=skillId==35?sampler35?.Age??0:sampler36?.Age??0;
                double impactAge=skillId==35?impact35?.Age??0:impact36?.Age??0;
                double clipDuration=skillId==35?LuohanSourceData.ClipDuration:JiayeSourceData.ClipDuration;
                Check(casterDead||poseChanged&&Math.Abs(samplerAge-clipDuration)<.000001,label+"_natural_original_curve_pose_and_sampler_endpoint");
                Check(!hurt||impactAge>=1.5&&impactAge<=1.5+maxProcessDelta+.000001,label+"_natural_original_1_5_process_seconds_impact_endpoint");
                Check(adapter.ActiveVisualCount==0&&sounds.All(a=>!GodotObject.IsInstanceValid(a))&&
                    (sampler35 is null||!GodotObject.IsInstanceValid(sampler35))&&(sampler36 is null||!GodotObject.IsInstanceValid(sampler36))&&
                    (impact35 is null||!GodotObject.IsInstanceValid(impact35))&&(impact36 is null||!GodotObject.IsInstanceValid(impact36)),label+"_natural_queuefree_releases_native_nodes_before_any_scene_retirement");
                return new{tracks,sourceClip=clip,initialSamplerAge,initialImpactAge,samplerAge,impactAge,poseChanged,maxProcessDelta,
                    wallElapsed=(Time.GetTicksUsec()-started)/1_000_000d,wallClockFrameGranularity=true,audioBudget,soundLength,soundFinished=SoundFinished(),
                    audioOrigins=soundRows.Select(p=>new{addedAtUsec=p.Value.AddedAt,finishedAtUsec=fxAudioFinishedAt.GetValueOrDefault(p.Key),
                        wallElapsed=(fxAudioFinishedAt.GetValueOrDefault(p.Key)-p.Value.AddedAt)/1_000_000d,length=p.Value.Length,origin="NodeAdded_before_production_Play"}).ToArray(),
                    audioDriver=AudioServer.GetDriverName(),mixRate=AudioServer.GetMixRate(),active=adapter.ActiveVisualCount,
                    naturalCompletion=true,manualAdvance=false,forcedStop=false,actualPixels=false,audibilityTested=false};
            }
            finally{foreach(var row in soundRows)if(GodotObject.IsInstanceValid(row.Value.Player))row.Value.Player.Finished-=row.Value.Finished;}
        }
        async Task CastOriginalFxOnce(int skillId)
        {
            string label="gs"+skillId;
            await Until(()=>StableOwner(105)&&_adventure.CombatTestActorsReady&&_combatTestSkillSaved&&
                _combatTestSkillPages.Complete?.Count==1245&&_ui.CombatTestSkillsAvailable,label+"_complete_current_skill_pages",90);
            Check(_combatTestSkillAcceptedSession==_adventureMovement!.Session&&
                FindCombatTestLearnedSkill(skillId) is{Supported:true,WeaponRequirementMask:1,Level:>=1,MaximumExecutableLevel:>=1}&&
                _combatTestState!.EquippedWeaponType==0,label+"_real_learned_level1_and_saved_detail0_glove");
            Check(_adventure.Player is{NativePresentation:true,SourceMeshCount:>0} player&&player.ModelPath==TrainingAssets.Model,label+"_exact_original_male1011_actor");
            Check(_adventure.QaVisualAdapter is null&&_adventure.LastCombatTestVisualResult is null&&
                _adventure.QaVisualWatermark==_combatTestState!.Combat!.LastEventId,label+"_first_snapshot_history_consumed_without_animation");
            await Click("OrdinarySkillsOpen");await Until(()=>_ui.CombatTestSkillsOpen,label+"_original_skill_panel_open");
            int pages=0;
            while(!ButtonsReady("CombatTestLearnedSkill"+skillId))
            {if(++pages>_ui.SkillUiProbeBook.PageCount)throw new InvalidOperationException(label+"_not_in_saved_ui_pages");await Click("CombatTestSkillNextPage");}
            await Click("CombatTestLearnedSkill"+skillId);await Click("CombatTestSkillLevel1");await Click("CombatTestBindSlot1");
            Check(_ui.SkillUiProbeBook.Bindings[0] is{} bound&&bound.SkillId==skillId&&bound.Level==1,label+"_original_panel_binds_original_slot");
            await KeyInput(Key.Escape);if(_ui.CombatTestSkillsOpen)await KeyInput(Key.Escape);
            Check(!_ui.ModalOpen&&!_ui.CombatTestSkillsOpen,label+"_original_panel_closed");
            await Until(()=>StableOwner(105)&&FreshCombatReadWindow(),label+"_normal_movement_owner_current");
            var rabbit=_combatTestState!.Combat!.Monsters.Single(m=>m.ModelResource=="monster_10025");
            Check(rabbit.Hp>0&&rabbit.Lifecycle=="alive",label+"_current_white_rabbit_alive");
            var target=rabbit.Position;
            // Read-only choice of a real navigable ground point. One physical
            // world gesture enters the normal movement controller, never a setter.
            var offsets=new[]{new Vector2(1,0),new Vector2(-1,0),new Vector2(0,1),new Vector2(0,-1),new Vector2(.7f,.7f),new Vector2(-.7f,.7f),new Vector2(.7f,-.7f),new Vector2(-.7f,-.7f)};
            var candidates=offsets.Select(o=>new Vec3(target.X+o.X,target.Y,target.Z+o.Y)).Where(p=>
                _adventure.Map!.IsWalkable(new(p.X,p.Z))&&_adventure.Map.IsWalkableSegment(new(p.X,p.Z),new(target.X,target.Z))&&
                _adventure.Map.IsWalkableSegment(new(_adventureMovement!.Position.X,_adventureMovement.Position.Z),new(p.X,p.Z)))
                .Select(p=>_adventure.ScreenPoint(p)).OfType<Vector2>().Where(p=>GetViewport().GetVisibleRect().HasPoint(p)&&
                    !SourceClickGesture.IsPointerOverGui(GetViewport(),p)&&!_adventure.TryHitCombatTest(p,out _)&&!_adventure.TryStarterNpc(p,out _)&&
                    _adventure.TryDestination(p,out var destination)&&Vec3.Distance(destination,target)<1.3f).ToArray();
            Check(candidates.Length>0,label+"_real_ground_point_in_source_range");
            long priorSequence=_adventureMovement!.LastSequence;
            await GroundClick(candidates[0],label+"_one_ground_approach");
            await Until(()=>StableOwner(105)&&!CombatTestForeignMutation&&_adventureMovement!.LastSequence>priorSequence&&
                Vec3.Distance(_adventureMovement.Position,target)<1.4f,label+"_saved_stopped_in_both_source_ranges",30);
            await Until(()=>FreshCombatReadWindow(),label+"_target_selection_read_window");
            Vector2 targetPoint=_adventure.CombatTestTargetScreenPoint(rabbit.EntityId)??throw new InvalidOperationException(label+"_rabbit_projection_missing");
            Check(_adventure.TryHitCombatTest(targetPoint,out var hit)&&hit.EntityId==rabbit.EntityId,label+"_exact_white_rabbit_mesh_hit");
            await GroundClick(targetPoint,label+"_one_target_selection");
            Check(_adventure.SelectedCombatTestTarget?.EntityId==rabbit.EntityId,label+"_real_world_pointer_selected_white_rabbit");
            await Until(()=>CanCastCombatTestSkill(skillId,1,out _)&&FreshCombatReadWindow()&&!_ui.SkillUiProbeRootButton(0).Disabled,label+"_final_cast_gate_current");
            var beforeState=_combatTestState!;var beforeCounts=VisualCounts();
            // The same read-only pre-down window policy as C2, with one actual
            // physical down max. A sent command, including a miss, is never retried.
            fxWatchingSkill=skillId;
            var request=await ClickOriginalHud(skillId,label+"_original_hud_cast");
            Check(request.Action=="cast-skill"&&request.SkillId==skillId&&request.SkillLevel==1&&request.TargetId==rabbit.EntityId&&
                request.TargetGeneration==rabbit.Generation,label+"_one_explicit_current_cast");
            await Until(()=>_pendingCombatTest is null&&_combatTestSaved&&_combatTestState!.Combat!.Events.Any(e=>
                e.OperationId==request.OperationId&&e.Kind=="Completed"),label+"_saved_complete_current_operation",8);
            var after=_combatTestState!;var events=after.Combat!.Events.Where(e=>e.OperationId==request.OperationId).ToArray();
            var result=events.Single(e=>e.Kind is "Damage" or "Miss");bool hurt=events.Any(e=>e.Kind=="Hurt"),dead=events.Any(e=>e.Kind=="Death"),casterDead=events.Any(e=>e.Kind=="PlayerDeath");
            var visual=_adventure.LastCombatTestVisualResult??throw new InvalidOperationException(label+"_current_visual_result_missing");
            Check(_adventure.QaVisualAdapter is not null,label+"_current_visual_adapter_present");
            Check(visual.Receipt.OperationId==request.OperationId&&visual.Receipt.SkillId==skillId&&visual.Receipt.TargetId==rabbit.EntityId&&
                visual.Receipt.TargetGeneration==request.TargetGeneration&&visual.Receipt.Events.SequenceEqual(events),label+"_exact_saved_receipt_visual_binding");
            Check(visual.CastPlayed&&visual.ImpactPlayed==hurt&&visual.TargetReactionPlayed==hurt&&visual.TargetDeathPlayed==dead&&
                visual.CasterCastRetired==casterDead,label+"_visual_outcome_matches_real_hit_or_miss");
            var afterCounts=VisualCounts();
            Check(afterCounts.Chant==beforeCounts.Chant+1&&afterCounts.Impact==beforeCounts.Impact+(hurt?1:0)&&
                afterCounts.Hurt==beforeCounts.Hurt+(hurt?1:0)&&afterCounts.Death==beforeCounts.Death+(dead?1:0)&&
                afterCounts.CasterDeath==beforeCounts.CasterDeath+(casterDead?1:0)&&afterCounts.Sound==beforeCounts.Sound+(hurt?1:0),label+"_one_current_cast_and_only_server_impact");
            var savedRabbit=after.Combat.Monsters.Single(m=>m.EntityId==rabbit.EntityId);
            Check(after.ActorRevision>request.ExpectedActorRevision&&after.PlayerRevision>request.ExpectedPlayerRevision&&after.Revision>request.ExpectedTestRevision&&
                after.Mana==beforeState.Mana-beforeState.CombatManaCost&&after.Stamina==beforeState.Stamina-beforeState.CombatStaminaCost&&
                savedRabbit.Hp==result.HpAfter&&result.HpBefore==rabbit.Hp&&result.HpAfter==result.HpBefore-result.Damage,label+"_canonical_hp_resources_immediate_and_once");
            Check(_adventure.QaVisualTarget(rabbit.EntityId).Dead==dead&&(!dead||_adventure.QaVisualTarget(rabbit.EntityId).CurrentClip=="death"),label+"_source_target_death_reconciled");
            if(casterDead)
            {
                await Until(()=>_adventure.Player?.Dead==true,label+"_real_world_canonical_caster_death",8);
                Check(_adventure.Player!.CurrentClip=="death"&&!Nodes(_adventure.Player).OfType<LuohanSourceAnimation>().Any(a=>!a.Finished)&&
                    !Nodes(_adventure.Player).OfType<JiayeSourceAnimation>().Any(a=>!a.Finished),label+"_real_caster_death_retires_original_sampler");
            }
            // Read observations only. No synthetic Advance, ForceStop, extra hit
            // roll, rewritten HP, or second cast is used to obtain coverage.
            var natural=await ObserveNaturalFx(skillId,rabbit.EntityId,hurt,casterDead,label);
            fxObservations.Add(new{skillId,request.OperationId,request.TargetId,request.TargetGeneration,request.ExpectedTargetRevision,
                firstEvent=events[0].EventId,lastEvent=events[^1].EventId,eventKinds=events.Select(e=>e.Kind).ToArray(),damage=result.Damage,
                missed=result.Kind=="Miss",impactObserved=visual.ImpactPlayed,visual.CastPlayed,visual.TargetDeathPlayed,visual.CasterCastRetired,
                visual.Coverage,visual.Diagnostic,sourceClip=skillId==35?LuohanSourceData.ClipName:JiayeSourceData.ClipName,natural,
                nativeModel=_adventure.Player!.ModelPath,viewEpoch=_adventure.LoadEpoch,mapEpoch=_travelState!.MapEpoch,
                counterDeltas=new{chant=afterCounts.Chant-beforeCounts.Chant,impact=afterCounts.Impact-beforeCounts.Impact,hurt=afterCounts.Hurt-beforeCounts.Hurt,
                    death=afterCounts.Death-beforeCounts.Death,casterDeath=afterCounts.CasterDeath-beforeCounts.CasterDeath,sound=afterCounts.Sound-beforeCounts.Sound},
                casterDeathObserved=casterDead,actualPixels=false,audibilityTested=false});
            File.WriteAllText(Path.Combine(output,"fx-observations.json"),JsonSerializer.Serialize(fxObservations,new JsonSerializerOptions{WriteIndented=true}));
            fxWatchingSkill=0;
            await NoReplayOnPoll(label);
        }
        string MapEpoch(string operation)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("combat-test-map-epoch:"+operation))).ToLowerInvariant();
        try
        {
            if(string.IsNullOrWhiteSpace(output)||string.IsNullOrWhiteSpace(hostOutput))throw new InvalidOperationException("live_output_paths_required");
            Directory.CreateDirectory(output);producer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);
            Check(!WantedEnvelopeProbeOnly&&_ui.AdventureUiEnabled,"normal_business_controller_and_ui_entry");
            Check(DisplayServer.GetName()=="headless","headless_scope_no_pixel_claim");
            GetTree().Root.Size=new(1440,900);GetTree().Root.ContentScaleSize=new(1440,900);await Frames(3);
            // Fresh account exists only in client memory; never serialize names/passwords.
            string user="c2"+Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(6)).ToLowerInvariant();
            string password=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
            await Click("RegisterButton");
            Named<LineEdit>("RegistrationUsername").Text=user;Named<LineEdit>("RegistrationPassword").Text=password;
            await Click("RegisterConfirmButton");
            await Until(()=>_authenticated&&!_authPending&&_pendingAdventureCatalog is null&&_adventureCatalog is{Enabled:true,CanCreate:true}&&ButtonsReady("CreateCharacterButton"),"registered_and_actual_creator_catalog",30);
            Check(_ui.Page=="characters","registration_uses_real_auth_and_creation_catalog");
            Named<LineEdit>("CharacterName").Text="验"+Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(5)).ToLowerInvariant();
            await Click("CreateCharacterButton");
            await Until(()=>_pendingAdventureCreate is null&&_pendingAdventureCatalog is null&&ButtonsReady("EnterSelectedCharacter"),"saved_creation_and_post_create_catalog",30);
            await Frames(3);await Click("EnterSelectedCharacter");
            await Until(()=>_inAdventure&&_selected!=0&&_cachedBusinessState is{Adventure:{}}&&AdventureGameplayReady&&_combatTestSaved&&_combatTestState is{Map:100},"first_real_town_native_ready",90);
            owner=_selected;generation=_cachedBusinessState!.Generation;nativeTown=true;
            Check(_adventureWorld?.CombatTestPolicy==CombatTestContract.Policy&&_adventure.ReadyFor(_adventureMovement!,_authenticationGeneration,_travelState!.MapEpoch),"admitted_test_world_and_original_town_native_ready");
            Check(_combatTestState!.Level==1&&_combatTestState.LearnedSkillCount==0,"new_profile_not_preseeded");
            await OpenTestNpc();
            await NpcAction("level-60");Check(_combatTestState!.Level==60&&_combatTestState.MaxHp==3000,"real_saved_level60");
            await NpcAction("learn-all-skills");Check(_combatTestState!.LearnedSkillCount==1245,"real_saved_learn_all_1245");
            await NpcAction("grant-equipment");Check(_combatTestState!.Items.Count(i=>i.Genre==0)==19&&_combatTestState.EquippedWeaponType==2,"real_saved_equipment19_default_sword");
            Check(_combatTestState.Items.Where(i=>i.Genre==0&&i.WeaponType>=0).Select(i=>i.WeaponType).Order().SequenceEqual(Enumerable.Range(0,15))&&
                _combatTestState.Items.Where(i=>i.Genre==0&&i.WeaponType<0).Select(i=>i.AllowedEquipmentSlot).Order().SequenceEqual(new[]{1,3,4,5}),"real_saved_all15_weapon_types_and_four_armor_slots");
            await NpcAction("grant-potions");Check(_combatTestState!.Items.Where(i=>i.Genre==1).Sum(i=>i.Quantity)==2970,"real_saved_potions2970");
            var granted=_combatTestState;
            Check(granted.Items.Where(i=>i.Genre==1).GroupBy(i=>i.Particular).OrderBy(g=>g.Key).Select(g=>(g.Key,g.Sum(i=>i.Quantity))).SequenceEqual(new[]{(42,990),(45,990),(48,990)})&&
                granted.Items.Count==49&&granted.Items.Count(i=>i.BagCell>=0)==44&&granted.Items.Count(i=>i.EquipmentSlot>0)==5&&granted.InventoryFreeCells==20,"real_saved_three_potion_kinds_and_full_grant_inventory_shape");
            var departure=await NpcAction("travel-out");
            await Until(()=>StableOwner(105)&&_adventure.CombatTestActorsReady&&_combatTestState!.Combat?.Monsters.Count==5,"real_field_native_ready",90);nativeField=true;
            Check(_travelState!.MapEpoch==MapEpoch(departure.OperationId),"saved_departure_owns_new_map_epoch");
            Check(_adventure.QaCombatActorReferences().All(a=>a.NativePresentation&&a.SourceMeshCount>0),"five_real_original_monster_models");
            await Click("StarterOpenInventory");await Until(()=>_ui.CombatTestItemsOpen,"original_inventory_button_opens_test_bag",8);
            var originalSword=_combatTestState!.Items.Single(i=>i.EquipmentSlot==2);
            var gloves=_combatTestState.Items.Single(i=>i.Genre==0&&i.WeaponType==0&&i.BagCell>=0);
            int oldGloveCell=gloves.BagCell;
            await ItemAction(gloves,"equip");
            Check(_combatTestState!.EquippedWeaponType==0&&_combatTestState.Items.Single(i=>i.InstanceId==gloves.InstanceId).EquipmentSlot==2&&
                _combatTestState.Items.Single(i=>i.InstanceId==originalSword.InstanceId).BagCell==oldGloveCell&&
                _combatTestState.Items.Single(i=>i.InstanceId==gloves.InstanceId).Generation==gloves.Generation&&_combatTestState.Items.Single(i=>i.InstanceId==originalSword.InstanceId).Generation==originalSword.Generation,"saved_glove_replaces_sword_in_original_inventory");
            await CloseItemBag("glove_for_fx");
            await CastOriginalFxOnce(35);
            int firstRabbitGeneration=_combatTestState!.Combat!.Monsters.Single(m=>m.ModelResource=="monster_10025").Generation;
            long firstVisitLastEvent=_combatTestState.Combat.LastEventId;
            await ReturnForFx("between_gs35_and_gs36");
            await OpenTestNpc();var secondDeparture=await NpcAction("travel-out");
            await Until(()=>StableOwner(105)&&_adventure.CombatTestActorsReady&&_combatTestState!.Combat?.Monsters.Count==5,"second_field_native_ready",90);
            Check(_travelState!.MapEpoch==MapEpoch(secondDeparture.OperationId)&&
                _combatTestState!.Combat!.Monsters.Single(m=>m.ModelResource=="monster_10025").Generation>firstRabbitGeneration&&
                _combatTestState.Combat.LastEventId==firstVisitLastEvent,"second_departure_new_target_generation_preserves_old_receipt_watermark");
            await CastOriginalFxOnce(36);
            await Click("StarterOpenInventory");await Until(()=>_ui.CombatTestItemsOpen,"original_bag_reopens_after_gs36",8);
            var beforeSwordVisual=VisualCounts();var beforeSwordResult=_adventure.LastCombatTestVisualResult;long beforeSwordEvent=_combatTestState!.Combat!.LastEventId;
            var swordInBag=_combatTestState.Items.Single(i=>i.InstanceId==originalSword.InstanceId);
            await ItemAction(swordInBag,"equip");
            Check(_combatTestState!.EquippedWeaponType==2&&_combatTestState.Items.Single(i=>i.InstanceId==originalSword.InstanceId).EquipmentSlot==2&&
                _combatTestState.Items.Single(i=>i.InstanceId==gloves.InstanceId).BagCell==oldGloveCell&&
                _combatTestState.Items.Single(i=>i.InstanceId==originalSword.InstanceId).Generation==swordInBag.Generation&&_combatTestState.Items.Single(i=>i.InstanceId==gloves.InstanceId).Generation==gloves.Generation,"saved_sword_replaces_glove_in_original_inventory");
            Check(VisualCounts()==beforeSwordVisual&&ReferenceEquals(beforeSwordResult,_adventure.LastCombatTestVisualResult)&&
                _adventure.QaVisualWatermark==beforeSwordEvent,"saved_weapon_switch_does_not_replay_retained_original_fx");
            await Until(()=>StableOwner(105)&&FreshCombatReadWindow()&&FindCombatTestLearnedSkill(35) is not null&&FindCombatTestLearnedSkill(36) is not null,"saved_sword_final_gate_owner_current");
            Check(!CanCastCombatTestSkill(35,1,out string reason35)&&reason35=="当前武器不满足服务器 GS 类别要求"&&
                !CanCastCombatTestSkill(36,1,out string reason36)&&reason36=="当前武器不满足服务器 GS 类别要求","saved_sword_rejects_both_glove_skills_specifically_for_weapon");
            await CloseItemBag("equipment");
            await NoReplayOnPoll("after_sword_switch");
            await Until(()=>_combatTestSkillSaved&&_combatTestSkillPages.Complete?.Count==1245&&_ui.CombatTestSkillsAvailable,"complete_server_skill_pages",90);
            Check(_combatTestSkillAcceptedSession==_adventureMovement!.Session,"learned_pages_bound_to_real_current_session");
            // Original GS78 is a currently learned sword-compatible proxy. Its
            // selection is explicit; C2 does not claim its original effect.
            Check(FindCombatTestLearnedSkill(78) is{Supported:true,WeaponRequirementMask:4},"server_declares_gs78_proxy_and_sword_requirement");
            await Click("OrdinarySkillsOpen");await Until(()=>_ui.CombatTestSkillsOpen,"original_skill_button_opens_test_panel");
            int pages=0;
            while(!ButtonsReady("CombatTestLearnedSkill78"))
            {if(++pages>_ui.SkillUiProbeBook.PageCount)throw new InvalidOperationException("gs78_not_in_saved_ui_pages");await Click("CombatTestSkillNextPage");}
            await Click("CombatTestLearnedSkill78");await Click("CombatTestSkillLevel1");await Click("CombatTestBindSlot1");
            Check(_ui.SkillUiProbeBook.Bindings[0] is{SkillId:78,Level:1},"original_panel_binds_gs78_level1_to_original_slot");
            await KeyInput(Key.Escape);if(_ui.CombatTestSkillsOpen)await KeyInput(Key.Escape);
            Check(!_ui.CombatTestSkillsOpen&&!_ui.ModalOpen,"original_escape_closes_choice_and_skill_panel");
            await Until(()=>StableOwner(105)&&_pendingCombatTest is null,"target_click_owner_current");
            // GS78's pinned Host source range is600 * default.01 =6. Read-only
            // preflight preserves the final Host nav/range gate; no direct move.
            var eligible78=_combatTestState!.Combat!.Monsters.Where(m=>m.Hp>0&&Vec3.Distance(m.Position,_adventureMovement!.Position)<=6&&
                _adventure.Map!.IsWalkableSegment(new(_adventureMovement.Position.X,_adventureMovement.Position.Z),new(m.Position.X,m.Position.Z)))
                .OrderBy(m=>Vec3.Distance(m.Position,_adventureMovement!.Position)).ToArray();
            Check(eligible78.Length>0,"gs78_current_living_target_within_source_range_and_real_navigation_segment");
            var monster=eligible78[0];
            Vector2 targetPoint=_adventure.CombatTestTargetScreenPoint(monster.EntityId)??throw new InvalidOperationException("target_projection_missing");
            Check(_adventure.TryHitCombatTest(targetPoint,out var target)&&target.EntityId==monster.EntityId&&!SourceClickGesture.IsPointerOverGui(GetViewport(),targetPoint),"real_monster_projection_has_exact_current_target");
            using(var move=new InputEventMouseMotion{Position=targetPoint,GlobalPosition=targetPoint})GetViewport().PushInput(move,true);
            using(var down=new InputEventMouseButton{Position=targetPoint,GlobalPosition=targetPoint,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})GetViewport().PushInput(down,true);
            await Frames();
            using(var up=new InputEventMouseButton{Position=targetPoint,GlobalPosition=targetPoint,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
            Check(_adventure.SelectedCombatTestTarget?.EntityId==monster.EntityId,"real_world_pointer_selects_monster");
            await Until(()=>CanCastCombatTestSkill(78,1,out _)&&FreshCombatReadWindow()&&!_ui.SkillUiProbeRootButton(0).Disabled,"actual_final_cast_gates_current");
            var beforeCast=_combatTestState!;
            var cast=await ClickOriginalHud(78,"original_hud_root_cast");
            Check(cast is{Action:"cast-skill",SkillId:78,SkillLevel:1}&&cast.TargetId==monster.EntityId,"one_explicit_hud_cast_request");
            await Until(()=>_pendingCombatTest is null&&_combatTestSaved&&_combatTestState!.Combat!.Events.Any(e=>e.OperationId==cast!.OperationId&&e.Kind=="Completed"),"saved_cast_matches_explicit_operation",8);
            var afterCast=_combatTestState!;var events=afterCast.Combat!.Events.Where(e=>e.OperationId==cast!.OperationId).ToArray();
            var impact=events.Single(e=>e.Kind is "Damage" or "Miss");damage=impact.Damage;missed=impact.Kind=="Miss";
            var afterMonster=afterCast.Combat.Monsters.Single(m=>m.EntityId==monster.EntityId);
            Check(afterCast.ActorRevision>cast!.ExpectedActorRevision&&afterCast.PlayerRevision>cast.ExpectedPlayerRevision&&afterCast.Revision>cast.ExpectedTestRevision,"saved_cast_advances_all_canonical_fences");
            Check(afterMonster.Hp==impact.HpAfter&&impact.HpBefore==monster.Hp&&impact.HpAfter==impact.HpBefore-impact.Damage,"server_impact_and_target_hp_consistent");
            Check(afterCast.Mana==beforeCast.Mana-beforeCast.CombatManaCost&&afterCast.Stamina==beforeCast.Stamina-beforeCast.CombatStaminaCost,"saved_cast_debits_server_resources_once");
            Check(VisualCounts()==beforeSwordVisual&&ReferenceEquals(beforeSwordResult,_adventure.LastCombatTestVisualResult)&&
                _adventure.QaVisualWatermark==afterCast.Combat.LastEventId,"unbound_gs78_advances_watermark_without_replaying_gs36");
            await Click("StarterOpenInventory");await Until(()=>_ui.CombatTestItemsOpen,"original_inventory_button_reopens_for_potion",8);
            var beforePotionVisual=VisualCounts();var beforePotionResult=_adventure.LastCombatTestVisualResult;long beforePotionEvent=_combatTestState!.Combat!.LastEventId;
            var potion=_combatTestState!.Items.Where(i=>i.Genre==1&&i.ManaRestorePercent>0&&i.HpRestorePercent==0&&i.CanUse).OrderBy(i=>i.InstanceId).First();
            int hpBeforePotion=_combatTestState.Hp,staminaBeforePotion=_combatTestState.Stamina,totalPotionBefore=_combatTestState.Items.Where(i=>i.Genre==1).Sum(i=>i.Quantity);
            await ItemAction(potion,"use-potion");
            var savedPotion=_combatTestState!.Items.Single(i=>i.InstanceId==potion.InstanceId);
            Check(savedPotion.Quantity==potion.Quantity-1&&savedPotion.Generation==potion.Generation&&_combatTestState.Items.Where(i=>i.Genre==1).Sum(i=>i.Quantity)==totalPotionBefore-1,"saved_original_potion_uses_one_owned_quantity");
            Check(_combatTestState.Mana==_combatTestState.MaxMana&&_combatTestState.Hp==hpBeforePotion&&_combatTestState.Stamina==staminaBeforePotion,"saved_original_mana_potion_restores_only_server_resource");
            Check(VisualCounts()==beforePotionVisual&&ReferenceEquals(beforePotionResult,_adventure.LastCombatTestVisualResult)&&
                _adventure.QaVisualWatermark==beforePotionEvent,"saved_potion_and_world_refresh_do_not_replay_old_fx");
            await CloseItemBag("potion");
            await NoReplayOnPoll("after_potion");
            await Until(()=>CanReturnCombatTest(out _)&&ButtonsReady("CombatTestReturn"),"return_control_current");
            var returning=await Click("CombatTestReturn")??throw new InvalidOperationException("return_command_not_sent");Check(returning is{Action:"travel-return",TargetMap:100},"one_explicit_new_test_return_control_request");
            await Until(()=>StableOwner(100),"returned_town_native_ready",90);returned=true;
            Check(_travelState!.MapEpoch==MapEpoch(returning!.OperationId)&&_combatTestState!.Hp==_combatTestState.MaxHp&&_combatTestState.Mana==_combatTestState.MaxMana,"saved_return_epoch_and_refill_from_server");
            await Click("AdventureMenu");await Click("AdventureReturn");await Until(()=>_selected==0&&!_leaving&&_ui.Page=="characters"&&ButtonsReady("CharacterLogoutButton"),"normal_character_leave_complete");
            await Click("CharacterLogoutButton");await Until(()=>!_logoutPending&&!_authenticated&&_ui.Page=="login"&&_ui.BusinessStatus=="已退出登录","normal_logout_confirmed",30);loggedOut=true;
            Check(!_connection.Connected,"normal_logout_retired_network_connection");
            Check(_adventure.QaVisualAdapter is null&&_adventure.LastCombatTestVisualResult is null,"final_return_and_logout_retire_all_visual_context");
            Check(explicitActions.Count==14&&explicitActions.Select(a=>a.OperationId).Distinct().Count()==14&&
                explicitActions.Count(a=>a.Action=="cast-skill"&&a.SkillId==35)==1&&explicitActions.Count(a=>a.Action=="cast-skill"&&a.SkillId==36)==1&&
                explicitActions.Count(a=>a.Action=="cast-skill"&&a.SkillId==78)==1&&explicitActions.Count(a=>a.Action=="use-potion")==1&&
                explicitActions.Count(a=>a.Action=="travel-out")==2&&explicitActions.Count(a=>a.Action=="travel-return")==2&&
                explicitActions.All(a=>a.Action!="reset-monsters"),"fourteen_distinct_explicit_operations_no_cast_retry_or_direct_reset");
            await Until(()=>_adventure.ActiveLoads==0,"all_native_loads_settled_before_exit",30);exit=0;
        }
        catch(Exception e)
        {
            error=e.GetType().Name+":"+phase;
            try
            {
                if(GodotObject.IsInstanceValid(_ui)&&!_ui.IsQueuedForDeletion())
                    RecordInput("terminal_failure",phase,diagnosticItem>0?_ui.C2LiveBagItemAliases(diagnosticItem):[],null);
            }
            catch(Exception diagnosticError){inputDiagnosticFailure=diagnosticError.GetType().Name;}
            if(output.Length>0)File.WriteAllText(Path.Combine(output,"first-failure.json"),JsonSerializer.Serialize(new{error,phase,checks=checks.Count},new JsonSerializerOptions{WriteIndented=true}));
        }
        finally
        {
            GetTree().NodeAdded-=ObserveAddedFxNode;
            foreach(var row in fxAudioWitnesses.Values)if(GodotObject.IsInstanceValid(row.Player))row.Player.Finished-=row.Finished;
            try{FlushInputDiagnostics();}
            catch(Exception diagnosticError){inputDiagnosticFailure=diagnosticError.GetType().Name;error??="input_diagnostic_write_failed";exit=1;}
            if(!string.IsNullOrWhiteSpace(output))
                File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=exit==0?"PASS":"FAIL",checks=checks.Count,assertions=checks,error,phase,producer,liveHost=true,syntheticWire=false,oneContinuousClient=true,actualPixels=false,captures=Array.Empty<string>(),nativeTown,nativeField,returned,loggedOut,damage,missed,characterId=owner,generation,operations,fxObservations,originalFxOperationsObserved=fxObservations.Count,synthetic59Inherited=false,actualCasterDeathRequired=false,inputDiagnosticRows=inputDiagnostics.Count,inputGestureRows=inputGestures.Count,inputDiagnosticFailure},new JsonSerializerOptions{WriteIndented=true}));
            if(exit==0&&hostOutput.Length>0)File.WriteAllText(Path.Combine(hostOutput,"stop.request"),"complete\n");
            if(error is not null)GD.PushError("COMBAT_TEST_C2_FX_LIVE "+error);
            GD.Print("COMBAT_TEST_C2_FX_LIVE "+(exit==0?"PASS":"FAIL")+" checks="+checks.Count);GetTree().Quit(exit);
        }
    }
}
