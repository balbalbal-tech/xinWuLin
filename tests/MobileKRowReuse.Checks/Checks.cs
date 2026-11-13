using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Jianxia2.Client.Business;
using RowFixture;
namespace Jianxia2.Client.UI
{
    // Test-only partial: invokes the complete production methods directly.
    // No production patch hooks, method extraction or copied pool algorithm.
    public partial class GameUi
    {
        internal static readonly List<string> Completed=new();
        internal static readonly List<object> Observations=new();
        private static int assertions;
        private static void Need(bool value,string message)
        {assertions++;if(!value)throw new InvalidOperationException("check:"+message);}
        private static Exception Capture(Action action)
        {try{action();}catch(Exception ex){return ex;}throw new InvalidOperationException("expected_exception");}
        private static GameUi Setup(params int[] ids)
        {
            var g=new GameUi();g._mobileCombatHudOwner=new object();
            g._mobileCombatShortcuts.Observe(g._mobileCombatHudOwner,ids);return g;
        }
        private static GameUi Open(params int[] ids)
        {var g=Setup(ids);Need(g.ToggleMobileCombatSkills(),"open");return g;}
        private static Control RowOf(GameUi g,int id)=>g._mobileCombatSkillRows.Single(r=>r.GetMeta("mobile_combat_skill_id").AsInt32()==id);
        private static Button ClickOf(Control row)=>Tree(row).OfType<Button>().Single();
        private static MobileCombatHudHint HintOf(Control row)=>ClickOf(row).GetNodeOrNull<MobileCombatHudHint>("MobileCombatLiveHint")!;
        private static void Observe(GameUi g,params int[] ids)=>g._mobileCombatShortcuts.Observe(g._mobileCombatHudOwner!,ids);
        private static void Case(string label,Action run)
        {
            Trace.Events.Clear();Callable.Pending.Clear();int before=assertions;run();
            Completed.Add(label);Observations.Add(new {label,assertions=assertions-before,managed_boundary_events=Trace.Events.Count});
            Console.WriteLine("PASS "+label);
        }
        private static int[] AllIds=>MobileCombatShortcutBook.Skills.Select(s=>s.Id).ToArray();
        internal static void RunChecks()
        {
#if CANDIDATE
            CandidateChecks();
#else
            Case("baseline_growth",()=>
            {
                var g=Open(AllIds);var p=g.LastPanel!;var old=g._mobileCombatSkillRows.ToArray();
                for(int i=0;i<2;i++)
                {
                    Need(g._mobileCombatShortcuts.Swap(g._mobileCombatHudOwner!,g._mobileCombatShortcuts.Epoch,35,(g._mobileCombatShortcuts.SlotOf(35)+1)%6),"accepted_swap");
                    g.RenderMobileCombatSkillRows();
                }
                Need(p.CloneCalls==18,"before_three_renders_clone_18");
                Need(p.GraphicRegistrationCalls==18&&p.HitRegistrationCalls==18,"double_registration_call_counts");
                Need(g._mobileCombatSkillRows.Count==6,"only_six_active");
                Need(old.All(r=>r.IsQueuedForDeletion()&&!r.IsInsideTree()),"old_nodes_detached_and_queued");
                // Counts describe this managed collaborator. Retention in the
                // production registries is established separately by source audit.
                g.CloseModal();
            });
#endif
        }
#if CANDIDATE
        private static void CandidateChecks()
        {
            Case("first_open",()=>
            {
                var g=Open(35,36);var p=g.LastPanel!;
                Need(p.CloneCalls==2&&g._mobileCombatSkillRowPool.Count==2,"lazy_two_rows");
                Need(g._mobileCombatSkillRows.Select(r=>r.GetMeta("mobile_combat_skill_id").AsInt32()).SequenceEqual(new[]{35,36}),"source_book_order");
                Need(RowOf(g,36).Position.Y==p.Template.Position.Y+100,"authored_grid_spacing");
                Need(g._mobileCombatSkillRows.All(r=>r.IsVisibleInTree()&&!ClickOf(r).Disabled&&ClickOf(r).Subscribers==1),"one_live_callback_each");
                Need(g.TestViewport.SizeChangedSubscribers==1,"one_actual_tooltip_resize_closure");
                g.CloseModal();
            });
            Case("repeat_swaps",()=>
            {
                var g=Open(AllIds);var p=g.LastPanel!;var initial=g._mobileCombatSkillRowPool.ToDictionary(x=>x.Key,x=>x.Value);
                for(int i=0;i<48;i++)
                {
                    ClickOf(RowOf(g,35)).EmitPressed();Need(p.Choice.Visible,"choice_open");
                    int destination=(g._mobileCombatShortcuts.SlotOf(35)+1)%6;
                    var cell=SourcePrefabView.ChildNamed(p.Choice,"BaseSkill"+(destination+1))!;
                    FirstButton(cell)!.EmitPressed();
                    Need(g._mobileCombatShortcuts.SlotOf(35)==destination,"actual_destination_handler_swapped");
                    Need(!p.Choice.Visible,"full_render_closes_choice");
                    Need(p.CloneCalls==6&&g._mobileCombatSkillRowPool.Count==6,"bounded_six");
                    Need(g._mobileCombatSkillRowPool.All(x=>ReferenceEquals(initial[x.Key],x.Value)),"all_identities_reused");
                    Need(g._mobileCombatSkillRows.All(r=>ClickOf(r).Subscribers==1),"no_pressed_accumulation");
                    Need(g._mobileCombatSkillClicks.Count<=13,"row_choice_destination_handlers_bounded");
                    Need(g._mobileCombatSkillRows.All(r=>ClickOf(r).GetChildren().OfType<MobileCombatHudHint>().Count()==1),"one_hint_per_row");
                    Need(SourcePrefabView.ChildComponent<Label>(RowOf(g,35),"$skillInfo")!.Text.Contains("快捷"+(destination+1),StringComparison.Ordinal),"new_slot_text");
                    Callable.Drain();
                }
                Need(p.GraphicRegistrationCalls==6&&p.HitRegistrationCalls==6,"only_six_double_registration_calls");
                Need(g.TestViewport.SizeChangedSubscribers==1,"one_resize_subscription");
                g.CloseModal();
            });
            Case("learned_shrink_expand",()=>
            {
                var g=Open(AllIds);var p=g.LastPanel!;var initial=g._mobileCombatSkillRowPool.ToDictionary(x=>x.Key,x=>x.Value);
                Observe(g,35);g.RenderMobileCombatSkillRows();
                Need(g._mobileCombatSkillRows.Count==1&&g._mobileCombatSkillRowPool.Count==6,"active_vs_retained");
                foreach(var pair in initial.Where(x=>x.Key!=35))
                {
                    Need(!pair.Value.Visible&&ClickOf(pair.Value).Disabled&&ClickOf(pair.Value).Subscribers==0,"hidden_disconnected");
                    Need(HintOf(pair.Value).Raw==""&&!g._mobileCombatSkillTooltipRows.ContainsKey(ClickOf(pair.Value)),"hidden_hint_retired");
                }
                Observe(g,35,38,41);g.RenderMobileCombatSkillRows();
                Need(p.CloneCalls==6,"expand_no_new_clone");
                Need(g._mobileCombatSkillRows.All(r=>ReferenceEquals(initial[r.GetMeta("mobile_combat_skill_id").AsInt32()],r)),"expand_same_id_rows");
                Need(g._mobileCombatSkillRows.Select(r=>r.GetMeta("mobile_combat_skill_id").AsInt32()).SequenceEqual(new[]{35,38,41}),"expanded_order");
                g.CloseModal();
            });
            Case("same_count_different_ids",()=>
            {
                var g=Open(35,36);var p=g.LastPanel!;var removed=RowOf(g,36);long version=g._mobileCombatSkillRowsRevision;
                Observe(g,35,46);g.RenderMobileCombatSkillRows(preserveChoice:true);
                Need(g._mobileCombatSkillRowsRevision>version,"fast_path_rejected_wrong_ids");
                Need(p.CloneCalls==3&&g._mobileCombatSkillRowPool.Count==3,"only_new_id_cloned");
                Need(!removed.Visible&&ClickOf(removed).Subscribers==0,"removed_id_inert");
                Need(g._mobileCombatSkillRows.Select(r=>r.GetMeta("mobile_combat_skill_id").AsInt32()).SequenceEqual(new[]{35,46}),"replacement_ids");
                g.CloseModal();
            });
            Case("held_press_rebind",()=>
            {
                var g=Open(35,36);var row=RowOf(g,35);var button=ClickOf(row);var hint=HintOf(row);
                var old=button.CapturePressed()!;button.ButtonPressed=true;Trace.Events.Clear();
                g.RenderMobileCombatSkillRows();
                int remove=Trace.Events.IndexOf(button.Identity+":unsubscribe");
                int notify=Trace.Events.IndexOf(button.Identity+":notification:"+Control.NotificationScrollBegin);
                int disable=Trace.Events.IndexOf(button.Identity+":disable");
                int clear=Trace.Events.IndexOf(hint.Identity+":hint-clear");
                int add=Trace.Events.IndexOf(button.Identity+":subscribe");
                Need(remove>=0&&remove<notify&&notify<disable&&disable<clear&&clear<add,"retire_request_order");
                Need(ReferenceEquals(RowOf(g,35),row),"same_button_owner");
                g._mobileCombatSkillDetailId=null;old();
                Need(g._mobileCombatSkillDetailId is null,"old_delegate_cannot_act");
                // Do not assert a native release event from the double's flag.
                g.CloseModal();
            });
            Case("stale_delegates",()=>
            {
                var g=Open(35,36);var old=ClickOf(RowOf(g,35)).CapturePressed()!;
                g.RenderMobileCombatSkillRows();old();Need(g._mobileCombatSkillDetailId is null,"same_epoch_revision");
                old=ClickOf(RowOf(g,35)).CapturePressed()!;
                Need(g._mobileCombatShortcuts.Swap(g._mobileCombatHudOwner!,g._mobileCombatShortcuts.Epoch,35,1),"swap");
                old();Need(g._mobileCombatSkillDetailId is null,"old_book_epoch");
                g.RenderMobileCombatSkillRows();old=ClickOf(RowOf(g,35)).CapturePressed()!;
                g._mobileCombatHudOwner=new object();Observe(g,35,36);old();Need(g._mobileCombatSkillDetailId is null,"old_owner");
                g.RenderMobileCombatSkillRows();old=ClickOf(RowOf(g,35)).CapturePressed()!;
                g.CloseMobileCombatSkills();Need(g.ToggleMobileCombatSkills(),"reopen");old();
                Need(g._mobileCombatSkillDetailId is null,"old_panel_callback");g.CloseModal();
            });
            Case("resource_fast_path",()=>
            {
                var g=Open(35,36);var p=g.LastPanel!;var row=RowOf(g,35);var button=ClickOf(row);
                button.EmitPressed();Need(p.Choice.Visible,"initial_choice");button.ButtonPressed=true;
                var callback=button.CapturePressed();long revision=g._mobileCombatSkillRowsRevision;int clones=p.CloneCalls;
                g.ResourceSuffix=" resource-B";Trace.Events.Clear();g.RenderMobileCombatSkillRows(preserveChoice:true);
                Need(g._mobileCombatSkillRowsRevision==revision&&ReferenceEquals(row,RowOf(g,35))&&p.CloneCalls==clones,"fast_keeps_identity");
                Need(ReferenceEquals(callback,button.CapturePressed())&&button.ButtonPressed,"fast_keeps_callback_and_double_press");
                Need(!Trace.Events.Any(e=>e==button.Identity+":unsubscribe"||e==button.Identity+":notification:"+Control.NotificationScrollBegin),"no_retire_request");
                Need(p.Choice.Visible&&g._mobileCombatSkillDetailId==35,"choice_preserved");
                Need(SourcePrefabView.ChildComponent<Label>(row,"$skillInfo")!.Text.Contains("resource-B",StringComparison.Ordinal),"resource_text_refreshed");
                g.CloseModal();
            });
            Case("scroll_cancel",()=>
            {
                var g=Open(35,36,46);var hidden=RowOf(g,46);Observe(g,35,36);g.RenderMobileCombatSkillRows();
                var active=g._mobileCombatSkillRows.Select(ClickOf).ToArray();var hiddenButton=ClickOf(hidden);
                foreach(var b in active)b.ButtonPressed=true;hiddenButton.ButtonPressed=true;
                Trace.Events.Clear();g._mobileCombatSkillScroll!.SetOffset(10);
                foreach(var b in active)Need(Trace.Events.Contains(b.Identity+":notification:"+Control.NotificationScrollBegin),"active_scroll_cancel_request");
                Need(!Trace.Events.Contains(hiddenButton.Identity+":notification:"+Control.NotificationScrollBegin),"no_hidden_row_scroll_iteration");
                int count=Trace.Events.Count;g._mobileCombatSkillScroll.SetOffset(10);Need(count==Trace.Events.Count,"same_offset_no_cancel");
                Need(g._mobileCombatSkillScroll.Maximum==80,"double_bounds_ignore_hidden");g.CloseModal();
            });
            Case("choice_lifecycle",()=>
            {
                var g=Open(35,36);var p=g.LastPanel!;ClickOf(RowOf(g,35)).EmitPressed();
                Need(g._mobileCombatSkillDetailId==35&&p.Choice.Visible,"selection");
                FirstButton(SourcePrefabView.ChildNamed(p.Choice,"$CloseBtn")!)!.EmitPressed();Need(!p.Choice.Visible,"choice_close_only");
                ClickOf(RowOf(g,35)).EmitPressed();
                var oldDestination=FirstButton(SourcePrefabView.ChildNamed(p.Choice,"BaseSkill2")!)!.CapturePressed()!;
                Observe(g,36);g.RenderMobileCombatSkillRows();
                Need(g._mobileCombatSkillDetailId is null&&!SourcePrefabView.ChildNamed(p.Page,"$Tips")!.Visible,"lost_selection_hidden");
                long epoch=g._mobileCombatShortcuts.Epoch;oldDestination();Need(g._mobileCombatShortcuts.Epoch==epoch,"stale_destination_did_not_swap");
                g.CloseModal();
            });
            Case("tooltip_retirement",()=>
            {
                var g=Open(35,36);var oldPanel=g.LastPanel!;var hidden=RowOf(g,36);var hint=HintOf(hidden);
                Observe(g,35);g.RenderMobileCombatSkillRows();int count=hint.PresentCalls;
                Need(g._mobileCombatSkillTooltipRows.Count==1&&!g._mobileCombatSkillTooltipRows.ContainsKey(ClickOf(hidden)),"actual_tooltip_table_pruned");
                g.TestViewport.Resize();Need(hint.PresentCalls==count,"hidden_row_not_resized");
                var resize=g.TestViewport.CaptureSizeChanged()!;g.CloseModal();
                Need(g._mobileCombatSkillTooltipOwner is null&&g._mobileCombatSkillTooltipRows.Count==0&&g.TestViewport.SizeChangedSubscribers==0,"real_tooltip_exit_closure");
                Need(g.ToggleMobileCombatSkills(),"new_panel");var fresh=RowOf(g,35);count=HintOf(fresh).PresentCalls;resize();
                Need(HintOf(fresh).PresentCalls==count&&ReferenceEquals(g._mobileCombatSkillTooltipOwner,g.LastPanel),"old_resize_cannot_touch_new_owner");
                Need(!ReferenceEquals(oldPanel,g.LastPanel),"new_lifetime");g.CloseModal();
            });
            Case("generic_close",()=>
            {
                var g=Open(35,36);var old=g.LastPanel!;
                g.CloseModal();
                Need(g._mobileCombatSkillPanel is null&&g._mobileCombatSkillRowPool.Count==0&&g._mobileCombatSkillRows.Count==0,"tree_exit_clears_pool");
                Need(g._mobileCombatSkillClicks.Count==0&&g._mobileCombatSkillScroll is null&&g._mobileCombatSkillStatusScroll is null,"tree_exit_clears_callbacks_scroll");
                Need(g._mobileCombatSkillTooltipRows.Count==0&&g._mobileCombatSkillTooltipOwner is null,"actual_tooltip_exit_cleanup");
                Need(old.IsQueuedForDeletion()&&!old.IsInsideTree(),"close_collaborator_removed_view");
            });
            Case("late_old_exit",()=>
            {
                var g=Open(35,36);var old=g.LastPanel!;var exit=old.CaptureTreeExiting()!;
                g.CloseModal();Need(g.ToggleMobileCombatSkills(),"new_view");
                var fresh=g.LastPanel!;var row=RowOf(g,35);var scroll=g._mobileCombatSkillScroll;long revision=g._mobileCombatSkillRowsRevision;
                exit();Callable.Drain();
                Need(ReferenceEquals(g._mobileCombatSkillPanel,fresh)&&ReferenceEquals(RowOf(g,35),row)&&ReferenceEquals(scroll,g._mobileCombatSkillScroll),"late_exit_keeps_new_state");
                Need(g._mobileCombatSkillRowsRevision==revision&&ReferenceEquals(g._mobileCombatSkillTooltipOwner,fresh),"both_real_owner_checks");
                Need(g.TestViewport.SizeChangedSubscribers==1&&g._mobileCombatSkillTooltipRows.Count==2,"new_resize_subscription_kept");g.CloseModal();
            });
            Case("hide_and_reopen",()=>
            {
                var g=Open(35,36);var old=g.LastPanel!;var row=RowOf(g,35);var callback=ClickOf(row).CapturePressed()!;
                old.Visible=false;g.TestViewport.Resize();callback();
                Need(g._mobileCombatSkillDetailId is null,"hidden_row_action_blocked");
                Need(!HintOf(row).WouldPresentInDouble(),"hidden_hint_double_boundary");
                g.CloseMobileCombatSkills();Need(g.ToggleMobileCombatSkills(),"reopen");
                Need(!ReferenceEquals(old,g.LastPanel)&&!ReferenceEquals(row,RowOf(g,35))&&g.LastPanel!.CloneCalls==2,"new_panel_new_pool");
                callback();Need(g._mobileCombatSkillDetailId is null,"old_hidden_callback_blocked");g.CloseModal();
            });
            Case("broken_pool",()=>
            {
                foreach(string fault in new[]{"invalid","queued","detached","wrong_parent"})
                {
                    var g=Open(35,36);var p=g.LastPanel!;var row=RowOf(g,35);
                    switch(fault)
                    {
                        case "invalid":row.Valid=false;break;
                        case "queued":row.QueueFree();break;
                        case "detached":row.GetParent()!.RemoveChild(row);break;
                        case "wrong_parent":row.Reparent(p);break;
                    }
                    int count=p.CloneCalls;g.RenderMobileCombatSkillRows();
                    Need(!g.MobileCombatSkillsOpen&&g._mobileCombatSkillRowPool.Count==0,"broken_closes:"+fault);
                    Need(p.CloneCalls==count,"no_replacement_clone:"+fault);
                }
            });
            Case("clone_exception",()=>
            {
                foreach(bool partial in new[]{false,true})
                {
                    var g=Setup(35,36);var original=new InvalidOperationException("clone_fault");
                    g.ConfigurePanel=p=>{p.FailCloneOrdinal=2;p.PartialCloneFailure=partial;p.CloneFailure=original;};
                    var error=Capture(()=>g.ToggleMobileCombatSkills());var p=g.LastPanel!;
                    Need(ReferenceEquals(error,original),"original_clone_exception");
                    Need(!p.IsInsideTree()&&p.IsQueuedForDeletion()&&p.AttachedCloneRoots.All(r=>r.IsQueuedForDeletion()),"partial_view_removed_by_close");
                    Need(p.AttachedCloneRoots.Count==(partial?2:1),"specified_partial_boundary");
                    Need(g._mobileCombatSkillRowPool.Count==0&&g._mobileCombatSkillPanel is null,"state_retired_after_clone_error");
                    g.RenderMobileCombatSkillRows();Need(p.CloneCalls==2,"no_automatic_retry");
                }
                {
                    var g=Setup(35,36);var original=new InvalidOperationException("clone_fault");var cleanup=new IOException("close_fault");
                    g.ConfigurePanel=p=>{p.FailCloneOrdinal=2;p.PartialCloneFailure=true;p.CloneFailure=original;g.CloseFailure=cleanup;};
                    var error=Capture(()=>g.ToggleMobileCombatSkills());var p=g.LastPanel!;
                    Need(ReferenceEquals(error,original)&&ReferenceEquals(error.Data["MobileCombatSkillRowCleanupFailure"],cleanup),"cleanup_diagnostic_preserves_original");
                    Need(g._mobileCombatSkillPanel is null&&g._mobileCombatSkillRowPool.Count==0,"finally_invalidates_state");
                    Need(p.IsInsideTree()&&!p.IsQueuedForDeletion(),"failed_cleanup_not_claimed_destroyed");
                    g.RenderMobileCombatSkillRows();Need(p.CloneCalls==2,"no_retry_after_failed_cleanup");
                    g.CloseFailure=null;g.CloseModal();
                }
            });
            Case("capacity_bound",()=>
            {
                var g=Open(AllIds);var p=g.LastPanel!;
                var error=Capture(()=>g.GetMobileCombatSkillRow(p,p.Template,p.Grid,999));
                Need(error is InvalidDataException&&error.Message=="mobile_combat_skill_row_capacity","explicit_capacity_guard");
                Need(p.CloneCalls==6&&!g.MobileCombatSkillsOpen&&g._mobileCombatSkillRowPool.Count==0,"no_seventh_clone");
            });
        }
#endif
    }
}
