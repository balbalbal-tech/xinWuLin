using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.QA;

// Actual retained K controls and pointer input; qualification snapshots and
// selection callbacks are synthetic. No learning/equipment/MP/qi is granted.
public partial class BawangRootMenuProbe:Node
{
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private int _checks,_requests,_selected;
    private static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,Private)!.GetValue(o)!;
    private static void Set(object o,string n,object v)=>o.GetType().GetField(n,Private)!.SetValue(o,v);
    private static IEnumerable<Node> Walk(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Walk));
    private void Check(bool v,string n){if(!v)throw new InvalidDataException(n);_checks++;GD.Print("BAWANG_MENU_PASS "+n);}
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
        var definitions=old.Select(d=>d.SourceSkillId==2458?MobileAggregatedQiExtensionContract.Yangyan():d)
            .Concat(MobilePlayerRootWeaponContract.All.Select(MobilePlayerRootWeaponContract.Definition))
            .Append(MobileAggregatedQiExtensionContract.Meihua()).Append(MobileAggregatedQiExtensionContract.Lieyang()).Append(MobileQiongtuRootContract.Definition()).Append(MobileAggregatedQiExtensionContract.Jingang()).Append(MobileGunsaoRootContract.Definition()).Append(MobileBawangRootContract.Definition()).ToArray();
        Check(definitions.Length==24&&MobileBladeRootCombatContract.IsCatalogShapeValid(definitions),"strict_current36_24_roots_not_arbitrary_UI_grant");
        Check(definitions.Select(d=>d.SourceSkillId).SequenceEqual(new[]{2359,2360,24,27,25,28,31,35,36,38,39,41,46,42,51,2458,116,722,2374,1056,2336,2376,2337,107}),"joint36_exact_Catalog28All_source_order_then2337_then107");
        GetWindow().Size=new(960,600);GetWindow().ContentScaleSize=Vector2I.Zero;
        var ui=new GameUi{WantedEnvelopeProbeOnly=true,MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(ui);ui.SetProcess(false);
        typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly",Private)!.SetValue(ui,false);typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui,"adventure");ui.Theme=Ui.MakeTheme();Ui.Fill(ui);
        var page=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};var modal=new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};ui.AddChild(page);Ui.Fill(page);ui.AddChild(modal);Ui.Fill(modal);Set(ui,"_page",page);Set(ui,"_modal",modal);
        object owner=new();
        var view=new MobileTumoDemoView(true,definitions,11063,"",100,true,true,true,true,"无赖",false,true,"ready",RootCombat:true,TargetHealth:144,TargetMaximumHealth:144,CurrentHp:100,CurrentMaxHp:105,CurrentMaxMp:110,TargetLocallyInRange:true,Gas:new(MobileLuohanRootContract.GasPolicyId,1,10,10,1),AggregatedQi:MobileAggregatedQiExtensionContract.Inactive());
        view=view with{Cooldown=new(true,true,0,1000)};
        int self26=0,self53=0;ui.MobileSelfSupportRequested+=()=>self26++;ui.MobileWuxiangRequested+=()=>self53++;
        ui.MobileTumoDemoRequested+=_=>_requests++;
        ui.MobileTumoDemoSelectionRequested+=id=>{_selected=id;view=view with{SelectedDisplaySkillId=id,Cooldown=new(true,true,0,definitions.Single(d=>d.DisplaySkillId==id).Cooldown!.DurationMs)};ui.ObserveMobileTumoDemo(owner,view);};
        ui.ObserveMobileTumoDemo(owner,view);ui.ObserveMobileSelfSupport(new MobileSelfSupportState{Granted=true,Available=false,Status="weapon_required"},false,false);ui.ObserveMobileWuxiang(new MobileWuxiangState{Granted=true,Available=true,Status="ready"},true,false);Check(ui.ToggleMobileTumoDemo(),"original_K_opens_without_cast");await Frames();
        var panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");var scroll=Field<SourceScrollRegion>(ui,"_mobileBladeScroll");
        Check(Walk(panel).OfType<Button>().Count(b=>b.Name.ToString().StartsWith("MobileBladeActionSelect"))==24&&Walk(panel).OfType<Button>().Count(b=>b.Name=="MobileSelfSupportCast11043")==1&&Walk(panel).OfType<Button>().Count(b=>b.Name=="MobileWuxiangCast11057")==1,"twentyfour_attack_plus_26_plus_53_exact26_retained_rows");
        foreach(int id in new[]{11063,11926,11802,11065,11803,11793,11931})
        {
          var row=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeActionSelect"+id);
          var point=await RevealBladeRow(panel,scroll,row);await Click(row,point);await Frames();
          Check(_selected==id&&view.Selected?.DisplaySkillId==id&&_requests==0&&self26==0&&self53==0,"real_slider_pointer_selects_without_cast_or_self_dispatch_"+id);
          Check(view.Name==MobileTumoDemoView.NameOf(id)&&view.CostText.Contains(id==11931?"聚气1":id==11065?"聚气2":id==11793?"内力4":"内力1"),"typed_name_and_cost_"+id);
          Check(Walk(panel).OfType<Label>().Any(l=>l.Text.Contains(MobileTumoDemoView.NameOf(id))),"source_row_label_"+id);
        }
        Check(definitions.Single(d=>d.SourceSkillId==2336).Requirement?.WeaponType==1009&&MobileTumoDemoView.IconOf(11802)=="UI_Skill:qiong_tu_gun_fa","Qiongtu_preserved_exact_real_stick_icon_and_definition");
        Check(definitions.Single(d=>d.SourceSkillId==2337).Requirement?.WeaponType==1009&&MobileTumoDemoView.IconOf(11803)=="UI_Skill:gun_sao_liu_he","Gunsao_preserved_real_stick_and_own_source_icon");
        Check(view.Ready&&view.AggregatedQiText.Contains("尚未激活"),"first_named_initial1_eligible_not_fake_zero");
        var zero=MobileAggregatedQiExtensionContract.Inactive() with{Activated=true,Current=0,Revision=1};
        view=view with{AggregatedQi=zero};ui.ObserveMobileTumoDemo(owner,view);await Frames();
        Check(!view.Ready&&view.CostText=="消耗聚气1"&&view.AggregatedQiText.Contains("0/3"),"zero_qi_blocks_Lieyang_not_free_MP0");
        view=view with{AggregatedQi=zero with{Current=1,Revision=2},CurrentMp=0};ui.ObserveMobileTumoDemo(owner,view);
        Check(view.Ready&&view.Gas!.Current==10,"Lieyang_uses_independent_qi_not_MP_or_Shaolin_Gas");
        view=view with{SelectedDisplaySkillId=11063,Cooldown=new(true,true,0,1000),CurrentMp=1,Gas=view.Gas! with{Current=0},AggregatedQi=zero};ui.ObserveMobileTumoDemo(owner,view);
        Check(view.Ready&&view.CostText=="消耗内力1","Meihua_MP1_no_qi_or_Gas_dependency");
        Check(!(view with{CurrentMp=0}).Ready&&!(view with{WeaponEligible=false}).Ready&&!(view with{Pending=true}).Ready,"no_cost_weapon_pending_optimism");
        view=view with{SelectedDisplaySkillId=11065,Cooldown=new(true,true,0,1000),CurrentMp=0,AggregatedQi=zero with{Current=1,Revision=2}};ui.ObserveMobileTumoDemo(owner,view);
        Check(!view.Ready&&view.CostText=="消耗聚气2","Jingang_cost2_not_free_MP0_or_initial1");
        view=view with{AggregatedQi=zero with{Current=2,Revision=3}};ui.ObserveMobileTumoDemo(owner,view);
        Check(view.Ready&&view.Gas!.Current==0&&view.CurrentMp==0,"Jingang_exact_two_qi_independent_MP_Gas");
        view=view with{SelectedDisplaySkillId=11793,CurrentMp=4,AggregatedQi=zero,Gas=view.Gas! with{Current=0}};ui.ObserveMobileTumoDemo(owner,view);
        Check(view.Ready&&view.CostText=="消耗内力4"&&view.Name=="霸王拳"&&MobileTumoDemoView.IconOf(11793)=="UI_Skill:ba_wang_quan","Bawang_named_MP4_independent_zero_Qi_and_Gas");
        Check(!(view with{CurrentMp=3}).Ready&&!(view with{WeaponEligible=false}).Ready&&!(view with{Pending=true}).Ready,"Bawang_exact_MP4_weapon_pending_guards");
        view=view with{SelectedDisplaySkillId=11063,CurrentMp=1};ui.ObserveMobileTumoDemo(owner,view);
        var captured=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeActionSelect11931");ui.CloseMobileTumoDemo();captured.EmitSignal(Button.SignalName.Pressed);
        Check(_selected==11931&&view.SelectedDisplaySkillId==11063&&_requests==0,"close_revokes_old_row_callback_no_cast");
        ui.QueueFree();await Frames();GD.Print("BAWANG_ROOT_MENU_FINALPASS "+_checks);GetTree().Quit(0);
      }
      catch(Exception e){GD.PushError("BAWANG_ROOT_MENU_FAIL "+e);GetTree().Quit(1);}
    }
}
