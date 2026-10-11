using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using System.Text.Json;
using System.Security.Cryptography;
namespace Jianxia2.Client.QA;

// Real retained UI and physical pointer input with SYNTHETIC model/gates.
// No controller/network/Host, weapon authority, combat damage or pixel claim.
public partial class CombatUiFeedbackProbe : Node
{
    private SkillUiFixture _ui=null!;
    private CanvasLayer _layer=null!;
    private readonly List<string> _checks=[];
    private readonly List<object> _geometry=[];
    private readonly List<object> _panelGeometryDiagnostics=[];
    private readonly List<object> _captures=[];
    private bool _captureRequested;
    private int _casts, _worldDown, _physicalDown;
    private long _gateSequence;
    private string _output="", _phase="prepare";
    private const string WeaponReason="需要单刀；当前长剑。请在背包换装单刀。";
    public override async void _Ready()
    {
        Exception? failure=null;
        CombatTestRuntimeProducer.Evidence? producer=null;
        try
        {
            _output=OS.GetEnvironment("COMBAT_UI_FEEDBACK_OUTPUT");
            if(string.IsNullOrWhiteSpace(_output))throw new InvalidOperationException("output_required");
            Directory.CreateDirectory(_output);
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            _captureRequested=OS.GetEnvironment("COMBAT_UI_FEEDBACK_CAPTURE")=="1";
            if(_captureRequested&&DisplayServer.GetName()=="headless")throw new InvalidOperationException("rendered_capture_requires_non_headless_display");
            GetTree().Root.Size=new(1280,800);GetTree().Root.ContentScaleSize=new(1280,800);
            _layer=new CanvasLayer();AddChild(_layer);_ui=new SkillUiFixture();_layer.AddChild(_ui);
            _ui.OrdinarySkillsOpenRequested+=()=>_ui.ShowCombatTestSkills();
            _ui.CombatTestSkillCastRequested+=(id,level)=>{Check(id==24&&level==1,"current_gs24_level1_only");_casts++;};
            await Frames(3);
            var skills=new CombatTestSkillView[]{new(24,"斩魔刀法",1,2,1,5,true,"","单刀",MaximumExecutableLevel:1,WeaponRequirementMask:8),
                new(35,"罗汉拳",1,4,1,7,true,"","拳套",MaximumExecutableLevel:1,WeaponRequirementMask:1)}
                .Concat(Enumerable.Range(0,8).Select(i=>new CombatTestSkillView(5001+i,"合成目录项"+i,10,1,1,1,false,"synthetic_unimplemented","不限"))).ToArray();
            var snapshot=new CombatTestSkillBookSnapshot(7,1,1,"feedback-synthetic-session-a",true,0,skills);
            Check(_ui.ObserveCombatTestSkills(snapshot),"synthetic_saved_model_to_real_ui");
            Gate(false,WeaponReason);
            foreach(var size in new[]{new Vector2I(1280,800),new Vector2I(1280,720),new Vector2I(1024,768),new Vector2I(1920,1080)})
            {
                GetTree().Root.Size=size;GetTree().Root.ContentScaleSize=size;await Frames(3);CheckToolbar(size);
            }
            foreach(var content in new[]{new Vector2I(1440,900),new Vector2I(1024,640)})
            {
                GetTree().Root.Size=new(1280,800);GetTree().Root.ContentScaleSize=content;await Frames(3);CheckToolbar(new(1280,800));
            }
            // Exact user-window ratio: 1280x800 physical, 1440x900 canvas.
            GetTree().Root.Size=new(1280,800);GetTree().Root.ContentScaleSize=new(1440,900);await Frames(3);
            await Capture("01-original-hud-unbound");
            _phase="first_time_skill_binding";int bindStart=_physicalDown;
            await ClickButtons("OrdinarySkillsOpen");Check(_ui.CombatTestSkillsOpen,"original_skill_button_opens_modal");
            Check(_ui.SkillUiProbePanel.SourcePath=="Assets/Resources/SkillForm.prefab","real_original_skill_panel_identity");
            Check(!Walk(_ui).OfType<Control>().Single(c=>c.Name=="CombatTestCompactSkillGroup").IsVisibleInTree(),"modal_hides_toolbar_instead_of_covering_it");
            CheckGeometryReceiverClassification();
            CheckModalGeometry("skill_list");
            await CheckOriginalScroll();
            await AssertModalShield();
            await ClickButtons("CombatTestLearnedSkill24");
            CheckModalGeometry("selected_skill_and_choice");
            Check(VisibleLabels(_ui.SkillUiProbePanel).Any(l=>l.Text.Contains("斩魔刀法")),"selected_skill_name_visible");
            await Capture("02-original-gs24-selection");
            if(_ui.SkillUiProbeChoice.Visible)
            {
                var level=Buttons("CombatTestSkillLevel1");
                if(level.Length>0)await ClickControls(level,"learned_level_one");
                await ClickButtons("CombatTestBindSlot1");
            }
            Check(_ui.CombatTestSkillBindings[0]==new CombatTestSkillBinding(24,1),"original_pointer_bound_gs24_to_slot1");
            if(_ui.ModalOpen)
            {
                var close=_ui.SkillUiProbePanel.At<Button>("SkillForm/Title/$closeBtn")??throw new InvalidOperationException("original_close_missing");
                Check(close.GetParent().GetMeta("unity_file_id").AsString()=="1931852100543178","original_close_identity");
                await ClickControls([close],"original_close");
            }
            Check(!_ui.ModalOpen,"binding_flow_returns_to_unobscured_hud");
            Check(_physicalDown-bindStart<=6,"first_time_binding_requires_at_most_six_presses_including_modal_shield");
            await Frames(3);CheckToolbar(new(1280,800));
            var slot=_ui.SkillUiProbeSlot(0);var icon=SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon");
            Check(icon is not null&&icon.IsVisibleInTree()&&icon.Texture is not null||VisibleLabels(slot).Any(l=>l.Text.Contains("斩魔刀法")),"bound_skill_has_original_icon_or_readable_name_not_only_gs_number");
            _phase="wrong_weapon_visible_explanation";Gate(false,WeaponReason);await Frames(2);
            var explainer=Walk(slot).OfType<Control>().Single(c=>c.Name=="CombatTestSkillExplain1");
            Check(explainer is not Button&&_ui.SkillUiProbeRootButton(0).Disabled,"explanation_preserves_disabled_cast_sender");
            int castsBefore=_casts;await ClickControls([explainer],"wrong_weapon_explanation");
            Check(_casts==castsBefore&&!_ui.SkillUiProbeBook.Pending,"wrong_weapon_emits_zero_cast_and_no_pending");
            var notice=VisibleLabels(_ui).SingleOrDefault(l=>l.Name=="AdventureTransientNoticeText"&&l.Text.Contains(WeaponReason));
            Check(notice is not null,"wrong_weapon_original_notice_actually_visible");
            CheckLabel(notice!,"wrong_weapon_notice");
            var feedback=VisibleLabels(_ui).SingleOrDefault(l=>l.Name=="CombatTestSkillHudFeedback"&&l.Text.Contains("单刀")&&l.Text.Contains("长剑"));
            Check(feedback is not null,"wrong_weapon_current_and_required_labels_visible");CheckLabel(feedback!,"wrong_weapon_feedback");
            Check(!feedback!.Text.Contains("GS类别")&&!feedback!.Text.Contains("类别3"),"weapon_feedback_is_actionable_chinese");
            await Capture("03-original-wrong-weapon-notice");
            _phase="ready_one_cast";Gate(true,"");await Frames(2);
            if(_captureRequested)
            {
                long until=(long)Time.GetTicksMsec()+9500;
                while(notice!.IsVisibleInTree()&&(long)Time.GetTicksMsec()<until)await Frames();
                Check(!notice.IsVisibleInTree(),"old_error_notice_expires_normally_before_ready_capture");
            }
            await Capture("04-original-bound-ready-hud");
            Check(!explainer.IsVisibleInTree(),"ready_hides_explanation_receiver");
            var currentAction=_ui.SkillUiProbeSavedHudClick(_ui.SkillUiProbeRootButton(0));
            await ClickControls(_ui.SkillUiProbeAliases(0),"ready_original_hud");
            Check(_casts==castsBefore+1&&_ui.SkillUiProbeBook.Pending,"ready_original_pointer_sends_one_intent");
            Check(_ui.SkillUiProbeAliases(0).All(b=>b.Disabled)&&!explainer.IsVisibleInTree(),"pending_disables_sender_and_explanation");
            int pendingWorld=_worldDown;await PressPoint(CanvasRect(_ui.SkillUiProbeRootButton(0)).GetCenter());
            Check(_casts==castsBefore+1&&_worldDown==pendingWorld,"pending_second_physical_press_never_resends_or_navigates");
            Gate(true,"",true);await ClickButtons("OrdinarySkillsOpen");
            int beforeModalCast=_casts;await AssertModalShield();Check(_casts==beforeModalCast,"modal_shield_never_casts");
            _phase="retirement";
            Check(_ui.ObserveCombatTestSkills(snapshot with{MovementSession="feedback-synthetic-session-b",Revision=2}),"new_session_retires_old_shortcut");
            currentAction();Check(_casts==beforeModalCast&&_ui.CombatTestSkillBindings.All(b=>b is null),"retired_callback_cannot_cast_or_rebind");
        }
        catch(Exception e)
        {
            failure=e;
            if(_output.Length>0)File.WriteAllText(Path.Combine(_output,"FIRST_FAILURE.json"),JsonSerializer.Serialize(new{phase=_phase,type=e.GetType().Name,message=e.Message}));
        }
        finally
        {
            try
            {
                if(_ui is not null&&GodotObject.IsInstanceValid(_ui)){_ui.ResetCombatTestSkills();_ui.QueueFree();}
                await Frames(3);
                if(_layer is not null&&GodotObject.IsInstanceValid(_layer))_layer.QueueFree();
                await Frames(2);
            }
            catch(Exception e){failure??=e;}
        }
        var result=new{status=failure is null?"PASS":"FAIL",checks=_checks.Count,assertions=_checks,phase=_phase,error=failure?.Message,producer,
            syntheticModel=true,syntheticGate=true,realRetainedControls=true,physicalDownCount=_physicalDown,castIntentCount=_casts,
            realHost=false,authenticatedWorldReady=false,worldSceneLoaded=false,renderedPixelsReviewed=false,captureRequested=_captureRequested,captures=_captures,geometry=_geometry,panelGeometryDiagnostics=_panelGeometryDiagnostics};
        if(_output.Length>0)File.WriteAllText(Path.Combine(_output,"RESULT.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
        if(failure is not null)GD.PushError("COMBAT_UI_FEEDBACK "+failure.GetType().Name+":"+failure.Message);
        GD.Print("COMBAT_UI_FEEDBACK "+(failure is null?"PASS":"FAIL")+" checks="+_checks.Count);GetTree().Quit(failure is null?0:1);
    }
    private async Task Capture(string name)
    {
        if(!_captureRequested)return;
        await Frames(2);await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        using var pixels=GetViewport().GetTexture().GetImage();
        Check(pixels.GetWidth()>0&&pixels.GetHeight()>0,"actual_framebuffer_nonempty_"+name);
        string file=name+".png",path=Path.Combine(_output,file);
        Check(pixels.SavePng(path)==Error.Ok,"original_size_capture_saved_"+name);
        var transform=GetViewport().GetScreenTransform();var visible=GetViewport().GetVisibleRect();
        _captures.Add(new{file,width=pixels.GetWidth(),height=pixels.GetHeight(),windowWidth=GetTree().Root.Size.X,windowHeight=GetTree().Root.Size.Y,
            contentWidth=GetTree().Root.ContentScaleSize.X,contentHeight=GetTree().Root.ContentScaleSize.Y,
            screenTransform=new{x0=transform.X.X,x1=transform.X.Y,y0=transform.Y.X,y1=transform.Y.Y,ox=transform.Origin.X,oy=transform.Origin.Y},
            visibleRect=new{x=visible.Position.X,y=visible.Position.Y,width=visible.Size.X,height=visible.Size.Y},
            sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant(),resized=false,syntheticModel=true,worldSceneLoaded=false,pixelsReviewed=false});
    }
    private void Gate(bool canCast,string reason,bool resolved=false)
    {
        Check(_ui.UpdateCombatTestSkillGates(_ui.SkillUiProbeBook.Snapshot!.Revision,++_gateSequence,[new(24,canCast,reason)],resolved),"gate_observed_"+_gateSequence);
    }
    private void CheckToolbar(Vector2I size)
    {
        var screen=GetViewport().GetScreenTransform()*GetViewport().GetVisibleRect();var roots=Enumerable.Range(0,9).Select(_ui.SkillUiProbeRootButton).ToArray();var rects=roots.Select(ScreenRect).ToArray();
        _geometry.Add(new{width=size.X,height=size.Y,contentWidth=GetTree().Root.ContentScaleSize.X,contentHeight=GetTree().Root.ContentScaleSize.Y,coordinateSpace="screen",slots=rects.Select(r=>new{x=r.Position.X,y=r.Position.Y,width=r.Size.X,height=r.Size.Y}).ToArray()});
        Check(roots.Distinct().Count()==9,"nine_distinct_original_root_receivers_"+size);
        for(int i=0;i<9;i++)
        {
            Check(roots[i].IsVisibleInTree()&&screen.Grow(-8).Encloses(rects[i]),"slot_safearea_"+size+"_"+i);
            Check(rects[i].Size.X>=40&&rects[i].Size.Y>=40,"slot_hit_area_"+size+"_"+i);
            if(i>0)Check(rects[i-1].End.X<=rects[i].Position.X+.1f&&Math.Abs(rects[i-1].GetCenter().Y-rects[i].GetCenter().Y)<=2,"slot_single_row_order_"+size+"_"+i);
        }
        var bounds=rects.Aggregate((a,b)=>a.Merge(b));Check(bounds.Size.Y<=128&&bounds.Position.Y>=screen.Position.Y+screen.Size.Y*.60f,"compact_bottom_band_"+size);
        var artRects=Enumerable.Range(0,9).Select(i=>Walk(_ui.SkillUiProbeSlot(i)).OfType<SourcePrefabImage>()
            .Where(g=>g.IsVisibleInTree()&&g.Texture is not null&&g.Tint.A>.1f&&g.Size.X>0&&g.Size.Y>0).Select(ScreenRect).ToArray()).ToArray();
        Check(artRects.All(a=>a.Length>0),"all_nine_original_frames_have_visible_art_"+size);
        var artBounds=artRects.Select(a=>a.Aggregate((x,y)=>x.Merge(y))).ToArray();
        Check(artBounds.All(r=>screen.Grow(-4).Encloses(r)),"original_frame_art_safearea_"+size);
        for(int i=1;i<9;i++)Check(!artBounds[i-1].Intersects(artBounds[i]),"original_frame_art_not_overlapping_"+size+"_"+i);
        var notice=Walk(_ui).OfType<Control>().Single(c=>c.Name=="HudNoticeSourceBackground");
        Check(!bounds.Intersects(ScreenRect(notice)),"toolbar_does_not_cover_notice_"+size);
        foreach(var button in Buttons("StarterOpenInventory").Concat(Buttons("OrdinarySkillsOpen")))
            Check(!bounds.Intersects(ScreenRect(button)),"toolbar_does_not_cover_original_menu_"+size+"_"+button.Name);

    }
    private async Task CheckOriginalScroll()
    {
        var track=Walk(_ui.SkillUiProbePanel).OfType<Control>().Single(c=>c.Name=="CombatTestSkillScrollTrack"&&c.IsVisibleInTree());
        var scroll=_ui.SkillUiProbeScroll;
        Check(scroll.Maximum>0,"real_skill_list_requires_scroll_for_ten_synthetic_rows");
        int world=_worldDown;float before=scroll.Offset;var point=CanvasRect(track).GetCenter();
        GetViewport().GuiReleaseFocus();using(var move=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(move,true);
        await Frames();Check(ReferenceEquals(GetViewport().GuiGetHoveredControl(),track),"one_current_scroll_track_is_actual_pointer_receiver");
        foreach(var direction in new[]{MouseButton.WheelDown,MouseButton.WheelUp})
        {
            using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=direction,Pressed=true})GetViewport().PushInput(down,true);
            using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=direction,Pressed=false})GetViewport().PushInput(up,true);
            await Frames(2);
            if(direction==MouseButton.WheelDown)Check(scroll.Offset>before,"real_wheel_moves_original_skill_list");
        }
        Check(Math.Abs(scroll.Offset-before)<.1f&&_worldDown==world,"real_wheel_restores_first_row_without_world_leak");
    }
    private static readonly string[] GeometryButtonStates=["normal","hover","pressed","disabled","focus","hover_pressed"];
    private static bool IsInertTransparentReceiver(Control control)=>control is SourceDepthButton button&&button.Disabled&&
        button.MouseFilter==Control.MouseFilterEnum.Ignore&&button.FocusMode==Control.FocusModeEnum.None&&
        button.Text.Length==0&&button.Icon is null&&GeometryButtonStates.All(state=>button.GetThemeStylebox(state) is StyleBoxEmpty);
    private void CheckGeometryReceiverClassification()
    {
        var original=Walk(_ui.SkillUiProbePanel).OfType<Control>().Single(c=>c.HasMeta("unity_file_id")&&c.GetMeta("unity_file_id").AsString()=="1799091046308200")
            .GetChildren().OfType<SourceDepthButton>().Single();
        Check(IsInertTransparentReceiver(original),"original_disabled_empty_close_receiver_is_not_visible_content");
        static void Prepare(Button button)
        {
            button.Disabled=true;button.MouseFilter=Control.MouseFilterEnum.Ignore;button.FocusMode=Control.FocusModeEnum.None;button.Text="";button.Icon=null;
            foreach(var state in GeometryButtonStates){using var style=new StyleBoxEmpty();button.AddThemeStyleboxOverride(state,style);}
        }
        var probe=new SourceDepthButton();var ordinary=new Button();
        try
        {
            Prepare(probe);Prepare(ordinary);
            Check(IsInertTransparentReceiver(probe),"geometry_predicate_inert_source_receiver_only");
            Check(!IsInertTransparentReceiver(ordinary),"geometry_predicate_does_not_exclude_arbitrary_button");
            probe.Disabled=false;Check(!IsInertTransparentReceiver(probe),"geometry_predicate_keeps_enabled_sender");probe.Disabled=true;
            probe.MouseFilter=Control.MouseFilterEnum.Stop;Check(!IsInertTransparentReceiver(probe),"geometry_predicate_keeps_pointer_receiver");probe.MouseFilter=Control.MouseFilterEnum.Ignore;
            probe.FocusMode=Control.FocusModeEnum.All;Check(!IsInertTransparentReceiver(probe),"geometry_predicate_keeps_focusable_receiver");probe.FocusMode=Control.FocusModeEnum.None;
            probe.Text="visible text";Check(!IsInertTransparentReceiver(probe),"geometry_predicate_keeps_button_text");probe.Text="";
            using(var icon=new GradientTexture2D()){probe.Icon=icon;Check(!IsInertTransparentReceiver(probe),"geometry_predicate_keeps_button_icon");probe.Icon=null;}
            foreach(var state in GeometryButtonStates)
            {
                using(var visibleStyle=new StyleBoxFlat()){probe.AddThemeStyleboxOverride(state,visibleStyle);Check(!IsInertTransparentReceiver(probe),"geometry_predicate_keeps_visible_style_"+state);}
                using var empty=new StyleBoxEmpty();probe.AddThemeStyleboxOverride(state,empty);
            }
        }
        finally{probe.Free();ordinary.Free();}
    }
    private void CheckModalGeometry(string label)
    {
        var screen=GetViewport().GetVisibleRect();var rects=new List<Rect2>();
        var viewportToScreen=GetViewport().GetScreenTransform();
        var diagnostics=new List<(bool Offending,bool Excluded,object Row)>();int clippedOut=0;
        static object Rect(Rect2 r)=>new{x=r.Position.X,y=r.Position.Y,width=r.Size.X,height=r.Size.Y};
        static string Limited(string value,int cap)=>value.Length<=cap?value:value[..cap];
        foreach(var c in Walk(_ui.SkillUiProbePanel).OfType<Control>())
        {
            if(!c.IsVisibleInTree()||c.Size.X<=0||c.Size.Y<=0||c is not (Label or RichTextLabel or SourcePrefabImage or Button))continue;
            if(c is Label text&&text.Text.Length==0||c is SourcePrefabImage image&&image.Texture is null)continue;
            var original=CanvasRect(c);var effective=original;var clips=new List<object>();
            for(Node? n=c.GetParent();n is Control parent;n=n.GetParent())
                if(parent.ClipContents)
                {
                    var clip=CanvasRect(parent);effective=effective.Intersection(clip);
                    if(clips.Count<16)clips.Add(new{path=Limited(_ui.GetPathTo(parent).ToString(),512),rect=Rect(clip)});
                }
            bool hasArea=effective.Size.X>0&&effective.Size.Y>0;
            bool inside=!hasArea||screen.Grow(-4).Encloses(effective);
            bool excluded=IsInertTransparentReceiver(c);
            float alpha=1;for(Node? n=c;n is not null;n=n.GetParent())if(n is CanvasItem item)alpha*=item.Modulate.A*item.SelfModulate.A;
            Control? owner=c;while(owner is not null&&!owner.HasMeta("unity_name"))owner=owner.GetParent() as Control;
            diagnostics.Add((hasArea&&!inside&&!excluded,excluded,new{
                path=Limited(_ui.SkillUiProbePanel.GetPathTo(c).ToString(),512),name=Limited(c.Name.ToString(),128),type=c.GetType().Name,
                sourceName=owner is not null?Limited(owner.GetMeta("unity_name").AsString(),128):null,
                sourceId=owner is not null&&owner.HasMeta("unity_file_id")?owner.GetMeta("unity_file_id").AsString():null,
                canvasRect=Rect(original),clippedCanvasRect=Rect(effective),screenRect=Rect(viewportToScreen*original),clippedScreenRect=Rect(viewportToScreen*effective),
                hasArea,insideExistingSafeArea=inside,excludedFromContentBounds=excluded,exclusionReason=excluded?"inert_disabled_source_receiver_no_text_icon_or_style":null,alpha,imageTintAlpha=c is SourcePrefabImage graphic?(float?)graphic.Tint.A:null,
                disabled=c is Button button?(bool?)button.Disabled:null,mouseFilter=c.MouseFilter.ToString(),clips,
                textHead=c is Label textLabel?Limited(textLabel.Text,160):c is RichTextLabel rich?Limited(rich.Text,160):null
            }));
            if(!hasArea){clippedOut++;continue;}
            // Exclude only this inert empty collider; Walk still checks every child graphic/text.
            if(excluded)continue;
            rects.Add(effective);
        }
        // Save bounded quantitative evidence before the unchanged assertion.
        // Offending nodes have priority; no test gate uses alpha or this sample.
        if(_panelGeometryDiagnostics.Count<4)
            _panelGeometryDiagnostics.Add(new{panel=label,coordinateSpace="canvas_with_explicit_screen_projection",canvasViewport=Rect(screen),
                physicalViewport=Rect(viewportToScreen*screen),windowWidth=GetTree().Root.Size.X,windowHeight=GetTree().Root.Size.Y,
                contentWidth=GetTree().Root.ContentScaleSize.X,contentHeight=GetTree().Root.ContentScaleSize.Y,
                screenTransform=new{x0=viewportToScreen.X.X,x1=viewportToScreen.X.Y,y0=viewportToScreen.Y.X,y1=viewportToScreen.Y.Y,ox=viewportToScreen.Origin.X,oy=viewportToScreen.Origin.Y},
                candidateNodes=diagnostics.Count,clippedOutNodes=clippedOut,offendingNodes=diagnostics.Count(x=>x.Offending),excludedInertReceiverNodes=diagnostics.Count(x=>x.Excluded),
                sampleLimit=128,sampleTruncated=diagnostics.Count>128,nodes=diagnostics.OrderByDescending(x=>x.Offending).ThenByDescending(x=>x.Excluded).Take(128).Select(x=>x.Row).ToArray()});
        Check(rects.Count>0&&rects.All(r=>screen.Grow(-4).Encloses(r)),label+"_visible_authored_content_in_safearea");
        var bounds=rects.Aggregate((a,b)=>a.Merge(b));
        _geometry.Add(new{panel=label,x=bounds.Position.X,y=bounds.Position.Y,width=bounds.Size.X,height=bounds.Size.Y});
    }
    private async Task AssertModalShield()
    {
        Check(_ui.ModalOpen,"modal_shield_precondition");int casts=_casts,world=_worldDown;
        var screen=GetViewport().GetVisibleRect();await PressPoint(new(screen.Position.X+screen.Size.X*.5f,screen.End.Y-30));
        Check(_worldDown==world&&_casts==casts,"modal_overlay_consumes_pointer_without_world_or_cast");
    }
    private void CheckLabel(Label label,string key)
    {
        var rect=CanvasRect(label);Check(label.IsVisibleInTree()&&rect.Size.X>0&&rect.Size.Y>0&&GetViewport().GetVisibleRect().Grow(-4).Encloses(rect),key+"_nonzero_safe_rect");
        float alpha=1;for(Node? n=label;n is not null;n=n.GetParent())if(n is CanvasItem c)alpha*=c.Modulate.A*c.SelfModulate.A;
        Check(alpha>.1f&&label.Text.Length>0,key+"_nontransparent_text");
        float physicalFont=label.GetThemeFontSize("font_size")*(GetViewport().GetScreenTransform()*label.GetGlobalTransformWithCanvas()).Y.Length();
        Check(physicalFont>=12,key+"_physical_font_at_least_twelve_pixels");
        for(Node? n=label.GetParent();n is Control c;n=n.GetParent())if(c.ClipContents)Check(CanvasRect(c).Encloses(rect),key+"_inside_parent_clip");
    }
    private Button[] Buttons(string name)=>Walk(_ui).OfType<Button>().Where(b=>b.Name.ToString().StartsWith(name,StringComparison.Ordinal)&&b.IsVisibleInTree()&&!b.IsQueuedForDeletion()&&!b.Disabled).ToArray();
    private Task ClickButtons(string name)=>ClickControls(Buttons(name),name);
    private async Task ClickControls(IEnumerable<Control> candidates,string label)
    {
        var controls=candidates.ToArray();long deadline=(long)Time.GetTicksMsec()+8000;
        while((long)Time.GetTicksMsec()<deadline)
        {
            foreach(var c in controls)
            {
                if(!GodotObject.IsInstanceValid(c)||c.IsQueuedForDeletion()||!c.IsVisibleInTree()||c is Button{Disabled:true})continue;
                var point=CanvasRect(c).GetCenter();if(!GetViewport().GetVisibleRect().Grow(-4).HasPoint(point))continue;
                GetViewport().GuiReleaseFocus();using(var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(motion,true);
                await Frames();
                if(!GodotObject.IsInstanceValid(c)||c.IsQueuedForDeletion()||!c.IsVisibleInTree()||c is Button{Disabled:true}||!ReferenceEquals(GetViewport().GuiGetHoveredControl(),c))continue;
                int world=_worldDown,presses=0;void Pressed()=>presses++;
                if(c is Button button)button.Pressed+=Pressed;
                try{await PressPoint(point);}
                finally{if(c is Button b&&GodotObject.IsInstanceValid(b))b.Pressed-=Pressed;}
                Check(_worldDown==world,label+"_no_world_leak");if(c is Button)Check(presses==1,label+"_one_original_pressed");
                return;
            }
            await Frames();
        }
        throw new TimeoutException(label+"_real_pointer_receiver_missing");
    }
    private async Task PressPoint(Vector2 point)
    {
        using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true}){_physicalDown++;GetViewport().PushInput(down,true);}
        await Frames();
        using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
        await Frames(2);
    }
    private Rect2 ScreenRect(Control c)=>GetViewport().GetScreenTransform()*CanvasRect(c);
    private static Rect2 CanvasRect(Control c)=>c.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,c.Size);
    private static IEnumerable<Label> VisibleLabels(Node node)=>Walk(node).OfType<Label>().Where(l=>l.IsVisibleInTree()&&!l.IsQueuedForDeletion());
    private static IEnumerable<Node> Walk(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Walk(c))yield return d;}
    private void Check(bool condition,string label){if(!condition)throw new InvalidOperationException(label);_checks.Add(label);GD.Print("PASS COMBAT_UI_FEEDBACK "+label);}
    private async Task Frames(int count=1){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    // The real controller refreshes HUD presentation each frame. This synthetic
    // model fixture mirrors that presentation call, never changes gate authority.
    public override void _Process(double delta)
    {
        if(_ui is not null&&GodotObject.IsInstanceValid(_ui)&&!_ui.IsQueuedForDeletion())_ui.RefreshCombatTestSkillsHud();
    }
    public override void _UnhandledInput(InputEvent input){if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true})_worldDown++;}
}
