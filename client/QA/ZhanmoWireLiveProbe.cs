using Godot;
using Jianxia2.Client.Business;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.QA;

// Exact prepared admission runs before constructing the normal controller.
public partial class ZhanmoWireLiveProbe : Node
{
    private BusinessMain? _main;
    public override void _Process(double delta)=>_main?.ObserveZhanmoWireDispatch();
    public override async void _Ready()
    {
        ProcessPriority=-1000;
        string output=OS.GetEnvironment("ZHANMO_WIRE_LIVE_OUTPUT");bool outputOwned=false,controllerCreated=false;int exit=1;
        try
        {
            if(!Path.IsPathFullyQualified(output))throw new InvalidDataException("zhanmo_absolute_fresh_output_required");
            Directory.CreateDirectory(output);
            if(Directory.EnumerateFileSystemEntries(output).Any())throw new InvalidDataException("zhanmo_fresh_output_required");
            outputOwned=true;
            if(!Path.IsPathFullyQualified(OS.GetEnvironment("COMBAT_TEST_LIVE_HOST_OUTPUT")))throw new InvalidDataException("zhanmo_host_output_required");
            var producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            var prepared=ZhanmoWireContract.Load(OS.GetEnvironment("ZHANMO_WIRE_PREPARED"),OS.GetEnvironment("ZHANMO_WIRE_PREPARED_SHA256"),ProjectSettings.GlobalizePath("res://"),producer.Sha256);
            File.WriteAllText(Path.Combine(output,"admission.json"),JsonSerializer.Serialize(new{status="ADMITTED",prepared=prepared.Evidence(),
                producer=new{producer.Sha256,producer.Mvid,producer.DiskMvid,producer.LoadKind},validatedBeforeControllerCreated=true,businessControllerCreated=false,businessMutations=0}));
            _main=new BusinessMain();controllerCreated=true;AddChild(_main);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            exit=await _main.RunZhanmoWireLiveProbe(prepared,producer);
        }
        catch(Exception e)
        {
            if(outputOwned&&!File.Exists(Path.Combine(output,"RESULT.json")))
                File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{schema="gs24-wire-live-result-v1",status=controllerCreated?"FAIL":"REJECTED_BEFORE_CONTROLLER",
                    error=e.GetType().Name,phase="entry",businessControllerCreated=controllerCreated,businessMutations=controllerCreated?(int?)null:0,scope=new{actualHostTcp=false}}));
        }
        finally
        {
            SkillBatchOwnedCleanup.Evidence? cleanup=null;
            if(_main is not null){var owner=_main;_main=null;cleanup=await SkillBatchOwnedCleanup.Run(this,owner);if(!cleanup.Passed)exit=1;}
            if(outputOwned)
            {
                try
                {
                    string path=Path.Combine(output,"RESULT.json");var result=JsonNode.Parse(File.ReadAllText(path))!.AsObject();
                    if(controllerCreated)result["status"]=exit==0?"PASS":"FAIL";
                    result["cleanupComplete"]=cleanup?.Passed==true;result["cleanupEvidence"]=JsonSerializer.SerializeToNode(cleanup);
                    File.WriteAllText(path,result.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));
                    if(exit==0)File.WriteAllText(Path.Combine(OS.GetEnvironment("COMBAT_TEST_LIVE_HOST_OUTPUT"),"stop.request"),"complete\n");
                }
                catch{exit=1;}
            }
            GD.Print("ZHANMO_WIRE_LIVE "+(exit==0?"PASS":"FAIL"));GetTree().Quit(exit);
        }
    }
}
