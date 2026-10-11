using Godot;
using Jianxia2.Client.Business;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.QA;

// Admission precedes even constructing BusinessMain. A rejected input cannot
// create the normal controller, open a connection, or emit a gameplay mutation.
public partial class CombatTestSkillBatchLiveProbe : Node
{
    private BusinessMain? _main;
    public override async void _Ready()
    {
        ProcessPriority=-1000;
        string output=OS.GetEnvironment("COMBAT_TEST_SKILL_BATCH_LIVE_OUTPUT");
        bool controllerCreated=false;CombatTestRuntimeProducer.Evidence? producer=null;
        CombatTestSkillBatchManifest? batch=null;
        int exit=1;string? entryError=null;bool admissionOnly=false,freshOutputOwned=false;
        try
        {
            if(string.IsNullOrWhiteSpace(output))throw new InvalidDataException("skill_batch_output_required");
            Directory.CreateDirectory(output);
            if(File.Exists(Path.Combine(output,"RESULT.json"))||File.Exists(Path.Combine(output,"admission.json")))
                throw new InvalidDataException("skill_batch_fresh_output_required");
            freshOutputOwned=true;
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            batch=CombatTestSkillBatchManifest.LoadFiles(OS.GetEnvironment("COMBAT_TEST_BATCH_MANIFEST"),
                OS.GetEnvironment("COMBAT_TEST_BATCH_COVERAGE_INDEX"),OS.GetEnvironment("COMBAT_TEST_BATCH_COVERAGE_DATA"),
                OS.GetEnvironment("COMBAT_TEST_BATCH_ITEM_CATALOG"));
            CombatTestSkillBatchStrategy.Require(batch);batch.VerifyFrozenInputs();
            string validation=OS.GetEnvironment("COMBAT_TEST_BATCH_VALIDATE_ONLY");
            if(validation is not ("" or "0" or "1"))throw new InvalidDataException("skill_batch_validate_flag");
            if(validation!="1"&&string.IsNullOrWhiteSpace(OS.GetEnvironment("COMBAT_TEST_LIVE_HOST_OUTPUT")))
                throw new InvalidDataException("skill_batch_host_output_required");
            var admission=new{status="ADMITTED",batch.ManifestSha256,boundInputs=batch.Inputs,producer,
                strategy=CombatTestSkillBatchStrategy.IdentityFor(batch),sourceAdmittedProxyCount=136,runtimeSupportedSkillIds=CombatTestSkillBatchStrategy.RegisteredSkillIds,skills=batch.Skills,orderedActions=batch.OrderedActions,declaredRouteSteps=batch.RouteSteps,expectedBusinessMutations=batch.ExpectedBusinessMutations,
                validatedBeforeControllerCreated=true,businessControllerCreated=false,businessMutations=0};
            File.WriteAllText(Path.Combine(output,"admission.json"),JsonSerializer.Serialize(admission,new JsonSerializerOptions{WriteIndented=true}));
            if(validation=="1")
            {
                batch.VerifyFrozenInputs();var after=CombatTestRuntimeProducer.Capture(GetType().Assembly);
                if(after!=producer.Value)throw new InvalidDataException("skill_batch_producer_changed_during_admission");
                File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status="ADMISSION_ONLY_PASS",batch.ManifestSha256,
                    boundInputs=batch.Inputs,producer,finalProducer=after,inputsVerifiedAtEnd=true,strategy=CombatTestSkillBatchStrategy.IdentityFor(batch),
                    declaredRouteSteps=batch.RouteSteps,expectedBusinessMutations=batch.ExpectedBusinessMutations,businessControllerCreated=false,businessMutations=0,liveHost=false},new JsonSerializerOptions{WriteIndented=true}));
                admissionOnly=true;exit=0;GD.Print("COMBAT_TEST_SKILL_BATCH_ADMISSION PASS");return;
            }
            _main=new BusinessMain();controllerCreated=true;AddChild(_main);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            exit=await _main.RunCombatTestSkillBatchLiveProbe(batch,producer.Value);
        }
        catch(Exception exception)
        {
            // Do not log environment paths, account fields or file exception text.
            string code=exception is InvalidDataException&&exception.Message.StartsWith("skill_batch_",StringComparison.Ordinal)?exception.Message:exception.GetType().Name;
            string status=controllerCreated?"ENTRY_FAILED_AFTER_CONTROLLER_CREATED":"REJECTED_BEFORE_CONTROLLER";
            if(freshOutputOwned)
            {
                string file=Path.Combine(output,"RESULT.json");
                if(!File.Exists(file))File.WriteAllText(file,JsonSerializer.Serialize(new{status,error=code,producer,
                    manifestSha256=batch?.ManifestSha256,boundInputs=batch?.Inputs,businessControllerCreated=controllerCreated,
                    businessMutations=controllerCreated?(int?)null:0,liveHost=false},new JsonSerializerOptions{WriteIndented=true}));
            }
            entryError=code;exit=1;
        }
        finally
        {
            SkillBatchOwnedCleanup.Evidence? cleanup=null;
            if(_main is not null)
            {
                var owner=_main;_main=null; // stop entry observation before retiring its owner
                cleanup=await SkillBatchOwnedCleanup.Run(this,owner);
                if(!cleanup.Passed)exit=1;
            }
            if(!admissionOnly&&freshOutputOwned)
            {
                try
                {
                    string path=Path.Combine(output,"RESULT.json");
                    var result=File.Exists(path)?JsonNode.Parse(File.ReadAllText(path))!.AsObject():new JsonObject();
                    if(controllerCreated)result["status"]=exit==0?"PASS":"FAIL";
                    result["cleanupEvidence"]=JsonSerializer.SerializeToNode(cleanup);
                    result["cleanupComplete"]=cleanup?.Passed==true;
                    if(entryError is not null&&result["error"] is null)result["error"]=entryError;
                    if(cleanup is{Passed:false})
                    {
                        result["cleanupError"]=cleanup.Error;
                        if(result["error"] is null)result["error"]="owned_cleanup_failed";
                    }
                    File.WriteAllText(path,result.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));
                    if(exit==0)File.WriteAllText(Path.Combine(OS.GetEnvironment("COMBAT_TEST_LIVE_HOST_OUTPUT"),"stop.request"),"complete\n");
                    if(exit!=0)GD.PushError("COMBAT_TEST_SKILL_BATCH_LIVE "+(result["error"]?.GetValue<string>()??"entry_failed"));
                    GD.Print("COMBAT_TEST_SKILL_BATCH_LIVE "+(exit==0?"PASS":"FAIL")+" checks="+(result["checks"]?.GetValue<int>()??0));
                }
                catch(Exception finalError)
                {
                    exit=1;
                    try
                    {
                        string path=Path.Combine(output,"RESULT.json");
                        var failed=File.Exists(path)?JsonNode.Parse(File.ReadAllText(path))!.AsObject():new JsonObject();
                        failed["status"]="FAIL";failed["finalizeError"]=finalError.GetType().Name;
                        if(failed["error"] is null)failed["error"]="entry_finalize_failed";
                        File.WriteAllText(path,failed.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));
                        string first=Path.Combine(output,"first-failure.json");
                        if(!File.Exists(first))File.WriteAllText(first,JsonSerializer.Serialize(new{error="entry_finalize_failed",finalizeError=finalError.GetType().Name}));
                    }
                    catch(Exception persistError){GD.PushError("COMBAT_TEST_SKILL_BATCH_FINALIZE_PERSIST "+persistError.GetType().Name);}
                    GD.PushError("COMBAT_TEST_SKILL_BATCH_FINALIZE "+finalError.GetType().Name);
                }
            }
            if(!freshOutputOwned)GD.PushError("COMBAT_TEST_SKILL_BATCH_ADMISSION "+(entryError??"output_not_owned"));
            GetTree().Quit(exit);
        }
    }
    public override void _Process(double delta)=>_main?.ObserveCombatTestSkillBatchLive();
}

