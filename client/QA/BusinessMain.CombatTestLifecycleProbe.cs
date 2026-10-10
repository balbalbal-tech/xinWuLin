using Godot;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunCombatTestLifecycleProbe()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_LIFECYCLE_OUTPUT");var checks=new List<string>();int exit=1;string? error=null;object? producer=null;
        void Check(bool pass,string label){if(!pass)throw new InvalidOperationException(label);checks.Add(label);GD.Print("PASS COMBAT_TEST_LIFECYCLE "+label);}
        void SeedRetirement()
        {
            const string id="11111111111111111111111111111111";
            _pendingCombatTest=id;_pending[id]=new(CombatTestOp.Command,1,1,7);
            _combatTestState=ProbeState();_combatTestSaved=_combatTestMode=_combatTestNpcWanted=true;
            _combatTestSkillSaved=true;_combatTestSkillAcceptedSession="retired-session";
        }
        void AssertRetired(string phase)
        {
            Check(_pendingCombatTest is null&&_combatTestRequest is null&&_pending.Count==0,phase+"_pending_owner_retired");
            Check(_combatTestState is null&&!_combatTestSaved&&!_combatTestMode&&!_combatTestNpcWanted,phase+"_canonical_cache_retired");
            Check(!_combatTestSkillSaved&&_combatTestSkillAcceptedSession==""&&_combatTestLearnedById.Count==0,phase+"_skill_cache_retired");
        }
        try
        {
            if(string.IsNullOrWhiteSpace(output))throw new InvalidOperationException("output_required");Directory.CreateDirectory(output);
            producer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);
            Check(_ui is null,"before_ui_creation_is_real_null");
            _combatTestNpcWanted=true;CancelCombatTestNpc();Check(!_combatTestNpcWanted,"before_ui_creation_cancel_clears_local_intent");
            SeedRetirement();RetireCombatTest();AssertRetired("before_ui_creation");
            _ui=new GameUi{WantedEnvelopeProbeOnly=true};AddChild(_ui);_ui.CombatTestLifecyclePage("adventure");
            Check(!_ui.ModalOpen&&!_ui.CombatTestNpcOpen,"probe_only_adventure_without_modal_is_closed");
            _combatTestNpcWanted=true;CancelCombatTestNpc();Check(!_combatTestNpcWanted&&!_ui.CombatTestNpcOpen,"probe_only_cancel_without_modal_is_safe");
            SeedRetirement();RetireCombatTest();AssertRetired("probe_only");
            var modal=_ui.CombatTestLifecycleModal("combat-test-npc",true);
            Check(_ui.CombatTestNpcOpen,"live_visible_npc_modal_remains_open");
            long navigation=_ui.CombatTestNavigationRevision;_ui.ResetCombatTestNpcMenu();
            Check(!_ui.CombatTestNpcOpen&&!modal.Visible&&_ui.CombatTestNavigationRevision==navigation+1,"normal_reset_closes_live_npc_modal_once");
            _ui.CombatTestLifecycleSection("ordinary-other");modal.Visible=true;navigation=_ui.CombatTestNavigationRevision;
            _ui.ResetCombatTestNpcMenu();Check(modal.Visible&&_ui.CombatTestLifecycleCurrentSection=="ordinary-other"&&_ui.CombatTestNavigationRevision==navigation,"npc_reset_preserves_unrelated_modal");
            _ui.CombatTestLifecycleSection("combat-test-npc");modal.Visible=false;
            Check(!_ui.CombatTestNpcOpen,"hidden_npc_modal_is_closed");modal.Visible=true;modal.QueueFree();
            Check(GodotObject.IsInstanceValid(modal)&&modal.IsQueuedForDeletion()&&!_ui.CombatTestNpcOpen,"queued_modal_is_closed_before_native_free");
            _ui.ResetCombatTestNpcMenu();Check(!_ui.CombatTestNpcOpen,"queued_modal_reset_is_safe");
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(!GodotObject.IsInstanceValid(modal)&&!_ui.CombatTestNpcOpen,"freed_modal_wrapper_is_closed");
            _ui.ResetCombatTestNpcMenu();Check(!_ui.CombatTestNpcOpen,"freed_modal_wrapper_reset_is_safe");
            SeedRetirement();RetireCombatTest();AssertRetired("freed_modal");
            _ui.QueueFree();Check(GodotObject.IsInstanceValid(_ui)&&_ui.IsQueuedForDeletion()&&!CombatTestUiAlive,"queued_game_ui_is_unavailable");
            SeedRetirement();CancelCombatTestNpc();RetireCombatTest();AssertRetired("queued_game_ui");
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(!GodotObject.IsInstanceValid(_ui)&&!CombatTestUiAlive,"freed_game_ui_wrapper_is_unavailable");
            SeedRetirement();CancelCombatTestNpc();RetireCombatTest();AssertRetired("freed_game_ui");
            RetireCombatTest();AssertRetired("repeated_retirement");exit=0;
        }
        catch(Exception e){error=e.GetType().Name+":"+e.Message;GD.PushError(error);}
        finally
        {
            FinishCombatTestLifecycleProbe();
            if(!string.IsNullOrWhiteSpace(output))File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=exit==0?"PASS":"FAIL",checks=checks.Count,assertions=checks,error,producer,syntheticLifecycle=true,realNativeControls=true,realHost=false,rendered=false},new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("COMBAT_TEST_LIFECYCLE "+(exit==0?"PASS":"FAIL")+" checks="+checks.Count);GetTree().Quit(exit);
        }
    }
    internal void FinishCombatTestLifecycleProbe(){_connection.Dispose();if(CombatTestUiAlive)_ui.QueueFree();}
}
