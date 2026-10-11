using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// Real Host + normal authentication/controller/input. The observer reads pending
// controller requests before Main drains replies and immediately after input.
// This is not a TCP frame tap and must not be reported as a full wire trace.
public partial class BusinessMain
{
    private bool _feedbackLiveObserving;
    private Action<CombatTestActionRequest>? _feedbackLiveCommand;
    private readonly List<object> _feedbackLiveDispatchState=[];
    private readonly HashSet<string> _feedbackLiveSeenCommands=[];
    private readonly HashSet<string> _feedbackLiveSeenMoves=[];
    private readonly List<object> _feedbackLiveMoveObservations=[];
    private readonly Dictionary<string,AdventureMovementState> _feedbackLiveCastMovement=[];
    private string? _feedbackLiveObserverError;
    private string _feedbackLivePhase="initializing";
    internal void ObserveCombatUiFeedbackLive()
    {
        if(!_feedbackLiveObserving)return;
        try
        {
            if(_pendingAdventureMovement is{Opcode:AdventureMovementOp.Move} move&&_feedbackLiveSeenMoves.Add(move.Id))
                _feedbackLiveMoveObservations.Add(new{phase=_feedbackLivePhase,move.Id,move.Opcode,move.Session,sequence=_adventureSequence,
                    positionRevision=_adventureMovement?.PositionRevision,ticks=Time.GetTicksMsec()});
            if(_combatTestRequest?.Request is CombatTestActionRequest request&&_feedbackLiveSeenCommands.Add(request.RequestId))
            {
                _feedbackLiveDispatchState.Add(new{phase=_feedbackLivePhase,request.RequestId,request.OperationId,request.Action,request.SkillId,
                    movementSaved=_adventureMovement?.Saved,movementMoving=_adventureMovement?.Moving,
                    movementLastSequence=_adventureMovement?.LastSequence,localMovementSequence=_adventureSequence,
                    movementPositionRevision=_adventureMovement?.PositionRevision,position=_adventureMovement?.Position,
                    destination=_adventureMovement?.Destination,pendingMovement=_pendingAdventureMovement is not null,
                    snapshotCurrent=CombatTestSnapshotCurrent(out _),testPlayerRevision=_combatTestState?.PlayerRevision,
                    targetId=_adventure.SelectedCombatTestTarget?.EntityId,ticks=Time.GetTicksMsec()});
                if(request.Action=="cast-skill"&&_adventureMovement is{} observedMovement)_feedbackLiveCastMovement.Add(request.OperationId,observedMovement);
                _feedbackLiveCommand?.Invoke(request);
            }
        }
        catch(Exception e){_feedbackLiveObserverError??=e.GetType().Name;}
    }
    internal async Task RunCombatUiFeedbackLiveProbe()
    {
        string output=OS.GetEnvironment("COMBAT_UI_FEEDBACK_LIVE_OUTPUT"),hostOutput=OS.GetEnvironment("COMBAT_TEST_LIVE_HOST_OUTPUT");
        var checks=new List<string>();var operations=new List<object>();var explicitActions=new List<CombatTestActionRequest>();
        string phase="initializing";string? error=null;int exit=1;object? producer=null;
        uint owner=0;int generation=0;bool nativeTown=false,nativeField=false,returned=false,loggedOut=false;
        var captures=new List<object>();var impacts=new List<object>();var actionWindows=new List<object>();var approachMoves=new List<AdventureMoveRequest>();
        bool capture=OS.GetEnvironment("COMBAT_UI_FEEDBACK_CAPTURE")=="1";
        bool watchingApproach=false;Action<AdventureMoveRequest>? previousMoveObserver=AdventureMoveRequestedForQa;
        var inputDiagnostics=new List<object>();var inputGestures=new List<object>();ulong lastInputDiagnostic=0;
        int diagnosticAttempt=0;bool diagnosticDownStarted=false;
        void Check(bool value,string label){if(!value){phase=label;_feedbackLivePhase=label;throw new InvalidOperationException(label);}checks.Add(label);GD.Print("PASS COMBAT_UI_FEEDBACK_LIVE "+label);}
        async Task Frames(int count=1){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);ObserveCombatUiFeedbackLive();}
        async Task Until(Func<bool> condition,string label,double seconds=30)
        {
            phase=label;_feedbackLivePhase=label;ulong start=Time.GetTicksMsec();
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
            if(explicitActions.Any(x=>x.RequestId==q.RequestId))return;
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
                item=(object?)null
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
                        var wheelReceiver=Nodes(_ui).OfType<Control>().SingleOrDefault(c=>c.Name=="CombatTestSkillScrollTrack"&&c.IsVisibleInTree());
                        Vector2 wheelPoint=wheelReceiver is null?scroll.GetGlobalTransformWithCanvas()*(scroll.Size/2):wheelReceiver.GetGlobalTransformWithCanvas()*(wheelReceiver.Size/2);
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
                ObserveCombatUiFeedbackLive();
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
        string MapEpoch(string operation)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("combat-test-map-epoch:"+operation))).ToLowerInvariant();
        async Task Capture(string filename)
        {
            if(!capture)return;
            Check(DisplayServer.GetName()!="headless","capture_requires_real_renderer");
            Check(_authenticated&&_inAdventure&&_ui.Page=="adventure","capture_only_authenticated_gameplay_no_credentials");
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var image=GetViewport().GetTexture().GetImage();string path=Path.Combine(output,filename);
            Check(image.GetWidth()==GetTree().Root.Size.X&&image.GetHeight()==GetTree().Root.Size.Y,"capture_full_original_viewport_dimensions");
            Check(image.SavePng(path)==Error.Ok,"capture_png_saved");
            captures.Add(new{filename,width=image.GetWidth(),height=image.GetHeight(),sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant(),
                cropped=false,resized=false,actualWorld=true,renderedPixelsReviewed=false,contentWidth=GetTree().Root.ContentScaleSize.X,contentHeight=GetTree().Root.ContentScaleSize.Y});
        }
        void CheckHud(string label)
        {
            Rect2 screen=GetViewport().GetScreenTransform()*GetViewport().GetVisibleRect();
            var rects=Enumerable.Range(0,9).Select(i=>{var b=_ui.SkillUiProbeRootButton(i);return GetViewport().GetScreenTransform()*(b.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,b.Size));}).ToArray();
            Check(rects.All(r=>r.Size.X>=40&&r.Size.Y>=40&&screen.Grow(-8).Encloses(r)),label+"_nine_physical_receivers_inside_safearea");
            Check(rects.Skip(1).Select((r,i)=>Math.Abs(r.GetCenter().Y-rects[0].GetCenter().Y)<=2&&r.Position.X>=rects[i].End.X).All(v=>v),label+"_single_ordered_nonoverlapping_row");
            Check(rects.All(r=>r.Position.Y>screen.Position.Y+screen.Size.Y*.6f),label+"_protects_middle_gameplay_area");
        }
        async Task BindOriginalSkill(int skillId)
        {
            await Until(()=>StableOwner(105)&&_combatTestSkillSaved&&_combatTestSkillPages.Complete?.Count==1245&&_ui.CombatTestSkillsAvailable&&FreshCombatReadWindow(),"complete_real_skill_pages_before_bind",90);
            await Click("OrdinarySkillsOpen");await Until(()=>_ui.CombatTestSkillsOpen,"original_skill_panel_open");
            Check(!Nodes(_ui).OfType<Control>().Single(c=>c.Name=="CombatTestCompactSkillGroup").IsVisibleInTree(),"modal_hides_compact_hud");
            await Click("CombatTestSkillFilterAll");
            int pages=0;
            while(!ButtonsReady("CombatTestLearnedSkill"+skillId))
            {if(++pages>_ui.SkillUiProbeBook.PageCount)throw new InvalidOperationException("learned_skill_not_in_real_pages");await Click("CombatTestSkillNextPage");}
            await Click("CombatTestLearnedSkill"+skillId);await Click("CombatTestSkillLevel1");await Click("CombatTestBindSlot1");
            Check(_ui.CombatTestSkillBindings[0] is{} binding&&binding.SkillId==skillId&&binding.Level==1,"original_selection_level_slot_binding_"+skillId);
            var selectedIcon=Nodes(_ui.SkillUiProbePanel).OfType<SourcePrefabImage>().Single(i=>i.Name=="CombatTestSelectedSkillIcon");
            var selectedSkill=FindCombatTestLearnedSkill(skillId);
            Check(selectedIcon.IsVisibleInTree()&&selectedIcon.Texture is not null&&ReferenceEquals(selectedIcon.Texture,CombatTestSkillIcons.Get(selectedSkill)),"selected_skill_has_exact_mapped_original_icon_"+skillId);
            await Capture("02-skill-selection-"+skillId+".png");
            await KeyInput(Key.Escape);if(_ui.CombatTestSkillsOpen)await KeyInput(Key.Escape);
            Check(!_ui.ModalOpen&&!_ui.CombatTestSkillsOpen,"normal_escape_returns_to_unobscured_hud_"+skillId);
            CheckHud("bound_"+skillId);
        }
        async Task ClickExplanation()
        {
            ulong start=Time.GetTicksMsec(),deadline=start+8000;int attempts=0,downs=0;long downElapsed=-1;bool returnedPointer=false;
            try
            {
                while(Time.GetTicksMsec()<deadline)
                {
                    attempts++;
                    if(!StableOwner(105)||!FreshCombatReadWindow()){await Frames();continue;}
                    var c=Nodes(_ui).OfType<Control>().SingleOrDefault(c=>c.Name=="CombatTestSkillExplain1"&&c.IsVisibleInTree());
                    if(c is null){await Frames();continue;}
                    Vector2 point=c.GetGlobalTransformWithCanvas()*(c.Size/2);
                    GetViewport().GuiReleaseFocus();using(var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(motion,true);
                    await Frames();
                    bool Current()=>Time.GetTicksMsec()<deadline&&GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsVisibleInTree()&&
                        ReferenceEquals(GetViewport().GuiGetHoveredControl(),c)&&StableOwner(105)&&FreshCombatReadWindow();
                    if(!Current())continue;
                    Check(c is not Button&&_ui.SkillUiProbeRootButton(0).Disabled,"wrong_weapon_uses_explanation_receiver_not_cast_sender");
                    using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})
                    {if(!Current())continue;downs++;downElapsed=(long)(Time.GetTicksMsec()-start);GetViewport().PushInput(down,true);ObserveCombatUiFeedbackLive();}
                    await Frames();
                    using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
                    ObserveCombatUiFeedbackLive();await Frames();returnedPointer=true;
                    Check(downs==1,"explanation_exactly_one_real_down");
                    var feedback=Named<Label>("CombatTestSkillHudFeedback");
                    var notice=Named<Label>("AdventureTransientNoticeText");
                    foreach(var item in new[]{feedback,notice})
                    {
                        Rect2 rect=GetViewport().GetScreenTransform()*(item.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,item.Size)),screen=GetViewport().GetScreenTransform()*GetViewport().GetVisibleRect();
                        Check(item.Text.Contains("单刀")&&item.Text.Contains("长剑")&&item.Text.Contains("需要")&&item.Text.Contains("当前"),"visible_wrong_weapon_names_required_and_current_"+item.Name);
                        Check(item.IsVisibleInTree()&&rect.Size.X>0&&rect.Size.Y>0&&screen.Grow(-4).Encloses(rect),"visible_wrong_weapon_safe_rect_"+item.Name);
                    }
                    return;
                }
                throw new TimeoutException("wrong_weapon_explanation_deadline");
            }
            finally{inputGestures.Add(new{label="wrong_weapon_explanation",attempts,physicalDownCount=downs,downStarted=downs>0,downElapsedMs=downElapsed,returned=returnedPointer,elapsedMs=Time.GetTicksMsec()-start,deadlineMs=8000});}
        }
        async Task WorldTargetClick(long entityId,bool labelPoint,string label)
        {
            ulong start=Time.GetTicksMsec(),deadline=start+8000;int attempts=0,downs=0;long downElapsed=-1;bool released=false;
            try
            {
                while(Time.GetTicksMsec()<deadline)
                {
                    attempts++;
                    if(!StableOwner(105)||!FreshCombatReadWindow()||_ui.ModalOpen){await Frames();continue;}
                    Vector2? projected=labelPoint?_adventure.QaCombatTargetLabelPoint(entityId):_adventure.CombatTestTargetScreenPoint(entityId);
                    if(projected is not{} point)throw new InvalidOperationException(label+"_current_projection_missing");
                    GetViewport().GuiReleaseFocus();using(var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(motion,true);
                    await Frames();
                    bool Current()=>Time.GetTicksMsec()<deadline&&StableOwner(105)&&FreshCombatReadWindow()&&!_ui.ModalOpen&&
                        GetViewport().GetVisibleRect().Grow(-2).HasPoint(point)&&!SourceClickGesture.IsPointerOverGui(GetViewport(),point)&&
                        _adventure.TryHitCombatTest(point,out var target)&&target.EntityId==entityId&&CombatTestTargetCurrent(target,out _);
                    if(!Current())continue;
                    using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})
                    {if(!Current())continue;downs++;downElapsed=(long)(Time.GetTicksMsec()-start);GetViewport().PushInput(down,true);ObserveCombatUiFeedbackLive();}
                    Check(_combatTestTargetPointerOwned,label+"_real_entity_down_owns_release");await Frames();
                    using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
                    ObserveCombatUiFeedbackLive();released=true;
                    Check(!_combatTestTargetPointerOwned,label+"_up_consumed_without_ground_fallthrough");
                    Check(downs==1,label+"_one_physical_down");await Frames();return;
                }
                throw new TimeoutException(label+"_current_world_pointer_deadline");
            }
            finally{inputGestures.Add(new{label,attempts,physicalDownCount=downs,downStarted=downs>0,downElapsedMs=downElapsed,returned=released,elapsedMs=Time.GetTicksMsec()-start,deadlineMs=8000});}
        }
        async Task ObserveSavedCast(CombatTestActionRequest q,CombatTestState before,CombatTestMonsterSnapshot target,string label)
        {
            Check(q is{Action:"cast-skill",SkillId:78,SkillLevel:1}&&q.TargetId==target.EntityId&&q.TargetGeneration==target.Generation&&q.ExpectedTargetRevision==target.Revision,label+"_one_exact_current_target_intent");
            await Until(()=>_pendingCombatTest is null&&_combatTestSaved&&_combatTestState?.Combat?.Events.Any(e=>e.OperationId==q.OperationId&&e.Kind=="Completed")==true,label+"_real_saved_completed_event",8);
            var after=_combatTestState!;var events=after.Combat!.Events.Where(e=>e.OperationId==q.OperationId).ToArray();var impact=events.Single(e=>e.Kind is "Damage" or "Miss");
            Check(events.Count(e=>e.Kind=="Completed")==1&&after.ActorRevision>q.ExpectedActorRevision&&after.PlayerRevision>q.ExpectedPlayerRevision&&after.Revision>q.ExpectedTestRevision,label+"_saved_all_canonical_fences");
            Check(impact.HpBefore==target.Hp&&impact.HpAfter==impact.HpBefore-impact.Damage&&after.Combat.Monsters.Single(m=>m.EntityId==target.EntityId).Hp==impact.HpAfter,label+"_actual_damage_or_miss_matches_target_hp");
            Check(after.Mana==before.Mana-before.CombatManaCost&&after.Stamina==before.Stamina-before.CombatStaminaCost,label+"_single_server_resource_debit");
            impacts.Add(new{label,q.OperationId,q.SkillId,q.TargetId,q.TargetGeneration,impact.Kind,impact.Damage,impact.HpBefore,impact.HpAfter,manaBefore=before.Mana,manaAfter=after.Mana});
        }
        try
        {
            if(string.IsNullOrWhiteSpace(output)||string.IsNullOrWhiteSpace(hostOutput))throw new InvalidOperationException("live_output_paths_required");
            Directory.CreateDirectory(output);producer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);
            _feedbackLiveCommand=ObserveCommand;_feedbackLiveObserving=true;
            AdventureMoveRequestedForQa=q=>{previousMoveObserver?.Invoke(q);if(watchingApproach)approachMoves.Add(q);};
            Check(!WantedEnvelopeProbeOnly&&_ui.AdventureUiEnabled,"normal_business_controller_and_ui_entry");
            Check(!capture||DisplayServer.GetName()!="headless","capture_flag_matches_renderer");
            GetTree().Root.Size=new(1280,800);GetTree().Root.ContentScaleSize=new(1440,900);await Frames(3);
            string user="fb"+Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(6)).ToLowerInvariant();string password=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
            await Click("RegisterButton");Named<LineEdit>("RegistrationUsername").Text=user;Named<LineEdit>("RegistrationPassword").Text=password;await Click("RegisterConfirmButton");
            await Until(()=>_authenticated&&!_authPending&&_pendingAdventureCatalog is null&&_adventureCatalog is{Enabled:true,CanCreate:true}&&ButtonsReady("CreateCharacterButton"),"normal_registration_and_creator_catalog",30);
            Named<LineEdit>("CharacterName").Text="验"+Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(5)).ToLowerInvariant();await Click("CreateCharacterButton");
            await Until(()=>_pendingAdventureCreate is null&&_pendingAdventureCatalog is null&&ButtonsReady("EnterSelectedCharacter"),"saved_creation_and_post_create_catalog",30);
            await Frames(3);await Click("EnterSelectedCharacter");
            await Until(()=>_inAdventure&&_selected!=0&&_cachedBusinessState is{Adventure:{}}&&AdventureGameplayReady&&_combatTestSaved&&_combatTestState is{Map:100},"first_real_town_native_ready",90);
            owner=_selected;generation=_cachedBusinessState!.Generation;nativeTown=true;
            Check(_adventureWorld?.CombatTestPolicy==CombatTestContract.Policy&&_adventure.ReadyFor(_adventureMovement!,_authenticationGeneration,_travelState!.MapEpoch),"admitted_normal_original_town");
            Check(_combatTestState!.Level==1&&_combatTestState.LearnedSkillCount==0,"new_profile_not_preseeded");
            await OpenTestNpc();await NpcAction("level-60");Check(_combatTestState!.Level==60,"actual_saved_level60");
            await NpcAction("learn-all-skills");Check(_combatTestState!.LearnedSkillCount==1245,"actual_saved_all1245_skills");
            await NpcAction("grant-equipment");Check(_combatTestState!.EquippedWeaponType==2&&_combatTestState.Items.Count(i=>i.Genre==0)==19,"actual_saved_default_sword_and19_equipment");
            await NpcAction("grant-potions");Check(_combatTestState!.Items.Where(i=>i.Genre==1).Sum(i=>i.Quantity)==2970,"actual_saved_potions_grant_only");
            var departure=await NpcAction("travel-out");
            await Until(()=>StableOwner(105)&&_adventure.CombatTestActorsReady&&_combatTestState!.Combat?.Monsters.Count==5,"real105_native_five_models_ready",90);nativeField=true;
            Check(_travelState!.MapEpoch==MapEpoch(departure.OperationId)&&_adventure.QaCombatActorReferences().All(a=>a.NativePresentation&&a.SourceMeshCount>0),"real_departure_epoch_and_five_original_models");
            await Until(()=>_combatTestSkillSaved&&_combatTestSkillPages.Complete?.Count==1245,"complete_real_learned_pages",90);
            Check(FindCombatTestLearnedSkill(24) is{Supported:true,WeaponRequirementMask:8}&&FindCombatTestLearnedSkill(78) is{Supported:true,WeaponRequirementMask:4},"actual_catalog_gs24_sabre_and_gs78_sword");
            CheckHud("field1280x800");await Capture("01-original-field-and-hud.png");
            await BindOriginalSkill(24);await Until(()=>StableOwner(105)&&FreshCombatReadWindow(),"wrong_weapon_current_read_window");
            int commandsBefore=explicitActions.Count,movesBefore=_feedbackLiveMoveObservations.Count;long seqBefore=_adventureSequence;
            await ClickExplanation();await Frames(3);ObserveCombatUiFeedbackLive();
            Check(explicitActions.Count==commandsBefore&&_feedbackLiveMoveObservations.Count==movesBefore&&_adventureSequence==seqBefore,"wrong_weapon_zero_controller_command_and_move_intent");
            actionWindows.Add(new{label="wrong_weapon",commands=explicitActions.Count-commandsBefore,moves=_feedbackLiveMoveObservations.Count-movesBefore,sequenceDelta=_adventureSequence-seqBefore});
            await Capture("03-visible-wrong-weapon-feedback.png");
            var rabbit=_combatTestState!.Combat!.Monsters.Single(m=>m.ModelResource=="monster_10025"&&m.Hp>0);
            Check(Vec3.Distance(rabbit.Position,_adventureMovement!.Position)>.45,"first_rabbit_requires_real_approach");
            commandsBefore=explicitActions.Count;movesBefore=_feedbackLiveMoveObservations.Count;seqBefore=_adventureSequence;
            await WorldTargetClick(rabbit.EntityId,true,"rabbit_label_first_select");
            Check(_adventure.SelectedCombatTestTarget?.EntityId==rabbit.EntityId&&!_combatTestClickAttack.PendingAttack,"first_label_click_only_selects_current_rabbit");
            Check(explicitActions.Count==commandsBefore&&_feedbackLiveMoveObservations.Count==movesBefore&&_adventureSequence==seqBefore,"first_label_zero_controller_command_and_move_intent");
            actionWindows.Add(new{label="rabbit_first_label",commands=explicitActions.Count-commandsBefore,moves=_feedbackLiveMoveObservations.Count-movesBefore,sequenceDelta=_adventureSequence-seqBefore});
            var beforeDefault=_combatTestState!;watchingApproach=true;
            await WorldTargetClick(rabbit.EntityId,false,"rabbit_second_click_attack");
            Check(approachMoves.Count==1&&_combatTestClickAttack.PendingAttack,"second_click_owns_exactly_one_real_approach_move");
            Check(_ui.AdventureNotice.Contains("玉女剑法")||Nodes(_ui).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text.Contains("玉女剑法")&&l.Text.Contains("一次")),"default_attack_names_selected_compatible_skill");
            await Until(()=>explicitActions.Count==commandsBefore+1,"automatic_arrival_dispatch_observed",35);watchingApproach=false;
            var defaultCast=explicitActions.Last();var approach=approachMoves.Single();
            Check(_feedbackLiveCastMovement.TryGetValue(defaultCast.OperationId,out var stopped)&&stopped is{Saved:true,Moving:false}&&stopped.LastSequence==approach.Sequence&&
                Vec3.Distance(stopped.Position,new Vec3((float)approach.TargetX,0,(float)approach.TargetZ))<=.02&&stopped.PositionRevision>beforeDefault.PlayerRevision,"real_saved_stop_matches_owned_sequence_and_endpoint");
            Check(_feedbackLiveMoveObservations.Count==movesBefore+1&&_ui.CombatTestSkillBindings[0]?.SkillId==24&&!_combatTestClickAttack.PendingAttack,"default_cast_one_move_and_preserves_explicit_gs24_binding");
            await ObserveSavedCast(defaultCast,beforeDefault,rabbit,"default_approach_gs78");
            await BindOriginalSkill(78);await Until(()=>StableOwner(105)&&FreshCombatReadWindow(),"hud_second_target_current");
            var eligible=_combatTestState!.Combat!.Monsters.Where(m=>m.Hp>0&&m.EntityId!=rabbit.EntityId&&Vec3.Distance(m.Position,_adventureMovement!.Position)<=6&&
                _adventure.Map!.IsWalkableSegment(new(_adventureMovement.Position.X,_adventureMovement.Position.Z),new(m.Position.X,m.Position.Z)))
                .OrderBy(m=>Vec3.Distance(m.Position,_adventureMovement!.Position)).ToArray();
            Check(eligible.Length>0,"different_live_target_in_gs78_source_range_and_los");var second=eligible[0];
            movesBefore=_feedbackLiveMoveObservations.Count;commandsBefore=explicitActions.Count;
            await WorldTargetClick(second.EntityId,false,"different_target_first_select");
            Check(explicitActions.Count==commandsBefore&&_feedbackLiveMoveObservations.Count==movesBefore,"different_target_selection_does_not_move_or_cast");
            await Until(()=>CanCastCombatTestSkill(78,1,out _)&&FreshCombatReadWindow()&&!_ui.SkillUiProbeRootButton(0).Disabled,"compatible_original_hud_is_ready");
            await Capture("04-compatible-hud-on-real-field.png");var beforeHud=_combatTestState!;
            var hudCast=await ClickOriginalHud(78,"compatible_original_hud");
            Check(_feedbackLiveMoveObservations.Count==movesBefore,"explicit_hud_cast_has_no_default_approach");
            await ObserveSavedCast(hudCast,beforeHud,second,"explicit_hud_gs78");
            Check(defaultCast.OperationId!=hudCast.OperationId&&defaultCast.TargetId!=hudCast.TargetId,"two_single_casts_have_distinct_operations_and_targets");
            await Until(()=>CanReturnCombatTest(out _)&&ButtonsReady("CombatTestReturn")&&FreshCombatReadWindow(),"normal_return_control_ready");
            var returning=await Click("CombatTestReturn",()=>CanReturnCombatTest(out _)&&FreshCombatReadWindow())??throw new InvalidOperationException("return_not_sent");
            Check(returning is{Action:"travel-return",TargetMap:100},"one_normal_return_request");await Until(()=>StableOwner(100),"normal_returned_town_ready",90);returned=true;
            Check(_travelState!.MapEpoch==MapEpoch(returning.OperationId),"real_saved_return_epoch");
            await Click("AdventureMenu");await Click("AdventureReturn");await Until(()=>_selected==0&&!_leaving&&_ui.Page=="characters"&&ButtonsReady("CharacterLogoutButton"),"normal_leave_character");
            await Click("CharacterLogoutButton");await Until(()=>!_logoutPending&&!_authenticated&&_ui.Page=="login"&&_ui.BusinessStatus=="已退出登录","normal_logout_confirmed",30);loggedOut=true;
            Check(!_connection.Connected,"normal_logout_releases_connection");ObserveCombatUiFeedbackLive();
            Check(explicitActions.Count==8&&explicitActions.Select(q=>q.OperationId).Distinct().Count()==8&&explicitActions.Select(q=>q.Action).SequenceEqual(new[]{"level-60","learn-all-skills","grant-equipment","grant-potions","travel-out","cast-skill","cast-skill","travel-return"}),"eight_distinct_real_operations_without_reset_equip_or_potion_use");
            Check(_feedbackLiveObserverError is null,"continuous_controller_observer_no_failure");
            await Until(()=>_adventure.ActiveLoads==0,"native_loads_quiescent_before_exit",30);exit=0;
        }
        catch(Exception ex)
        {
            error=ex.GetType().Name+":"+phase;
            if(output.Length>0)File.WriteAllText(Path.Combine(output,"first-failure.json"),JsonSerializer.Serialize(new{error,phase,checks=checks.Count}));
        }
        finally
        {
            ObserveCombatUiFeedbackLive();_feedbackLiveObserving=false;_feedbackLiveCommand=null;AdventureMoveRequestedForQa=previousMoveObserver;
            try
            {
                _connection.Disconnect(false);
                ulong cleanupStart=Time.GetTicksMsec();
                while((_adventure is not null&&GodotObject.IsInstanceValid(_adventure)&&_adventure.ActiveLoads>0)||(_station is not null&&GodotObject.IsInstanceValid(_station)&&_station.ActiveLoads>0))
                {if(Time.GetTicksMsec()-cleanupStart>=30000)throw new TimeoutException("native_cleanup_loads");await Frames();}
                FlushInputDiagnostics();
                File.WriteAllText(Path.Combine(output,"controller-observations.json"),JsonSerializer.Serialize(new{observationKind="production_pending_before_main_process_and_after_input",fullWireTrace=false,
                    dispatches=_feedbackLiveDispatchState,moves=_feedbackLiveMoveObservations,actionWindows,approachMoves,observerError=_feedbackLiveObserverError},new JsonSerializerOptions{WriteIndented=true}));
            }
            catch(Exception ex){error??="evidence_write_failed:"+ex.GetType().Name;exit=1;}
            if(output.Length>0)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=exit==0?"PASS":"FAIL",checks=checks.Count,assertions=checks,error,phase,producer,
                liveHost=true,syntheticWire=false,oneContinuousClient=true,nativeTown,nativeField,returned,loggedOut,characterId=owner,generation,operations,impacts,actionWindows,
                controllerObservationOnly=true,fullWireTrace=false,actualPixels=captures.Count>0,renderedPixelsReviewed=false,captures,inputGestureRows=inputGestures.Count,
                observerError=_feedbackLiveObserverError,inventoryMutationAfterGrant=false,coldReconnectTested=false},new JsonSerializerOptions{WriteIndented=true}));
            if(exit==0&&hostOutput.Length>0)File.WriteAllText(Path.Combine(hostOutput,"stop.request"),"complete\n");
            if(error is not null)GD.PushError("COMBAT_UI_FEEDBACK_LIVE "+error);
            GD.Print("COMBAT_UI_FEEDBACK_LIVE "+(exit==0?"PASS":"FAIL")+" checks="+checks.Count);GetTree().Quit(exit);
        }
    }
}