// Shared by the real entry and the controlled-failure native probe. Only the
// still-live parent awaits frames; no continuation calls Godot on a freed Main.
internal static class SkillBatchOwnedCleanup
{
    internal sealed record Evidence(bool Passed,string? Error,bool Retired,bool LoadsQuiescent,
        int AdventureLoads,int StationLoads,bool ConnectionClosed,bool MainFreed,bool AdventureFreed,bool StationFreed,bool UiFreed,int ReleaseFrames);
    internal static async Task<Evidence> Run(Node parent,BusinessMain owner)
    {
        bool retired=false,quiescent=false,closed=false,mainFreed=false,adventureFreed=false,stationFreed=false,uiFreed=false;
        int adventureLoads=-1,stationLoads=-1,frames=0;string? error=null;
        Node[] children=[];
        try
        {
            if(!GodotObject.IsInstanceValid(owner)||owner.IsQueuedForDeletion())throw new InvalidOperationException("cleanup_owner_not_live");
            children=owner.SkillBatchQaOwnedNodes();
            owner.RetireSkillBatchQaOwner();retired=true;
            ulong start=Time.GetTicksMsec();
            while(true)
            {
                (adventureLoads,stationLoads)=owner.SkillBatchQaLoads();
                if(adventureLoads==0&&stationLoads==0){quiescent=true;break;}
                if(Time.GetTicksMsec()-start>=30000)throw new TimeoutException("cleanup_native_loads_timeout");
                await parent.ToSignal(parent.GetTree(),SceneTree.SignalName.ProcessFrame);
            }
            closed=!owner.SkillBatchQaConnected;
            owner.QueueFree();
            for(int i=0;i<3;i++){await parent.ToSignal(parent.GetTree(),SceneTree.SignalName.ProcessFrame);frames++;}
            mainFreed=!GodotObject.IsInstanceValid(owner);
            adventureFreed=children.Length==3&&!GodotObject.IsInstanceValid(children[0]);
            stationFreed=children.Length==3&&!GodotObject.IsInstanceValid(children[1]);
            uiFreed=children.Length==3&&!GodotObject.IsInstanceValid(children[2]);
            if(!closed||!mainFreed||!adventureFreed||!stationFreed||!uiFreed)throw new InvalidOperationException("cleanup_owned_tree_not_released");
        }
        catch(Exception exception){error=exception.GetType().Name+":"+exception.Message;}
        return new(error is null,error,retired,quiescent,adventureLoads,stationLoads,closed,mainFreed,adventureFreed,stationFreed,uiFreed,frames);
    }
}


// At most three skills, 1,245 learned entries and the production 24-row page.
// Reserve 64 additional real controls/ground/world/HUD gestures. Never truncate.
internal static class SkillBatchGestureLedger
{
    internal const int MaximumSkills=3,LearnedSkillLimit=1245;
    internal const int MaximumPages=(LearnedSkillLimit+CombatTestSkillBook.PageSize-1)/CombatTestSkillBook.PageSize;
    // 16 session/NPC/equipment/exit controls; per skill 5 bind controls,
    // 1 target selection, 1 HUD and at most 2 explicit ground route steps.
    internal const int NonPagingUpperBound=16+MaximumSkills*(5+1+1+2);
    internal const int MaximumRecords=MaximumSkills*MaximumPages+64;
    internal static void RequireRoom(List<object> records)
    {if(records.Count>=MaximumRecords)throw new InvalidOperationException("skill_batch_gesture_evidence_limit");}
    internal static void Append(List<object> records,object record)
    {RequireRoom(records);records.Add(record);}
}
