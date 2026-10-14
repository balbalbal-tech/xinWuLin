using Jianxia2.Client;
namespace Jianxia2.Client.QA;

// Explicit in-engine lifecycle fixture: only the two existing frame waits are
// controlled. Packet parsing, Main handlers, map loading and ownership are real.
public partial class ControlledReceiveMain : Main
{
    public List<TaskCompletionSource> Boundaries { get; } = [];
    protected override Task WaitSourceMapFrameAsync()
    {
        var boundary=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Boundaries.Add(boundary);return boundary.Task;
    }
}
