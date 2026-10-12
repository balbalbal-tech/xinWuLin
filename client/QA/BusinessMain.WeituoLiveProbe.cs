using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
using Jianxia2.Client.QA;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Weituo;
using System.Security.Cryptography;
using RandomNumberGenerator = System.Security.Cryptography.RandomNumberGenerator;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// Real normal controls and TCP. The pointer/navigation helpers preserve the
// existing ZhanmoWireLiveProbe path. No fixture setters or synthesized receipts.
public partial class BusinessMain
{
    private Action? _weituoLiveDispatch;
    internal void ObserveWeituoLiveDispatch()=>_weituoLiveDispatch?.Invoke();
    internal async Task<int> RunWeituoLiveProbe()
    {
        string output=OS.GetEnvironment("WEITUO_LIVE_OUTPUT");
        var checks=new List<string>();var operations=new List<object>();var stages=new List<object>();
        var savedRows=new List<object>();var movementRows=new List<object>();var selectionRows=new List<object>();var evidence=new List<object>();
        var explicitActions=new List<CombatTestActionRequest>();var allMoves=new List<AdventureMoveRequest>();
        var inputDiagnostics=new List<object>();var inputGestures=new List<object>();
        var castEvidence=new List<object>();string phase="initializing";string? error=null,observerFailure=null;int exit=1;
        uint owner=0;int generation=0;bool returned=false,loggedOut=false,nativeTown=false,nativeField=false;
        int hitCasts=0,missCasts=0;long diagnosticItem=0;ulong lastInputDiagnostic=0;int diagnosticAttempt=0;bool diagnosticDownStarted=false;
        WeituoLiveWitness? witness=null;Action<AdventureMoveRequest>? previousMoveObserver=AdventureMoveRequestedForQa;
        void FlushRaw()=>File.WriteAllText(Path.Combine(output,"observations.json"),JsonSerializer.Serialize(new{phase,stages,operations,savedRows,movementRows,selectionRows,evidence,inputDiagnostics,inputGestures}));
        void Stage(string name,object? detail=null){stages.Add(new{ordinal=stages.Count,name,ticks=Time.GetTicksMsec(),detail});FlushRaw();}
        void Check(bool value,string label){if(!value){phase=label;throw new InvalidOperationException(label);}checks.Add(label);GD.Print("PASS WEITUO_LIVE "+label);}
        async Task Frames(int count=1){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);ObserveWeituoLiveDispatch();if(observerFailure is not null)throw new InvalidOperationException(observerFailure);}
        async Task Until(Func<bool> condition,string label,double seconds=30)
        {phase=label;ulong start=Time.GetTicksMsec();while(!condition()){if(Time.GetTicksMsec()-start>=seconds*1000)throw new TimeoutException(label);await Frames();}}
        IEnumerable<Node> Nodes(Node node)
        {if(!GodotObject.IsInstanceValid(node)||node.IsQueuedForDeletion())yield break;yield return node;foreach(var child in node.GetChildren())foreach(var nested in Nodes(child))yield return nested;}
        Button[] NamedButtons(string name)=>Nodes(_ui).OfType<Button>().Where(b=>b.Name==name&&b.IsVisibleInTree()).ToArray();
        T Named<T>(string name) where T:Control=>Nodes(_ui).OfType<T>().Single(c=>c.Name==name&&c.IsVisibleInTree());
        bool ButtonsReady(string name)=>NamedButtons(name).Any(b=>!b.Disabled);
        void ObserveCommand(CombatTestActionRequest q)
        {
            if(explicitActions.Any(x=>x.RequestId==q.RequestId))return;
            explicitActions.Add(q);
            Check(explicitActions.Count<=9,"bounded_normal_operations");
            Check(q.Action is "level-60" or "learn-all-skills" or "grant-equipment" or "equip" or "travel-out" or "cast-skill" or "travel-return","normal_operation_kind");
            if(q.Action=="cast-skill")Check(q.SkillId==38&&q.SkillLevel==1,"only_gs38_level1_cast");
            operations.Add(new{q.Action,q.OperationId,q.ExpectedActorRevision,q.ExpectedPlayerRevision,q.ExpectedTestRevision,q.TargetMap,q.SkillId,q.SkillLevel,q.TargetId,q.TargetGeneration,q.ExpectedTargetRevision,q.ItemInstanceId,q.ItemGeneration,q.EquipmentSlot});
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
                ObserveWeituoLiveDispatch();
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
                if(inputGestures.Count>=256)throw new InvalidDataException("gesture_budget");inputGestures.Add(new{label,attempts,physicalDownCount=physicalDowns,downStarted=physicalDowns>0,
                    downWindowMs,downElapsedMs,returned,elapsedMs=Time.GetTicksMsec()-started,deadlineMs=8000});
            }
        }
        async Task<CombatTestActionRequest?> Click(string name,Func<bool>? gate=null)
        {var result=await ClickCandidates(()=>NamedButtons(name),name,gate);return result.Request;}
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
            await Until(()=>StableOwner(100)&&FreshCombatReadWindow()&&_ui.CombatTestItemsOpen&&
                ReferenceEquals(_ui.C2LiveItemsSnapshot,_combatTestState),"item_menu_current_"+action,8);
            bool worn=item.EquipmentSlot>0;
            Button[] Receivers()=>worn?Nodes(_ui).OfType<Button>().Where(b=>b.IsVisibleInTree() &&
                (b.Name=="CombatTestEquippedItem_"+item.InstanceId || b.Name.ToString().StartsWith("CombatTestEquippedItem_"+item.InstanceId+"_Icon",StringComparison.Ordinal))).ToArray():_ui.C2LiveBagItemReceivers(item.InstanceId);
            Check(worn?Receivers().Length>0:Receivers().Length==1,"current_original_item_receiver_"+action);
            string itemLabel="CombatTestBagItem_"+item.InstanceId;
            bool ItemGate()=>StableOwner(100)&&FreshCombatReadWindow()&&ReferenceEquals(_ui.C2LiveItemsSnapshot,_combatTestState);
            RecordInput("before_item_hover",itemLabel,_ui.C2LiveBagItemAliases(item.InstanceId),ItemGate());
            var selected=await ClickCandidates(Receivers,itemLabel,ItemGate);
            Check(Receivers().Contains(selected.Button),"original_receiver_still_bound_to_current_item_"+action);
            Check(_ui.C2LiveItemTipOpen,"original_item_tip_is_visible_"+action);
            var q=await Click("CombatTestItemAction_"+item.InstanceId,()=>StableOwner(100)&&FreshCombatReadWindow()&&
                ReferenceEquals(_ui.C2LiveItemsSnapshot,_combatTestState))??throw new InvalidOperationException("item_command_not_sent");
            Check(q.Action==action&&q.ItemInstanceId==item.InstanceId&&q.ItemGeneration==item.Generation&&q.EquipmentSlot==(action=="equip"?item.AllowedEquipmentSlot:action=="unequip"?item.EquipmentSlot:0),"single_original_item_action_"+action);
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
        async Task<CombatTestActionRequest> ClickOriginalHud(int skillId,int slotIndex,string label)
        {
            
            ulong deadline=Time.GetTicksMsec()+8000,started=Time.GetTicksMsec();int attempts=0,physicalDowns=0;bool returned=false;
            long downElapsedMs=-1,downWindowMs=0;
            try
            {
                while(Time.GetTicksMsec()<deadline)
                {
                    attempts++;
                    if(!CanCastCombatTestSkill(skillId,1,out _)||!FreshCombatReadWindow()){await Frames();continue;}
                    var root=_ui.SkillUiProbeRootButton(slotIndex);var aliases=_ui.SkillUiProbeAliases(slotIndex);
                    if(root.Disabled){await Frames();continue;}
                    var points=new[]{new Vector2(.5f,.02f),new Vector2(.5f,.98f),new Vector2(.02f,.5f),new Vector2(.98f,.5f)}
                        .Select(v=>root.GetGlobalTransformWithCanvas()*(root.Size*v)).Where(p=>GetViewport().GetVisibleRect().HasPoint(p)&&
                            aliases.Where(a=>!ReferenceEquals(a,root)&&a.IsVisibleInTree()).All(a=>!new Rect2(Vector2.Zero,a.Size).HasPoint(a.GetGlobalTransformWithCanvas().AffineInverse()*p))).ToArray();
                    if(points.Length==0)throw new InvalidOperationException(label+"_uncovered_original_hud_point_missing");
                    var point=points[0];GetViewport().GuiReleaseFocus();
                    using(var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(motion,true);
                    await Frames();
                    bool Current()=>Time.GetTicksMsec()<deadline&&GodotObject.IsInstanceValid(root)&&!root.IsQueuedForDeletion()&&
                        root.IsVisibleInTree()&&!root.Disabled&&ReferenceEquals(root,_ui.SkillUiProbeRootButton(slotIndex))&&
                        ReferenceEquals(GetViewport().GuiGetHoveredControl(),root)&&CanCastCombatTestSkill(skillId,1,out _)&&FreshCombatReadWindow();
                    if(!Current())continue;
                    var request=await Pointer(root,point,label,Current,()=>
                    {physicalDowns++;witness?.MarkPhysicalDown();downElapsedMs=(long)(Time.GetTicksMsec()-started);downWindowMs=(long)_combatTestNextRead-(long)Time.GetTicksMsec();});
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
                inputGestures.Add(new{label,attempts,physicalDownCount=physicalDowns,downStarted=physicalDowns>0,
                    downElapsedMs,downWindowMs,returned,elapsedMs=Time.GetTicksMsec()-started,deadlineMs=8000});
            }
        }
        async Task KeyInput(Key key)
        {
            GetViewport().GuiReleaseFocus();
            using(var down=new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true})GetViewport().PushInput(down,true);
            using(var up=new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false})GetViewport().PushInput(up,true);
            await Frames(2);
        }
        async Task BindOriginalSkill()
        {
            await Until(()=>StableOwner(105)&&_combatTestSkillSaved&&_combatTestSkillPages.Complete?.Count==1245&&_ui.CombatTestSkillsAvailable&&FreshCombatReadWindow(),"complete_real1245_book_before_binding",90);
            var skill=FindCombatTestLearnedSkill(38);
            evidence.Add(new{kind="skill_identity",skill});FlushRaw();
            Check(skill is{Supported:true,Level:1,MaximumExecutableLevel:>=1,WeaponRequirementMask:1,SourceClientSkillId:11072},"gs38_exact_server_skill_and_new11072_mapping");
            Check(CombatTestSkillIcons.TryResolve(skill,out var sourceIcon)&&sourceIcon is{FamilyIcon:false},"gs38_original_exact_row_icon_resolves");
            var expectedIcon=CombatTestSkillIcons.Get(skill);Check(expectedIcon is not null,"gs38_original_icon_resource_exists");
            await Click("OrdinarySkillsOpen");await Until(()=>_ui.CombatTestSkillsOpen,"original_skill_panel_open");
            Check(_ui.SkillUiProbeBook.PageCount is>0 and<=256,"bounded_original_book_pages");
            await Click("OriginalSkillPage1");
            Check(_ui.OriginalSkillProbePage==1,"original_advanced_page_selected");
            // Explicit test-character browser. Its native popup is operated only
            // through physical pointer edges, never Select/EmitSignal/state writes.
            var careerPicker=_ui.OriginalSkillProbePicker;
            int careerIndex=Enumerable.Range(0,careerPicker.ItemCount).Single(i=>careerPicker.GetItemId(i)==3);
            Check(careerPicker.ItemCount is>0 and<=32&&careerPicker.IsVisibleInTree()&&!careerPicker.Disabled,
                "test_only_career_browser_available_for_saved_faction0");
            int careerSelections=0;long selectedCareerIndex=-1;
            void CareerSelected(long index){careerSelections++;selectedCareerIndex=index;}
            careerPicker.ItemSelected+=CareerSelected;
            try
            {
                await Click("TestOnlyCareerPicker");
                var popup=careerPicker.GetPopup();
                await Until(()=>popup.Visible,"career_popup_open_from_real_pointer");
                Check(popup.IsEmbedded()&&popup.GetItemId(careerIndex)==3&&!popup.IsItemDisabled(careerIndex),
                    "career_popup_live_embedded_item3");
                Vector2? careerPoint=null;int hoverSteps=0;
                Vector2 lastCareerPoint=careerPicker.GetGlobalTransformWithCanvas()*(careerPicker.Size/2);
                for(int y=2;y<popup.Size.Y-2&&hoverSteps<512;y+=2)
                {
                    var point=new Vector2(popup.Position.X+popup.Size.X/2f,popup.Position.Y+y);
                    if(!GetViewport().GetVisibleRect().HasPoint(point))throw new InvalidDataException("career_popup_hover_outside_viewport");
                    using(var move=new InputEventMouseMotion{Position=point,GlobalPosition=point,Relative=point-lastCareerPoint,Velocity=(point-lastCareerPoint)*60f})GetViewport().PushInput(move,true);
                    lastCareerPoint=point;hoverSteps++;await Frames();
                    if(popup.GetFocusedItem()==careerIndex){careerPoint=point;break;}
                }
                Check(careerPoint.HasValue&&popup.Visible&&popup.GetFocusedItem()==careerIndex,
                    "career3_item_resolved_by_actual_popup_hover");
                Vector2 itemPoint=careerPoint!.Value;
                using(var down=new InputEventMouseButton{Position=itemPoint,GlobalPosition=itemPoint,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})GetViewport().PushInput(down,true);
                await Frames();
                using(var up=new InputEventMouseButton{Position=itemPoint,GlobalPosition=itemPoint,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
                await Until(()=>!popup.Visible&&careerPicker.GetSelectedId()==3&&_ui.OriginalSkillProbeCareer==3,
                    "career3_selected_by_one_native_popup_click");
                Check(careerSelections==1&&selectedCareerIndex==careerIndex,"career3_one_actual_item_selected_signal");
                evidence.Add(new{kind="test_career_browser_pointer",page=_ui.OriginalSkillProbePage,careerId=careerPicker.GetSelectedId(),careerIndex,
                    hoverSteps,point=new[]{itemPoint.X,itemPoint.Y},physicalDownCount=1,physicalUpCount=1,itemSelectedSignals=careerSelections});FlushRaw();
            }
            finally{careerPicker.ItemSelected-=CareerSelected;}
            await Until(()=>ButtonsReady("OriginalStudy306"),"original_shaolin_study306_visible");
            var originalStudyButton=Nodes(_ui.SkillUiProbePanel).OfType<Button>().Single(b=>b.Name=="OriginalStudy306"&&b.IsVisibleInTree());
            SourcePrefabImage? originalStudyIcon=null;
            for(Node? owner=originalStudyButton.GetParent();owner is Control originalRow;owner=owner.GetParent())
                if(SourcePrefabView.ChildComponent<Label>(originalRow,"$level") is not null)
                {originalStudyIcon=SourcePrefabView.ChildComponent<SourcePrefabImage>(originalRow,"$Icon");break;}
            Check(originalStudyIcon is not null&&originalStudyIcon.IsVisibleInTree()&&ReferenceEquals(originalStudyIcon.Texture,expectedIcon),"gs38_original_learned_row_icon_identity");
            await Click("OriginalStudy306");
            var selectedIcon=SourcePrefabView.ChildComponent<SourcePrefabImage>(_ui.SkillUiProbeChoice,"$icon");
            Check(selectedIcon is not null&&selectedIcon.IsVisibleInTree()&&ReferenceEquals(selectedIcon.Texture,expectedIcon),"gs38_selected_original_icon_identity");
            await Click("CombatTestSkillLevel1");await Click("CombatTestBindSlot8");
            Check(_ui.CombatTestSkillBindings[7] is{SkillId:38,Level:1},"gs38_level1_real_slot8_bound");
            await KeyInput(Key.Escape);if(_ui.CombatTestSkillsOpen)await KeyInput(Key.Escape);
            Check(!_ui.ModalOpen&&!_ui.CombatTestSkillsOpen&&ReferenceEquals(_ui.SkillBatchHudIcon(7)?.Texture,expectedIcon),"gs38_real_hud_original_icon_visible");
        }
        async Task MoveNear(CombatTestMonsterSnapshot target)
        {
            await Until(()=>StableOwner(105)&&FreshCombatReadWindow()&&!_ui.ModalOpen,"ground_current_owner");
            // Ground Move uses the same source-native FindPath kernel as the server's
            // CombatTestMapProfile.TryPlan. A direct line is not a production prerequisite.
            byte[] navigationBytes=Godot.FileAccess.GetFileAsBytes("res://assets/maps/10008_quanzhoufuxi/navigation.json.gz");
            string navigationSha=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(navigationBytes)).ToLowerInvariant();
            Check(navigationSha==_adventureMovement!.NavigationSha256&&_adventureMovement.GsMap==105&&_adventureMovement.ClientMap==10008,"ground_original_navigation_matches_authority");
            using var navigationDocument=JsonDocument.Parse(Jianxia2.Shared.NavigationMesh.DecodePayload(navigationBytes,true));
            var movementNavigation=Jianxia2.Shared.NavigationMesh.FromJson(navigationDocument.RootElement.GetProperty("navigation"));
            Check(movementNavigation.IsNative&&movementNavigation.PolygonCount==1225,"ground_original_native_navigation_domain");
            List<Vec3>? selectedPath=null;double selectedPathLength=0;Vec3 selectedPathOrigin=new(),selectedPathDestination=new();
            bool Plan(Vec3 requested)
            {
                selectedPath=null;selectedPathLength=0;
                // Exact existing map105 Q16 destination quantization; client never supplies an origin.
                const double anchorX=43.047934,anchorZ=50.666993,scaleX=.32,scaleZ=-.16,one=65536;
                double gx=1000+(requested.X-anchorX)/scaleX,gz=1000+(requested.Z-anchorZ)/scaleZ;
                if(!double.IsFinite(gx)||!double.IsFinite(gz)||gx is <1 or >100000||gz is <1 or >100000)return false;
                long x=(long)Math.Round(gx*one,MidpointRounding.AwayFromZero),z=(long)Math.Round(gz*one,MidpointRounding.AwayFromZero);
                Vec3 destination=new((float)(anchorX+scaleX*(x/one-1000)),0,(float)(anchorZ+scaleZ*(z/one-1000)));
                Vec3 origin=_adventureMovement!.Position;
                if(!movementNavigation.Contains(origin.X,origin.Z)||!movementNavigation.Contains(destination.X,destination.Z))return false;
                var path=movementNavigation.FindPath(origin,destination);
                if(path is null||path.Count is <1 or >256)return false;
                Vec3 current=origin;double length=0;
                foreach(var waypoint in path)
                {
                    if(!waypoint.IsFinite||waypoint.Y!=0||!movementNavigation.ContainsSegment(current,waypoint))return false;
                    length+=Math.Sqrt((double)(current.X-waypoint.X)*(current.X-waypoint.X)+(double)(current.Z-waypoint.Z)*(current.Z-waypoint.Z));if(length>256)return false;current=waypoint;
                }
                selectedPath=path;selectedPathLength=length;selectedPathOrigin=origin;selectedPathDestination=destination;return true;
            }
            // QA candidate search only: source target LOS, range and actual UI hit gates stay required.
            var offsets=new List<Vector2>{new(1,0),new(-1,0),new(0,1),new(0,-1),new(.7f,.7f),new(-.7f,.7f),new(.7f,-.7f),new(-.7f,-.7f)};
            foreach(float radius in new[]{.55f,.7f,.8f})
                for(int i=0;i<32;i++){float angle=i*Mathf.Tau/32;offsets.Add(new(Mathf.Cos(angle)*radius,Mathf.Sin(angle)*radius));}
            int candidatePasses=0;
            Vector2? Pick(out Vec3 endpoint)
            {
                endpoint=new();var candidates=new List<object>();Vector2? selected=null;
                foreach(var o in offsets)
                {
                    var p=new Vec3(target.Position.X+o.X,0,target.Position.Z+o.Y);string reason="";Vector2? screen=null;Vec3? destination=null;
                    if(Vec3.Distance(p,_adventureMovement!.Position)<.2)reason="too_close_to_current_position";
                    else if(!_adventure.Map!.IsWalkable(new(p.X,p.Z)))reason="endpoint_not_walkable";
                    else if(!_adventure.Map.IsWalkableSegment(new(p.X,p.Z),new(target.Position.X,target.Position.Z)))reason="endpoint_target_los_blocked";
                    else if(!Plan(p))reason="approach_original_path_rejected";
                    else if(!CombatTestAttackPlanner.KeepsTargetCenterClear(_adventureMovement.Position,p,target.Position))reason="approach_crosses_target_center";
                    else if(_adventure.ScreenPoint(p) is not{} projected)reason="screen_projection_missing";
                    else
                    {
                        screen=projected;
                        if(!GetViewport().GetVisibleRect().Grow(-2).HasPoint(projected))reason="outside_visible_viewport";
                        else if(SourceClickGesture.IsPointerOverGui(GetViewport(),projected))reason="gui_occluded";
                        else if(_adventure.TryHitCombatTest(projected,out _))reason="would_hit_combat_actor";
                        else if(_adventure.TryStarterNpc(projected,out _))reason="would_hit_npc";
                        else if(!_adventure.TryDestination(projected,out var clicked))reason="ground_projection_missing";
                        else
                        {
                            destination=clicked;
                            if(Vec3.Distance(clicked,target.Position)>=.86||Vec3.Distance(clicked,target.Position)<=.15)reason="projected_endpoint_outside_approach_ring";
                            else if(!CombatTestAttackPlanner.KeepsTargetCenterClear(_adventureMovement.Position,clicked,target.Position))reason="projected_approach_crosses_target_center";
                            else if(!Plan(clicked))reason="projected_original_path_rejected";
                            else{reason="accepted";selected=projected;endpoint=clicked;}
                        }
                    }
                    candidates.Add(new{offsetX=o.X,offsetZ=o.Y,proposed=p,screen,destination,reason,path=selectedPath,pathLength=selectedPathLength});
                    if(selected is not null)break;
                }
                if(candidatePasses++<128)
                {
                    evidence.Add(new{kind="ground_candidates",pass=candidatePasses,ticks=Time.GetTicksMsec(),
                        currentPosition=_adventureMovement?.Position,targetPosition=target.Position,
                        viewport=GetViewport().GetVisibleRect().ToString(),accepted=selected is not null,candidates});
                    FlushRaw();
                }
                return selected;
            }
            ulong start=Time.GetTicksMsec(),deadline=start+8000;int attempts=0,downs=0;bool released=false;
            int commands=explicitActions.Count,moves=allMoves.Count;long previousSequence=_adventureMovement!.LastSequence;Vec3 chosen=new();
            var selectedBefore=_adventure.SelectedCombatTestTarget;
            try
            {
                while(Time.GetTicksMsec()<deadline)
                {
                    attempts++;if(!StableOwner(105)||!FreshCombatReadWindow()||_ui.ModalOpen){await Frames();continue;}
                    if(Pick(out _) is not{} point){phase="ground_visible_navigable_endpoint_missing";throw new InvalidDataException(phase);}
                    GetViewport().GuiReleaseFocus();using(var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(motion,true);await Frames();
                    bool Current()=>Time.GetTicksMsec()<deadline&&StableOwner(105)&&FreshCombatReadWindow()&&!_ui.ModalOpen&&Pick(out chosen) is{} p&&p.IsEqualApprox(point);
                    using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})
                    {if(!Current())continue;downs++;GetViewport().PushInput(down,true);ObserveWeituoLiveDispatch();}
                    await Frames();
                    using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
                    released=true;ObserveWeituoLiveDispatch();await Frames();break;
                }
                movementRows.Add(new{moment="original_navigation_plan",navigationSha,origin=selectedPathOrigin,destination=selectedPathDestination,path=selectedPath,pathLength=selectedPathLength,maximumWaypoints=256,maximumPathLength=256});FlushRaw();
                movementRows.Add(new{moment="after_ground_release",downs,released,commandsBefore=commands,commandsAfter=explicitActions.Count,movesBefore=moves,movesAfter=allMoves.Count,chosen});FlushRaw();
                Check(downs==1&&released&&allMoves.Count==moves+1&&explicitActions.Count==commands,"one_real_ground_movement_no_cast");
                var request=allMoves.Last();
                Check(request.Sequence>previousSequence&&Vec3.Distance(new((float)request.TargetX,0,(float)request.TargetZ),chosen)<.02,"ground_request_matches_clicked_endpoint");
                await Until(()=>StableOwner(105)&&_adventureMovement!.LastSequence==request.Sequence&&Vec3.Distance(_adventureMovement.Position,chosen)<.02,"actual_saved_stopped_movement",45);
                var current=_combatTestState!.Combat!.Monsters.Single(m=>m.EntityId==target.EntityId);
                movementRows.Add(new{moment="saved_stop",sequence=request.Sequence,position=_adventureMovement!.Position,destination=_adventureMovement.Destination,
                    _adventureMovement.Saved,_adventureMovement.Moving,_adventureMovement.PositionRevision,distance=Vec3.Distance(_adventureMovement.Position,target.Position),
                    targetEntity=target.EntityId,targetGeneration=target.Generation,targetRevision=current.Revision,targetHp=current.Hp});FlushRaw();
                Check(Vec3.Distance(_adventureMovement!.Position,target.Position)<.96&&current.Generation==target.Generation&&current.Revision==target.Revision&&current.Hp==target.Hp&&
                    Equals(selectedBefore,_adventure.SelectedCombatTestTarget)&&!_combatTestClickAttack.PendingAttack,"saved_stop_source_range_target_unchanged_unselected");
            }
            finally{inputGestures.Add(new{label="ground_move",attempts,physicalDownCount=downs,downStarted=downs>0,returned=released,elapsedMs=Time.GetTicksMsec()-start,deadlineMs=8000});}
        }
        async Task SelectTarget(CombatTestMonsterSnapshot target)
        {
            ulong start=Time.GetTicksMsec(),deadline=start+8000;int attempts=0,downs=0;bool released=false;
            int commands=explicitActions.Count,moves=allMoves.Count;
            try
            {
                while(Time.GetTicksMsec()<deadline)
                {
                    attempts++;if(!StableOwner(105)||!FreshCombatReadWindow()||_ui.ModalOpen){await Frames();continue;}
                    if(_adventure.CombatTestTargetScreenPoint(target.EntityId) is not{} point)throw new InvalidDataException("target_projection_missing");
                    GetViewport().GuiReleaseFocus();using(var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(motion,true);await Frames();
                    bool Current()=>Time.GetTicksMsec()<deadline&&StableOwner(105)&&FreshCombatReadWindow()&&!_ui.ModalOpen&&
                        GetViewport().GetVisibleRect().Grow(-2).HasPoint(point)&&!SourceClickGesture.IsPointerOverGui(GetViewport(),point)&&
                        _adventure.TryHitCombatTest(point,out var hit)&&hit.EntityId==target.EntityId&&hit.TargetGeneration==target.Generation&&CombatTestTargetCurrent(hit,out _);
                    using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})
                    {if(!Current())continue;downs++;GetViewport().PushInput(down,true);ObserveWeituoLiveDispatch();}
                    Check(_combatTestTargetPointerOwned,"target_down_normal_controller_owns_release");await Frames();
                    using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
                    released=true;ObserveWeituoLiveDispatch();await Frames();break;
                }
                var selected=_adventure.SelectedCombatTestTarget;
                selectionRows.Add(new{target.EntityId,target.Generation,target.Revision,selectedEntity=selected?.EntityId,selectedGeneration=selected?.TargetGeneration,selectedRevision=selected?.TargetRevision,
                    downs,released,pendingAttack=_combatTestClickAttack.PendingAttack,pointerOwned=_combatTestTargetPointerOwned,commandsBefore=commands,commandsAfter=explicitActions.Count,movesBefore=moves,movesAfter=allMoves.Count});FlushRaw();
                Check(downs==1&&released&&!_combatTestTargetPointerOwned&&!_combatTestClickAttack.PendingAttack&&selected?.EntityId==target.EntityId&&selected.TargetGeneration==target.Generation&&
                    explicitActions.Count==commands&&allMoves.Count==moves,"single_world_selection_no_default_attack_or_movement");
            }
            finally{inputGestures.Add(new{label="target_selection",attempts,physicalDownCount=downs,downStarted=downs>0,returned=released,elapsedMs=Time.GetTicksMsec()-start,deadlineMs=8000});}
        }
        try
        {
            Check(!_connection.Connected&&!_authenticated&&!WantedEnvelopeProbeOnly&&_ui.AdventureUiEnabled,"normal_controller_before_registration");
            _weituoLiveDispatch=()=>{try{if(_combatTestRequest?.Request is CombatTestActionRequest q)ObserveCommand(q);}catch(Exception e){observerFailure??=e.GetType().Name;}};
            AdventureMoveRequestedForQa=q=>{previousMoveObserver?.Invoke(q);allMoves.Add(q);};
            GetTree().Root.Size=new(1440,900);GetTree().Root.ContentScaleSize=new(1440,900);await Frames(3);
            // Ephemeral test credentials remain only in the registration controls/memory.
            string user="wt"+Convert.ToHexString(RandomNumberGenerator.GetBytes(6)).ToLowerInvariant(),password=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
            await Click("RegisterButton");Named<LineEdit>("RegistrationUsername").Text=user;Named<LineEdit>("RegistrationPassword").Text=password;await Click("RegisterConfirmButton");
            await Until(()=>_authenticated&&!_authPending&&_pendingAdventureCatalog is null&&_adventureCatalog is{Enabled:true,CanCreate:true}&&ButtonsReady("CreateCharacterButton"),"real_registration_saved");
            Named<LineEdit>("CharacterName").Text="验"+Convert.ToHexString(RandomNumberGenerator.GetBytes(5)).ToLowerInvariant();await Click("CreateCharacterButton");
            await Until(()=>_pendingAdventureCreate is null&&_pendingAdventureCatalog is null&&ButtonsReady("EnterSelectedCharacter"),"real_character_created");
            await Frames(3);await Click("EnterSelectedCharacter");
            await Until(()=>_inAdventure&&_selected!=0&&_cachedBusinessState is{Adventure:{}}&&AdventureGameplayReady&&_combatTestSaved&&_combatTestState is{Map:100},"real_town_ready",90);
            owner=_selected;generation=_cachedBusinessState!.Generation;nativeTown=true;
            Check(_adventure.Player is{ModelPath:TrainingAssets.Model,NativePresentation:true},"normal_male1011_exact_native_model");
            Check(_combatTestState!.Level==1&&_combatTestState.LearnedSkillCount==0,"fresh_profile_not_preseeded");
            Stage("fresh_town");
            await OpenTestNpc();await NpcAction("level-60");Check(_combatTestState!.Level==60,"saved_level60");
            await NpcAction("learn-all-skills");Check(_combatTestState!.LearnedSkillCount==1245,"saved_learn_all1245");
            await NpcAction("grant-equipment");Check(_combatTestState!.Items.Count(i=>i.Genre==0)==19,"saved_original19_equipment");
            await Click("CombatTestNpc_close");await Click("StarterOpenInventory");await Until(()=>_ui.CombatTestItemsOpen,"original_inventory_open",8);
            var glove=_combatTestState!.Items.Single(i=>i.Genre==0&&i.Detail==0&&i.Particular==4219);
            Check(glove is{WeaponType:0,RequiredLevel:60,AllowedEquipmentSlot:2,CanEquip:true},"original_level60_glove4219");
            await ItemAction(glove,"equip");
            Check(_combatTestState!.EquippedWeaponType==0&&_combatTestState.Items.Single(i=>i.InstanceId==glove.InstanceId).EquipmentSlot==2,"saved_glove_weapontype0_equipped");
            await CloseItemBag("weituo");Stage("original_glove_equipped");
            await OpenTestNpc();await NpcAction("travel-out");
            await Until(()=>StableOwner(105)&&_adventure.CombatTestActorsReady&&_combatTestState!.Combat is{DeploymentId:CombatTestDeployment.HumanoidField,Monsters.Count:40},"real105_humanoid40_ready",90);nativeField=true;
            Check(_adventure.QaCombatActorReferences().All(a=>a.NativePresentation&&a.SourceMeshCount>0),"forty_original_native_actors");
            await BindOriginalSkill();Stage("gs38_original_slot8_bound");
            var target=_combatTestState!.Combat!.Monsters.Where(m=>m.Hp>0&&m.Lifecycle=="alive"&&m.ModelResource=="monster_10019")
                .OrderBy(m=>Vec3.Distance(_adventureMovement!.Position,m.Position)).ThenBy(m=>m.EntityId).First();
            await MoveNear(target);await SelectTarget(target);Stage("normal_ground_move_and_selection");
            // One physical HUD click per intent. A genuine random Miss may be
            // followed by at most two NEW normal casts after every normal gate.
            // There is no seed override, repeat of a saved receipt, or +200ms hit.
            for(int castNumber=1;castNumber<=3;castNumber++)
            {
                if(castNumber>1)
                {
                    target=_combatTestState!.Combat!.Monsters.Single(m=>m.EntityId==target.EntityId);
                    Check(target.Hp>0&&target.Lifecycle=="alive"&&_combatTestState.Hp>0,"retry_after_miss_has_living_eligible_owners");
                    await SelectTarget(target);
                }
                await Until(()=>StableOwner(105)&&FreshCombatReadWindow()&&CanCastCombatTestSkill(38,1,out _)&&!_ui.SkillUiProbeRootButton(7).Disabled,"normal_gs38_cooldown_range_target_gate",30);
                var before=_combatTestState!;target=before.Combat!.Monsters.Single(m=>m.EntityId==target.EntityId);
                int commandsBefore=explicitActions.Count,movesBefore=allMoves.Count;long capturesBefore=CombatVisualCaptureCount;
                witness=new WeituoLiveWitness();GetParent().AddChild(witness);
                witness.Begin(_adventure,_adventure.Player!,_adventure.QaVisualTarget(target.EntityId),()=>
                    _combatTestSaved&&_combatTestState?.Combat?.Monsters.SingleOrDefault(m=>m.EntityId==target.EntityId)?.Revision==target.Revision+1);
                var cast=await ClickOriginalHud(38,7,"gs38_original_hud_"+castNumber);
                Check(explicitActions.Count==commandsBefore+1&&allMoves.Count==movesBefore&&cast.Action=="cast-skill"&&cast.TargetId==target.EntityId&&cast.TargetGeneration==target.Generation&&cast.ExpectedTargetRevision==target.Revision,"one_hud_cast_no_extra_command_or_move");
                await Until(()=>_pendingCombatTest is null&&_combatTestSaved&&_combatTestState?.Combat?.Events.Any(e=>e.OperationId==cast.OperationId&&e.Kind=="Completed")==true,"real_saved_completed_gs38",8);
                var after=_combatTestState!;var events=after.Combat!.Events.Where(e=>e.OperationId==cast.OperationId).ToArray();
                var afterTarget=after.Combat.Monsters.Single(m=>m.EntityId==target.EntityId);
                var impact=events.Single(e=>e.Kind is"Damage" or"Miss");bool missed=impact.Kind=="Miss";
                var expectedKinds=new List<string>{"Cast",impact.Kind};if(!missed)expectedKinds.Add("Hurt");
                if(afterTarget.Hp==0)expectedKinds.Add("Death");else expectedKinds.Add(after.Hp==0?"PlayerDeath":"Retaliation");expectedKinds.Add("Completed");
                Check(events.Select(e=>e.Kind).SequenceEqual(expectedKinds)&&events.Select((e,i)=>e.EventId==before.Combat.LastEventId+1+i&&e.OperationId==cast.OperationId&&e.SkillId==38&&e.SkillLevel==1&&e.TargetId==target.EntityId&&e.TargetGeneration==target.Generation).All(x=>x),"one_authoritative_ordered_gs38_event_group");
                Check(after.ActorRevision>cast.ExpectedActorRevision&&after.PlayerRevision>cast.ExpectedPlayerRevision&&after.Revision>cast.ExpectedTestRevision&&afterTarget.Generation==target.Generation&&afterTarget.Revision==target.Revision+1,"real_saved_cas_fences_advanced");
                Check(impact.HpBefore==target.Hp&&impact.HpAfter==target.Hp-impact.Damage&&afterTarget.Hp==impact.HpAfter&&(missed?impact.Damage==0&&!events.Any(e=>e.Kind is"Hurt" or"Death"):impact.Damage>0&&events.Any(e=>e.Kind=="Hurt")),"authoritative_hit_or_miss_no_invented_second_hit");
                Check(after.Mana==before.Mana-before.CombatManaCost&&after.Stamina==before.Stamina-before.CombatStaminaCost,"one_resource_debit_for_one_cast");
                Check(CombatVisualCaptureCount==capturesBefore+1&&LastCombatVisualCaptureSkillId==38&&LastCombatVisualCaptureReason=="context_captured","normal_main_saved_context_capture");
                Check(_adventure.LastCombatCastVisualSkillId==38&&_adventure.LastCombatTestVisualResult?.Receipt.OperationId==cast.OperationId&&_adventure.LastCombatTestVisualResult.Receipt.SourceClientSkillId==11072,"normal_five_argument_receipt_chain_source11072");
                savedRows.Add(new{castNumber,cast.OperationId,cast.SkillId,cast.SkillLevel,cast.TargetId,cast.TargetGeneration,cast.ExpectedTargetRevision,
                    before=new{before.ActorRevision,before.PlayerRevision,before.Revision,before.Mana,before.Stamina,targetHp=target.Hp},
                    after=new{after.ActorRevision,after.PlayerRevision,after.Revision,after.Mana,after.Stamina,targetHp=afterTarget.Hp},events,
                    sourceClientSkillId=_adventure.LastCombatTestVisualResult?.Receipt.SourceClientSkillId,
                    captureReason=LastCombatVisualCaptureReason,captureSkill=LastCombatVisualCaptureSkillId});
                witness.Capture("saved_observed");
                await Until(()=>witness.Failure is not null||witness.Complete,"natural_ready_animation_hit_sound_finish",8);
                Check(witness.Failure is null&&witness.Complete,"native_visuals_natural_completion");
                Check(witness.PreCastObserved&&witness.NoEarlyFeedback&&witness.CanonicalBeforeFeedback&&witness.ReadyBeforeCast&&witness.Animation123BeforeCast&&witness.FeedbackDueObserved,"NEW166ms_defers_feedback_after_real_ready_and123_tracks");
                Check(missed?witness.HitLayers==0&&witness.SoundStarts==0:witness.HitLayers==7&&witness.SoundStarts==1&&witness.HitStartedAfterCast,"real_damage_hurt_seven_hit_layers_and_wtq_once_or_miss_neither");
                var adapter=_adventure.QaVisualAdapter!;var visual=_adventure.LastCombatTestVisualResult!;
                if(missed)missCasts++;else hitCasts++;
                Check(adapter.ChantCount==castNumber&&adapter.ImpactCount==hitCasts&&adapter.HitSoundCount==hitCasts&&adapter.MissTextCount==missCasts&&adapter.DamageTextCount==hitCasts&&adapter.ActiveVisualCount==0&&!adapter.WeituoFeedbackPending,"cumulative_once_only_visual_feedback_counts");
                Check(visual.CastPlayed&&visual.ImpactPlayed==!missed&&!visual.FeedbackDeferred&&visual.MissTextShown==missed&&visual.DamageTextShown==!missed&&
                    visual.TargetReactionPlayed==(!missed&&afterTarget.Hp>0)&&visual.TargetDeathPlayed==(afterTarget.Hp==0)&&_adventure.QaVisualTarget(target.EntityId).Dead==(afterTarget.Hp==0),"actual_final_feedback_matches_saved_hit_or_miss");
                // Poll after all native timelines settle, not a replay of the command.
                ulong nextRead=_combatTestNextRead;await Until(()=>StableOwner(105)&&_pendingCombatTest is null&&_combatTestNextRead>nextRead,"fresh_actual_saved_poll",8);
                Check(ReferenceEquals(visual,_adventure.LastCombatTestVisualResult)&&_adventure.QaVisualWatermark==after.Combat.LastEventId&&_combatTestState!.Combat!.LastEventId==after.Combat.LastEventId&&_combatTestState.Mana==after.Mana&&_combatTestState.Stamina==after.Stamina&&
                    adapter.ChantCount==castNumber&&adapter.ImpactCount==hitCasts&&adapter.HitSoundCount==hitCasts&&explicitActions.Count==commandsBefore+1&&adapter.ActiveVisualCount==0,"real_poll_no_replay_no_second_debit");
                castEvidence.Add(witness.Evidence());witness.Detach();witness.QueueFree();witness=null;
                Stage(missed?"genuine_random_miss":"genuine_random_hit",new{castNumber,impact.Damage});
                if(!missed)break;
            }
            await Until(()=>CanReturnCombatTest(out _)&&ButtonsReady("CombatTestReturn")&&FreshCombatReadWindow(),"normal_return_gate");
            var returning=await Click("CombatTestReturn",()=>CanReturnCombatTest(out _)&&FreshCombatReadWindow());
            Check(returning is{Action:"travel-return",TargetMap:100},"normal_return_request");await Until(()=>StableOwner(100),"real_returned_town",90);returned=true;
            Check(_adventure.QaVisualAdapter is null,"return_retires_visual_adapter");
            await Click("AdventureMenu");await Click("AdventureReturn");await Until(()=>_selected==0&&!_leaving&&_ui.Page=="characters"&&ButtonsReady("CharacterLogoutButton"),"normal_character_exit");
            await Click("CharacterLogoutButton");await Until(()=>!_logoutPending&&!_authenticated&&_ui.Page=="login"&&_ui.BusinessStatus=="已退出登录","normal_logout");loggedOut=true;
            Check(!_connection.Connected,"logout_connection_retired");
            var expectedActions=new[]{"level-60","learn-all-skills","grant-equipment","equip","travel-out"}.Concat(Enumerable.Repeat("cast-skill",hitCasts+missCasts)).Append("travel-return");
            Check(explicitActions.Select(q=>q.Action).SequenceEqual(expectedActions)&&explicitActions.Select(q=>q.OperationId).Distinct().Count()==explicitActions.Count&&allMoves.Count==1,"exact_normal_operation_sequence_and_one_ground_move");
            await Until(()=>_adventure.ActiveLoads==0,"native_loads_settled",30);exit=0;
        }
        catch(Exception e){error=e.GetType().Name+":"+phase;}
        finally
        {
            _weituoLiveDispatch=null;AdventureMoveRequestedForQa=previousMoveObserver;
            if(witness is not null){castEvidence.Add(witness.Evidence());witness.Detach();witness.QueueFree();}
            FlushRaw();
            File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{schema="gs38-live-result-v1",status=exit==0?(hitCasts>0?"PASS":"PASS_MISS_ONLY"):"FAIL",error,phase,
                checks=checks.Count,assertions=checks,nativeTown,nativeField,returned,loggedOut,hitCasts,missCasts,castLimit=3,
                hitBranch=hitCasts>0?"observed":"unobserved",missBranch=missCasts>0?"observed":"unobserved",operations,savedRows,castEvidence,
                scope=new{actualHostTcp=true,normalMain=true,oneContinuousClient=true,syntheticSaved=false,directAdapterPlay=false,manualSourceClock=false,
                    defaultRandomHit=true,forcedHit=false,inventedSecondImpact=false,pixelsReviewed=false,audibilityTested=false,sourceClientSkillId=11072,newCastDelayMs=166,
                    originalFormulaClaimed=false,goAddressableResolved=false}},new JsonSerializerOptions{WriteIndented=true}));
        }
        return exit;
    }
}
