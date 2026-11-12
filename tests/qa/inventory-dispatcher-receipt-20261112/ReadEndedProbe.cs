namespace Jianxia2.Client.Networking;

// Test-only, read-only partial. No production field is assigned, no TCP client
// or authority is fabricated. It captures the actual generation's existing
// read-loop completion Task so cleanup awaits the real finally, not a delay.
public sealed partial class GameConnection
{
    internal Task CaptureReadEndedForChecks()
    {
        lock (_lifecycleGate)
            return _writes?.ReadEnded.Task ?? throw new InvalidOperationException("test_requires_attached_generation");
    }
}
