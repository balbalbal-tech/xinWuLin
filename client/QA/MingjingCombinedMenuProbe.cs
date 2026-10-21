using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.QA;

// Actual retained K panel, original slider and pointer input. State snapshots
// are explicitly synthetic UI inputs; authoritative cast/cost tests are TCP.
// No direct presentation call, no resource mutation and no learning grant.
public partial class MingjingCombinedMenuProbe:Node
{
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private int _checks,_requests,_selected,_selectionCalls;
    private static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,Private)!.GetValue(o)!;
    private static void Set(object o,string n,object v)=>o.GetType().GetField(n,Private)!.SetValue(o,v);
    private static IEnumerable<Node> Walk(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Walk));
    private void Check(bool v,string n){if(!v)throw new InvalidDataException(n);_checks++;GD.Print("MINGJING_RECOVERY_MENU_PASS "+n);}
    private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button b,Vector2 point){foreach(bool down in new[]{true,false}){GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=down,Position=point,GlobalPosition=point,ButtonMask=down?MouseButtonMask.Left:0},true);await Frames(1);}}
    private async Task<Vector2> RevealBladeRow(SourcePrefabView panel, SourceScrollRegion scroll, Button row)
    {
        // Aim each chosen row at the visible clip centre as the catalog grows,
        // always dragging to the bottom can hide an earlier row (e.g. third).
        // Read the same original foreground endpoints as the production binder;
        // use only real pointer input, never SetOffset or a selection callback.
        Control SourceId(string id) => Walk(panel).OfType<Control>().Single(c =>
            c.HasMeta("unity_file_id") && c.GetMeta("unity_file_id").AsString() == id);
        Rect2 CanvasRect(Control c) => c.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero,c.Size);
        var thumb=SourceId("1062737349233234");
        var graphic=thumb.GetChildren().OfType<SourcePrefabImage>().Single();
        var foreground=SourceId("1621432279273718");
        var slider=(Control)thumb.GetParent();
        var sourceRect=panel.SerializedNode(foreground).GetProperty("components").EnumerateArray()
            .Single(c=>c.TryGetProperty("kind",out var kind)&&kind.GetString()=="image").GetProperty("rect");
        var bounds=new Rect2(sourceRect[0].GetSingle(),sourceRect[1].GetSingle(),sourceRect[2].GetSingle(),sourceRect[3].GetSingle());
        var bottom=foreground.GetTransform()*new Vector2(bounds.GetCenter().X,bounds.End.Y);
        var top=foreground.GetTransform()*new Vector2(bounds.GetCenter().X,bounds.Position.Y);
        var viewport=GetViewport().GetVisibleRect();
        var clip=CanvasRect(scroll).Intersection(viewport);
        if(scroll.Maximum<=0||clip.Size.X<=20||clip.Size.Y<=20)
            throw new InvalidDataException("blade_original_slider_input_domain");
        var rowCentre=row.GetGlobalTransformWithCanvas()*(row.Size/2);
        var local=scroll.GetGlobalTransformWithCanvas().AffineInverse();
        float wanted=Math.Clamp(scroll.Offset+(local*rowCentre).Y-(local*clip.GetCenter()).Y,0,scroll.Maximum);
        var from=graphic.GetGlobalTransformWithCanvas()*(graphic.Size/2);
        var sliderCanvas=slider.GetGlobalTransformWithCanvas();
        var to=sliderCanvas*(sliderCanvas.AffineInverse()*from+new Vector2(0,
            (wanted-scroll.Offset)/scroll.Maximum*(top.Y-bottom.Y)));
        GD.Print($"BLADE_UI_ROW_BEFORE row={CanvasRect(row)} clip={clip} offset={scroll.Offset} maximum={scroll.Maximum} wanted={wanted} center={rowCentre} from={from} to={to}");
        if(!viewport.HasPoint(from)||!viewport.HasPoint(to))
            throw new InvalidDataException("blade_original_slider_input_domain");
        int requests=_requests,selection=_selected;
        GetViewport().GuiReleaseFocus();
        GetViewport().PushInput(new InputEventMouseMotion {Position=from,GlobalPosition=from},true);await Frames(1);
        GetViewport().PushInput(new InputEventMouseButton {ButtonIndex=MouseButton.Left,Pressed=true,Position=from,GlobalPosition=from,ButtonMask=MouseButtonMask.Left},true);await Frames(1);
        GetViewport().PushInput(new InputEventMouseMotion {Position=to,GlobalPosition=to,Relative=to-from,ButtonMask=MouseButtonMask.Left},true);await Frames(1);
        GetViewport().PushInput(new InputEventMouseButton {ButtonIndex=MouseButton.Left,Pressed=false,Position=to,GlobalPosition=to},true);await Frames();
        var hit=CanvasRect(row).Intersection(CanvasRect(scroll)).Intersection(viewport);
        GD.Print($"BLADE_UI_ROW_AFTER row={CanvasRect(row)} clip={CanvasRect(scroll)} hit={hit} offset={scroll.Offset} maximum={scroll.Maximum} selection={_selected} requests={_requests}");
        if(Math.Abs(scroll.Offset-wanted)>1.5f||hit.Size.X<=20||hit.Size.Y<=20||_requests!=requests||_selected!=selection)
            throw new InvalidDataException("blade_original_slider_must_reveal_without_select_or_cast");
        return hit.GetCenter();
    }
    public override async void _Ready()
    {
      try
      {
        string clientRoot=ProjectSettings.GlobalizePath("res://");
        var fixture=Path.GetFullPath(Path.Combine(clientRoot,"../tests/MeihuaRootPolicy/catalog20-definitions.json"));
        var old=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(fixture))!["ordinary"];
        var definitions=old.Select(d=>d.SourceSkillId==2458?MobileAggregatedQiExtensionContract.Yangyan():d)
            .Concat(MobilePlayerRootWeaponContract.All.Select(MobilePlayerRootWeaponContract.Definition))
            .Append(MobileAggregatedQiExtensionContract.Meihua()).Append(MobileAggregatedQiExtensionContract.Lieyang()).Append(MobileQiongtuRootContract.Definition()).Append(MobileAggregatedQiExtensionContract.Jingang()).Append(MobileGunsaoRootContract.Definition()).Append(MobileBawangRootContract.Definition()).Append(MobileMingjingRootContract.Definition()).ToArray();
        Check(definitions.Length==25&&MobileBladeRootCombatContract.IsCatalogShapeValid(definitions),"strict_twentyfive_attack_definitions_not_UI_grant");
        string hook=File.ReadAllText(Path.Combine(clientRoot,"Business/BusinessMain.MobileTumoDemo.cs"));
        string cast=File.ReadAllText(Path.Combine(clientRoot,"Business/BusinessMain.MobileWuxiang.cs"));
        Check(hook.Contains("_ui.MobileWuxiangRequested += CastMobileWuxiang;",StringComparison.Ordinal)&&
            hook.Contains("_ui.ObserveMobileWuxiang(owner.WuxiangState,owner.CanCastWuxiang,owner.WuxiangPending);",StringComparison.Ordinal),"static_actual_BusinessMain_event_and_authoritative_state_hook");
        Check(cast.Contains("owner.TryCastWuxiang()",StringComparison.Ordinal)&&cast.Contains("MobileTumoOwnerCurrent(_mobile)",StringComparison.Ordinal)&&
            cast.Contains("MobileCombatWindowFocused",StringComparison.Ordinal)&&cast.Contains("_ui.MobileTumoDemoOpen",StringComparison.Ordinal),"static_actual_BusinessMain_guarded_network_cast_not_presentation");
        GD.Print("WUXIANG_MENU_HOOK_SHA "+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(hook))).ToLowerInvariant());
        GetWindow().Size=new(960,600);GetWindow().ContentScaleSize=Vector2I.Zero;
        var ui=new GameUi{WantedEnvelopeProbeOnly=true,MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(ui);ui.SetProcess(false);
        typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly",Private)!.SetValue(ui,false);typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui,"adventure");ui.Theme=Ui.MakeTheme();Ui.Fill(ui);
        var page=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};var modal=new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};ui.AddChild(page);Ui.Fill(page);ui.AddChild(modal);Ui.Fill(modal);Set(ui,"_page",page);Set(ui,"_modal",modal);
        object owner=new();
        var view=new MobileTumoDemoView(true,definitions,11063,"",110,true,true,true,true,"无赖",false,true,"ready",RootCombat:true,TargetHealth:144,TargetMaximumHealth:144,CurrentHp:105,CurrentMaxHp:105,CurrentMaxMp:110,TargetLocallyInRange:true,Gas:new(MobileLuohanRootContract.GasPolicyId,1,10,10,1),AggregatedQi:MobileAggregatedQiRootContract.Inactive());
        view=view with{Cooldown=new(true,true,0,1000)};
        var shield=new MobileWuxiangState{Granted=true,Available=true,Status="ready"};
        int attacks=0,jinzhong=0,lastAttack=0,learning45=0;
        var passive45=new MobileChanyuanLearningState{Sequence=1,EquipmentRevision=1,PlayerRevision=1,ActorRevision=1,MetricRevision=1,Status="unlearned"};
        ui.MobileChanyuanLearningRequested+=()=>{learning45++;ui.ObserveMobileChanyuan(passive45,false,true);};
        ui.MobileTumoDemoRequested+=id=>{attacks++;lastAttack=id;view=view with{Pending=true};ui.ObserveMobileTumoDemo(owner,view);};
        ui.MobileTumoDemoSelectionRequested+=id=>{_selectionCalls++;_selected=id;view=view with{SelectedDisplaySkillId=id,Cooldown=new(true,true,0,definitions.Single(d=>d.DisplaySkillId==id).Cooldown!.DurationMs)};ui.ObserveMobileTumoDemo(owner,view);};
        ui.MobileSelfSupportRequested+=()=>jinzhong++;
        ui.MobileWuxiangRequested+=()=>{_requests++;ui.ObserveMobileWuxiang(shield with{Available=false,Status="busy"},false,true);};
        ui.ObserveMobileTumoDemo(owner,view);
        ui.ObserveMobileSelfSupport(new MobileSelfSupportState{Granted=true,Available=false,Status="weapon_required"},false,false);
        ui.ObserveMobileWuxiang(shield,true,false);
        ui.ObserveMobileChanyuan(passive45,true,false);
        Check(ui.ToggleMobileTumoDemo(),"original_K_opens_without_cast");await Frames();
        var panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");var scroll=Field<SourceScrollRegion>(ui,"_mobileBladeScroll");
        var buttons=Walk(panel).OfType<Button>().ToArray();
        Check(buttons.Count(b=>b.Name.ToString().StartsWith("MobileBladeActionSelect",StringComparison.Ordinal))==25&&
            buttons.Count(b=>b.Name=="MobileSelfSupportCast11043")==1&&buttons.Count(b=>b.Name=="MobileWuxiangCast11057")==1&&buttons.Count(b=>b.Name=="MobileChanyuanLearn11051")==1,"twentyfive_attack_plus_26_53_45_exact_twenty_eight_rows");
        var bawang=buttons.Single(b=>b.Name=="MobileBladeActionSelect11793");
        var bpoint=await RevealBladeRow(panel,scroll,bawang);await Click(bawang,bpoint);await Frames();
        Check(_selected==11793&&view.Selected?.DefinitionId==MobileBawangRootContract.DefinitionId&&attacks==0&&learning45==0,"actual_pointer_preserves_published_Bawang_selection_no_implicit45_grant");
        var mingjing=buttons.Single(b=>b.Name=="MobileBladeActionSelect11049");
        var qpoint=await RevealBladeRow(panel,scroll,mingjing);await Click(mingjing,qpoint);await Frames();
        Check(_selected==11049&&view.Selected?.SourceSkillId==2367&&attacks==0&&_requests==0&&jinzhong==0,"real_original_slider_pointer_selects_mingjing_no_auto_cast_or_self_support");
        Check(view.Name=="明镜非台"&&view.CostText=="消耗内力10"&&view.Selected!.Requirement!.WeaponType==1010&&MobileTumoDemoView.IconOf(11049)=="UI_Skill:ming_jing_fei_tai","mingjing_source_name_icon_real_staff_MP10");
        Check(Walk(panel).OfType<Label>().Any(l=>l.Text.Contains("明镜非台",StringComparison.Ordinal)),"actual_retained_mingjing_label_visible");
        var zero=MobileAggregatedQiRootContract.Inactive() with{Activated=true,Current=0,Revision=1};
        view=view with{CurrentMp=10,Gas=view.Gas! with{Current=0},AggregatedQi=zero};ui.ObserveMobileTumoDemo(owner,view);await Frames();
        Check(view.Ready&&!(view with{CurrentMp=9}).Ready&&!(view with{WeaponEligible=false}).Ready&&!(view with{Pending=true}).Ready,"mingjing_exact_MP10_not_Gas_or_Qi_no_cost_weapon_pending_optimism");
        Check(hook.Contains("_ui.MobileTumoDemoRequested += CastMobileTumoDemo;",StringComparison.Ordinal)&&hook.Contains("owner.TryCastBladeRootEndurance(selected.Entry, displaySkillId)",StringComparison.Ordinal)&&hook.Contains("!bound || !view.Ready",StringComparison.Ordinal),"static_actual_ordinary_guarded_network_cast_hook_not_presentation");
        var learnRow=buttons.Single(b=>b.Name=="MobileChanyuanLearn11051");
        var learnPoint=await RevealBladeRow(panel,scroll,learnRow);await Click(learnRow,learnPoint);await Frames();
        Check(learning45==1&&learnRow.Disabled&&attacks==0&&_requests==0&&_selected==11049,"actual_passive45_pointer_only_learning_request_no_attack_or_selection");
        await Click(learnRow,learnPoint);Check(learning45==1,"passive45_pending_duplicate_click_rejected");
        var row=buttons.Single(b=>b.Name=="MobileWuxiangCast11057");
        Check(!row.Disabled&&_requests==0&&_selected==11049,"ready_row_no_auto_cast_or_attack_selection");
        var point=await RevealBladeRow(panel,scroll,row);
        Check(scroll.Offset>0&&_requests==0,"original_slider_reveals_last_53_without_cast");
        await Click(row,point);await Frames();
        Check(_requests==1&&row.Disabled&&attacks==0&&jinzhong==0&&_selected==11049,"one_real_ready_click_emits_only_self53_and_pending_disables");
        await Click(row,point);await Frames();
        Check(_requests==1,"second_real_click_while_pending_does_not_emit");
        foreach(var pair in new[]{("cooldown","冷却中"),("mana_insufficient","内力不足"),("weapon_required","需要装备锡杖"),("dead","死亡不可用")})
        {
          ui.ObserveMobileWuxiang(shield with{Available=false,Status=pair.Item1},false,false);await Frames();
          await Click(row,point);await Frames();
          Check(row.Disabled&&_requests==1&&Walk(panel).OfType<Label>().Any(l=>l.Text.Contains(pair.Item2,StringComparison.Ordinal)),"real_pointer_rejected_and_reason_visible_"+pair.Item1);
        }
        ui.ObserveMobileWuxiang(shield,true,false);await Frames();Check(!row.Disabled,"fresh_ready_view_reenables_same_retained_row");
        int selectionCallsAtClose=_selectionCalls;ui.CloseMobileTumoDemo();row.EmitSignal(Button.SignalName.Pressed);mingjing.EmitSignal(Button.SignalName.Pressed);learnRow.EmitSignal(Button.SignalName.Pressed);
        Check(!ui.MobileTumoDemoOpen&&_requests==1&&attacks==0&&_selectionCalls==selectionCallsAtClose&&learning45==1,"close_revokes_retained_old_53_and_attack_selection_callbacks");
        ui.ObserveMobileTumoDemo(owner,view);await Frames();
        var slot=Field<List<Control>>(ui,"_mobileRootSlots")[0];var shortcut=slot.GetChildren().OfType<Button>().First();
        var pointOnHud=shortcut.GetGlobalTransformWithCanvas()*(shortcut.Size/2);
        Check(shortcut.IsVisibleInTree()&&GetViewport().GetVisibleRect().HasPoint(pointOnHud),"actual_original_hotbar_slot_visible_after_K_close");
        await Click(shortcut,pointOnHud);await Frames();
        Check(attacks==1&&lastAttack==11049&&view.Pending&&view.CurrentMp==10&&_requests==1&&jinzhong==0,"actual_hotbar_pointer_requests_only_mingjing_once_no_optimistic_MP_change");
        await Click(shortcut,pointOnHud);await Frames();Check(attacks==1,"pending_second_real_hotbar_pointer_no_duplicate_request");
        ui.QueueFree();await Frames();GD.Print("MINGJING_RECOVERY_COMBINED_MENU_FINALPASS "+_checks);GetTree().Quit(0);
      }
      catch(Exception e){GD.PushError("MINGJING_RECOVERY_COMBINED_MENU_FAIL "+e);GetTree().Quit(1);}
    }
}
