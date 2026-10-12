using Godot;
using Jianxia2.Client.Business;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.QA;

// Only this explicit QA scene drives the real normal BusinessMain controller.
public partial class WeituoLiveProbe : Node
{
    private BusinessMain? _main;
    public override void _Process(double delta)=>_main?.ObserveWeituoLiveDispatch();
    public override async void _Ready()
    {
        ProcessPriority=-1000;
        string output=OS.GetEnvironment("WEITUO_LIVE_OUTPUT"),hostOutput=OS.GetEnvironment("COMBAT_TEST_LIVE_HOST_OUTPUT");
        bool owned=false;int exit=1;
        try
        {
            if(!Path.IsPathFullyQualified(output)||!Path.IsPathFullyQualified(hostOutput)||!File.Exists(Path.Combine(hostOutput,"ready.json")))
                throw new InvalidDataException("absolute_output_and_live_host_required");
            Directory.CreateDirectory(output);if(Directory.EnumerateFileSystemEntries(output).Any())throw new InvalidDataException("fresh_output_required");owned=true;
            _main=new BusinessMain();AddChild(_main);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            exit=await _main.RunWeituoLiveProbe();
        }
        catch(Exception e)
        {
            if(owned&&!File.Exists(Path.Combine(output,"RESULT.json")))File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{schema="gs38-live-result-v1",status="FAIL",error=e.GetType().Name,phase="entry"}));
        }
        finally
        {
            SkillBatchOwnedCleanup.Evidence? cleanup=null;
            if(_main is not null){var main=_main;_main=null;cleanup=await SkillBatchOwnedCleanup.Run(this,main);if(!cleanup.Passed)exit=1;}
            if(owned)
            {
                try
                {
                    string file=Path.Combine(output,"RESULT.json");var result=JsonNode.Parse(File.ReadAllText(file))!.AsObject();
                    if(exit!=0)result["status"]="FAIL";
                    result["cleanupComplete"]=cleanup?.Passed==true;result["cleanupEvidence"]=JsonSerializer.SerializeToNode(cleanup);
                    File.WriteAllText(file,result.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));
                    // The host cold-validation is only requested after successful
                    // normal return/logout plus complete native-owner cleanup.
                    if(exit==0)File.WriteAllText(Path.Combine(hostOutput,"stop.request"),"complete\n");
                }
                catch{exit=1;}
            }
            GD.Print("WEITUO_LIVE "+(exit==0?"PASS":"FAIL"));GetTree().Quit(exit);
        }
    }
}
