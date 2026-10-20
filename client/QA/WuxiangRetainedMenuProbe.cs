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
public partial class WuxiangRetainedMenuProbe:Node
{
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private int _checks,_requests,_selected;
    private static T Field<T>(object o,string n)=>(T)o.GetType().GetField(n,Private)!.GetValue(o)!;
    private static void Set(object o,string n,object v)=>o.GetType().GetField(n,Private)!.SetValue(o,v);
    private static IEnumerable<Node> Walk(Node n)=>new[]{n}.Concat(n.GetChildren().SelectMany(Walk));
    private void Check(bool v,string n){if(!v)throw new InvalidDataException(n);_checks++;GD.Print("WUXIANG_MENU_PASS "+n);}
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
        var definitions=old.Select(d=>d.SourceSkillId==2458?MobileAggregatedQiRootContract.Yangyan():d)
            .Concat(MobilePlayerRootWeaponContract.All.Select(MobilePlayerRootWeaponContract.Definition))
            .Append(MobileMeihuaRootContract.Definition()).Append(MobileAggregatedQiRootContract.Lieyang()).ToArray();
        Check(definitions.Length==20&&MobileBladeRootCombatContract.IsCatalogShapeValid(definitions),"strict_twenty_attack_definitions_not_UI_grant");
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
        int attacks=0,jinzhong=0;
        ui.MobileTumoDemoRequested+=_=>attacks++;
        ui.MobileTumoDemoSelectionRequested+=id=>_selected=id;
        ui.MobileSelfSupportRequested+=()=>jinzhong++;
        ui.MobileWuxiangRequested+=()=>{_requests++;ui.ObserveMobileWuxiang(shield with{Available=false,Status="busy"},false,true);};
        ui.ObserveMobileTumoDemo(owner,view);
        ui.ObserveMobileSelfSupport(new MobileSelfSupportState{Granted=true,Available=false,Status="weapon_required"},false,false);
        ui.ObserveMobileWuxiang(shield,true,false);
        Check(ui.ToggleMobileTumoDemo(),"original_K_opens_without_cast");await Frames();
        var panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");var scroll=Field<SourceScrollRegion>(ui,"_mobileBladeScroll");
        var buttons=Walk(panel).OfType<Button>().ToArray();
        Check(buttons.Count(b=>b.Name.ToString().StartsWith("MobileBladeActionSelect",StringComparison.Ordinal))==20&&
            buttons.Count(b=>b.Name=="MobileSelfSupportCast11043")==1&&buttons.Count(b=>b.Name=="MobileWuxiangCast11057")==1,"twenty_attack_plus_26_plus_53_exact_twenty_two_rows");
        var row=buttons.Single(b=>b.Name=="MobileWuxiangCast11057");
        Check(!row.Disabled&&_requests==0&&_selected==0,"ready_row_no_auto_cast_or_attack_selection");
        var point=await RevealBladeRow(panel,scroll,row);
        Check(scroll.Offset>0&&_requests==0,"original_slider_reveals_last_53_without_cast");
        await Click(row,point);await Frames();
        Check(_requests==1&&row.Disabled&&attacks==0&&jinzhong==0&&_selected==0,"one_real_ready_click_emits_only_self53_and_pending_disables");
        await Click(row,point);await Frames();
        Check(_requests==1,"second_real_click_while_pending_does_not_emit");
        foreach(var pair in new[]{("cooldown","冷却中"),("mana_insufficient","内力不足"),("weapon_required","需要装备锡杖"),("dead","死亡不可用")})
        {
          ui.ObserveMobileWuxiang(shield with{Available=false,Status=pair.Item1},false,false);await Frames();
          await Click(row,point);await Frames();
          Check(row.Disabled&&_requests==1&&Walk(panel).OfType<Label>().Any(l=>l.Text.Contains(pair.Item2,StringComparison.Ordinal)),"real_pointer_rejected_and_reason_visible_"+pair.Item1);
        }
        ui.ObserveMobileWuxiang(shield,true,false);await Frames();Check(!row.Disabled,"fresh_ready_view_reenables_same_retained_row");
        ui.CloseMobileTumoDemo();row.EmitSignal(Button.SignalName.Pressed);
        Check(!ui.MobileTumoDemoOpen&&_requests==1,"close_revokes_retained_old_53_callback");
        ui.QueueFree();await Frames();GD.Print("WUXIANG_RETAINED_MENU_FINALPASS "+_checks);GetTree().Quit(0);
      }
      catch(Exception e){GD.PushError("WUXIANG_RETAINED_MENU_FAIL "+e);GetTree().Quit(1);}
    }
}
