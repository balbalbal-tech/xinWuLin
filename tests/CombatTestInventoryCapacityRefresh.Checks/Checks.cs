using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    internal sealed record Group(string Label,int Assertions);
    internal static readonly List<Group> Groups=[];
    internal static readonly List<string> Details=[];
    private static int count;
    private static void Check(bool value,string detail)
    { if(!value)throw new InvalidOperationException(detail);count++;Details.Add(detail); }
    private static void Case(string label,Action test)
    { count=0;test();if(count==0)throw new InvalidOperationException("empty_case");Groups.Add(new(label,count));Console.WriteLine("PASS "+label); }
    private static CombatTestState Empty()=>new(){Enabled=true,CharacterId=11,Generation=2,Revision=7,ActorRevision=9,PlayerRevision=13,Hp=10,Level=1,InventoryFreeCells=64,InventoryMaximumWeight=1000};
    private static CombatTestItemSnapshot Item()=>new(){InstanceId=3,Generation=1,Name="provided equipment",Genre=0,Quantity=1,MaximumStack=1,Weight=1000,BagCell=0,AllowedEquipmentSlot=2,CanEquip=true};
    private static GameUi Seed(CombatTestState state)=>new(state);
    internal static void Run()
    {
#if BEFORE
        Case("current_owner_max_only_update_retains_old_summary",()=>{
            var old=Empty();var u=Seed(old);var next=old with{Revision=8,InventoryMaximumWeight=2000};
            Check(CombatTestItemGate.ValidInventory(old)&&CombatTestItemGate.ValidInventory(next),"provided_old_and_next_inventory_valid");
            u.ObserveCombatTestItems(next);
            Check(ReferenceEquals(u._combatItemsState,next),"before_stores_new_snapshot");
            Check(u.RenderCalls==0&&ReferenceEquals(u.Rendered,old),"before_does_not_refresh_capacity_snapshot");
            Check(u.Summary.Contains("0/1000")&&!u.Summary.Contains("0/2000"),"before_summary_retains_prior_limit");
        });
#else
        Case("max_increase_refreshes_once",()=>{
            var old=Empty();var next=old with{Revision=8,InventoryMaximumWeight=2000};var u=Seed(old);
            string a=JsonSerializer.Serialize(old),b=JsonSerializer.Serialize(next);
            u.ObserveCombatTestItems(next);
            Check(u.RenderCalls==1&&ReferenceEquals(u.Rendered,next),"increase_renders_supplied_snapshot_once");
            Check(u.Summary.Contains("0/2000 · 剩余 2000"),"increase_summary_uses_new_limit");
            Check(u.ResetCalls==0&&u.BusyCalls==0,"increase_keeps_admission_paths_unchanged");
            Check(JsonSerializer.Serialize(old)==a&&JsonSerializer.Serialize(next)==b,"increase_inputs_not_mutated");
        });
        Case("max_decrease_at_weight_limit_refreshes_once",()=>{
            var old=Empty() with{Items=[Item()],InventoryFreeCells=63,InventoryWeight=1000,InventoryMaximumWeight=2000};
            var next=old with{Revision=8,InventoryMaximumWeight=1000};var u=Seed(old);u.ObserveCombatTestItems(next);
            Check(u.RenderCalls==1&&ReferenceEquals(u.Rendered,next),"decrease_renders_supplied_snapshot");
            Check(u.Summary.Contains("1000/1000 · 已达负重上限"),"decrease_reports_new_limit_not_headroom");
            Check(ReferenceEquals(old.Items,next.Items)&&next.Items[0].CanEquip==old.Items[0].CanEquip,"decrease_does_not_rewrite_items_or_permissions");
        });
        Case("zero_weight_unknown_known_transitions",()=>{
            var old=Empty() with{InventoryMaximumWeight=0};var u=Seed(old);
            Check(u.Summary.Contains("尚未核验"),"zero_max_initial_summary_unknown");
            var known=old with{Revision=8,InventoryMaximumWeight=1000};u.ObserveCombatTestItems(known);
            Check(u.RenderCalls==1&&u.Summary.Contains("0/1000"),"unknown_to_known_refreshes");
            var unknown=known with{Revision=9,InventoryMaximumWeight=0};u.ObserveCombatTestItems(unknown);
            Check(u.RenderCalls==2&&u.Summary.Contains("尚未核验")&&!u.Summary.Contains("0/1000"),"known_to_unknown_withdraws_old_limit");
        });
        Case("same_max_repeated_observe_no_rebuild",()=>{
            var old=Empty();var u=Seed(old);var latest=old;
            for(int i=0;i<100;i++){latest=latest with{Revision=latest.Revision+1};u.ObserveCombatTestItems(latest);}
            Check(u.RenderCalls==0&&ReferenceEquals(u.Rendered,old),"same_capacity_no_rebuild_for_100_observations");
            Check(ReferenceEquals(u._combatItemsState,latest),"same_capacity_still_accepts_latest_snapshot");
            Check(u.ResetCalls==0&&u.BusyCalls==0,"same_capacity_no_owner_or_busy_side_effect");
        });
        Case("existing_items_freecells_weight_triggers_preserved",()=>{
            var old=Empty() with{Items=[Item()],InventoryFreeCells=63,InventoryWeight=1000,InventoryMaximumWeight=2000};
            var items=Seed(old);items.ObserveCombatTestItems(old with{Revision=8,Items=[Item() with{Name="new name"}]});
            Check(items.RenderCalls==1,"changed_item_still_rebuilds");
            var cells=Seed(old);cells.ObserveCombatTestItems(old with{Revision=8,Items=[],InventoryFreeCells=64,InventoryWeight=0});
            Check(cells.RenderCalls==1&&cells.Summary.Contains("空余 64 格"),"changed_slots_and_items_still_rebuild");
            var weight=Seed(old);weight.ObserveCombatTestItems(old with{Revision=8,InventoryWeight=999});
            Check(weight.RenderCalls==1&&weight.Summary.Contains("999/2000"),"changed_weight_still_rebuilds_without_invented_distribution");
        });
        Case("three_revision_regressions_rejected",()=>{
            var old=Empty();
            var test=Seed(old);test.ObserveCombatTestItems(old with{Revision=6,InventoryMaximumWeight=2000});
            Check(test.RenderCalls==0&&test.BusyCalls==1&&ReferenceEquals(test._combatItemsState,old),"test_revision_regression_rejected");
            var actor=Seed(old);actor.ObserveCombatTestItems(old with{ActorRevision=8,InventoryMaximumWeight=2000});
            Check(actor.RenderCalls==0&&actor.BusyCalls==1&&ReferenceEquals(actor._combatItemsState,old),"actor_revision_regression_rejected");
            var player=Seed(old);player.ObserveCombatTestItems(old with{PlayerRevision=12,InventoryMaximumWeight=2000});
            Check(player.RenderCalls==0&&player.BusyCalls==1&&ReferenceEquals(player._combatItemsState,old),"player_revision_regression_rejected");
        });
        Case("different_character_or_generation_resets",()=>{
            var old=Empty();var character=Seed(old);character.ObserveCombatTestItems(old with{CharacterId=12,InventoryMaximumWeight=2000});
            Check(character.ResetCalls==1&&character.RenderCalls==0&&character._combatItemsState is null,"different_character_resets_before_acceptance");
            var generation=Seed(old);generation.ObserveCombatTestItems(old with{Generation=3,InventoryMaximumWeight=2000});
            Check(generation.ResetCalls==1&&generation.RenderCalls==0&&generation._combatItemsState is null,"different_generation_resets_before_acceptance");
        });
        Case("closed_or_missing_old_state_no_effect",()=>{
            var old=Empty();var closed=Seed(old);closed.MobileOpen=false;closed.ObserveCombatTestItems(old with{InventoryMaximumWeight=2000});
            Check(closed.RenderCalls==0&&closed.ResetCalls==0&&closed.BusyCalls==0&&ReferenceEquals(closed._combatItemsState,old),"closed_view_ignores_provided_snapshot");
            var missing=Seed(old);missing._combatItemsState=null;missing.ObserveCombatTestItems(old with{InventoryMaximumWeight=2000});
            Check(missing.RenderCalls==0&&missing.ResetCalls==0&&missing.BusyCalls==0&&missing._combatItemsState is null,"missing_old_snapshot_ignored");
        });
        Case("invalid_inventory_marks_busy_without_acceptance",()=>{
            var old=Empty();var u=Seed(old);u.ObserveCombatTestItems(old with{InventoryFreeCells=63,InventoryMaximumWeight=2000});
            Check(u.BusyCalls==1&&u.Busy&&u.RenderCalls==0,"invalid_inventory_marks_busy_no_render");
            Check(ReferenceEquals(u._combatItemsState,old)&&ReferenceEquals(u.Rendered,old)&&u.Summary.Contains("0/1000"),"invalid_inventory_not_accepted_as_current");
        });
        Case("unrelated_fields_update_current_without_rebuild",()=>{
            var old=Empty();var next=old with{Revision=8,ActorRevision=10,PlayerRevision=14,Hp=9,Potential=100,Level=2};var u=Seed(old);
            u.ObserveCombatTestItems(next);
            Check(u.RenderCalls==0&&ReferenceEquals(u.Rendered,old),"unrelated_changes_do_not_expand_rebuild_trigger");
            Check(ReferenceEquals(u._combatItemsState,next)&&u._combatItemsState?.Level==2,"unrelated_changes_still_update_current_state");
            Check(u.ResetCalls==0&&u.BusyCalls==0,"unrelated_changes_keep_existing_admission");
        });
#endif
    }
}
