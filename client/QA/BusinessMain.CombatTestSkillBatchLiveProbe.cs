using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
using Jianxia2.Client.QA;
using Jianxia2.Client.SkillVisual;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// Real Host + normal authentication/controller/input. The observer reads pending
// controller requests before Main drains replies and immediately after input.
// This is not a TCP frame tap and must not be reported as a full wire trace.
public partial class BusinessMain
{
    private bool _skillBatchLiveObserving;
    private Action<CombatTestActionRequest>? _skillBatchLiveCommand;
    private readonly List<object> _skillBatchLiveDispatchState=[];
    private readonly HashSet<string> _skillBatchLiveSeenCommands=[];
    private readonly HashSet<string> _skillBatchLiveSeenMoves=[];
    private readonly List<object> _skillBatchLiveMoveObservations=[];
    private readonly Dictionary<string,AdventureMovementState> _skillBatchLiveCastMovement=[];
    private string? _skillBatchLiveObserverError;
    private string _skillBatchLivePhase="initializing";
    internal void ObserveCombatTestSkillBatchLive()
    {
        if(!_skillBatchLiveObserving)return;
        try
        {
            if(_pendingAdventureMovement is{Opcode:AdventureMovementOp.Move} move&&_skillBatchLiveSeenMoves.Add(move.Id))
                _skillBatchLiveMoveObservations.Add(new{phase=_skillBatchLivePhase,move.Id,move.Opcode,move.Session,sequence=_adventureSequence,
                    positionRevision=_adventureMovement?.PositionRevision,ticks=Time.GetTicksMsec()});
            if(_combatTestRequest?.Request is CombatTestActionRequest request&&_skillBatchLiveSeenCommands.Add(request.RequestId))
            {
                _skillBatchLiveDispatchState.Add(new{phase=_skillBatchLivePhase,request.RequestId,request.OperationId,request.Action,request.SkillId,
                    movementSaved=_adventureMovement?.Saved,movementMoving=_adventureMovement?.Moving,
                    movementLastSequence=_adventureMovement?.LastSequence,localMovementSequence=_adventureSequence,
                    movementPositionRevision=_adventureMovement?.PositionRevision,position=_adventureMovement?.Position,
                    destination=_adventureMovement?.Destination,pendingMovement=_pendingAdventureMovement is not null,
                    equippedWeaponType=_combatTestState?.EquippedWeaponType,authentication=_authenticationGeneration,mapEpoch=_travelState?.MapEpoch,combatEpoch=_combatTestState?.Combat?.Epoch,
                    snapshotCurrent=CombatTestSnapshotCurrent(out _),testPlayerRevision=_combatTestState?.PlayerRevision,
                    targetId=_adventure.SelectedCombatTestTarget?.EntityId,ticks=Time.GetTicksMsec()});
                if(request.Action=="cast-skill"&&_adventureMovement is{} observedMovement)_skillBatchLiveCastMovement.Add(request.OperationId,observedMovement);
                _skillBatchLiveCommand?.Invoke(request);
            }
        }
        catch(Exception e){_skillBatchLiveObserverError??=e.GetType().Name;}
    }
    internal async Task<int> RunCombatTestSkillBatchLiveProbe(CombatTestSkillBatchManifest batch, CombatTestRuntimeProducer.Evidence admittedProducer)
    {
        string output=OS.GetEnvironment("COMBAT_TEST_SKILL_BATCH_LIVE_OUTPUT"),hostOutput=OS.GetEnvironment("COMBAT_TEST_LIVE_HOST_OUTPUT");
        var checks=new List<string>();var operations=new List<object>();var explicitActions=new List<CombatTestActionRequest>();
        string phase="initializing";string? error=null;string? errorReason=null;int exit=1;object? producer=null;
        object? finalProducer=null;object? weaponTransitionEvidence=null;bool inputsVerifiedAtEnd=false;var perSkillEvidence=new List<object>();
        uint owner=0;int generation=0;bool nativeTown=false,nativeField=false,returned=false,loggedOut=false;
        var captures=new List<object>();var impacts=new List<object>();var inventorySnapshots=new List<object>();var visualObservations=new List<object>();var selectionObservations=new List<object>();var groundMoves=new List<AdventureMoveRequest>();var groundObservations=new List<object>();var castInputObservations=new List<object>();
        string strategy=CombatTestSkillBatchStrategy.IdentityFor(batch);
        bool isWenshu=strategy==CombatTestSkillBatchStrategy.WenshuIdentity;
        string weaponLabel=batch.Weapon.Action=="none"?"default_sword":isWenshu?"glove":"blade";
        bool capture=OS.GetEnvironment("COMBAT_TEST_SKILL_BATCH_CAPTURE")=="1";
        bool watchingGround=false;Action<AdventureMoveRequest>? previousMoveObserver=AdventureMoveRequestedForQa;
        WenshuLiveWitness? wenshuWitness=null;object? visualEvidence=null;bool visualWitnessCreated=false,visualWitnessFreed=false;
        var groundDiagnostics=new List<object>();
        var targetSelectionDiagnostics=new List<object>();
        var inputDiagnostics=new List<object>();var inputGestures=new List<object>();ulong lastInputDiagnostic=0;
        int diagnosticAttempt=0;bool diagnosticDownStarted=false;
        void Check(bool value,string label){if(!value){phase=label;_skillBatchLivePhase=label;throw new InvalidOperationException(label);}checks.Add(label);GD.Print("PASS COMBAT_TEST_SKILL_BATCH_LIVE "+label);}
        async Task Frames(int count=1)
        {
            for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            ObserveCombatTestSkillBatchLive();
            if(_skillBatchLiveObserving&&_skillBatchLiveObserverError is not null)throw new InvalidOperationException("batch_observer_failed");
        }
        async Task Until(Func<bool> condition,string label,double seconds=30)
        {
            phase=label;_skillBatchLivePhase=label;ulong start=Time.GetTicksMsec();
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
            int ordinal=explicitActions.Count;
            explicitActions.Add(q);
            if(ordinal>=batch.OrderedActions.Count||q.Action!=batch.OrderedActions[ordinal])
                throw new InvalidOperationException("undeclared_batch_operation");
            if(q.Action=="cast-skill")
            {
                int castOrdinal=explicitActions.Count(x=>x.Action=="cast-skill")-1;
                var declared=batch.Skills[castOrdinal];
                if(q.SkillId!=declared.SkillId||q.SkillLevel!=declared.Level)
                    throw new InvalidOperationException("undeclared_batch_skill");
            }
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
                ObserveCombatTestSkillBatchLive();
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
            SkillBatchGestureLedger.RequireRoom(inputGestures);
            batch.VerifyFrozenInputs();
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
                SkillBatchGestureLedger.Append(inputGestures,new{label,attempts,physicalDownCount=physicalDowns,downStarted=physicalDowns>0,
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
        async Task<CombatTestActionRequest> ClickOriginalHud(int skillId,int slotIndex,string label)
        {
            SkillBatchGestureLedger.RequireRoom(inputGestures);
            batch.VerifyFrozenInputs();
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
                SkillBatchGestureLedger.Append(inputGestures,new{label,attempts,physicalDownCount=physicalDowns,downStarted=physicalDowns>0,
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
        async Task BindOriginalSkill(int skillId,int slotIndex)
        {
            await Until(()=>StableOwner(105)&&_combatTestSkillSaved&&_combatTestSkillPages.Complete?.Count==1245&&_ui.CombatTestSkillsAvailable&&FreshCombatReadWindow(),"complete_real_skill_pages_before_bind",90);
            await Click("OrdinarySkillsOpen");await Until(()=>_ui.CombatTestSkillsOpen,"original_skill_panel_open");
            Check(!Nodes(_ui).OfType<Control>().Single(c=>c.Name=="CombatTestCompactSkillGroup").IsVisibleInTree(),"modal_hides_compact_hud");
            await Click("CombatTestSkillFilterAll");
            if(_ui.SkillUiProbeBook.PageCount>SkillBatchGestureLedger.MaximumPages)throw new InvalidOperationException("skill_batch_page_budget_exceeded");
            int pages=0;
            while(!ButtonsReady("CombatTestLearnedSkill"+skillId))
            {if(++pages>_ui.SkillUiProbeBook.PageCount)throw new InvalidOperationException("learned_skill_not_in_real_pages");await Click("CombatTestSkillNextPage");}
            var declared=batch.Skills.Single(s=>s.SkillId==skillId);
            var actualSkill=FindCombatTestLearnedSkill(skillId);
            Check(_combatTestState!.EquippedWeaponType==batch.Weapon.EffectiveWeaponType&&actualSkill is{Supported:true,MaximumExecutableLevel:>=1}&&
                actualSkill.WeaponRequirementMask==declared.WeaponMask&&actualSkill.Name==declared.Name&&actualSkill.Faction==declared.FactionId&&
                actualSkill.Route==declared.RouteId&&actualSkill.MaximumLevel==declared.SourceMaxLevel&&actualSkill.Level==declared.Level,
                "saved_weapon_and_exact_declared_learned_source_before_binding_"+skillId);
            bool mapped=declared.IconStatus=="ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN";
            bool resolved=CombatTestSkillIcons.TryResolve(actualSkill,out var sourceIcon);
            Check(mapped?resolved&&sourceIcon is{FamilyIcon:false}&&sourceIcon.IconKey==declared.IconKey:
                declared.IconStatus=="UNMAPPED_EXPLICIT_GENERIC_AND_TEXT"&&!resolved&&declared.IconKey.Length==0,"icon_policy_matches_bound_source_crosswalk_"+skillId);
            Texture2D? expectedIcon=mapped?CombatTestSkillIcons.Get(actualSkill):CombatTestSkillIcons.GetUnmappedIcon();
            Check(expectedIcon is not null&&ReferenceEquals(_ui.SkillBatchRowIcon(skillId)?.Texture,expectedIcon),"learned_row_exact_admitted_icon_policy_"+skillId);
            Check(mapped||NamedButtons("CombatTestLearnedSkill"+skillId).Any(b=>b.TooltipText.Contains("原通用技能图；当前技能图标未对应")),"unmapped_row_explicit_generic_notice_"+skillId);
            await Click("CombatTestLearnedSkill"+skillId);await Click("CombatTestSkillLevel1");await Click("CombatTestBindSlot"+(slotIndex+1));
            Check(_ui.CombatTestSkillBindings[slotIndex] is{} binding&&binding.SkillId==skillId&&binding.Level==1,"original_selection_level_slot_binding_"+skillId);
            var selectedIcon=Nodes(_ui.SkillUiProbePanel).OfType<SourcePrefabImage>().Single(i=>i.Name=="CombatTestSelectedSkillIcon");
            Check(selectedIcon.IsVisibleInTree()&&selectedIcon.Texture is not null&&ReferenceEquals(selectedIcon.Texture,expectedIcon),"selected_skill_has_exact_admitted_icon_policy_"+skillId);
            var detail=_ui.SkillUiProbePanel.At<Label>("SkillForm/$Center/$jiBenPage?/$Tips/$infoTable/$SpellDetail");
            Check(mapped||detail is{Visible:true}&&detail.Text.Contains("原通用技能图；当前技能图标未对应"),"unmapped_detail_does_not_claim_dedicated_icon_"+skillId);
            await Capture("02-skill-selection-"+skillId+".png");
            await KeyInput(Key.Escape);if(_ui.CombatTestSkillsOpen)await KeyInput(Key.Escape);
            Check(!_ui.ModalOpen&&!_ui.CombatTestSkillsOpen,"normal_escape_returns_to_unobscured_hud_"+skillId);
            CheckHud("bound_"+skillId);
            Check(ReferenceEquals(_ui.SkillBatchHudIcon(slotIndex)?.Texture,expectedIcon)&&_ui.SkillBatchHudIcon(slotIndex)?.Texture is not null,"original_hud_exact_admitted_icon_policy_"+skillId);
            Check(mapped||_ui.SkillUiProbeRootButton(slotIndex).TooltipText.Contains("原通用技能图；当前技能图标未对应"),"unmapped_hud_preserves_explicit_generic_notice_"+skillId);
        }
        object? TargetIdentity(CombatTestTargetRef? value)=>value is null?null:new
        {
            value.EntityId,value.TargetGeneration,value.TargetRevision,value.CharacterGeneration,
            value.AuthenticationEpoch,value.ViewEpoch,
            sessionMatches=value.MovementSession==_adventureMovement?.Session,
            mapEpochMatches=value.MapEpoch==_travelState?.MapEpoch,
            combatEpochMatches=value.CombatEpoch==_combatTestState?.Combat?.Epoch
        };
        void RecordTargetSelection(string moment,string label,long expectedEntity,Vector2? point=null)
        {
            // Dedicated bounded memory: scrolling cannot consume this budget.
            // This never changes input/gates, writes files or retries a gesture.
            if(moment=="before_down"&&targetSelectionDiagnostics.Count>=16)return;
            if(targetSelectionDiagnostics.Count>=64)return;
            try
            {
                bool hitFound=false;CombatTestTargetRef? hit=null;
                if(point is{} probe)hitFound=_adventure.TryHitCombatTest(probe,out hit);
                var selected=_adventure.SelectedCombatTestTarget;
                targetSelectionDiagnostics.Add(new
                {
                    moment,label,ticks=Time.GetTicksMsec(),processFrame=Engine.GetProcessFrames(),expectedEntity,
                    point=point is{} p?new{p.X,p.Y}:null,
                    pressed=TargetIdentity(_combatTestPressedTarget),hitFound,hit=TargetIdentity(hit),
                    selected=TargetIdentity(selected),intentSelected=TargetIdentity(_combatTestClickAttack.Selected),
                    selectedCurrent=selected is not null&&CombatTestTargetCurrent(selected,out _),
                    pressedCurrent=_combatTestPressedTarget is{} pressed&&CombatTestTargetCurrent(pressed,out _),
                    hitCurrent=hit is not null&&CombatTestTargetCurrent(hit,out _),
                    hitEqualsPressed=hit is not null&&hit==_combatTestPressedTarget,
                    pointerOwned=_combatTestTargetPointerOwned,pendingAttack=_combatTestClickAttack.PendingAttack,
                    retirementReason=_combatTestClickAttack.RetirementReason,
                    pendingChoice=_combatTestClickAttackChoice is{} choice?new{choice.SkillId,choice.Level}:null,
                    pendingLocalSequence=_combatTestClickAttackLocalSequence,
                    owner=CombatTestOwner,gameplayReady=AdventureGameplayReady,uiAlive=CombatTestUiAlive,
                    modalOpen=CombatTestUiAlive&&_ui.ModalOpen,mutationPending=CombatTestMutationPending,
                    pointerOverGui=point is{} guiPoint&&SourceClickGesture.IsPointerOverGui(GetViewport(),guiPoint),
                    snapshotCurrent=CombatTestSnapshotCurrent(out _),freshReadWindow=FreshCombatReadWindow(),
                    pendingOpcode=_combatTestRequest is{} request?(int?)request.Opcode:null,
                    nextReadInMs=(long)_combatTestNextRead-(long)Time.GetTicksMsec(),
                    movementSaved=_adventureMovement?.Saved,movementMoving=_adventureMovement?.Moving,
                    movementLastSequence=_adventureMovement?.LastSequence,localSequence=_adventureSequence,
                    viewEpoch=_adventure.LoadEpoch,stateViewEpoch=_combatTestStateViewEpoch,
                    commands=explicitActions.Count,moves=_skillBatchLiveMoveObservations.Count
                });
            }
            catch(Exception diagnosticError)
            {targetSelectionDiagnostics.Add(new{moment,label,diagnosticError=diagnosticError.GetType().Name});}
        }
        async Task WorldTargetClick(long entityId,bool labelPoint,string label)
        {
            SkillBatchGestureLedger.RequireRoom(inputGestures);
            batch.VerifyFrozenInputs();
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
                    RecordTargetSelection("before_down",label,entityId,point);
                    using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})
                    {if(!Current())continue;downs++;downElapsed=(long)(Time.GetTicksMsec()-start);GetViewport().PushInput(down,true);ObserveCombatTestSkillBatchLive();}
                    RecordTargetSelection("after_down",label,entityId,point);
                    Check(_combatTestTargetPointerOwned,label+"_real_entity_down_owns_release");await Frames();
                    RecordTargetSelection("before_up",label,entityId,point);
                    using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
                    ObserveCombatTestSkillBatchLive();released=true;
                    RecordTargetSelection("after_up",label,entityId,point);
                    Check(!_combatTestTargetPointerOwned,label+"_up_consumed_without_ground_fallthrough");
                    Check(downs==1,label+"_one_physical_down");await Frames();
                    RecordTargetSelection("after_return_frame",label,entityId,point);return;
                }
                throw new TimeoutException(label+"_current_world_pointer_deadline");
            }
            finally{SkillBatchGestureLedger.Append(inputGestures,new{label,attempts,physicalDownCount=downs,downStarted=downs>0,downElapsedMs=downElapsed,returned=released,elapsedMs=Time.GetTicksMsec()-start,deadlineMs=8000});}
        }
        (int Chant,int Impact,int Hurt,int Death,int CasterDeath,int Sound,int Active) VisualCounts()
        {
            var adapter=_adventure.QaVisualAdapter;
            return adapter is null||!GodotObject.IsInstanceValid(adapter)?(0,0,0,0,0,0,0):
                (adapter.ChantCount,adapter.ImpactCount,adapter.HurtCount,adapter.DeathCount,adapter.CasterDeathRetireCount,adapter.HitSoundCount,adapter.ActiveVisualCount);
        }
        object VisualSnapshot((int Chant,int Impact,int Hurt,int Death,int CasterDeath,int Sound,int Active) counts)=>new
        {counts.Chant,counts.Impact,counts.Hurt,counts.Death,counts.CasterDeath,counts.Sound,counts.Active};
        void InventoryShape(string label)
        {
            var state=_combatTestState!;
            Check(state.Items.Count==49&&state.Items.Select(i=>i.InstanceId).Distinct().Count()==49&&
                state.Items.Count(i=>i.BagCell>=0)==44&&state.Items.Count(i=>i.EquipmentSlot>0)==5&&state.InventoryFreeCells==20,label+"_49_unique_instances_44_bag_5_wear_20_free");
            Check(new[]{42,45,48}.All(id=>state.Items.Where(i=>i.Genre==1&&i.Particular==id).Sum(i=>i.Quantity)==990),label+"_potions_990_each_no_use");
            inventorySnapshots.Add(new{label,state.Revision,state.ActorRevision,state.PlayerRevision,state.EquippedWeaponType,state.InventoryFreeCells,
                items=state.Items.Select(i=>new{i.InstanceId,i.Generation,i.Genre,i.Detail,i.Particular,i.Quantity,i.BagCell,i.EquipmentSlot,i.WeaponType}).ToArray()});
        }
        async Task<CombatTestActionRequest> EquipOriginalWeapon(CombatTestItemSnapshot item)
        {
            await Until(()=>StableOwner(105)&&FreshCombatReadWindow()&&_ui.CombatTestItemsOpen&&
                ReferenceEquals(_ui.SkillBatchItemsSnapshot,_combatTestState),"blade_item_menu_current".Replace("blade",weaponLabel,StringComparison.Ordinal),8);
            Check(_ui.SkillBatchBagItemReceivers(item.InstanceId).Length==1,"one_current_original_blade_90_by_90_receiver".Replace("blade",weaponLabel,StringComparison.Ordinal));
            bool Gate()=>StableOwner(105)&&FreshCombatReadWindow()&&ReferenceEquals(_ui.SkillBatchItemsSnapshot,_combatTestState);
            var selected=await ClickCandidates(()=>_ui.SkillBatchBagItemReceivers(item.InstanceId),"blade_bag_row".Replace("blade",weaponLabel,StringComparison.Ordinal),Gate);
            Check(_ui.SkillBatchBagItemAliases(item.InstanceId).Contains(selected.Button)&&_ui.SkillBatchIsDirectBagReceiver(selected.Button),"original_receiver_bound_to_exact_blade".Replace("blade",weaponLabel,StringComparison.Ordinal));
            Check(_ui.SkillBatchItemTipOpen,"original_blade_item_tip_visible".Replace("blade",weaponLabel,StringComparison.Ordinal));
            var q=await ClickCandidates(()=>NamedButtons("CombatTestItemAction_"+item.InstanceId),"blade_equip_action".Replace("blade",weaponLabel,StringComparison.Ordinal),Gate);
            var request=q.Request??throw new InvalidOperationException("blade_equip_command_not_sent".Replace("blade",weaponLabel,StringComparison.Ordinal));
            Check(request.Action=="equip"&&request.ItemInstanceId==item.InstanceId&&request.ItemGeneration==item.Generation&&request.EquipmentSlot==2,"one_exact_blade_equip_intent".Replace("blade",weaponLabel,StringComparison.Ordinal));
            await Until(()=>_pendingCombatTest is null&&_combatTestSaved&&_combatTestState is{} saved&&
                saved.ActorRevision>request.ExpectedActorRevision&&saved.PlayerRevision>request.ExpectedPlayerRevision&&saved.Revision>request.ExpectedTestRevision,"blade_equip_saved_canonical_result".Replace("blade",weaponLabel,StringComparison.Ordinal),8);
            Check(!_ui.SkillBatchItemTipOpen,"saved_blade_equip_retires_tip".Replace("blade",weaponLabel,StringComparison.Ordinal));
            await KeyInput(Key.Escape);
            Check(!_ui.CombatTestItemsOpen&&!_ui.SkillBatchItemTipOpen&&!_ui.ModalOpen,"original_bag_closed_after_saved_blade".Replace("blade",weaponLabel,StringComparison.Ordinal));
            return request;
        }
        async Task MoveNear(CombatTestMonsterSnapshot target,string label,int routeOrdinal,CombatTestBatchRouteStep route)
        {
            SkillBatchGestureLedger.RequireRoom(inputGestures);
            batch.VerifyFrozenInputs();
            await Until(()=>StableOwner(105)&&!_ui.ModalOpen&&FreshCombatReadWindow(),label+"_ground_owner_current");
            bool shortApproach=isWenshu&&route.Kind=="approach";
            float approachLimit=shortApproach ? .90f : 1.3f;
            var offsets=shortApproach?new[]{new Vector2(.65f,0),new Vector2(-.65f,0),new Vector2(0,.65f),new Vector2(0,-.65f),new Vector2(.45f,.45f),new Vector2(-.45f,.45f),new Vector2(.45f,-.45f),new Vector2(-.45f,-.45f)}:
                new[]{new Vector2(1,0),new Vector2(-1,0),new Vector2(0,1),new Vector2(0,-1),new Vector2(.7f,.7f),new Vector2(-.7f,.7f),new Vector2(.7f,-.7f),new Vector2(-.7f,-.7f)};
            Vector2? Pick()
            {
                var candidates=new List<object>();Vector2? selectedPoint=null;
                var matches=_combatTestState!.Combat!.Monsters.Where(m=>m.EntityId==target.EntityId).ToArray();
                bool targetCurrent=matches.Length==1&&matches[0].Generation==target.Generation&&matches[0].Revision==target.Revision&&matches[0].Hp>0&&matches[0].Position==target.Position;
                if(targetCurrent)foreach(var o in offsets)
                {
                    var p=new Vec3(target.Position.X+o.X,0,target.Position.Z+o.Y);string reason="";Vector2? screen=null;Vec3? endpoint=null;
                    if(Vec3.Distance(p,_adventureMovement!.Position)<.2)reason="too_close_to_current_position";
                    else if(!_adventure.Map!.IsWalkable(new(p.X,p.Z)))reason="endpoint_not_walkable";
                    else if(!_adventure.Map.IsWalkableSegment(new(p.X,p.Z),new(target.Position.X,target.Position.Z)))reason="endpoint_target_los_blocked";
                    else if(!_adventure.Map.IsWalkableSegment(new(_adventureMovement.Position.X,_adventureMovement.Position.Z),new(p.X,p.Z)))reason="approach_direct_segment_blocked";
                    else if(!CombatTestAttackPlanner.KeepsTargetCenterClear(_adventureMovement.Position,p,target.Position))reason="approach_crosses_target_center";
                    else if(_adventure.ScreenPoint(p) is not{} projected)reason="screen_projection_missing";
                    else
                    {
                        screen=projected;
                        if(!GetViewport().GetVisibleRect().Grow(-2).HasPoint(projected))reason="outside_visible_viewport";
                        else if(SourceClickGesture.IsPointerOverGui(GetViewport(),projected))reason="gui_occluded";
                        else if(_adventure.TryHitCombatTest(projected,out _))reason="would_hit_combat_actor";
                        else if(_adventure.TryStarterNpc(projected,out _))reason="would_hit_npc";
                        else if(!_adventure.TryDestination(projected,out var destination))reason="ground_projection_missing";
                        else
                        {
                            endpoint=destination;
                            if(Vec3.Distance(destination,target.Position)>=approachLimit||Vec3.Distance(destination,target.Position)<=.15)reason="projected_endpoint_outside_approach_ring";
                            else if(!CombatTestAttackPlanner.KeepsTargetCenterClear(_adventureMovement.Position,destination,target.Position))reason="projected_approach_crosses_target_center";
                            else {reason="accepted";selectedPoint=projected;}
                        }
                    }
                    candidates.Add(new{offsetX=o.X,offsetZ=o.Y,proposed=p,screen,endpoint,reason});
                    if(selectedPoint is not null)break;
                }
                if(groundDiagnostics.Count<128)groundDiagnostics.Add(new{label,routeOrdinal,route.BeforeSkillId,route.AnchorModel,route.Kind,
                    ticks=Time.GetTicksMsec(),targetCurrent,currentPosition=_adventureMovement?.Position,targetPosition=target.Position,
                    viewport=GetViewport().GetVisibleRect().ToString(),candidates});
                return selectedPoint;
            }
            ulong started=Time.GetTicksMsec(),deadline=started+8000;int attempts=0,downs=0;long downElapsed=-1;bool released=false;
            var selectionBefore=_adventure.SelectedCombatTestTarget;
            watchingGround=true;int observedMovesBefore=_skillBatchLiveMoveObservations.Count;int movesBefore=groundMoves.Count,commandsBefore=explicitActions.Count;long previousSequence=_adventureMovement!.LastSequence;Vec3 chosen=new();
            try
            {
                while(Time.GetTicksMsec()<deadline)
                {
                    attempts++;if(!StableOwner(105)||_ui.ModalOpen||!FreshCombatReadWindow()){await Frames();continue;}
                    phase=label+"_ground_pick";_skillBatchLivePhase=phase;
                    if(Pick() is not{} point)throw new InvalidOperationException(label+"_navigable_visible_ground_endpoint_missing");
                    GetViewport().GuiReleaseFocus();using(var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(motion,true);await Frames();
                    bool Current()=>Time.GetTicksMsec()<deadline&&StableOwner(105)&&!_ui.ModalOpen&&FreshCombatReadWindow()&&
                        Pick() is{} now&&now.IsEqualApprox(point)&&!SourceClickGesture.IsPointerOverGui(GetViewport(),point)&&
                        !_adventure.TryHitCombatTest(point,out _)&&_adventure.TryDestination(point,out chosen);
                    if(!Current())continue;
                    using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})
                    {if(!Current())continue;downs++;downElapsed=(long)(Time.GetTicksMsec()-started);GetViewport().PushInput(down,true);ObserveCombatTestSkillBatchLive();}
                    await Frames();
                    using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
                    ObserveCombatTestSkillBatchLive();released=true;await Frames();break;
                }
                Check(downs==1&&released,label+"_one_ground_down_up");
                Check(groundMoves.Count==movesBefore+1&&explicitActions.Count==commandsBefore,label+"_one_real_move_no_cast");
                var move=groundMoves.Last();
                Check(move.Sequence>previousSequence&&Vec3.Distance(new Vec3((float)move.TargetX,0,(float)move.TargetZ),chosen)<=.02,label+"_actual_move_matches_clicked_ground_endpoint");
                await Until(()=>StableOwner(105)&&_adventureMovement!.LastSequence==move.Sequence&&
                    Vec3.Distance(_adventureMovement.Position,new Vec3((float)move.TargetX,0,(float)move.TargetZ))<=.02,label+"_real_saved_stopped_owned_endpoint",30);
                Check(Vec3.Distance(_adventureMovement!.Position,target.Position)<(shortApproach ? .96f : 1.4f)&&_adventure.Map!.IsWalkableSegment(new(_adventureMovement.Position.X,_adventureMovement.Position.Z),new(target.Position.X,target.Position.Z)),label+"_saved_stop_in_source_range_and_line_of_sight");
                Check(_skillBatchLiveMoveObservations.Count==observedMovesBefore+1,label+"_one_continuous_pending_move_observation");
                var anchorAfter=_combatTestState!.Combat!.Monsters.Single(m=>m.EntityId==target.EntityId);
                var selectionAfter=_adventure.SelectedCombatTestTarget;
                Check(Equals(selectionBefore,selectionAfter)&&!_combatTestClickAttack.PendingAttack,label+"_ground_does_not_select_or_request_attack");
                Check(anchorAfter.Generation==target.Generation&&anchorAfter.Revision==target.Revision&&anchorAfter.Hp==target.Hp&&anchorAfter.Position==target.Position,label+"_ground_anchor_canonical_state_unchanged");
                groundObservations.Add(new{label,routeOrdinal,beforeSkillId=route.BeforeSkillId,anchorModel=route.AnchorModel,kind=route.Kind,
                    observedCommandsBefore=commandsBefore,observedCommandsAfter=explicitActions.Count,
                    selectionBefore,selectionAfter,anchorPosition=target.Position,anchorHpBefore=target.Hp,anchorHpAfter=anchorAfter.Hp,anchorRevisionAfter=anchorAfter.Revision,
                    targetEntity=target.EntityId,targetGeneration=target.Generation,targetRevision=target.Revision,
                    requested=move,savedStop=_adventureMovement,chosen,distance=Vec3.Distance(_adventureMovement!.Position,target.Position),
                    observedMovesBefore,observedMovesAfter=_skillBatchLiveMoveObservations.Count,callbackRequestIdEmpty=move.RequestId.Length==0});
            }
            finally{watchingGround=false;SkillBatchGestureLedger.Append(inputGestures,new{label=label+"_ground",attempts,physicalDownCount=downs,downStarted=downs>0,downElapsedMs=downElapsed,returned=released,elapsedMs=Time.GetTicksMsec()-started,deadlineMs=8000});}
        }
        async Task ObserveSavedBladeCast(CombatTestActionRequest q,CombatTestState before,CombatTestMonsterSnapshot target,int skillId,string label)
        {
            Check(q.Action=="cast-skill"&&q.SkillId==skillId&&q.SkillLevel==1&&q.TargetId==target.EntityId&&q.TargetGeneration==target.Generation&&q.ExpectedTargetRevision==target.Revision,label+"_one_exact_current_target_intent");
            await Until(()=>_pendingCombatTest is null&&_combatTestSaved&&_combatTestState?.Combat?.Events.Any(e=>e.OperationId==q.OperationId&&e.Kind=="Completed")==true,label+"_real_saved_completed_event",8);
            var after=_combatTestState!;
            if(isWenshu&&!wenshuWitness!.RecordSaved(q,after))throw new InvalidOperationException("gs39_observer_saved_receipt_rejected");
            var events=after.Combat!.Events.Where(e=>e.OperationId==q.OperationId).ToArray();var impact=events.Single(e=>e.Kind is "Damage" or "Miss");
            var afterTarget=after.Combat.Monsters.Single(m=>m.EntityId==target.EntityId);
            Check(events.Length is>=3 and<=6&&events[0].Kind=="Cast"&&events[^1].Kind=="Completed"&&events.Count(e=>e.Kind=="Completed")==1,label+"_one_cast_impact_completed_group");
            Check(events.Select((e,i)=>e.EventId==before.Combat!.LastEventId+1+i&&e.OperationId==q.OperationId&&e.SkillId==skillId&&e.SkillLevel==1&&e.TargetId==target.EntityId&&e.TargetGeneration==target.Generation).All(x=>x)&&events[^1].EventId==after.Combat.LastEventId,label+"_contiguous_current_event_identity");
            Check(after.ActorRevision>q.ExpectedActorRevision&&after.PlayerRevision>q.ExpectedPlayerRevision&&after.Revision>q.ExpectedTestRevision&&afterTarget.Generation==target.Generation&&afterTarget.Revision==target.Revision+1,label+"_saved_all_canonical_fences_and_target_revision");
            Check(impact.HpBefore==target.Hp&&impact.HpAfter==impact.HpBefore-impact.Damage&&afterTarget.Hp==impact.HpAfter,label+"_actual_damage_or_miss_matches_target_hp");
            Check(impact.Kind=="Damage"?impact.Damage>0&&events.Count(e=>e.Kind=="Hurt")==1&&events.Count(e=>e.Kind=="Death")== (impact.HpAfter==0?1:0):impact.Damage==0&&impact.HpAfter==target.Hp&&!events.Any(e=>e.Kind is "Hurt" or "Death"),label+"_miss_is_terminal_without_forced_hit");
            Check(after.Mana==before.Mana-before.CombatManaCost&&after.Stamina==before.Stamina-before.CombatStaminaCost&&events.All(e=>e.ManaBefore==before.Mana&&e.ManaAfter==after.Mana),label+"_single_authoritative_mp_and_stamina_debit");
            var retaliation=events.SingleOrDefault(e=>e.Kind is "Retaliation" or "PlayerDeath");
            Check(retaliation is null?after.Hp==before.Hp:after.Hp==retaliation.PlayerHpAfter&&retaliation.PlayerHpBefore==before.Hp&&retaliation.Damage==before.Hp-after.Hp&&impact.HpAfter>0,label+"_actual_player_hp_including_possible_retaliation");
            var expectedKinds=new List<string>{"Cast",impact.Kind};
            if(impact.Kind=="Damage")expectedKinds.Add("Hurt");
            if(afterTarget.Hp==0)expectedKinds.Add("Death");
            else expectedKinds.Add(after.Hp==0?"PlayerDeath":"Retaliation");
            expectedKinds.Add("Completed");
            Check(events.Select(e=>e.Kind).SequenceEqual(expectedKinds)&&events.All(e=>e.ServerTimeMs==events[0].ServerTimeMs),label+"_exact_ordered_group_including_required_alive_target_retaliation");
            Check(events[0].Damage==0&&events[0].HpBefore==target.Hp&&events[0].HpAfter==target.Hp&&events[0].PlayerHpBefore==before.Hp&&events[0].PlayerHpAfter==before.Hp&&
                impact.PlayerHpBefore==before.Hp&&impact.PlayerHpAfter==before.Hp,label+"_cast_and_impact_authoritative_player_hp_fields");
            Check(events.Where(e=>e.Kind is "Hurt" or "Death").All(e=>e.Damage==0&&e.HpBefore==afterTarget.Hp&&e.HpAfter==afterTarget.Hp&&e.PlayerHpBefore==before.Hp&&e.PlayerHpAfter==before.Hp)&&
                events[^1].Damage==0&&events[^1].PlayerHpBefore==after.Hp&&events[^1].HpBefore==afterTarget.Hp,label+"_stationary_event_fields_match_canonical_outcome");
            Check(events[^1].PlayerHpAfter==after.Hp&&events[^1].HpAfter==afterTarget.Hp&&after.Combat.RulesSha256==before.Combat!.RulesSha256,label+"_completed_canonical_hp_and_stable_rules");
            Check(_adventure.QaVisualTarget(target.EntityId).Dead==(afterTarget.Hp==0),label+"_canonical_model_death_matches_server");
            impacts.Add(new{label,q.OperationId,q.SkillId,q.TargetId,q.TargetGeneration,expectedTargetRevision=q.ExpectedTargetRevision,actualTargetRevision=afterTarget.Revision,
                impact.Kind,impact.Damage,impact.HpBefore,impact.HpAfter,playerHpBefore=before.Hp,playerHpAfter=after.Hp,manaBefore=before.Mana,manaAfter=after.Mana,
                staminaBefore=before.Stamina,staminaAfter=after.Stamina,firstEventId=events[0].EventId,lastEventId=events[^1].EventId,rulesSha256=after.Combat.RulesSha256,
                originalActionFxBound=isWenshu});
        }
        try
        {
            if(string.IsNullOrWhiteSpace(output)||string.IsNullOrWhiteSpace(hostOutput))throw new InvalidOperationException("live_output_paths_required");
            Directory.CreateDirectory(output);CombatTestSkillBatchStrategy.Require(batch);batch.VerifyFrozenInputs();
            var initialProducer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);
            if(initialProducer!=admittedProducer)throw new InvalidOperationException("batch_producer_changed_after_admission");
            producer=initialProducer;
            Check(!_connection.Connected&&!_authenticated,"admitted_before_first_connection");
            _skillBatchLiveCommand=ObserveCommand;_skillBatchLiveObserving=true;
            AdventureMoveRequestedForQa=q=>{previousMoveObserver?.Invoke(q);if(watchingGround)groundMoves.Add(q);};
            Check(!WantedEnvelopeProbeOnly&&_ui.AdventureUiEnabled,"normal_business_controller_and_ui_entry");
            Check(!capture||DisplayServer.GetName()!="headless","capture_flag_matches_renderer");
            GetTree().Root.Size=new(1280,800);GetTree().Root.ContentScaleSize=new(1440,900);await Frames(3);
            string user="bl"+Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(6)).ToLowerInvariant();string password=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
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
            Check(_combatTestSkillPages.Complete!.Count(s=>s.Supported)==136&&_combatTestState!.SkillCatalogSha256=="866cfb0c38432639aad28a1ed7afb10a82754fa82be2fba8e49312af5bb14f3e","actual_136_single_impact_proxy_catalog");
            Check(_combatTestState.CombatManaCost==1&&_combatTestState.CombatStaminaCost==1&&_combatTestState.CombatCooldownMs==1000&&
                _combatTestState.Combat!.RulesSha256=="0218a2498d1efd10d4fc62e2cc3baba8c1a710202c04d30a84481b9c3d8618cb"&&_combatTestState.Combat.PolicyId=="new-source-monster-single-impact-five-models-v2","actual_default_resource_cooldown_and_rules_identity");
            Check(_adventure.QaVisualAdapter is null&&_adventure.LastCombatTestVisualResult is null,"fresh_field_has_no_inherited_original_visual_adapter_or_result");
            InventoryShape("before_"+weaponLabel);
            var originalSword=_combatTestState.Items.Single(i=>i.EquipmentSlot==2);
            Check(originalSword is{Genre:0,Detail:2,Particular:14219,WeaponType:2,EquipmentSlot:2,BagCell:-1,Generation:1}&&
                originalSword.Name=="无我道人之四象法剑"&&originalSword.RequiredLevel==60,"actual_saved_default_sword_exact_source_identity");
            int equipmentCommandsBefore=explicitActions.Count;
            if(batch.Weapon.Action=="none")
            {
                // A no-transition policy performs no bag interaction or equip request.
                var unchanged=_combatTestState.Items.Single(i=>i.EquipmentSlot==2);
                Check(ReferenceEquals(originalSword,unchanged)&&explicitActions.Count==equipmentCommandsBefore&&
                    _combatTestState.EquippedWeaponType==2&&!_ui.CombatTestItemsOpen&&!_ui.ModalOpen,"default_sword_none_no_item_input_or_equipment_command");
                weaponTransitionEvidence=new{action="none",effectiveWeaponType=2,commandsBefore=equipmentCommandsBefore,commandsAfter=explicitActions.Count,
                    request=(CombatTestActionRequest?)null,selectedBefore=originalSword,selectedAfter=unchanged,defaultSwordBefore=originalSword,defaultSwordAfter=unchanged};
            }
            else
            {
                var weapon=_combatTestState.Items.Single(i=>i.Genre==batch.Weapon.Genre&&i.Detail==batch.Weapon.Detail&&i.Particular==batch.Weapon.Particular&&i.BagCell>=0);
                string expectedName=isWenshu?"护法罗汉之斗气手":"伏魔金刚之战意刀";
                Check(weapon.Name==expectedName&&weapon.RequiredLevel==60&&weapon.WeaponType==batch.Weapon.EffectiveWeaponType&&
                    weapon.AllowedEquipmentSlot==2&&weapon.CanEquip,
                    isWenshu?"actual_level60_detail0_particular4219_glove_source_identity":"actual_level60_detail3_particular2219_blade_source_identity");
                int originalCell=weapon.BagCell;
                await Click("StarterOpenInventory");await Until(()=>_ui.CombatTestItemsOpen,"original_inventory_open_before_"+weaponLabel,8);
                var equipment=await EquipOriginalWeapon(weapon);
                var equipped=_combatTestState!.Items.Single(i=>i.InstanceId==weapon.InstanceId);
                var displaced=_combatTestState.Items.Single(i=>i.InstanceId==originalSword.InstanceId);
                Check(_combatTestState.EquippedWeaponType==batch.Weapon.EffectiveWeaponType&&equipped.EquipmentSlot==2&&equipped.BagCell==-1&&equipped.Generation==weapon.Generation&&
                    displaced.BagCell==originalCell&&displaced.EquipmentSlot==0&&displaced.Generation==originalSword.Generation,
                    "saved_exact_"+weaponLabel+"_replaces_sword_before_any_skill_binding");
                weaponTransitionEvidence=new{action="equip",effectiveWeaponType=batch.Weapon.EffectiveWeaponType,commandsBefore=equipmentCommandsBefore,commandsAfter=explicitActions.Count,
                    request=equipment,selectedBefore=weapon,selectedAfter=equipped,defaultSwordBefore=originalSword,defaultSwordAfter=displaced};
            }
            InventoryShape("after_"+weaponLabel);
            CheckHud(weaponLabel+"_field1280x800");await Capture("01-original-"+weaponLabel+"-field-hud.png");
            foreach(var declared in batch.Skills)await BindOriginalSkill(declared.SkillId,declared.SlotIndex);
            var models=batch.Skills.Select(s=>s.TargetModel).ToArray();var skills=batch.Skills;
            var selectedTargets=new HashSet<(long,int)>();
            for(int index=0;index<skills.Count;index++)
            {
                var declared=skills[index];int skillId=declared.SkillId,slotIndex=declared.SlotIndex;string label="gs"+skillId;
                batch.VerifyFrozenInputs();
                await Until(()=>StableOwner(105)&&FreshCombatReadWindow()&&!_ui.ModalOpen,label+"_owner_ready_before_ground");
                var target=_combatTestState!.Combat!.Monsters.Single(m=>m.ModelResource==models[index]);
                Check(target.Hp>0&&target.Lifecycle=="alive"&&selectedTargets.Add((target.EntityId,target.Generation)),label+"_different_current_living_target_identity");
                foreach(var routeEntry in batch.RouteSteps.Select((step,ordinal)=>(step,ordinal)).Where(x=>x.step.BeforeSkillId==skillId))
                {
                    var anchor=_combatTestState!.Combat!.Monsters.Single(m=>m.ModelResource==routeEntry.step.AnchorModel);
                    Check(anchor.Hp>0&&anchor.Lifecycle=="alive","route"+routeEntry.ordinal+"_current_living_anchor");
                    await MoveNear(anchor,"route"+routeEntry.ordinal+"_gs"+skillId+"_"+routeEntry.step.Kind,routeEntry.ordinal,routeEntry.step);
                }
                int approachRouteOrdinal=batch.RouteSteps.Select((step,ordinal)=>(step,ordinal)).Single(x=>x.step.BeforeSkillId==skillId&&x.step.Kind=="approach").ordinal;
                await Until(()=>StableOwner(105)&&FreshCombatReadWindow(),label+"_saved_stop_before_selection");
                int commandsBefore=explicitActions.Count,movesBefore=_skillBatchLiveMoveObservations.Count;
                bool alreadySelected=_adventure.SelectedCombatTestTarget is{} selected&&selected.EntityId==target.EntityId&&selected.TargetGeneration==target.Generation&&selected.TargetRevision==target.Revision;
                if(!alreadySelected)
                    await WorldTargetClick(target.EntityId,false,label+"_first_target_selection");
                RecordTargetSelection("before_selection_assertion",label,target.EntityId);
                bool selectedEntityMatches=_adventure.SelectedCombatTestTarget?.EntityId==target.EntityId;
                bool selectedGenerationMatches=_adventure.SelectedCombatTestTarget?.TargetGeneration==target.Generation;
                bool noPendingAttack=!_combatTestClickAttack.PendingAttack;
                bool noCommandAdded=explicitActions.Count==commandsBefore,noMoveAdded=_skillBatchLiveMoveObservations.Count==movesBefore;
                selectionObservations.Add(new{skillId,target.EntityId,target.Generation,target.Revision,alreadySelected,physicalSelectionPerformed=!alreadySelected,
                    observedCommands=explicitActions.Count-commandsBefore,observedMoves=_skillBatchLiveMoveObservations.Count-movesBefore,
                    selectedEntity=_adventure.SelectedCombatTestTarget?.EntityId,selectedGeneration=_adventure.SelectedCombatTestTarget?.TargetGeneration,
                    selectedRevision=_adventure.SelectedCombatTestTarget?.TargetRevision,
                    selectedEntityMatches,selectedGenerationMatches,noPendingAttack,noCommandAdded,noMoveAdded,
                    commandsBefore,commandsAfter=explicitActions.Count,movesBefore,movesAfter=_skillBatchLiveMoveObservations.Count});
                Check(selectedEntityMatches&&selectedGenerationMatches&&noPendingAttack&&noCommandAdded&&noMoveAdded,label+"_selection_only_no_default_attack");
                await Until(()=>StableOwner(105)&&_combatTestState!.EquippedWeaponType==batch.Weapon.EffectiveWeaponType&&CanCastCombatTestSkill(skillId,1,out _)&&FreshCombatReadWindow()&&!_ui.SkillUiProbeRootButton(slotIndex).Disabled,label+"_original_hud_final_server_gate");
                var before=_combatTestState!;var beforeVisual=VisualCounts();var priorVisualResult=_adventure.LastCombatTestVisualResult;long watermarkBefore=_adventure.QaVisualWatermark;
                Check(before.Combat!.Monsters.Single(m=>m.EntityId==target.EntityId).Generation==target.Generation&&before.Combat.Monsters.Single(m=>m.EntityId==target.EntityId).Revision==target.Revision,label+"_captured_target_still_current_at_down");
                if(isWenshu)
                {
                    wenshuWitness=new WenshuLiveWitness();visualWitnessCreated=true;GetParent().AddChild(wenshuWitness);
                    bool observing=wenshuWitness.Begin(_adventure,_adventure.Player!,_adventure.QaVisualTarget(target.EntityId));
                    Check(observing&&wenshuWitness.Failure is null,"gs39_real_observer_attached_before_single_hud_down");
                }
                var cast=await ClickOriginalHud(skillId,slotIndex,label+"_original_hud");
                Check(explicitActions.Count==commandsBefore+1&&_skillBatchLiveMoveObservations.Count==movesBefore,label+"_one_hud_command_no_extra_move_or_default_cast");
                Check(_skillBatchLiveCastMovement.TryGetValue(cast.OperationId,out var stopped)&&stopped is{Saved:true,Moving:false}&&
                    stopped.LastSequence==groundMoves.Last().Sequence&&Vec3.Distance(stopped.Position,target.Position)<1.4&&Vec3.Distance(stopped.Position,target.Position)<declared.Range,label+"_cast_uses_saved_owned_stop_and_source_range");
                castInputObservations.Add(new{skillId,slotIndex,approachRouteOrdinal,operationId=cast.OperationId,observedMovesBefore=movesBefore,observedMovesAfter=_skillBatchLiveMoveObservations.Count,
                    observedCommandsBefore=commandsBefore,observedCommandsAfter=explicitActions.Count,savedStop=stopped,
                    targetPosition=target.Position,distance=Vec3.Distance(stopped!.Position,target.Position)});
                await ObserveSavedBladeCast(cast,before,target,skillId,label);
                if(isWenshu)
                {
                    var visual=_adventure.LastCombatTestVisualResult;
                    var impact=_combatTestState!.Combat!.Events.Single(e=>e.OperationId==cast.OperationId&&e.Kind is "Damage" or "Miss");
                    bool hit=impact.Kind=="Damage";
                    Check(CombatTestVisualAdapter.Coverage(skillId,TrainingAssets.Model,"res://assets/characters/"+target.ModelResource+".gltf")=="original_cast_and_whitelisted_impact"&&
                        visual is{CastPlayed:true,Coverage:"original_cast_and_whitelisted_impact"}&&visual.Receipt.OperationId==cast.OperationId&&
                        visual.Receipt.SkillId==39&&visual.Receipt.TargetId==target.EntityId&&visual.Receipt.TargetGeneration==target.Generation,
                        "gs39_actual_saved_receipt_and_original_adapter_identity");
                    var actualVisual=VisualCounts();
                    Check(visual!.ImpactPlayed==hit&&visual.TargetReactionPlayed==hit&&visual.TargetDeathPlayed==(hit&&impact.HpAfter==0)&&
                        actualVisual.Chant==beforeVisual.Chant+1&&actualVisual.Impact==beforeVisual.Impact+(hit?1:0)&&
                        actualVisual.Hurt==beforeVisual.Hurt+(hit?1:0)&&actualVisual.Death==beforeVisual.Death+(hit&&impact.HpAfter==0?1:0)&&
                        actualVisual.Sound==beforeVisual.Sound&&actualVisual.CasterDeath==beforeVisual.CasterDeath+(visual.CasterCastRetired?1:0),"gs39_one_actual_chant_hit_or_miss_branch_no_borrowed_audio");
                    Check(!_adventure.CombatTestVisualDiagnostic.StartsWith("original_visual_failed",StringComparison.Ordinal)&&
                        _adventure.QaVisualWatermark==_combatTestState.Combat.LastEventId,"gs39_saved_watermark_matches_actual_receipt");
                }
                else
                {
                    Check(CombatTestVisualAdapter.Coverage(skillId,TrainingAssets.Model,"res://assets/characters/"+target.ModelResource+".gltf")=="original_skill_unbound",label+"_static_original_action_fx_not_bound");
                    Check(!_adventure.CombatTestVisualDiagnostic.StartsWith("original_visual_failed",StringComparison.Ordinal)&&VisualCounts()==beforeVisual&&ReferenceEquals(priorVisualResult,_adventure.LastCombatTestVisualResult)&&
                        _adventure.QaVisualWatermark==_combatTestState!.Combat!.LastEventId,label+"_saved_receipt_watermark_without_new_or_historical_original_visual");
                }
                var afterCastState=_combatTestState!;var targetAfterCast=afterCastState.Combat!.Monsters.Single(m=>m.EntityId==target.EntityId);
                var afterVisual=VisualCounts();bool lastResultSameAfter=ReferenceEquals(priorVisualResult,_adventure.LastCombatTestVisualResult);
                var savedVisualResult=_adventure.LastCombatTestVisualResult;
                long eventId=_combatTestState.Combat.LastEventId;
                if(isWenshu)
                {
                    await Until(()=>wenshuWitness!.Failure is not null||wenshuWitness.ObservationComplete,"gs39_actual_native_lifecycle_observed",8);
                    Check(wenshuWitness!.Failure is null,"gs39_live_observer_has_no_sampling_or_lifecycle_failure");
                    wenshuWitness.Capture("afterNaturalObservation");
                    Check(VisualCounts().Active==0,"gs39_no_active_visual_roots_after_observed_lifetime");
                }
                ulong nextRead=_combatTestNextRead;
                await Until(()=>StableOwner(105)&&_pendingCombatTest is null&&_combatTestNextRead>nextRead,label+"_one_new_real_saved_poll",8);
                await Until(()=>StableOwner(105)&&CombatTestSkillResourcesReady(_combatTestState!,out _),label+"_cooldown_elapsed_without_retry",8);
                Check(_combatTestState!.Hp==afterCastState.Hp&&_combatTestState.Mana==afterCastState.Mana&&_combatTestState.Stamina==afterCastState.Stamina&&
                    _combatTestState.Combat!.Monsters.Single(m=>m.EntityId==target.EntityId).Hp==targetAfterCast.Hp&&
                    _combatTestState.Combat.Monsters.Single(m=>m.EntityId==target.EntityId).Revision==targetAfterCast.Revision,label+"_poll_and_cooldown_do_not_repeat_hp_or_resources");
                if(isWenshu)
                {
                    wenshuWitness!.Capture("afterPoll");var polled=VisualCounts();
                    Check(polled.Chant==afterVisual.Chant&&polled.Impact==afterVisual.Impact&&polled.Hurt==afterVisual.Hurt&&
                        polled.Death==afterVisual.Death&&polled.CasterDeath==afterVisual.CasterDeath&&polled.Sound==afterVisual.Sound&&polled.Active==0&&
                        ReferenceEquals(savedVisualResult,_adventure.LastCombatTestVisualResult)&&_adventure.QaVisualWatermark==eventId&&
                        explicitActions.Count==commandsBefore+1&&_combatTestState.Combat!.LastEventId==eventId,"gs39_real_poll_preserves_counts_watermark_and_no_replay");
                }
                else Check(VisualCounts()==beforeVisual&&ReferenceEquals(priorVisualResult,_adventure.LastCombatTestVisualResult)&&_adventure.QaVisualWatermark==eventId&&
                    explicitActions.Count==commandsBefore+1&&_combatTestState.Combat!.LastEventId==eventId,label+"_poll_does_not_replay_damage_or_original_fx");
                visualObservations.Add(new{skillId,operationId=cast.OperationId,watermarkBefore,watermarkAfterSaved=eventId,watermarkAfterPoll=_adventure.QaVisualWatermark,
                    before=VisualSnapshot(beforeVisual),afterSaved=VisualSnapshot(afterVisual),afterPoll=VisualSnapshot(VisualCounts()),
                    lastResultSameAfter,lastResultSameAfterPoll=ReferenceEquals(priorVisualResult,_adventure.LastCombatTestVisualResult),
                    priorResultNull=priorVisualResult is null,afterPollResultNull=_adventure.LastCombatTestVisualResult is null,originalActionFxBound=isWenshu});
                perSkillEvidence.Add(new{skillId,declared.Level,declared.SlotIndex,declared.TargetModel,declared.Presentation,declared.Range,
                    sourceCatalogSha256=CombatTestSkillBatchManifest.WireCatalogIdentity,operationId=cast.OperationId,
                    authoritativeSavedCast=true,authoritativeResourceAndImpactMeasured=true,originalControlAndIconBound=declared.IconStatus=="ORIGINAL_ROOT_ICON_DISPLAY_NAME_JOIN",
                    originalControlBound=true,originalIconDisplayBound=true,iconDisplayPolicy=declared.IconStatus,iconKey=declared.IconKey,
                    nativeCanonicalTargetReconciled=true,originalPresentation=isWenshu?"original39-white-impact":"unbound-watermark-only",oneActualAttempt=true});
                batch.VerifyFrozenInputs();
            }
            Check(_combatTestState!.Mana==70-batch.Skills.Count&&_combatTestState.Stamina==100-batch.Skills.Count,"declared_single_debits_before_return_refill");
            Check(_combatTestState.Combat!.Monsters.Where(m=>models.Contains(m.ModelResource)).Select(m=>m.Generation).Distinct().Count()==1,"one_field_visit_declared_unique_targets_same_spawn_generation");
            Check(groundMoves.Count==batch.RouteSteps.Count&&_skillBatchLiveMoveObservations.Count==batch.RouteSteps.Count,"declared_ground_gestures_actual_move_intents");InventoryShape("before_return");
            await Capture("03-declared-proxy-results-original-hud.png");
            await Until(()=>CanReturnCombatTest(out _)&&ButtonsReady("CombatTestReturn")&&FreshCombatReadWindow(),"normal_return_control_ready");
            var returning=await Click("CombatTestReturn",()=>CanReturnCombatTest(out _)&&FreshCombatReadWindow())??throw new InvalidOperationException("return_not_sent");
            Check(returning is{Action:"travel-return",TargetMap:100},"one_normal_return_request");await Until(()=>StableOwner(100),"normal_returned_town_ready",90);returned=true;
            Check(_travelState!.MapEpoch==MapEpoch(returning.OperationId),"real_saved_return_epoch");
            if(isWenshu)
            {
                wenshuWitness!.Capture("afterReturn");
                Check(wenshuWitness.Failure is null&&_adventure.QaVisualAdapter is null,"gs39_return_retires_old_view_adapter_without_replay");
            }
            Check(_combatTestState!.Mana==70&&_combatTestState.Stamina==100&&_combatTestState.EquippedWeaponType==batch.Weapon.EffectiveWeaponType,"return_refill_after_declared_casts_"+weaponLabel+"_retained");InventoryShape("after_return");
            await Click("AdventureMenu");await Click("AdventureReturn");await Until(()=>_selected==0&&!_leaving&&_ui.Page=="characters"&&ButtonsReady("CharacterLogoutButton"),"normal_leave_character");
            await Click("CharacterLogoutButton");await Until(()=>!_logoutPending&&!_authenticated&&_ui.Page=="login"&&_ui.BusinessStatus=="已退出登录","normal_logout_confirmed",30);loggedOut=true;
            Check(!_connection.Connected,"normal_logout_releases_connection");ObserveCombatTestSkillBatchLive();
            Check(explicitActions.Count==batch.OrderedActions.Count&&explicitActions.Select(q=>q.OperationId).Distinct().Count()==batch.OrderedActions.Count&&
                explicitActions.Select(q=>q.Action).SequenceEqual(batch.OrderedActions),"exact_declared_distinct_operations_without_reset_or_potion_use");
            Check(explicitActions.Where(q=>q.Action=="cast-skill").Select(q=>(q.SkillId,q.SkillLevel)).SequenceEqual(batch.Skills.Select(s=>(s.SkillId,s.Level)))&&
                perSkillEvidence.Count==batch.Skills.Count,"exact_declared_cast_order_and_complete_per_skill_evidence");
            Check(_skillBatchLiveObserverError is null,"continuous_controller_observer_no_failure");
            Check(explicitActions.Count+_skillBatchLiveMoveObservations.Count==batch.ExpectedBusinessMutations,"exact_commands_plus_explicit_route_moves_business_mutations");
            await Until(()=>_adventure.ActiveLoads==0,"native_loads_quiescent_before_exit",30);exit=0;
        }
        catch(Exception ex)
        {
            error=ex.GetType().Name+":"+phase;
            // Only fixed identifier-shaped QA codes are exported. File paths,
            // credentials and arbitrary external exception text are never copied.
            errorReason=ex.Message.Length is >0 and <=180&&ex.Message.All(c=>char.IsAsciiLetterOrDigit(c)||c=='_')?ex.Message:"non_identifier_exception_message";
            if(output.Length>0)File.WriteAllText(Path.Combine(output,"first-failure.json"),JsonSerializer.Serialize(new{error,phase,errorReason,checks=checks.Count,selectionObservations,targetSelectionDiagnostics}));
        }
        finally
        {
            ObserveCombatTestSkillBatchLive();_skillBatchLiveObserving=false;_skillBatchLiveCommand=null;AdventureMoveRequestedForQa=previousMoveObserver;
            try
            {
                if(wenshuWitness is not null)
                {
                    try{visualEvidence=wenshuWitness.GetEvidence();}
                    finally
                    {
                        try{wenshuWitness.Detach();}
                        finally{wenshuWitness.QueueFree();await Frames(3);}
                        visualWitnessFreed=!GodotObject.IsInstanceValid(wenshuWitness);
                        if(!visualWitnessFreed)throw new InvalidOperationException("gs39_readonly_witness_not_freed");
                    }
                }
                // Ownership retirement/load cancellation is centralized in the parent cleanup.
                batch.VerifyFrozenInputs();inputsVerifiedAtEnd=true;
                var endingProducer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);finalProducer=endingProducer;
                if(endingProducer!=admittedProducer)throw new InvalidOperationException("batch_runtime_producer_changed");
                FlushInputDiagnostics();
                File.WriteAllText(Path.Combine(output,"target-selection-diagnostics.json"),JsonSerializer.Serialize(targetSelectionDiagnostics,new JsonSerializerOptions{WriteIndented=true}));
                File.WriteAllText(Path.Combine(output,"ground-candidate-diagnostics.json"),JsonSerializer.Serialize(groundDiagnostics,new JsonSerializerOptions{WriteIndented=true}));
                File.WriteAllText(Path.Combine(output,"controller-observations.json"),JsonSerializer.Serialize(new{observationKind="production_pending_before_main_process_and_after_input",fullWireTrace=false,
                    dispatches=_skillBatchLiveDispatchState,moves=_skillBatchLiveMoveObservations,groundMoves,groundObservations,castInputObservations,observerError=_skillBatchLiveObserverError},new JsonSerializerOptions{WriteIndented=true}));
            }
            catch(Exception ex){error??="evidence_write_failed:"+ex.GetType().Name;exit=1;}
            if(output.Length>0)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=exit==0?"PASS":"FAIL",checks=checks.Count,assertions=checks,error,errorReason,phase,producer,
                finalProducer,inputsVerifiedAtEnd,manifestSha256=batch.ManifestSha256,boundInputs=batch.Inputs,
                strategy,declaredSkills=batch.Skills,declaredActions=batch.OrderedActions,declaredRouteSteps=batch.RouteSteps,expectedBusinessMutations=batch.ExpectedBusinessMutations,routeMoveCount=groundMoves.Count,observedBusinessMutations=explicitActions.Count+_skillBatchLiveMoveObservations.Count,perSkillEvidence,
                liveHost=true,syntheticWire=false,oneContinuousClient=true,nativeTown,nativeField,returned,loggedOut,characterId=owner,generation,operations,impacts,inventorySnapshots,visualObservations,visualEvidence,visualWitnessCreated,visualWitnessFreed,selectionObservations,targetSelectionDiagnostics,
                controllerObservationOnly=true,fullWireTrace=false,actualPixels=captures.Count>0,renderedPixelsReviewed=false,captures,inputGestureRows=inputGestures.Count,inputGestureCapacity=SkillBatchGestureLedger.MaximumRecords,
                observerError=_skillBatchLiveObserverError,weaponTransitionEvidence,inventoryMutationAfterGrant=batch.Weapon.Action!="none",equipOperations=explicitActions.Count(q=>q.Action=="equip"),potionUses=0,sourceAdmittedProxyCount=136,runtimeSupportedSkillIds=CombatTestSkillBatchStrategy.RegisteredSkillIds,attemptedSkillCount=batch.Skills.Count,originalActionFxBound=isWenshu,coldReconnectTested=false},new JsonSerializerOptions{WriteIndented=true}));
        }
        return exit;
    }
    // QA lifecycle seam: stop polling/input before retiring the ordinary owner.
    // The parent scene remains alive to await load cancellation and tree release.
    internal Node[] SkillBatchQaOwnedNodes()=>[_adventure,_station,_ui];
    internal (int Adventure,int Station) SkillBatchQaLoads()=>(
        GodotObject.IsInstanceValid(_adventure)?_adventure.ActiveLoads:0,
        GodotObject.IsInstanceValid(_station)?_station.ActiveLoads:0);
    internal bool SkillBatchQaConnected=>_connection.Connected;
    internal void RetireSkillBatchQaOwner()
    {
        _skillBatchLiveObserving=false;_skillBatchLiveCommand=null;
        SetProcess(false);SetProcessInput(false);SetProcessUnhandledInput(false);
        CancelFactionTravelRecovery(true);RetireConnection();
    }
    internal bool PrepareSkillBatchFailureCleanupFixture()
    {
        // The independent failure test uses synthetic DTOs only. It deliberately
        // creates the actual map105/native five-model tree, never a live Host.
        SetProcess(false);SetProcessInput(false);SetProcessUnhandledInput(false);
        AttackInstallState(AttackArrival,true);
        return AdventureGameplayReady&&_adventure.CombatTestActorsReady&&_adventure.QaCombatActorReferences().Length==5&&!_connection.Connected;
    }
}
