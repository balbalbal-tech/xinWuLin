using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Reflection;
namespace Jianxia2.Client.QA;

// Real retained controls and pointer input with synthetic validated snapshots.
// No server, socket, durable inventory or receipt success is simulated by this probe.
public partial class MobileRootMedicineQuickUseProbe : Node
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private int _checks;
    private static T Field<T>(object value, string name) => (T)value.GetType().GetField(name, Private)!.GetValue(value)!;
    private static void Set(object value, string name, object field) => value.GetType().GetField(name, Private)!.SetValue(value, field);
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); ++_checks; GD.Print("ROOT_MEDICINE_QUICK_UI_PASS " + name); }
    private async Task Frames(int count=3)
    { for(int i=0;i<count;i++) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame); }
    private async Task Click(Button button)
    {
        var position=button.GetGlobalTransformWithCanvas()*(button.Size/2);
        if(!GetViewport().GetVisibleRect().HasPoint(position))throw new InvalidDataException("medicine_quick_pointer_outside_viewport");
        foreach(bool down in new[]{true,false})
        { GetViewport().PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=down,Position=position,GlobalPosition=position,ButtonMask=down?MouseButtonMask.Left:0},true); await Frames(1); }
    }
    public override async void _Ready()
    {
        try
        {
            GetWindow().Size=new Vector2I(960,600);GetWindow().ContentScaleSize=Vector2I.Zero;
            var ui=new GameUi{WantedEnvelopeProbeOnly=true,MouseFilter=Control.MouseFilterEnum.Ignore};AddChild(ui);ui.SetProcess(false);
            typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly",Private)!.SetValue(ui,false);
            typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui,"adventure");ui.Theme=Ui.MakeTheme();Ui.Fill(ui);
            var page=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};var modal=new Control{Visible=false,MouseFilter=Control.MouseFilterEnum.Stop};
            ui.AddChild(page);Ui.Fill(page);ui.AddChild(modal);Ui.Fill(modal);Set(ui,"_page",page);Set(ui,"_modal",modal);
            object owner=new(),hero=new();int uses=0,bagUses=0;long used=0,hp=40,mp=30;bool idle=true;
            MobileRootMedicineItem Item(long id,uint slot)=>new(id,1,MobileRootMedicineContract.WireGuid(42,id),MobileRootMedicineContract.WireGuid(42,id),1,slot,
                MobileRootMedicineContract.InitialQuantity(id),MobileRootMedicineContract.IsHp(id)?34501u:34511u);
            var state=new MobileRootMedicineState{CharacterId=42,Generation=1,MovementSession=new('a',32),MapId=8,StateSequence=2,Revision=1,
                PlayerRevision=2,PositionRevision=1,Granted=true,Saved=true,Hp=40,MaxHp=105,Mp=30,MaxMp=110,Items=[Item(4,3),Item(5,8),Item(6,12),Item(7,18)]};
            RootMedicineSnapshot snapshot=new(MobileMedicineLoadState.Ready,state,false,"");
            bool CanUse(MobileRootMedicineItem item)=>idle&&hp>0&&!snapshot.Pending&&(MobileRootMedicineContract.IsHp(item.SourceInstanceId)?hp<105:mp<110);
            void Observe()=>ui.ObserveMobileRootMedicine(owner,hero,owner,snapshot,false,hp,105,mp,110,CanUse,()=>false,
                (_,_)=>{++bagUses;return false;},(item,revision)=>{
                    Check(ReferenceEquals(item,state.Items.Single(i=>i.SourceInstanceId==item.SourceInstanceId))&&revision==state.Revision,"callback_exact_current_item_and_revision");
                    ++uses;used=item.SourceInstanceId;snapshot=snapshot with{State=MobileMedicineLoadState.Loading,Pending=true};Observe();return true;});
            Control Slot(int index)=>Field<List<Control>>(ui,"_rootMedicineQuickSlots")[index];
            Button Button(int index)=>Slot(index).GetChildren().OfType<Button>().First();
            Rect2 Rect(Control control)=>control.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,control.Size);
            Observe();await Frames();
            Check(Button(0).IsVisibleInTree()&&Button(1).IsVisibleInTree()&&!Button(0).Disabled&&!Button(1).Disabled,"both_retained_controls_ready_without_bag");
            Check(Button(0).TooltipText.Contains("NEW HP")&&Button(1).TooltipText.Contains("NEW MP")&&Button(0).TooltipText.Contains("100"),"new_labels_and_total99plus1_quantity");
            Check(GetViewport().GetVisibleRect().Encloses(Rect(Button(0)))&&GetViewport().GetVisibleRect().Encloses(Rect(Button(1)))&&!Rect(Button(0)).Intersects(Rect(Button(1))),"desktop_controls_visible_and_nonoverlapping");
            await Click(Button(0));Check(uses==1&&used==4&&bagUses==0&&snapshot.Pending,"real_pointer_submits_only_one_quick_HP_request");
            Check(hp==40&&mp==30&&state.Items.Sum(i=>(long)i.Count)==200&&Button(0).TooltipText.Contains("100"),"pending_never_optimistically_changes_count_or_resources");
            await Click(Button(0));Button(1).EmitSignal(Godot.Button.SignalName.Pressed);
            Check(uses==1&&Button(0).Disabled&&Button(1).Disabled,"repeated_HP_and_cross_kind_MP_block_while_pending");
            snapshot=snapshot with{Error="root_medicine_waiting_for_completion"};Observe();await Frames();
            Check(Button(0).Disabled&&Button(1).Disabled&&uses==1,"uncertain_completion_never_retries");
            hp=103;state=state with{StateSequence=3,Revision=2,PlayerRevision=3,Hp=103,HpUsed=1,Items=[state.Items[0] with{Count=98},state.Items[1],state.Items[2],state.Items[3]]};
            snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();await Frames();
            Check(Button(0).TooltipText.Contains("99")&&!Button(0).Disabled&&uses==1,"confirmed_snapshot_updates_total_without_automatic_use");
            hp=105;Observe();Check(Button(0).Disabled&&!Button(1).Disabled&&Button(0).TooltipText.Contains("HP已满"),"full_HP_blocks_only_HP");
            hp=0;Observe();Check(Button(0).Disabled&&Button(1).Disabled&&Button(1).TooltipText.Contains("已死亡"),"death_blocks_both_existing_controls");
            hp=40;idle=false;Observe();Check(Button(0).Disabled&&Button(1).Disabled,"moving_or_casting_disables_both");
            idle=true;Observe();modal.Visible=true;Button(1).EmitSignal(Godot.Button.SignalName.Pressed);
            Check(uses==1,"modal_guard_blocks_even_before_next_observation");Observe();Check(!Button(0).IsVisibleInTree(),"modal_hides_quick_controls");
            modal.Visible=false;Observe();await Frames();
            var text=new LineEdit();page.AddChild(text);text.GrabFocus();await Frames();Button(1).EmitSignal(Godot.Button.SignalName.Pressed);
            Check(uses==1,"text_focus_blocks_quick_callback");text.ReleaseFocus();text.QueueFree();Observe();await Frames();
            state=state with{StateSequence=4,Revision=100,HpUsed=99,Items=state.Items.Where(i=>i.SourceInstanceId!=4).ToArray()};
            snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();await Frames();
            Check(MobileRootMedicineContract.IsStateValid(state)&&Button(0).TooltipText.Contains("总数：1"),"confirmed_first_stack_depletion_selects_surviving_stack");
            await Click(Button(0));Check(uses==2&&used==5,"next_explicit_pointer_uses_second_HP_stack_only_once");
            state=state with{StateSequence=5,Revision=101,HpUsed=100,Items=state.Items.Where(i=>i.SourceInstanceId!=5).ToArray()};
            snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();await Frames();
            Check(Button(0).Disabled&&Button(0).TooltipText.Contains("耗尽")&&!Button(1).Disabled,"confirmed_HP_exhaustion_preserves_MP_ready");
            await Click(Button(1));Check(uses==3&&used==6&&mp==30,"explicit_MP_pointer_submits_without_local_restore");
            snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();var oldButton=Button(1);owner=new object();hero=new object();Observe();
            oldButton.EmitSignal(Godot.Button.SignalName.Pressed);Check(uses==3,"old_owner_button_revoked_immediately");await Frames();
            GetWindow().Size=new Vector2I(640,600);Observe();await Frames();
            Check(GetViewport().GetVisibleRect().Encloses(Rect(Button(0)))&&GetViewport().GetVisibleRect().Encloses(Rect(Button(1)))&&!Rect(Button(0)).Intersects(Rect(Button(1))),"narrow_controls_reflow_inside_viewport");
            var resetButton=Button(1);ui.ResetMobileRootMedicine();resetButton.EmitSignal(Godot.Button.SignalName.Pressed);
            Check(uses==3&&Field<List<Control>>(ui,"_rootMedicineQuickSlots").Count==0,"scope_reset_removes_HUD_and_revokes_old_callback");
            GD.Print("ROOT_MEDICINE_QUICK_UI_FINALPASS "+_checks);GetTree().Quit();
        }
        catch(Exception error){GD.PushError(error.ToString());GetTree().Quit(1);}
    }
}
