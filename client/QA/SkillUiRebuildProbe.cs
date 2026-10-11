using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
namespace Jianxia2.Client.QA;

public partial class SkillUiRebuildProbe : Node
{
    private SkillUiFixture _ui=null!;
    private readonly List<string> _checks=[];
    private int _casts, _worldClicks, _ordinaryIntents;
    private long _sequence;
    private string _output="";
    private readonly List<object> _hudPointerTrace=[];
    private long _hudPointerSequence;
    public override async void _Ready()
    {
        try
        {
            _output=OS.GetEnvironment("COMBAT_TEST_SKILL_UI_OUTPUT");
            if(string.IsNullOrWhiteSpace(_output))throw new InvalidOperationException("output_required");
            Directory.CreateDirectory(_output);
            GetTree().Root.Size=new Vector2I(1440,900); GetTree().Root.ContentScaleSize=new Vector2I(1440,900);
            var layer=new CanvasLayer();AddChild(layer);_ui=new SkillUiFixture();layer.AddChild(_ui);
            _ui.OrdinarySkillsOpenRequested+=()=>_ui.ShowCombatTestSkills();
            _ui.OrdinaryCombatCastRequested+=()=>_ordinaryIntents++;
            _ui.OrdinaryCombatSkillCastRequested+=_=>_ordinaryIntents++;
            _ui.CombatTestSkillCastRequested+=(id,level)=>{Check(id==35&&level==1,"cast_payload_current_selection");_casts++;};
            await Frames(2);
            var ordinary=new OrdinaryCombatState{Enabled=true,Saved=true,PolicyId=OrdinaryCombatContract.Policy,CombatNamespace=OrdinaryCombatContract.Namespace,Learned=[new(35,1,1)]};
            var ordinaryCast=new ActiveSkillState{Enabled=true,Saved=true,CharacterId=7,Generation=1,SkillId=35,SkillLevel=1,Gas=2,MaxGas=2};
            _ui.ObserveOrdinaryCombat(ordinary);_ui.UpdateOrdinaryCombatCastFeedback(ordinaryCast,0,true,true,"ready","",null);
            Check(_ui.OrdinaryCombatCastEnabled&&!FindButton("OrdinaryCombatCast0").Disabled,"positive_control_old_ordinary_gate_enabled_before_takeover");
            var skills=Enumerable.Range(1,1245).Select(i=>new CombatTestSkillView(i,"已学技能"+i,(i-1)%10+1,(i-1)%22+1,1,20,i==35||i==36,i==35||i==36?"":"not_implemented","NEW类型位1",MaximumExecutableLevel:1,WeaponRequirementMask:1)).ToArray();
            skills[34]=skills[34] with {Name="罗汉拳",Faction=1,Route=4,Level=3,MaximumLevel=7,MaximumExecutableLevel=3};
            skills[35]=skills[35] with {Name="迦叶腿",Faction=1,Route=4,MaximumLevel=7};
            var state=new CombatTestSkillBookSnapshot(7,1,1,"synthetic-session-a",true,0,skills);
            Check(_ui.ObserveCombatTestSkills(state),"validated_snapshot_projects_actual_widgets");
            Check(!_ui.OrdinaryCombatCastEnabled,"test_takeover_clears_previously_live_ordinary_gate");
            Check(_ui.SkillUiProbeBook.PageCount==52,"1245_skills_have_52_ui_pages_of_24_distinct_from_26_wire_pages");
            Check(Walk(_ui).OfType<SourcePrefabView>().Count(v=>v.Name=="UnityLegacyMainWindow")==1,"nine_slots_reuse_one_loaded_legacy_main_view");
            await Frames(2); CheckSlots();
            foreach(var size in new[]{new Vector2I(1280,800),new Vector2I(1280,720),new Vector2I(1920,1080),new Vector2I(1024,768),new Vector2I(1440,900)})
            {
                GetTree().Root.Size=size;GetTree().Root.ContentScaleSize=size;await Frames(3);CheckSlots();
                Check(Enumerable.Range(0,9).All(i=>_ui.SkillUiProbeSlot(i).HasMeta("unity_file_id")),"resize_preserves_original_slot_identities_"+size);
            }
            await Click(FindButton("OrdinarySkillsOpen"));Check(_ui.CombatTestSkillsOpen,"original_skill_button_opens_retained_skill_form");
            Check(_ui.SkillUiProbePanel.SourcePath=="Assets/Resources/SkillForm.prefab","original_skill_prefab_identity");
            Check(_ui.SkillUiProbeRowCount==24,"bounded_24_row_widget_pool");
            Check(VerifiedVisualDetail("unadapted").Contains("当前技能原动作/特效尚未绑定"),"unadapted_skill_detail_does_not_claim_original_visuals");
            var seen=new HashSet<int>();
            for(int page=0;page<52;page++)
            {
                Check(_ui.SkillUiProbeBook.Page==page,"page_index_"+page);
                foreach(var skill in _ui.SkillUiProbeBook.PageSkills) Check(seen.Add(skill.SkillId),"unique_page_skill_"+skill.SkillId);
                Check(_ui.SkillUiProbeVisibleRows.Length==(page==51?21:24),"page_row_count_"+page);
                Check(_ui.SkillUiProbeRowCount==24,"page_pool_no_monotonic_node_growth_"+page);
                if(page<51)await Click(FindButton("CombatTestSkillNextPage"));
            }
            Check(seen.Count==1245,"all_server_learned_rows_reachable");
            await Click(FindButton("CombatTestSkillNextPage"));Check(_ui.SkillUiProbeBook.Page==51,"last_page_clamped");
            await Click(FindButton("CombatTestSkillFilterAll"));Check(_ui.SkillUiProbeBook.Page==0,"filter_resets_page");
            await Click(FindButton("CombatTestSkillFilterFaction"));Check(_ui.SkillUiProbeBook.Filtered.All(s=>s.Faction==1),"faction_filter_uses_authoritative_rows");
            await Click(FindButton("CombatTestSkillFilterFaction"));Check(_ui.SkillUiProbeBook.Filtered.All(s=>s.Faction==2),"second_faction_has_no_synthetic_supported_rows");
            await Click(FindButton("CombatTestSkillFilterSupported"));Check(_ui.SkillUiProbeBook.Filtered.Count==0,"empty_filter_is_not_fabricated");
            await Click(FindButton("CombatTestSkillFilterAll"));await Click(FindButton("CombatTestSkillFilterSupported"));
            Check(_ui.SkillUiProbeBook.Filtered.Count==2,"proxy_filter_does_not_claim_all_1245_executable");
            await Click(FindButton("CombatTestLearnedSkill35"));Check(_ui.SkillUiProbeChoice.Visible,"source_choice_opens_from_learned_row");
            string coverage35=VerifiedVisualDetail("gs35");
            Check(coverage35.Contains("仅男1011")&&coverage35.Contains("35/36对白兔10025接原动作/受击特效"),"gs35_detail_names_exact_male_and_rabbit_visual_scope");
            Check(coverage35.Contains("其余四怪仅35动作实测，10001未验")&&!coverage35.Contains("当前技能原动作/特效尚未绑定"),"gs35_detail_preserves_other_model_and_unverified_target_limits");
            Check(Walk(_ui).OfType<Button>().Count(b=>b.Name.ToString().StartsWith("CombatTestSkillLevel")&&b.IsVisibleInTree())==3,"all_three_learned_levels_projected");
            await Click(FindButton("CombatTestChoiceClose"));Check(_ui.CombatTestSkillsOpen&&!_ui.SkillUiProbeChoice.Visible,"choice_close_keeps_parent_skill_window");
            await Click(FindButton("CombatTestLearnedSkill36"));
            string coverage36=VerifiedVisualDetail("gs36");
            Check(coverage36.Contains("仅男1011")&&coverage36.Contains("35/36对白兔10025接原动作/受击特效")&&coverage36.Contains("其余四怪仅35动作实测，10001未验"),"gs36_detail_states_exact_verified_visual_scope");
            await Click(FindButton("CombatTestChoiceClose"));
            var manyLevels=skills.Select(s=>s.SkillId==35?s with {Level=255,MaximumLevel=255,MaximumExecutableLevel=255}:s).ToArray();
            Check(_ui.ObserveCombatTestSkills(state with {Revision=2,Skills=manyLevels}),"255_level_boundary_snapshot");
            await Click(FindButton("CombatTestLearnedSkill35"));_ui.SkillUiProbeLevelScroll.SetOffset(_ui.SkillUiProbeLevelScroll.Maximum);await Frames();
            var lastLevel=FindButton("CombatTestSkillLevel255");
            var lastNumber=SourcePrefabView.ChildComponent<Label>((Control)lastLevel.GetParent(),"$level")!;
            Check(lastNumber.IsVisibleInTree()&&lastNumber.Text=="255"&&lastLevel.GetGlobalRect().Encloses(lastNumber.GetGlobalRect()),"last_level_digits_visible_inside_authored_cell");
            await Click(lastLevel);Check(_ui.SkillUiProbeBook.SelectedLevel==255,"last_learned_level_reachable_without_popup_offscreen");
            await Click(FindButton("CombatTestChoiceClose"));state=state with {Revision=3};Check(_ui.ObserveCombatTestSkills(state),"restore_current_three_level_fixture");
            await Click(FindButton("CombatTestLearnedSkill35"));await Click(FindButton("CombatTestSkillLevel1"));await Click(FindButton("CombatTestBindSlot1"));
            Check(_ui.CombatTestSkillBindings[0]==new CombatTestSkillBinding(35,1),"chosen_level_bound_to_source_slot1");
            await Click(FindButton("CombatTestLearnedSkill35"));await Click(FindButton("CombatTestSkillLevel1"));await Click(FindButton("CombatTestBindSlot9"));
            Check(_ui.CombatTestSkillBindings[8]==new CombatTestSkillBinding(35,1),"duplicate_binding_slot9_retains_shared_skill_identity");
            var oldRow=FindButton("CombatTestLearnedSkill35");var oldRowAction=_ui.SkillUiProbeSavedClick(oldRow);
            var close=_ui.SkillUiProbePanel.At<Godot.Button>("SkillForm/Title/$closeBtn") ?? throw new InvalidOperationException("root_close_source_path_missing");
            Check(close.GetParent().GetMeta("unity_file_id").AsString()=="1931852100543178","root_close_exact_original_file_id_not_hidden_life_subpage");
            var oldCloseCallbacks=close.GetSignalConnectionList(Button.SignalName.Pressed).Select(x=>x["callable"].AsCallable()).ToArray();
            await Click(close);Check(!_ui.ModalOpen,"root_close_returns_to_hud");
            Gate(true,"ready");await Frames(2);
            _ui.ObserveOrdinaryCombat(new Jianxia2.Shared.OrdinaryCombatState{Enabled=true,Saved=true,Learned=[]});
            _ui.UpdateOrdinaryCombatCastFeedback(ordinaryCast,0,true,true,"旧普通状态","旧普通状态",null);
            Check(_ui.SkillUiProbeSlot(0).IsVisibleInTree()&&!_ui.SkillUiProbeRootButton(0).Disabled,"ordinary_projection_cannot_overwrite_test_owned_slots");
            Check(_ui.SkillUiProbeAliases(0).Length==2&&_ui.SkillUiProbeAliases(8).Length==2,"source_root_and_icon_both_registered");
            var root=_ui.SkillUiProbeRootButton(0); var oldHudAction=_ui.SkillUiProbeSavedHudClick(root);
            await Click(root);Check(_casts==1&&_ui.SkillUiProbeBook.Pending,"real_pointer_cast_enters_pending_once");Check(_ordinaryIntents==0,"test_pointer_does_not_emit_stale_ordinary_intent");
            foreach(var alias in _ui.SkillUiProbeAliases(8))alias.EmitSignal(Button.SignalName.Pressed);
            Check(_casts==1,"retained_alias_callbacks_cannot_duplicate_pending_intent");
            Gate(false,"武器要求未满足",resolved:true);Check(!_ui.SkillUiProbeBook.Pending&&_ui.SkillUiProbeRootButton(0).Disabled,"definite_rejection_resolves_pending_but_preserves_weapon_gate");
            Gate(false,"cooldown",remaining:1000,duration:1000);Check(_ui.SkillUiProbeRootButton(0).Disabled,"server_cooldown_disables_slot");
            Gate(true,"ready",resolved:true);await Click(_ui.SkillUiProbeRootButton(8));Check(_casts==2,"slot9_real_pointer_requests_same_bound_skill");
            _ui.SuspendCombatTestSkills();Check(_ui.SkillUiProbeBook.Pending&&_ui.SkillUiProbeRootButton(0).Disabled,"uncertain_disconnect_keeps_intent_latched");
            Check(_ui.ObserveCombatTestSkills(state),"same_owner_recovery_snapshot_accepted");Gate(true,"ready");
            Check(_ui.SkillUiProbeBook.Pending&&_ui.SkillUiProbeRootButton(0).Disabled,"snapshot_and_unresolved_gate_cannot_rearm_uncertain_cast");
            Gate(true,"ready",resolved:true);Check(!_ui.SkillUiProbeBook.Pending&&!_ui.SkillUiProbeRootButton(0).Disabled,"matched_terminal_recovery_rearms_current_intent");
            var iconAlias=_ui.SkillUiProbeIconButton(0);
            Check(!ReferenceEquals(iconAlias,_ui.SkillUiProbeRootButton(0)),"source_icon_is_distinct_from_root_collider");
            await Click(iconAlias);Check(_casts==3&&_ui.SkillUiProbeBook.Pending,"original_icon_alias_real_pointer_has_one_intent");
            Gate(true,"ready",resolved:true);
            await Click(FindButton("OrdinarySkillsOpen")); var replacement=_ui.SkillUiProbePanel;
            oldRowAction();Check(ReferenceEquals(replacement,_ui.SkillUiProbePanel)&&!_ui.SkillUiProbeChoice.Visible,"retired_row_callback_cannot_open_new_choice");
            foreach(var callback in oldCloseCallbacks)callback.Call();
            Check(_ui.CombatTestSkillsOpen&&ReferenceEquals(replacement,_ui.SkillUiProbePanel),"retired_close_callback_cannot_close_new_window");
            Check(_ui.ObserveCombatTestSkills(state with {MovementSession="synthetic-session-b",Revision=4}),"new_session_snapshot_retires_shortcuts");
            Check(_ui.CombatTestSkillBindings.All(b=>b is null),"session_change_requires_authoritative_rebind");
            oldHudAction();Check(_casts==3,"retired_hud_callback_cannot_cast_new_session");
            _ui.CloseModal();_ui.ResetCombatTestSkills();await Frames(2);
            Check(!_ui.CombatTestSkillsAvailable&&_ui.CombatTestSkillBindings.All(b=>b is null),"mode_retirement_clears_book_and_binding_authority");
            Check(!Walk(_ui).Any(n=>n.Name=="CombatTestCompactSkillGroup"),"mode_retirement_removes_only_adapter_group");
            Check(Walk(_ui).OfType<SourcePrefabView>().Count(v=>v.Name=="UnityLegacyMainWindow")==1,"mode_retirement_preserves_shared_ordinary_hud_view");
            var producer=CombatTestRuntimeProducer.Capture(typeof(GameUi).Assembly);
            var sourceEvidence=VerifyActualPdb(producer.Path);
            var result=new{status="PASS",checks=_checks.Count,assertions=_checks,syntheticUiInput=true,realHost=false,rendered=DisplayServer.GetName()!="headless",producer,sourceEvidence};
            File.WriteAllText(Path.Combine(_output,"RESULT.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("SKILL_UI_REBUILD PASS checks="+_checks.Count);GetTree().Quit(0);
        }
        catch(Exception e)
        {
            if(_output.Length>0)File.WriteAllText(Path.Combine(_output,"RESULT.json"),JsonSerializer.Serialize(new{status="FAIL",checks=_checks.Count,assertions=_checks,error=e.ToString()}));
            GD.PushError(e.ToString());GetTree().Quit(1);
        }
    }
    private string VerifiedVisualDetail(string prefix)
    {
        var detail=_ui.SkillUiProbePanel.At<Label>("SkillForm/$Center/$jiBenPage?/$Tips/$infoTable/$SpellDetail")
            ??throw new InvalidOperationException("original_basic_skill_detail_missing");
        Check(GodotObject.IsInstanceValid(detail)&&!detail.IsQueuedForDeletion()&&detail.IsVisibleInTree(),prefix+"_original_basic_skill_detail_is_visible");
        Check(detail.GetParent().GetMeta("unity_file_id").AsString()=="1125240104111538",prefix+"_original_basic_skill_detail_source_identity");
        return detail.Text;
    }
    private object[] VerifyActualPdb(string assemblyPath)
    {
        using var peFile=File.OpenRead(assemblyPath);using var pe=new PEReader(peFile);
        using var pdbFile=File.OpenRead(Path.ChangeExtension(assemblyPath,".pdb"));
        using var provider=MetadataReaderProvider.FromPortablePdbStream(pdbFile);var reader=provider.GetMetadataReader();
        var debug=pe.ReadDebugDirectory().Single(d=>d.Type==DebugDirectoryEntryType.CodeView);
        var cv=pe.ReadCodeViewDebugDirectoryData(debug);var id=reader.DebugMetadataHeader!.Id.ToArray();
        Check(id.Length==20&&new Guid(id[..16])==cv.Guid&&BitConverter.ToUInt32(id,16)==debug.Stamp&&cv.Age==1,"actual_dll_codeview_matches_portable_pdb");
        var result=new List<object>();
        foreach(string name in new[]{"GameUi.CombatTestSkills.cs","GameUi.CombatTestSkillHud.cs","GameUi.OrdinaryCombat.cs"})
        {
            string path=ProjectSettings.GlobalizePath("res://UI/"+name);
            // A verified binary may run from an identical copied resource tree.
            // Keep one exact project-relative document identity and compare its
            // compiler-embedded digest against the current source bytes below.
            string relative="client/UI/"+name;
            var d=reader.Documents.Select(h=>reader.GetDocument(h)).Single(d=>
            {
                string compiled=reader.GetString(d.Name).Replace('\\','/');
                return compiled==relative||compiled.EndsWith("/"+relative,StringComparison.Ordinal);
            });
            Check(reader.GetGuid(d.HashAlgorithm)==new Guid("8829d00f-11b8-4213-878b-770e8597ac16"),"pdb_sha256_"+name);
            byte[] digest=SHA256.HashData(File.ReadAllBytes(path));Check(digest.SequenceEqual(reader.GetBlobBytes(d.Hash)),"pdb_direct_production_source_"+name);
            result.Add(new{path="client/UI/"+name,sha256=Convert.ToHexString(digest).ToLowerInvariant()});
        }
        return result.ToArray();
    }
    private void Gate(bool enabled,string reason,bool resolved=false,long remaining=0,long duration=0)
    {Check(_ui.UpdateCombatTestSkillGates(_ui.SkillUiProbeBook.Snapshot!.Revision,++_sequence,[new(35,enabled,reason,remaining,duration)],resolved),"gate_sample_"+_sequence);}
    private void CheckSlots()
    {
        var screen=GetViewport().GetScreenTransform()*GetViewport().GetVisibleRect();
        var rects=Enumerable.Range(0,9).Select(i=>GetViewport().GetScreenTransform()*(_ui.SkillUiProbeRootButton(i).GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,_ui.SkillUiProbeRootButton(i).Size))).ToArray();
        for(int i=0;i<9;i++)
        {
            var slot=_ui.SkillUiProbeSlot(i);var button=_ui.SkillUiProbeRootButton(i);
            Check(slot.IsVisibleInTree()&&screen.Grow(-8).Encloses(rects[i]),"original_slot_in_safe_viewport_"+(i+1));
            Check(button.Disabled,"unbound_slot_disabled_"+(i+1));
            Check(rects[i].Size.X>=40&&rects[i].Size.Y>=40,"original_slot_minimum_hit_area_"+(i+1));
            if(i>0)Check(rects[i-1].End.X<=rects[i].Position.X+.1f&&Math.Abs(rects[i-1].GetCenter().Y-rects[i].GetCenter().Y)<=2,"compact_single_row_order_"+(i+1));
        }
        Rect2 bounds=rects.Aggregate((a,b)=>a.Merge(b));
        Check(bounds.Size.Y<=128&&bounds.Position.Y>=screen.Position.Y+screen.Size.Y*.60f,"compact_toolbar_protects_gameplay_area");
    }
    private Button FindButton(string name)=>Walk(_ui).OfType<Button>().Single(b=>b.Name==name&&b.IsVisibleInTree()&&!b.IsQueuedForDeletion());
    private static IEnumerable<Node> Walk(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Walk(c))yield return d;}
    private void Check(bool value,string label){if(!value)throw new InvalidOperationException("assert:"+label);_checks.Add(label);GD.Print("CHECK "+label);}
    private async Task Frames(int count=1){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {
        await Frames(2);string name=button.Name.ToString();Check(button.IsVisibleInTree()&&!button.Disabled,"pointer_target_ready_"+name);
        int slotIndex=_ui.SkillUiProbeContainingSlot(button);
        bool rootSlot=_ui.SkillUiProbeIsRootButton(button);
        Vector2 point=button.GetGlobalTransformWithCanvas()*(button.Size/2);
        var aliases=slotIndex>=0?_ui.SkillUiProbeAliases(slotIndex):[];
        static bool Contains(Button target,Vector2 canvasPoint) => new Rect2(Vector2.Zero,target.Size).HasPoint(target.GetGlobalTransformWithCanvas().AffineInverse()*canvasPoint);
        if(rootSlot)
        {
            Check(slotIndex>=0&&ReferenceEquals(button,_ui.SkillUiProbeRootButton(slotIndex)),"root_pointer_structural_source_identity_"+name);
            // Slot 1 (also 2/5) has a 110px root and a 100px icon. A 10% X
            // point is still inside the icon. Select an original root-only edge
            // by transformed geometry, never by the generated Name/Alias suffix.
            var candidates=new[]{new Vector2(.5f,.02f),new Vector2(.5f,.98f),new Vector2(.02f,.5f),new Vector2(.98f,.5f)}
                .Select(fraction=>button.GetGlobalTransformWithCanvas()*(button.Size*fraction));
            var outside=candidates.Where(candidate=>Contains(button,candidate)&&aliases.Where(alias=>!ReferenceEquals(alias,button)).All(alias=>!Contains(alias,candidate))).ToArray();
            Check(outside.Length>0,"root_has_original_collider_exclusive_edge_"+name);point=outside[0];
            Check(aliases.Where(alias=>!ReferenceEquals(alias,button)).All(alias=>!Contains(alias,point)),"root_pointer_uses_authored_outer_ring_"+name);
        }
        Check(GetViewport().GetVisibleRect().HasPoint(point),"pointer_in_viewport_"+name);
        int pressed=0;void Observed()=>pressed++;button.Pressed+=Observed;int before=_worldClicks;
        var observers=new List<(Button Button,Action Down,Action Up,Action Pressed,Control.GuiInputEventHandler Input)>();
        void Trace(string eventName,Button? receiver=null)
        {
            if(slotIndex<0)return;
            _hudPointerTrace.Add(new{sequence=++_hudPointerSequence,eventName,ticks=Time.GetTicksMsec(),slot=slotIndex+1,
                requestedRoot=rootSlot,requestedName=name,receiverName=receiver?.Name.ToString(),receiverPath=receiver?.GetPath().ToString(),
                receiverRole=receiver is null?"none":_ui.SkillUiProbeIsRootButton(receiver)?"root":"icon",receiverId=receiver?.GetInstanceId(),
                sourceOwnerId=receiver?.GetParent().GetMeta("unity_file_id").AsString(),casts=_casts,pending=_ui.SkillUiProbeBook.Pending,
                point=new{x=point.X,y=point.Y}});
            File.WriteAllText(Path.Combine(_output,"HUD_POINTER_EVENTS.json"),JsonSerializer.Serialize(_hudPointerTrace,new JsonSerializerOptions{WriteIndented=true}));
        }
        void CastObserved(int _,int __)=>Trace("cast-intent");
        if(slotIndex>=0)
        {
            foreach(var alias in aliases)
            {
                _hudPointerTrace.Add(new{sequence=++_hudPointerSequence,eventName="collider-before",slot=slotIndex+1,
                    role=_ui.SkillUiProbeIsRootButton(alias)?"root":"icon",name=alias.Name.ToString(),path=alias.GetPath().ToString(),
                    sourceOwnerId=alias.GetParent().GetMeta("unity_file_id").AsString(),instanceId=alias.GetInstanceId(),
                    localRect=new{x=alias.Position.X,y=alias.Position.Y,width=alias.Size.X,height=alias.Size.Y},zIndex=alias.ZIndex,
                    pointInside=Contains(alias,point),disabled=alias.Disabled,visible=alias.IsVisibleInTree()});
                Action down=()=>Trace("button-down",alias),up=()=>Trace("button-up",alias),hit=()=>Trace("pressed",alias);
                Control.GuiInputEventHandler input=e=>{if(e is InputEventMouseButton mouse)Trace(mouse.Pressed?"gui-down":"gui-up",alias);};
                alias.ButtonDown+=down;alias.ButtonUp+=up;alias.Pressed+=hit;alias.GuiInput+=input;
                observers.Add((alias,down,up,hit,input));
            }
            _ui.CombatTestSkillCastRequested+=CastObserved;
        }
        try
        {
            Trace("before-pointer");
            GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);
            GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=point,GlobalPosition=point},true);Trace("after-down-sync");await Frames();
            GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=point,GlobalPosition=point},true);Trace("after-up-sync");await Frames();
            Trace("after-release-frame");
        }
        finally
        {
            _ui.CombatTestSkillCastRequested-=CastObserved;
            foreach(var observer in observers)if(GodotObject.IsInstanceValid(observer.Button))
            {observer.Button.ButtonDown-=observer.Down;observer.Button.ButtonUp-=observer.Up;observer.Button.Pressed-=observer.Pressed;observer.Button.GuiInput-=observer.Input;}
            if(GodotObject.IsInstanceValid(button))button.Pressed-=Observed;
        }
        Check(pressed==1,"real_pointer_pressed_once_"+name);Check(_worldClicks==before,"ui_pointer_handled_"+name);
    }
    public override void _UnhandledInput(InputEvent e){if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.Left})_worldClicks++;}
}
