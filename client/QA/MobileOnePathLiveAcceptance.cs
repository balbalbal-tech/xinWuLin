using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// QA-only entry; uses existing metadata-only relay and actual BusinessMain.
public partial class MobileOnePathLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            string[] args = OS.GetCmdlineUserArgs();
            string? Value(string key) { int i = Array.IndexOf(args, key); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
            if (!args.Contains("--mobile-one-path-v1") || !int.TryParse(Value("--mobile-qa-host-port"), out int port) || port is < 1 or > 65535)
                throw new InvalidOperationException("explicit_metric_qa_arguments_required");
            string output = Value("--mobile-qa-output") ?? throw new InvalidOperationException("fresh_qa_output_required");
            if (!Path.IsPathRooted(output) || Directory.Exists(output)) throw new InvalidOperationException("fresh_absolute_qa_output_required");
            Directory.CreateDirectory(output);
            await using var relay = new MobileBootstrapAcceptanceRelay(port);
            var main = BusinessMain.CreateMobileBootstrapAcceptance(relay.Port);
            AddChild(main);
            await main.RunMobileOnePathLiveAcceptance(relay, output);
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PrintErr("MOBILE_ONE_PATH_LIVE_FAILED kind=" + error.GetType().Name);
            GetTree().Quit(1);
        }
    }
}
