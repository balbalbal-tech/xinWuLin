using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    internal sealed record Group(string Label,int Assertions);
    internal static readonly List<Group> Groups=[];
    internal static readonly List<string> Details=[];
    private static int count;
    private static void Check(bool ok,string label)
    {if(!ok)throw new InvalidOperationException(label);count++;Details.Add(label);}
    private static void Case(string label,Action test)
    {count=0;test();if(count==0)throw new InvalidOperationException("empty_group");Groups.Add(new(label,count));Console.WriteLine("PASS "+label);}
    private sealed record Session(GameUi Ui,SourcePrefabView Panel,SourcePrefabView Tip,Button Cell,Control Reading,CombatTestItemSelectionView Selection,CombatTestItemSnapshot Item,CombatTestState State);
    private static Session Install(GameUi u)
    {
        u.Page="adventure";u._section="combat-test-items";u.ModalOpen=true;u.Valid=true;u.Queued=false;u.Inside=true;
        var modal=new Control{Name="modal"};u.AddChild(modal);u._modal=modal;
        var panel=new SourcePrefabView{Name="panel"};modal.AddChild(panel);u._sourcePanel=u._combatItemsPanel=panel;
        var cell=new Button{Name="cell",FocusMode=FocusModeEnum.None};panel.AddChild(cell);
        var tip=new SourcePrefabView{Name="tip"};modal.AddChild(tip);u._sourceItemTip=tip;
        var reading=new Control{Name="reading"};tip.AddChild(reading);
        var selection=new CombatTestItemSelectionView{Name="selection"};cell.AddChild(selection);u._combatItemSelection=selection;
        var item=new CombatTestItemSnapshot{InstanceId=3,Generation=1,Name="provided equipment",Genre=0,Quantity=1,MaximumStack=1,BagCell=0,AllowedEquipmentSlot=2};
        var state=new CombatTestState{Enabled=true,CharacterId=11,Generation=2,Revision=7,Items=[item],InventoryFreeCells=63};
        u._combatItemsState=state;u._combatItemsTipItem=item;u._combatItemsEpoch+=10;u._combatItemsPage=1;u._combatItemsBusy=false;
        u._combatItemsButtons.Add(cell);u._combatItemsKeyboardButtons.Add(cell);u._combatItemsKeyboardEntryButtons.Add(cell);
        var action=new Button{Name="action"};tip.AddChild(action);u._combatItemsTipButtons.Add(action);
        var next=new Button{Name="next",FocusMode=FocusModeEnum.None};u._combatItemsNext=next;panel.AddChild(next);
        var previous=new Button{Name="previous",Disabled=true,FocusMode=FocusModeEnum.None};u._combatItemsPrevious=previous;panel.AddChild(previous);
        u._combatItemsReturnFocus=cell;u._combatItemsReturnPanel=panel;u._combatItemsReturnItem=item;u._combatItemsReturnEpoch=u._combatItemsEpoch;
        u.GetViewport().Focus=reading;u.GetViewport().Calls.Clear();
        return new(u,panel,tip,cell,reading,selection,item,state);
    }
    private static Session Seed()=>Install(new GameUi{Name="ui"});
    private bool ReturnRetired()=>_combatItemsReturnFocus is null&&_combatItemsReturnPanel is null&&_combatItemsReturnItem is null&&_combatItemsReturnEpoch==0;
    private static void NoDetail(Session s)
    {
        // Controlled supplied state; does not call a native constructor or Show/Render.
        s.Ui._sourceItemTip=null;s.Ui._combatItemsTipItem=null;s.Ui._combatItemsTipButtons.Clear();
        s.Cell.FocusMode=FocusModeEnum.All;s.Ui.GetViewport().Focus=null;
    }
    internal static void Run()
    {
        Case("close_top_details_then_bag",()=>{
            var s=Seed();var u=s.Ui;int requests=0;u.CombatTestItemActionRequested+=(_,_,_)=>requests++;
            u.CloseCombatTestItemsTop();
            Check(u.CombatTestItemsOpen&&ReferenceEquals(u._combatItemsState,s.State)&&u.ModalCloseCalls==0,"first_close_keeps_current_bag_snapshot");
            Check(u._sourceItemTip is null&&s.Tip.QueueCalls==1&&u._combatItemsTipButtons.Count==0&&u.ReturnRetired(),"first_close_retires_tip_return_state");
            Check(s.Reading.ReleaseCalls==1&&s.Cell.HasFocus()&&s.Cell.GrabCalls==1,"first_close_restores_original_cell");
            Check(s.Selection.HideCalls==1&&s.Selection.QueueCalls==1&&u._combatItemSelection is null,"first_close_retires_selection");
            u.CloseCombatTestItemsTop();
            Check(!u.CombatTestItemsOpen&&u.ModalCloseCalls==1&&u._combatItemsState is null,"second_close_retires_owned_bag");
            Check(requests==0&&u.ActionSubscriptions==1,"close_path_never_dispatches_item_action");
        });
        Case("return_focus_eligibility_matrix",()=>{
            var eligible=Seed();eligible.Ui.CloseCombatTestItemDetails(eligible.Tip,true);
            Check(eligible.Cell.HasFocus(),"eligible_exact_cell_restored");
            Check(eligible.Ui._combatItemsNext?.FocusMode==FocusModeEnum.All&&eligible.Ui._combatItemsPrevious?.FocusMode==FocusModeEnum.None,"page_focus_modes_restore_with_disabled_boundary");
            var changes=new (string Name,Action<Session> Apply)[]
            {
                ("invalid",s=>s.Cell.Valid=false),("queued",s=>s.Cell.Queued=true),
                ("detached",s=>s.Cell.Detach()),("hidden",s=>s.Cell.Visible=false),
                ("disabled",s=>s.Cell.Disabled=true),("wrong_panel",s=>s.Ui._combatItemsReturnPanel=new SourcePrefabView()),
                ("wrong_epoch",s=>s.Ui._combatItemsReturnEpoch--),("removed_item",s=>s.Ui._combatItemsState=s.State with{Items=[]}),
                ("unregistered",s=>s.Ui._combatItemsKeyboardButtons.Clear()),("busy",s=>s.Ui._combatItemsBusy=true)
            };
            foreach(var (name,apply) in changes)
            {
                var s=Seed();apply(s);s.Ui.CloseCombatTestItemDetails(s.Tip,true);
                Check(s.Cell.GrabCalls==0,"reject_"+name+"_no_focus_grab");
                Check(s.Tip.QueueCalls==1&&s.Ui._sourceItemTip is null&&s.Ui.ReturnRetired(),"reject_"+name+"_still_retires_owned_tip");
            }
        });
        Case("unrelated_or_newer_focus_not_stolen",()=>{
            var empty=Seed();empty.Ui.GetViewport().Focus=null;bool retiredBeforeQueue=false;
            empty.Tip.OnQueueFree=()=>retiredBeforeQueue=empty.Ui._sourceItemTip is null&&empty.Ui.ReturnRetired();
            empty.Ui.CloseCombatTestItemDetails(empty.Tip,true);
            Check(empty.Cell.HasFocus()&&empty.Reading.ReleaseCalls==0,"no_existing_focus_returns_to_cell");
            Check(retiredBeforeQueue&&empty.Ui.GetViewport().Calls.SequenceEqual(new[]{"hide:selection","queue:selection","queue:tip","grab:cell"}),"retirement_precedes_tip_queue_and_focus");
            var root=Seed();root.Ui.GetViewport().Focus=root.Tip;root.Ui.CloseCombatTestItemDetails(root.Tip,true);
            Check(root.Tip.ReleaseCalls==1&&root.Cell.HasFocus(),"tip_root_focus_is_released_and_restored");
            Check(root.Ui.GetViewport().Calls[0]=="release:tip","tip_focus_release_precedes_retirement");
            var other=Seed();var foreign=new Control{Name="foreign"};other.Ui.AddChild(foreign);other.Ui.GetViewport().Focus=foreign;other.Ui.CloseCombatTestItemDetails(other.Tip,true);
            Check(foreign.HasFocus()&&foreign.ReleaseCalls==0&&other.Cell.GrabCalls==0,"unrelated_focus_is_not_displaced");
            Check(other.Tip.QueueCalls==1&&other.Ui.ReturnRetired(),"unrelated_focus_does_not_block_tip_retirement");
            var newer=Seed();var replacement=new Control{Name="newer"};newer.Ui.AddChild(replacement);
            newer.Tip.OnQueueFree=()=>replacement.GrabFocus();newer.Ui.CloseCombatTestItemDetails(newer.Tip,true);
            Check(newer.Reading.ReleaseCalls==1&&replacement.HasFocus()&&newer.Cell.GrabCalls==0,"controlled_newer_focus_during_queue_is_not_stolen");
            Check(newer.Ui.GetViewport().Calls.SequenceEqual(new[]{"release:reading","hide:selection","queue:selection","queue:tip","grab:newer"}),"controlled_queue_hook_order_is_explicit");
        });
        Case("late_tip_and_closed_ui_noop",()=>{
            var s=Seed();var replacement=new SourcePrefabView{Name="new-tip"};s.Ui.AddChild(replacement);s.Ui._sourceItemTip=replacement;
            s.Ui.CloseCombatTestItemDetails(s.Tip,true);
            Check(ReferenceEquals(s.Ui._sourceItemTip,replacement)&&s.Tip.QueueCalls==0&&s.Ui.GetViewport().Calls.Count==0,"late_old_tip_does_not_touch_new_tip");
            Check(ReferenceEquals(s.Ui._combatItemsReturnFocus,s.Cell)&&s.Ui._combatItemsTipButtons.Count==1,"late_old_tip_preserves_new_owner_state");
            var queued=Seed();queued.Tip.Queued=true;queued.Ui.CloseCombatTestItemDetails(queued.Tip,true);
            Check(ReferenceEquals(queued.Ui._sourceItemTip,queued.Tip)&&queued.Tip.QueueCalls==0,"queued_tip_callback_is_noop");
            var invalid=Seed();invalid.Tip.Valid=false;invalid.Ui.CloseCombatTestItemDetails(invalid.Tip,true);
            Check(ReferenceEquals(invalid.Ui._sourceItemTip,invalid.Tip)&&invalid.Tip.QueueCalls==0,"invalid_tip_callback_is_noop");
            var closed=Seed();closed.Ui._section="another-modal";closed.Ui.CloseCombatTestItemsTop();
            Check(closed.Ui.ModalCloseCalls==0&&ReferenceEquals(closed.Ui._sourceItemTip,closed.Tip),"close_top_does_not_close_other_modal");
            var replaced=Seed();replaced.Ui._sourcePanel=new SourcePrefabView();replaced.Ui.CloseCombatTestItemsTop();
            Check(replaced.Ui.ModalCloseCalls==0&&ReferenceEquals(replaced.Ui._combatItemsState,replaced.State),"close_top_rejects_replaced_panel");
        });
        Case("reset_retires_state_and_new_owner_is_independent",()=>{
            var s=Seed();var u=s.Ui;long epoch=u._combatItemsEpoch;u.ResetCombatTestItems();
            Check(u._combatItemsState is null&&u._combatItemsPanel is null&&u._combatItemsEpoch==epoch+1&&!u._combatItemsBusy&&u.ReturnRetired(),"reset_retires_snapshot_panel_epoch_return_state");
            Check(u._combatItemsButtons.Count==0&&u._combatItemsKeyboardButtons.Count==0&&u._combatItemsKeyboardEntryButtons.Count==0&&u._combatItemsTipButtons.Count==0&&u._combatItemsNext is null&&u._combatItemsPrevious is null&&u._combatItemsTipItem is null,"reset_clears_button_and_item_registries");
            Check(u.RoleResetCalls==1&&u.ModalCloseCalls==1&&u.GetViewport().Calls.SequenceEqual(new[]{"reset-role","hide:selection","queue:selection","close-modal"}),"reset_order_and_modal_boundary_are_recorded");
            Check(u._combatItemsPage==1&&s.Selection.HideCalls==1&&s.Selection.QueueCalls==1,"reset_preserves_page_field_and_retires_selection");
            var fresh=Install(u);u.CloseCombatTestItemDetails(s.Tip,true);
            Check(ReferenceEquals(u._sourceItemTip,fresh.Tip)&&ReferenceEquals(u._combatItemsState,fresh.State)&&fresh.Tip.QueueCalls==0&&u._combatItemsKeyboardButtons.Count==1,"old_tip_cannot_clear_manually_installed_new_owner");
            var other=Seed();other.Ui._section="another-modal";other.Ui.ResetCombatTestItems();
            Check(other.Ui.ModalCloseCalls==0&&other.Ui._combatItemsState is null&&other.Ui.RoleResetCalls==1,"reset_without_owned_modal_only_retires_local_state");
        });
        Case("keyboard_entry_is_current_synchronous_and_bounded",()=>{
            var s=Seed();NoDetail(s);
            var hidden=new Button{Name="hidden",Visible=false};s.Panel.AddChild(hidden);
            var foreign=new Button{Name="foreign-entry"};s.Ui.AddChild(foreign);
            var disabled=new Button{Name="disabled",Disabled=true};s.Panel.AddChild(disabled);
            s.Ui._combatItemsKeyboardEntryButtons.InsertRange(0,new[]{hidden,foreign,disabled});
            Check(s.Ui.FocusCombatTestItemsForKeyboard(s.State)&&s.Cell.HasFocus()&&s.Cell.GrabCalls==1,"keyboard_skips_ineligible_entries_and_selects_current_cell");
            Check(hidden.GrabCalls==0&&foreign.GrabCalls==0&&disabled.GrabCalls==0,"keyboard_never_grabs_rejected_entry");
            var changes=new (string Name,Action<Session> Apply)[]
            {
                ("busy",x=>x.Ui._combatItemsBusy=true),("text_focused",x=>x.Ui.TextFocused=true),
                ("queued_panel",x=>x.Panel.Queued=true),("invalid_ui",x=>x.Ui.Valid=false),
                ("closed_modal",x=>x.Ui.ModalOpen=false),("replaced_source",x=>x.Ui._sourcePanel=new SourcePrefabView()),
                ("detail_open",x=>x.Ui._sourceItemTip=x.Tip),("no_entry",x=>x.Ui._combatItemsKeyboardEntryButtons.Clear())
            };
            foreach(var (name,apply) in changes)
            {
                var x=Seed();NoDetail(x);apply(x);
                Check(!x.Ui.FocusCombatTestItemsForKeyboard(x.State)&&x.Cell.GrabCalls==0,"keyboard_reject_"+name);
            }
            var old=Seed();NoDetail(old);
            Check(!old.Ui.FocusCombatTestItemsForKeyboard(old.State with{})&&old.Cell.GrabCalls==0,"keyboard_rejects_equal_but_not_identical_snapshot");
            var failed=Seed();NoDetail(failed);failed.Cell.GrabEnabled=false;
            Check(!failed.Ui.FocusCombatTestItemsForKeyboard(failed.State)&&failed.Cell.GrabCalls==1,"keyboard_reports_actual_controlled_focus_failure");
        });
    }
}
