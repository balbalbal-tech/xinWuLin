using Godot;
using Jianxia2.Client.Business;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Controlled synthetic failure while the real original map/five models remain
// active. This verifies the same lifecycle helper as the real batch entry.
public partial class CombatTestSkillBatchFailureCleanupProbe : Node
{
    public override async void _Ready()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_SKILL_BATCH_CLEANUP_OUTPUT");
        BusinessMain? main=null;object? producer=null;string? failure=null;
        string? firstFailure=null;bool nativeReady=false;SkillBatchOwnedCleanup.Evidence? cleanup=null;
        var checks=new List<string>();
        void Check(bool okay,string label){if(!okay)throw new InvalidOperationException(label);checks.Add(label);GD.Print("PASS SKILL_BATCH_FAILURE_CLEANUP "+label);}
        try
        {
            if(string.IsNullOrWhiteSpace(output))throw new InvalidDataException("cleanup_probe_output_required");
            Directory.CreateDirectory(output);producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            GetTree().Root.Size=new(1280,800);GetTree().Root.ContentScaleSize=new(1440,900);
            var ledger=new List<object>();
            for(int i=0;i<129;i++)SkillBatchGestureLedger.Append(ledger,new{ordinal=i,label=i==128?"critical_hud_after128":"bounded_fixture_gesture"});
            Check(ledger.Count==129,"gesture129_preserved_instead_of_silently_dropped");
            while(ledger.Count<SkillBatchGestureLedger.MaximumRecords)SkillBatchGestureLedger.Append(ledger,new{ordinal=ledger.Count});
            Check(ledger.Count==220&&SkillBatchGestureLedger.MaximumRecords==220,"gesture_budget_matches_three_full52page_scans_plus64_controls");
            bool rejected=false;try{SkillBatchGestureLedger.RequireRoom(ledger);}catch(InvalidOperationException limit){rejected=limit.Message=="skill_batch_gesture_evidence_limit";}
            bool appendRejected=false;try{SkillBatchGestureLedger.Append(ledger,new{ordinal=220});}catch(InvalidOperationException limit){appendRejected=limit.Message=="skill_batch_gesture_evidence_limit";}
            Check(rejected&&appendRejected&&ledger.Count==220,"gesture221_rejected_before_input_without_truncating_existing_evidence");
            main=new BusinessMain();AddChild(main);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            nativeReady=main.PrepareSkillBatchFailureCleanupFixture();
            Check(nativeReady,"real_map105_and_five_native_models_ready_with_synthetic_owner");
            for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            try{throw new InvalidOperationException("controlled_skill_batch_failure_sentinel");}
            catch(InvalidOperationException expected){firstFailure=expected.Message;File.WriteAllText(Path.Combine(output,"first-failure.json"),JsonSerializer.Serialize(new{error=firstFailure,expected=true}));}
            Check(firstFailure=="controlled_skill_batch_failure_sentinel","fixed_first_failure_recorded_before_cleanup");
        }
        catch(Exception exception){failure=exception.GetType().Name+":"+exception.Message;}
        finally
        {
            if(main is not null)cleanup=await SkillBatchOwnedCleanup.Run(this,main);
            try
            {
                Check(cleanup is{Passed:true,Retired:true,LoadsQuiescent:true,AdventureLoads:0,StationLoads:0},"ordinary_retirement_cancels_native_loads");
                Check(cleanup is{ConnectionClosed:true,MainFreed:true,AdventureFreed:true,StationFreed:true,UiFreed:true,ReleaseFrames:3},"entire_owned_tree_freed_after_three_parent_frames");
                Check(firstFailure=="controlled_skill_batch_failure_sentinel"&&File.ReadAllText(Path.Combine(output,"first-failure.json")).Contains("controlled_skill_batch_failure_sentinel"),"first_failure_preserved_after_cleanup");
            }
            catch(Exception exception){failure??=exception.GetType().Name+":"+exception.Message;}
            if(output.Length>0)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=failure is null?"PASS":"FAIL",checks=checks.Count,assertions=checks,error=failure,producer,firstFailure,nativeReady,cleanup,
                syntheticOwner=true,realHost=false,realNativeMapAndFiveModels=nativeReady,renderedPixels=false,originalCrashRootCauseProven=false},new JsonSerializerOptions{WriteIndented=true}));
            if(failure is not null)GD.PushError("SKILL_BATCH_FAILURE_CLEANUP "+failure);
            GD.Print("SKILL_BATCH_FAILURE_CLEANUP "+(failure is null?"PASS":"FAIL")+" checks="+checks.Count);GetTree().Quit(failure is null?0:1);
        }
    }
}
