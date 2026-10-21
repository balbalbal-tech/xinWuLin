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
public partial class ChanyuanRetainedMenuProbe:Node
{
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private int _checks,_requests,_selected;
    private static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,Private)!.GetValue(o)!;
    private static void Set(object o,string n,object v)=>o.GetType().GetField(n,Private)!.SetValue(o,v);
    private static IEnumerable<Node> Walk(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Walk));
    private void Check(bool v,string n){if(!v)throw new InvalidDataException(n);_checks++;GD.Print("CHANYUAN_MENU_PASS "+n);}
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
        string root=ProjectSettings.GlobalizePath("res://");
        var old=JsonSerializer.Deserialize<Dictionary<string,MobileBladeActionDefinition[]>>(File.ReadAllText(Path.GetFullPath(Path.Combine(root,"../tests/MeihuaRootPolicy/catalog20-definitions.json"))))!["ordinary"];
        var definitions=old.Select(d=>d.SourceSkillId==2458?MobileAggregatedQiExtensionContract.Yangyan():d)
            .Concat(MobilePlayerRootWeaponContract.All.Select(MobilePlayerRootWeaponContract.Definition))
            .Append(MobileAggregatedQiExtensionContract.Meihua()).Append(MobileAggregatedQiExtensionContract.Lieyang()).Append(MobileQiongtuRootContract.Definition()).Append(MobileAggregatedQiExtensionContract.Jingang()).Append(MobileGunsaoRootContract.Definition()).Append(MobileBawangRootContract.Definition()).ToArray();
        Check(definitions.Length==24&&MobileBladeRootCombatContract.IsCatalogShapeValid(definitions),"unchanged_public36_exact24_attack_catalog");
        var activeIds=definitions.Select(d=>d.DisplaySkillId).ToArray();
        var hotbar=new MobileRootSkillHotbar();
        Check(!activeIds.Contains(11051)&&!hotbar.Bind(11051,true,activeIds)&&!hotbar.Contains(11051),"active_hotbar_Bind11051_rejected_passive_not_attack");
        Check(hotbar.Restore(new[]{11051,11803,11793,0,0,0},true,activeIds)&&hotbar[0]==0&&hotbar[1]==11803&&hotbar[2]==11793&&!hotbar.Contains(11051),"active_hotbar_Restore11051_discarded_keeps2337_and107");
        string hook=File.ReadAllText(Path.Combine(root,"Business/BusinessMain.MobileTumoDemo.cs"));
        string handler=File.ReadAllText(Path.Combine(root,"Business/BusinessMain.MobileChanyuan.cs"));
        Check(hook.Contains("_ui.MobileChanyuanLearningRequested += RequestMobileChanyuanLearning;")&&hook.Contains("_ui.ObserveMobileChanyuan("),"actual_BusinessMain_event_and_state_hook");
        Check(handler.Contains("owner.TryLearnChanyuan()")&&handler.Contains("owner.TryOpenChanyuan(")&&handler.Contains("MobileTumoOwnerCurrent(_mobile)")&&handler.Contains("_ui.MobileTumoDemoOpen")&&!handler.Contains("!MobileTumoInputReady"),"actual_modal_compatible_owner_guard_and_network_not_presentation");
        GetWindow().Size=new(960,600);GetWindow().ContentScaleSize=Vector2I.Zero;
        var ui=new GameUi{WantedEnvelopeProbeOnly=true,MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(ui);ui.SetProcess(false);
        typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly",Private)!.SetValue(ui,false);typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui,"adventure");ui.Theme=Ui.MakeTheme();Ui.Fill(ui);
        var page=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};var modal=new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};ui.AddChild(page);Ui.Fill(page);ui.AddChild(modal);Ui.Fill(modal);Set(ui,"_page",page);Set(ui,"_modal",modal);
        object owner=new();
        var view=new MobileTumoDemoView(true,definitions,11063,"",100,true,true,true,true,"无赖",false,true,"ready",RootCombat:true,TargetHealth:144,TargetMaximumHealth:144,CurrentHp:100,CurrentMaxHp:105,CurrentMaxMp:110,TargetLocallyInRange:true,Gas:new(MobileLuohanRootContract.GasPolicyId,1,10,10,1),AggregatedQi:MobileAggregatedQiExtensionContract.Inactive());
        var state=new MobileChanyuanLearningState{Sequence=1,EquipmentRevision=1,PlayerRevision=1,ActorRevision=1,MetricRevision=1,Status="unlearned"};
        int attacks=0,self=0;ui.MobileTumoDemoRequested+=_=>attacks++;ui.MobileTumoDemoSelectionRequested+=id=>_selected=id;
        ui.MobileSelfSupportRequested+=()=>self++;ui.MobileWuxiangRequested+=()=>self++;
        ui.MobileChanyuanLearningRequested+=()=>{_requests++;ui.ObserveMobileChanyuan(state,false,true);};
        ui.ObserveMobileTumoDemo(owner,view);ui.ObserveMobileSelfSupport(new MobileSelfSupportState{Granted=true},false,false);ui.ObserveMobileWuxiang(new MobileWuxiangState{Granted=true},false,false);ui.ObserveMobileChanyuan(state,true,false);
        Check(ui.ToggleMobileTumoDemo(),"real_original_K_open");await Frames();
        var panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");var scroll=Field<SourceScrollRegion>(ui,"_mobileBladeScroll");
        var rows=Walk(panel).OfType<Button>().ToArray();
        Check(rows.Count(b=>b.Name.ToString().StartsWith("MobileBladeActionSelect"))==24&&rows.Count(b=>b.Name=="MobileSelfSupportCast11043")==1&&rows.Count(b=>b.Name=="MobileWuxiangCast11057")==1&&rows.Count(b=>b.Name=="MobileChanyuanLearn11051")==1,"24_attacks_2_self_1_passive_exact27_rows");
        var row=rows.Single(b=>b.Name=="MobileChanyuanLearn11051");var point=await RevealBladeRow(panel,scroll,row);
        Check(!row.Disabled&&_requests==0,"original_scroll_reveals_passive_without_autolearn");
        await Click(row,point);await Frames();Check(_requests==1&&row.Disabled&&attacks==0&&self==0&&_selected==0,"one_real_click_only_learning_request_pending_immediate");
        await Click(row,point);Check(_requests==1,"double_click_pending_rejected");
        foreach(var pair in new[]{("full","内力已满"),("collecting","5/10秒"),("busy","动作处理中"),("capacity","容量已满"),("weapon_required","需要装备锡杖"),("dead","死亡不回气")})
        {
            state=state with{Learned=true,Status=pair.Item1,CollectedMs=pair.Item1=="collecting"?5000:0};
            ui.ObserveMobileChanyuan(state,false,false);ui.ObserveMobileTumoDemo(owner,view);await Frames();
            Check(row.Disabled&&Walk(panel).OfType<Label>().Any(l=>l.Text.Contains(pair.Item2)),"generic_render_preserves_exact_status_"+pair.Item1);
            await Click(row,point);Check(_requests==1,"unavailable_real_pointer_no_learning_"+pair.Item1);
        }
        state=state with{Learned=false,Status="unlearned",CanLearn=true,ContactToken=new('a',64),ContactExpiresMs=1,TeacherCreation=1};
        ui.ObserveMobileChanyuan(state,true,false);ui.ObserveMobileTumoDemo(owner,view);await Frames();
        Check(!row.Disabled&&Walk(panel).OfType<Label>().Any(l=>l.Text.Contains("再次点击确认学习")),"fresh_actual_contact_confirmation_label_after_generic_render");
        ui.CloseMobileTumoDemo();row.EmitSignal(Button.SignalName.Pressed);Check(_requests==1&&!ui.MobileTumoDemoOpen,"close_revokes_old_retained_callback");
        ui.QueueFree();await Frames();GD.Print("CHANYUAN_RETAINED_MENU_FINALPASS "+_checks);GetTree().Quit(0);
      }
      catch(Exception e){GD.PushError("CHANYUAN_RETAINED_MENU_FAIL "+e);GetTree().Quit(1);}
    }
}
