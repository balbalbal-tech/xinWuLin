using Godot;
using Jianxia2.Client.Business;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Explicit scene only. Launcher owns a fresh local host/save. Never a default scene.
public partial class Menu25Smoke : Node
{
    public override async void _Ready()
    {
        int exit = 1;
        try
        {
            string output = OS.GetEnvironment("MENU25_SMOKE_OUTPUT");
            if (!Path.IsPathFullyQualified(output) || Directory.Exists(output))
                throw new InvalidDataException("fresh_absolute_output_required");
            string ownerPath = OS.GetEnvironment("MENU25_SMOKE_OWNER");
            using var owner = JsonDocument.Parse(File.ReadAllText(ownerPath));
            if (owner.RootElement.GetProperty("schema").GetString() != "menu25-smoke-owned-host-v1" ||
                owner.RootElement.GetProperty("save").GetString() != Path.Combine(Path.GetDirectoryName(ownerPath)!, "save"))
                throw new InvalidDataException("owned_host_required");
            int port = owner.RootElement.GetProperty("port").GetInt32();
            var args = OS.GetCmdlineUserArgs();
            int index = Array.IndexOf(args, "--business-port");
            if (index < 0 || index + 1 >= args.Length || args[index + 1] != port.ToString())
                throw new InvalidDataException("owned_port_required");
            Directory.CreateDirectory(output);
            var main = new BusinessMain(); AddChild(main);
            exit = await main.RunMenu25Smoke(output);
            main.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        catch (Exception error) { GD.PrintErr("MENU25_SMOKE_FAILED " + error.GetType().Name); }
        GetTree().Quit(exit);
    }
}
