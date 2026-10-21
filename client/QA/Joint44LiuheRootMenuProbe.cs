using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.QA;

// Actual retained K controls and pointer input; qualification snapshots and
// selection callbacks are synthetic. No learning/equipment/MP/qi is granted.
public partial class Joint44LiuheRootMenuProbe:Node
{
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private int _checks,_requests,_selected;
    private static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,Private)!.GetValue(o)!;
    private static void Set(object o,string n,object v)=>o.GetType().GetField(n,Private)!.SetValue(o,v);
    private static IEnumerable<Node> Walk(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Walk));
    private void Check(bool v,string n){if(!v)throw new InvalidDataException(n);_checks++;GD.Print("JOINT43_RECOVERY_FOUR_MENU_PASS "+n);}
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
        var fixture=Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"),"QA/Fixtures/root-forwarding-catalog20.json"));
        var old=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(fixture))!["ordinary"];
        var definitions=old.Select(d=>d.SourceSkillId==2458?MobileAggregatedQiRecoveryContract.Yangyan():d)
            .Concat(MobilePlayerRootWeaponContract.All.Select(MobilePlayerRootWeaponContract.Definition))
            .Append(MobileAggregatedQiRecoveryContract.Meihua()).Append(MobileAggregatedQiRecoveryContract.Lieyang()).Append(MobileQiongtuRootContract.Definition()).Append(MobileAggregatedQiRecoveryContract.Jingang()).Append(MobileGunsaoRootContract.Definition()).Append(MobileBawangRootContract.Definition()).Append(MobileMingjingRootContract.Definition()).Append(MobileLiuheRootContract.Definition()).ToArray();
        Check(MobileBladeRootCombatContract.ActionCatalogVersion==44&&definitions.Length==26&&MobileBladeRootCombatContract.IsCatalogShapeValid(definitions),"strict_current44_exact26_input_not_arbitrary_UI_grant");
        var prior=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(Path.Combine(ProjectSettings.GlobalizePath("res://"),"QA/Fixtures/catalog43-public-definitions.json")),new JsonSerializerOptions{PropertyNameCaseInsensitive=true,UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow})!["standard"];
        Check(definitions.Take(25).SequenceEqual(prior)&&definitions[25]==MobileLiuheRootContract.Definition(),"exact_actual43_prefix25_unchanged_and110_appended");
        GetWindow().Size=new(960,600);GetWindow().ContentScaleSize=Vector2I.Zero;
        var ui=new GameUi{WantedEnvelopeProbeOnly=true,MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(ui);ui.SetProcess(false);
        typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly",Private)!.SetValue(ui,false);typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui,"adventure");ui.Theme=Ui.MakeTheme();Ui.Fill(ui);
        var page=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};var modal=new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};ui.AddChild(page);Ui.Fill(page);ui.AddChild(modal);Ui.Fill(modal);Set(ui,"_page",page);Set(ui,"_modal",modal);
        object owner=new();
        var view=new MobileTumoDemoView(true,definitions,11063,"",100,true,true,true,true,"无赖",false,true,"ready",RootCombat:true,TargetHealth:144,TargetMaximumHealth:144,CurrentHp:100,CurrentMaxHp:105,CurrentMaxMp:110,TargetLocallyInRange:true,Gas:new(MobileLuohanRootContract.GasPolicyId,1,10,10,1),AggregatedQi:MobileAggregatedQiRecoveryContract.Inactive());
        view=view with{Cooldown=new(true,true,0,1000)};
        var chanyuan=new MobileChanyuanLearningState{Sequence=1,EquipmentRevision=1,PlayerRevision=1,ActorRevision=1,MetricRevision=1,Status="unlearned"};
        int learning=0;ui.MobileChanyuanLearningRequested+=()=>{learning++;ui.ObserveMobileChanyuan(chanyuan,false,true);};
        int self26=0,self53=0;ui.MobileSelfSupportRequested+=()=>self26++;ui.MobileWuxiangRequested+=()=>self53++;
        ui.MobileTumoDemoRequested+=_=>_requests++;
        ui.MobileTumoDemoSelectionRequested+=id=>{_selected=id;view=view with{SelectedDisplaySkillId=id,Cooldown=new(true,true,0,definitions.Single(d=>d.DisplaySkillId==id).Cooldown!.DurationMs)};ui.ObserveMobileTumoDemo(owner,view);};
        ui.ObserveMobileTumoDemo(owner,view);ui.ObserveMobileSelfSupport(new MobileSelfSupportState{Granted=true,Available=false,Status="weapon_required"},false,false);ui.ObserveMobileWuxiang(new MobileWuxiangState{Granted=true,Available=true,Status="ready"},true,false);ui.ObserveMobileChanyuan(chanyuan,true,false);Check(ui.ToggleMobileTumoDemo(),"original_K_opens_without_cast");await Frames();
        var panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");var scroll=Field<SourceScrollRegion>(ui,"_mobileBladeScroll");
        Check(Walk(panel).OfType<Button>().Count(b=>b.Name.ToString().StartsWith("MobileBladeActionSelect"))==26&&Walk(panel).OfType<Button>().Count(b=>b.Name=="MobileSelfSupportCast11043")==1&&Walk(panel).OfType<Button>().Count(b=>b.Name=="MobileWuxiangCast11057")==1&&Walk(panel).OfType<Button>().Count(b=>b.Name=="MobileChanyuanLearn11051")==1,"twentysix_attack_plus26_plus53_plus45_exact29_retained_rows");
        foreach(int id in new[]{11063,11926,11802,11065,11793,11803,11049,11798,11931})
        {
          var row=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeActionSelect"+id);
          var point=await RevealBladeRow(panel,scroll,row);await Click(row,point);await Frames();
          Check(_selected==id&&view.Selected?.DisplaySkillId==id&&_requests==0&&self26==0&&self53==0&&learning==0,"real_slider_pointer_selects_without_cast_or_self_dispatch_"+id);
          Check(view.Name==MobileTumoDemoView.NameOf(id)&&view.CostText.Contains(id==11931?"聚气1":id==11065?"聚气2":id==11793?"内力4":id==11798?"内力5":id==11049?"内力10":"内力1"),"typed_name_and_cost_"+id);
          Check(Walk(panel).OfType<Label>().Any(l=>l.Text.Contains(MobileTumoDemoView.NameOf(id))),"source_row_label_"+id);
          if(id==11798)Check(view.SupportText=="NEW单NPC主击；真实拳套1005、显式五属性、源MP5/X200、NEW2秒冷却；原完整动作与lhqfA/C声音。Go/Hit特效、眩晕、子239、弹道与群攻未执行。","real_pointer_selected_Liuhe_exact_support_boundary");
        }
        Check(definitions.Single(d=>d.SourceSkillId==2336).Requirement?.WeaponType==1009&&MobileTumoDemoView.IconOf(11802)=="UI_Skill:qiong_tu_gun_fa","Qiongtu_preserved_exact_real_stick_icon_and_definition");
        Check(view.Ready&&view.AggregatedQiText.Contains("尚未激活"),"first_named_initial1_eligible_not_fake_zero");
        var zero=MobileAggregatedQiRecoveryContract.Inactive() with{Activated=true,Current=0,Revision=1};
        view=view with{AggregatedQi=zero};ui.ObserveMobileTumoDemo(owner,view);await Frames();
        Check(!view.Ready&&view.CostText=="消耗聚气1"&&view.AggregatedQiText.Contains("0/3"),"zero_qi_blocks_Lieyang_not_free_MP0");
        view=view with{AggregatedQi=zero with{Current=1,Revision=2},CurrentMp=0};ui.ObserveMobileTumoDemo(owner,view);
        Check(view.Ready&&view.Gas!.Current==10,"Lieyang_uses_independent_qi_not_MP_or_Shaolin_Gas");
        view=view with{SelectedDisplaySkillId=11063,Cooldown=new(true,true,0,1000),CurrentMp=1,Gas=view.Gas! with{Current=0},AggregatedQi=zero};ui.ObserveMobileTumoDemo(owner,view);
        Check(view.Ready&&view.CostText=="消耗内力1","Meihua_MP1_no_qi_or_Gas_dependency");
        Check(!(view with{CurrentMp=0}).Ready&&!(view with{WeaponEligible=false}).Ready&&!(view with{Pending=true}).Ready,"no_cost_weapon_pending_optimism");
        Check(!(view with{AggregatedQi=MobileAggregatedQiExtensionContract.Inactive()}).AggregatedQiKnown&&!(view with{AggregatedQi=MobileAggregatedQiRootContract.Inactive()}).AggregatedQiKnown,"old_v3_v4_view_cannot_authorize_new_recovery_roots");
        view=view with{SelectedDisplaySkillId=11065,Cooldown=new(true,true,0,1000),CurrentMp=0,AggregatedQi=zero with{Current=1,Revision=2}};ui.ObserveMobileTumoDemo(owner,view);
        Check(!view.Ready&&view.CostText=="消耗聚气2","Jingang_cost2_not_free_MP0_or_initial1");
        view=view with{AggregatedQi=zero with{Current=2,Revision=3}};ui.ObserveMobileTumoDemo(owner,view);
        Check(view.Ready&&view.Gas!.Current==0&&view.CurrentMp==0,"Jingang_exact_two_qi_independent_MP_Gas");
        Check(definitions.Single(d=>d.SourceSkillId==107)==MobileBawangRootContract.Definition()&&definitions.Single(d=>d.SourceSkillId==2337)==MobileGunsaoRootContract.Definition(),"published107_2337_exact_identity_no_Qi_replacement");
        var mingjing=definitions.Single(d=>d.SourceSkillId==2367);
        Check(definitions[24]==mingjing&&mingjing==MobileMingjingRootContract.Definition()&&mingjing.Requirement?.WeaponType==1010&&mingjing.ManaCost==10&&mingjing.AggregatedQiCost is null,"formal254_Mingjing25th_exact1010_MP10_no_Qi_not_new110_tail");
        var mingjingView=view with{SelectedDisplaySkillId=11049,CurrentMp=10,AggregatedQi=zero,Gas=view.Gas! with{Current=0},Cooldown=new(true,true,0,2000)};
        Check(mingjingView.Ready&&!(mingjingView with{CurrentMp=9}).Ready&&!(mingjingView with{WeaponEligible=false}).Ready&&!(mingjingView with{Pending=true}).Ready,"Mingjing_exact_MP10_and_real_weapon_pending_gates_not_v5Qi");
        var liuhe=definitions[25];
        Check(liuhe==MobileLiuheRootContract.Definition()&&liuhe.Requirement?.WeaponType==1005&&liuhe.ManaCost==5&&liuhe.AggregatedQiCost is null,"110_26th_exact1005_MP5_not_v5_or2367");
        var liuheView=view with{SelectedDisplaySkillId=11798,CurrentMp=5,AggregatedQi=zero,Gas=view.Gas! with{Current=0},Cooldown=new(true,true,0,2000)};
        Check(liuheView.Ready&&liuheView.CostText=="消耗内力5"&&liuheView.Name=="六合拳法"&&MobileTumoDemoView.IconOf(11798)=="UI_Skill:liu_he_zhang_fa","110_named_cost_icon_independent_Qi_Gas");
        Check(!(liuheView with{CurrentMp=4}).Ready&&!(liuheView with{WeaponEligible=false}).Ready&&!(liuheView with{Pending=true}).Ready,"110_MP5_weapon_pending_guards");
        var activeIds=definitions.Select(d=>d.DisplaySkillId).ToArray();var hotbar=new MobileRootSkillHotbar();
        Check(!activeIds.Contains(11051)&&!hotbar.Bind(11051,true,activeIds)&&!hotbar.Contains(11051),"45_passive_never_joins_active_hotbar");
        Check(hotbar.Restore(new[]{11051,11803,11793,11049,11798,0},true,activeIds)&&hotbar[0]==0&&hotbar[1]==11803&&hotbar[2]==11793&&hotbar[3]==11049&&hotbar[4]==11798,"hotbar_retains107_2337_2367_110_discards45");
        string root=ProjectSettings.GlobalizePath("res://"),businessHook=File.ReadAllText(Path.Combine(root,"Business/BusinessMain.MobileTumoDemo.cs")),chanyuanHandler=File.ReadAllText(Path.Combine(root,"Business/BusinessMain.MobileChanyuan.cs"));
        Check(businessHook.Contains("_ui.MobileChanyuanLearningRequested += RequestMobileChanyuanLearning;")&&businessHook.Contains("_ui.ObserveMobileChanyuan("),"published45_BusinessMain_event_and_state_hooks");
        Check(chanyuanHandler.Contains("owner.TryLearnChanyuan()")&&chanyuanHandler.Contains("owner.TryOpenChanyuan(")&&chanyuanHandler.Contains("MobileTumoOwnerCurrent(_mobile)")&&chanyuanHandler.Contains("_ui.MobileTumoDemoOpen")&&!chanyuanHandler.Contains("!MobileTumoInputReady"),"published45_modal_owner_and_network_guards");
        var passive=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileChanyuanLearn11051");var passivePoint=await RevealBladeRow(panel,scroll,passive);
        Check(!passive.Disabled&&learning==0,"actual_slider_reveals45_without_autolearn");
        await Click(passive,passivePoint);await Frames();
        Check(learning==1&&passive.Disabled&&_requests==0&&self26==0&&self53==0,"one45_pointer_request_no_attack_or_self_dispatch");
        await Click(passive,passivePoint);Check(learning==1,"45_pending_double_click_rejected");
        foreach(var pair in new[]{("full","内力已满"),("collecting","5/10秒"),("busy","动作处理中"),("capacity","容量已满"),("weapon_required","需要装备锡杖"),("dead","死亡不回气")})
        {
            chanyuan=chanyuan with{Learned=true,Status=pair.Item1,CollectedMs=pair.Item1=="collecting"?5000:0};
            ui.ObserveMobileChanyuan(chanyuan,false,false);ui.ObserveMobileTumoDemo(owner,view);await Frames();
            Check(passive.Disabled&&Walk(panel).OfType<Label>().Any(l=>l.Text.Contains(pair.Item2)),"generic44_render_preserves45_status_"+pair.Item1);
            await Click(passive,passivePoint);Check(learning==1,"unavailable45_real_pointer_no_request_"+pair.Item1);
        }
        chanyuan=chanyuan with{Learned=false,Status="unlearned",CanLearn=true,ContactToken=new('a',64),ContactExpiresMs=1,TeacherCreation=1};
        ui.ObserveMobileChanyuan(chanyuan,true,false);ui.ObserveMobileTumoDemo(owner,view);await Frames();
        Check(!passive.Disabled&&Walk(panel).OfType<Label>().Any(l=>l.Text.Contains("再次点击确认学习")),"45_contact_confirmation_survives44_generic_render");
        view=view with{SelectedDisplaySkillId=11063,CurrentMp=1};ui.ObserveMobileTumoDemo(owner,view);
        var captured=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeActionSelect11931");ui.CloseMobileTumoDemo();captured.EmitSignal(Button.SignalName.Pressed);passive.EmitSignal(Button.SignalName.Pressed);
        Check(_selected==11931&&view.SelectedDisplaySkillId==11063&&_requests==0&&learning==1,"close_revokes_old_row_callback_no_cast");
        ui.QueueFree();await Frames();GD.Print("JOINT44_LIUHE_ROOT_MENU_FINALPASS "+_checks);GetTree().Quit(0);
      }
      catch(Exception e){GD.PushError("JOINT44_LIUHE_ROOT_MENU_FAIL "+e);GetTree().Quit(1);}
    }
}
