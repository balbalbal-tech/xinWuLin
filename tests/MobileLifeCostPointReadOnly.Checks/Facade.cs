global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Threading;
global using System.Threading.Tasks;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Explicit transport, clock and outer-lifecycle doubles. No socket, Main, authentication or UI.
public enum SendMode { Complete, SynchronousFailure, TaskFailure, TaskCancelled, DisconnectedCompletion }
public sealed class FakeConnection
{
    public bool Connected { get; set; } = true;
    public SendMode Mode { get; set; } = SendMode.Complete;
    public List<(Packet Packet, CancellationToken Token)> Sent { get; } = new();
    public Task SendPacketAsync(Packet packet, CancellationToken cancellation)
    {
        Sent.Add((packet, cancellation));
        if (Mode == SendMode.SynchronousFailure) throw new IOException("controlled synchronous send failure");
        if (Mode == SendMode.TaskFailure) return Task.FromException(new IOException("controlled Task send failure"));
        if (Mode == SendMode.TaskCancelled) return Task.FromCanceled(new CancellationToken(true));
        if (Mode == SendMode.DisconnectedCompletion) Connected = false;
        return Task.CompletedTask;
    }
}
public sealed partial class MobileBootstrapClient
{
    private ulong _rpcSequence;
    private uint _selectingCharacter = 7;
    private readonly Func<long> _milliseconds;
    public MobileBootstrapClient() { _milliseconds = () => Now; }
    public long Now { get; set; }
    public long ConnectionGeneration { get; set; } = 1;
    public long AuthenticationGeneration { get; set; } = 1;
    public long ScopeEpoch { get; set; } = 1;
    public bool Enabled { get; set; } = true;
    public bool InMap { get; set; } = true;
    public bool WorldOwnerCurrent { get; set; } = true;
    public uint Character { get => _selectingCharacter; set => _selectingCharacter = value; }
    public FakeConnection Connection { get; } = new();
    public bool CanQueryLifeSkills => Enabled && InMap && WorldOwnerCurrent && Connection.Connected && _selectingCharacter != 0;
    public bool Handle(RpcResponse reply) => TryHandleLifeCostPointRpc(reply);
    public void SeedSharedSequence(ulong value) { _rpcSequence = value; }
    public void ResetConnectionForCheck() { ConnectionGeneration++; ResetLifeCostPointConnection(); }
}
