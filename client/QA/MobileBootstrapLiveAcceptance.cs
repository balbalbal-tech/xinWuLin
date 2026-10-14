using Godot;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Packet = Jianxia2.Shared.Packet;

namespace Jianxia2.Client.QA;

// Explicit QA entry: real BusinessMain, real GameConnection, real local Host.
// The relay observes only opcode/length metadata and can hold one real creation
// reply for cancellation testing. It never fabricates protocol state or objects.
public partial class MobileBootstrapLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try
        {
            string[] args = OS.GetCmdlineUserArgs();
            string? Value(string key) { int i = Array.IndexOf(args, key); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
            if (!int.TryParse(Value("--mobile-qa-host-port"), out int port) || port is < 1 or > 65535)
                throw new InvalidOperationException("explicit_mobile_qa_host_port_required");
            string output = Value("--mobile-qa-output") ?? throw new InvalidOperationException("explicit_fresh_qa_output_required");
            if (!Path.IsPathRooted(output) || Directory.Exists(output)) throw new InvalidOperationException("fresh_absolute_qa_output_required");
            Directory.CreateDirectory(output);
            await using var relay = new MobileBootstrapAcceptanceRelay(port);
            var main = BusinessMain.CreateMobileBootstrapAcceptance(relay.Port); // fixed before Ready
            AddChild(main);
            await main.RunMobileBootstrapLiveAcceptance(relay, output, Value("--mobile-qa-host-control"));
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            // No exception payload may expose credentials or raw control data.
            GD.PrintErr("MOBILE_BOOTSTRAP_LIVE_FAILED kind=" + error.GetType().Name);
            GetTree().Quit(1);
        }
    }
}

internal sealed record MobileBootstrapFrameTrace(long Sequence, int Connection, string Direction, ushort Opcode, int PayloadBytes);

internal sealed class MobileBootstrapAcceptanceRelay : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stop = new();
    private readonly object _gate = new();
    private readonly List<MobileBootstrapFrameTrace> _frames = [];
    private readonly List<Task> _connections = [];
    private readonly List<TcpClient> _sockets = [];
    private readonly Task _accept;
    private readonly int _hostPort;
    private int _connection;
    private long _sequence;
    private ushort? _holdOpcode;
    private TaskCompletionSource? _holdRelease;
    private bool _held;
    private Exception? _failure;
    internal int Port { get; }
    internal bool Held { get { lock (_gate) return _held; } }
    internal bool Failed { get { lock (_gate) return _failure is not null; } }
    internal MobileBootstrapFrameTrace[] Trace { get { lock (_gate) return _frames.ToArray(); } }
    internal MobileBootstrapAcceptanceRelay(int hostPort)
    {
        _hostPort = hostPort; _listener.Start(); Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        _accept = Accept();
    }
    internal void HoldNext(ushort opcode)
    {
        lock (_gate)
        {
            if (_holdRelease is not null) throw new InvalidOperationException("qa_reply_hold_already_active");
            _holdOpcode = opcode; _held = false; _holdRelease = new(TaskCreationOptions.RunContinuationsAsynchronously);
        }
    }
    internal void ReleaseHeld()
    {
        lock (_gate) { _holdRelease?.TrySetResult(); _holdRelease = null; _holdOpcode = null; _held = false; }
    }
    private async Task Accept()
    {
        try
        {
            while (!_stop.IsCancellationRequested)
            {
                TcpClient incoming = await _listener.AcceptTcpClientAsync(_stop.Token);
                lock (_gate) _sockets.Add(incoming);
                var task = Connect(incoming, Interlocked.Increment(ref _connection));
                lock (_gate) _connections.Add(task);
            }
        }
        catch (Exception error) when (_stop.IsCancellationRequested && error is OperationCanceledException or SocketException or ObjectDisposedException) { }
        catch (Exception error) { lock (_gate) _failure = error; }
    }
    private async Task Connect(TcpClient client, int generation)
    {
        using var host = new TcpClient { NoDelay = true };
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(_stop.Token);
        lock (_gate) _sockets.Add(host);
        try
        {
            await host.ConnectAsync(IPAddress.Loopback, _hostPort, linked.Token);
            Task outgoing = Relay(client.GetStream(), host.GetStream(), "client_to_host", generation, linked.Token);
            Task incoming = Relay(host.GetStream(), client.GetStream(), "host_to_client", generation, linked.Token);
            await Task.WhenAny(outgoing, incoming); linked.Cancel(); client.Dispose(); host.Dispose();
            try { await Task.WhenAll(outgoing, incoming); }
            catch (Exception error) when (error is OperationCanceledException or IOException or SocketException or ObjectDisposedException) { }
        }
        catch (Exception error) when (error is OperationCanceledException or IOException or SocketException or ObjectDisposedException)
        { if (!linked.IsCancellationRequested) lock (_gate) _failure = error; }
        finally { client.Dispose(); }
    }
    private async Task Relay(Stream source, Stream destination, string direction, int generation, CancellationToken stop)
    {
        while (!stop.IsCancellationRequested)
        {
            Packet? packet = await FrameCodec.ReadAsync(source, stop); if (packet is null) return;
            Task? held = null;
            lock (_gate)
            {
                _frames.Add(new(++_sequence, generation, direction, packet.Opcode, packet.Payload.Length));
                if (direction == "host_to_client" && _holdOpcode == packet.Opcode && !_held && _holdRelease is not null)
                { _held = true; held = _holdRelease.Task; }
            }
            if (held is not null) await held.WaitAsync(stop);
            await FrameCodec.WriteAsync(destination, packet.Opcode, packet.Payload, stop);
        }
    }
    public async ValueTask DisposeAsync()
    {
        _stop.Cancel(); _listener.Stop(); ReleaseHeld();
        TcpClient[] sockets; Task[] connections;
        lock (_gate) { sockets = _sockets.ToArray(); connections = _connections.ToArray(); }
        foreach (var socket in sockets) socket.Dispose();
        await _accept;
        await Task.WhenAll(connections);
        _stop.Dispose();
    }
}
