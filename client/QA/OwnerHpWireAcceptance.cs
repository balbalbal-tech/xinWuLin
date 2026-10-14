using Godot;
using Jianxia2.Client.Business;

namespace Jianxia2.Client.QA;

/// Explicit QA entry only; actual BusinessMain, Host socket and retained HP widgets.
public partial class OwnerHpWireAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            var args=OS.GetCmdlineUserArgs();
            string Value(string key){int i=Array.IndexOf(args,key);return i>=0&&i+1<args.Length?args[i+1]:throw new InvalidOperationException("qa_argument_missing");}
            var control=Value("--owner-hp-host-control");var output=Value("--owner-hp-output");
            if(!Path.IsPathRooted(control)||!Path.IsPathRooted(output)||Directory.Exists(output))throw new InvalidOperationException("qa_owned_paths_required");
            Directory.CreateDirectory(output);
            using var ready=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(control,"ready.json")));
            if(ready.RootElement.GetProperty("schema").GetString()!="owner-hp-fixture-qa-v1")throw new InvalidOperationException("qa_server_profile");
            var main=BusinessMain.CreateMobileBootstrapAcceptance(ready.RootElement.GetProperty("port").GetInt32());AddChild(main);
            await main.RunOwnerHpWireAcceptance(control,output);GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("OWNER_HP_WIRE_QA_FAILED "+e.GetType().Name+" "+e.Message);GetTree().Quit(1);}
    }
}
