using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Original retained NPC prefab and actual Viewport pointer dispatch. The contact
// snapshot and claim callback are synthetic; no inventory or server is modified.
public partial class MobileFemaleOptionDragProbe : Node
{
    private GameUi _ui=null!;
    private int _checks,_claims;
    private uint _claimedType;
    private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);_checks++;GD.Print("FEMALE_OPTION_DRAG_PASS "+name);}
    private async Task Frames(int count=3){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private static IEnumerable<Node> Walk(Node n){yield return n;foreach(Node c in n.GetChildren())foreach(var item in Walk(c))yield return item;}
    private SourcePrefabView Panel=>Walk(_ui).OfType<SourcePrefabView>().Single(p=>!p.IsQueuedForDeletion());
    private SourceScrollRegion Scroll=>Walk(Panel).OfType<SourceScrollRegion>().Single(s=>s.Name=="FemaleEquipmentOptionsScroll");
    private Button Row=>Walk(Panel).OfType<Button>().Single(b=>b.Name=="FemaleEquipment1012");
    private Button[] Claims=>Walk(Panel).OfType<Button>().Where(b=>b.Name=="FemaleEquipment1012"||b.Name=="FemaleEquipment1014"||b.Name=="FemaleEquipment1004").ToArray();
    private Vector2 Point()
    {
        Rect2 Rect(Control c)=>c.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,c.Size);
        var clip=Rect(Row).Intersection(Rect(Scroll)).Intersection(GetViewport().GetVisibleRect());
        Check(clip.Size.X>20&&clip.Size.Y>20,"actual_female_row_has_visible_pointer_area");return clip.GetCenter();
    }
    private void Open()
    {
        _ui.CloseModal();
        var state=new MobileFemaleEquipmentState{Enabled=true,Saved=true,ContactToken="synthetic-confirmed-contact",
            Items=MobileFemaleEquipmentCatalog.Entries.Select(e=>new MobileFemaleEquipmentStatus{Ordinal=e.Ordinal,Type=e.Type,CanClaim=true}).ToArray()};
        _ui.ShowMobileFemaleEquipment(new(MobileFemaleEquipmentLoadState.Ready,state,""),new object(),"测试女侠",true,
            type=>{_claims++;_claimedType=type;return true;},()=>_ui.CloseMobileFemaleEquipment());
    }
    private void Move(Vector2 p,bool down,Vector2 relative=default)=>GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p,Relative=relative,ButtonMask=down?MouseButtonMask.Left:0},true);
    private void Mouse(Vector2 p,bool pressed)=>GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=pressed,ButtonMask=pressed?MouseButtonMask.Left:0},true);
    private Vector2 Delta(Vector2 pixels)=>GetViewport().GetScreenTransform().AffineInverse().BasisXform(pixels);
    private async Task Gesture(Vector2 p,Vector2 delta)
    {GetViewport().GuiReleaseFocus();Move(p,false);await Frames(1);Mouse(p,true);await Frames(1);Move(p+delta,true,delta);await Frames(1);Mouse(p+delta,false);await Frames();}
    public override async void _Ready()
    {
        try
        {
            Check(DisplayServer.GetName()=="headless","actual_headless_pointer_nodes");
            GetWindow().ContentScaleSize=Vector2I.Zero;GetWindow().Size=new(960,600);
            _ui=new GameUi{WantedEnvelopeProbeOnly=true};AddChild(_ui);_ui.SetProcess(false);_ui.PrepareCombatTestNpcUiFixture();await Frames();
            Open();await Frames();
            Check(_ui.MobileFemaleEquipmentOpen&&Panel.SourcePath=="Assets/Resources/NpcMainWindow.prefab","female_menu_uses_original_retained_npc_prefab");
            Check(Claims.Length==3&&Claims.All(b=>!b.Disabled)&&Row.MouseFilter==Control.MouseFilterEnum.Stop,"actual_three_claim_buttons_keep_original_stop_filter");
            int before=_claims;var p=Point();await Gesture(p,Vector2.Zero);
            Check(_claims==before+1&&_claimedType==1012&&Claims.All(b=>b.Disabled),"short_click_claims_once_and_preserves_pending_disable");
            before=_claims;await Gesture(p,Vector2.Zero);Check(_claims==before&&Row.Disabled,"disabled_pending_cannot_claim_again");
            Open();await Frames();p=Point();before=_claims;await Gesture(p,Delta(new(0,-12)));
            Check(_claims==before&&Claims.All(b=>!b.Disabled),"vertical_row_drag_never_claims_or_changes_pending");
            Scroll.SetOffset(0);await Frames();p=Point();await Gesture(p,Delta(new(20,0)));
            Check(_claims==before&&Claims.All(b=>!b.Disabled),"horizontal_row_drag_does_not_claim");
            await Gesture(p,Delta(new(2,-2)));Check(_claims==before+1&&Row.Disabled,"subthreshold_pointer_motion_keeps_short_click");
            Open();await Frames();p=Point();_ui.ShowMobileFemaleEquipmentError("服务器请求待确认");before=_claims;await Gesture(p,Vector2.Zero);
            Check(_claims==before&&Claims.All(b=>b.Disabled),"actual_error_disabled_gate_still_blocks_claim");
            Open();await Frames();p=Point();before=_claims;Move(p,false);Mouse(p,true);await Frames(1);Open();await Frames();Mouse(p,false);await Frames();
            Check(_claims==before,"replaced_contact_token_drops_old_pressed_release");
            p=Point();await Gesture(p,Vector2.Zero);Check(_claims==before+1&&_claimedType==1012,"new_contact_short_click_recovers");
            _ui.CloseMobileFemaleEquipment();await Frames();Check(!_ui.MobileFemaleEquipmentOpen&&!_ui.ModalOpen,"close_retires_panel_and_pointer_context");
            GD.Print("FEMALE_OPTION_DRAG_COMPLETE checks="+_checks+" actual source nodes and pointer input; synthetic contact; no Host or GUI visual acceptance");GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("FEMALE_OPTION_DRAG_FAILURE "+e);GetTree().Quit(1);}
    }
}
