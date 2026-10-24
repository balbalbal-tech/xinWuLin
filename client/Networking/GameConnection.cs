using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Jianxia2.Shared;
namespace Jianxia2.Client.Networking;

/// <summary>A real bounded TCP connection. All Godot state changes happen when the main thread drains these queues.</summary>
public sealed class GameConnection : IDisposable
{
    private readonly Func<long> _milliseconds;
    private readonly ConditionalWeakTable<Packet, ReceiveStamp> _receiveStamps = new();
    private sealed record ReceiveStamp(int Generation, long Milliseconds);
    public GameConnection(Func<long>? monotonicMilliseconds = null)
    { _milliseconds = monotonicMilliseconds ?? (() => Environment.TickCount64); }
    private TcpClient? _client;
    private Stream? _stream;
    private IDisposable? _transportOwner;
    private sealed class OwnedTransportOwner(IDisposable resource) : IDisposable
    {
        private IDisposable? current=resource;
        public void Dispose()
        {
            var owner=Interlocked.Exchange(ref current,null);if(owner is null)return;
            try{owner.Dispose();}catch(Exception e)when(e is IOException or ObjectDisposedException){}
        }
    }

    private static readonly ConditionalWeakTable<Stream,object> _ownedStreams=new();
    private CancellationTokenSource? _cancel;
    private readonly SemaphoreSlim _sendLock=new(1,1);
    private int _generation;
    private readonly object _lifecycleGate = new();
    private long _lastSentMs = -1, _lastReceivedMs = -1;
    private int _receiveQueuePeak;
    private string _closeReason = "not_connected";
    public long LastSentMs => Interlocked.Read(ref _lastSentMs);
    public long LastReceivedMs => Interlocked.Read(ref _lastReceivedMs);
    public int ReceiveQueuePeak => Volatile.Read(ref _receiveQueuePeak);
    public string CloseReason => Volatile.Read(ref _closeReason);
    public readonly ConcurrentQueue<Packet> Incoming=new();
    public readonly ConcurrentQueue<string> Notices=new();
    public bool Connected=>_stream is not null && (_client is null||_client.Connected) && _cancel is {IsCancellationRequested:false};
    // Main-thread admission boundary for queued packets. Closure/cancellation and
    // dequeue share the transport gate. A packet admitted before closure may
    // finish its callback; no later packet is admitted after that closure.
    // Empty is distinct from closed: an idle live socket must retain its owner.
    // A receive lease identifies this socket attempt even when a frontend reuses
    // the same GameConnection for Resume. Idle/connecting snapshots never drain.
    public ConnectionReceiveLease CaptureReceiveLease()
    {
        lock (_lifecycleGate)
            return new(_generation, _closeReason != "connecting" &&
                (_client is not null || _stream is not null || !Notices.IsEmpty));
    }
    public bool IsReceiveGeneration(int generation)
    { lock (_lifecycleGate) return generation == _generation; }
    public ReceiveQueueStatus TakeIncoming(out Packet? packet, int? expectedGeneration = null)
        => TakeIncoming(out packet, out _, expectedGeneration);
    // Timestamp belongs to the complete locally received packet and captured
    // socket generation. Public diagnostic queue insertion cannot mint one.
    internal ReceiveQueueStatus TakeIncoming(out Packet? packet, out long? receivedAt, int? expectedGeneration = null)
    {
        lock (_lifecycleGate)
        {
            packet = null; receivedAt = null;
            if (expectedGeneration is { } owner && owner != _generation) return ReceiveQueueStatus.OwnerChanged;
            if (_stream is null || _cancel is null || _cancel.IsCancellationRequested ||
                _client is not null&&!_client.Connected || !Notices.IsEmpty) return ReceiveQueueStatus.Closed;
            if (!Incoming.TryDequeue(out packet)) return ReceiveQueueStatus.Empty;
            if (_receiveStamps.TryGetValue(packet, out var stamp) && stamp.Generation == _generation)
                receivedAt = stamp.Milliseconds;
            _receiveStamps.Remove(packet);
            return ReceiveQueueStatus.Packet;
        }
    }
    public async Task<bool> ConnectAsync(string host,int port)
    {
        int generation;TcpClient client;CancellationTokenSource cancel;Stream connectedStream;IDisposable connectedOwner;
        lock(_lifecycleGate)
        {
            Disconnect(false);generation=Interlocked.Increment(ref _generation);
            client=new TcpClient {NoDelay=true};cancel=new CancellationTokenSource();
            _client=client;_cancel=cancel;
            while(Notices.TryDequeue(out _)){}
            Interlocked.Exchange(ref _lastSentMs,-1);Interlocked.Exchange(ref _lastReceivedMs,-1);
            Volatile.Write(ref _receiveQueuePeak,0);Volatile.Write(ref _closeReason,"connecting");
        }
        try
        {
            await client.ConnectAsync(host,port,cancel.Token).AsTask().WaitAsync(TimeSpan.FromSeconds(8),cancel.Token);
            lock(_lifecycleGate)
            {
                if(generation!=_generation){client.Dispose();return false;}
                _stream=connectedStream=client.GetStream();_transportOwner=connectedOwner=new OwnedTransportOwner(client);
                Volatile.Write(ref _closeReason,"connected");
            }
            _=ReadLoopAsync(connectedStream,connectedOwner,cancel,generation);
            return true;
        }
        catch(Exception e) when(e is SocketException or IOException or OperationCanceledException or TimeoutException or ObjectDisposedException)
        {
            CloseGeneration(generation,e is TimeoutException?"connect_timeout":"connect_failed","连接失败，请确认本地服务端已启动");
            return false;
        }
    }
    // Internal unauthenticated transport seam. Owns and closes the stream; no identity/epoch parameters.
    internal void AttachOwnedStream(Stream transport)
    {
        ArgumentNullException.ThrowIfNull(transport);
        CancellationTokenSource cancel;int generation;IDisposable owner;
        lock(_lifecycleGate)
        {
            lock(_ownedStreams){if(_ownedStreams.TryGetValue(transport,out _))throw new InvalidOperationException("transport_already_owned");_ownedStreams.Add(transport,new object());}
            try{if(!transport.CanRead||!transport.CanWrite)throw new ArgumentException("duplex_transport_required");}catch{transport.Dispose();throw;}
            owner=new OwnedTransportOwner(transport);
            try{Disconnect(false);}catch{owner.Dispose();throw;}generation=Interlocked.Increment(ref _generation);
            _transportOwner=owner;_stream=transport;_client=null;cancel=new CancellationTokenSource();_cancel=cancel;
            while(Notices.TryDequeue(out _)){}
            Interlocked.Exchange(ref _lastSentMs,-1);Interlocked.Exchange(ref _lastReceivedMs,-1);
            Volatile.Write(ref _receiveQueuePeak,0);Volatile.Write(ref _closeReason,"connected");
        }
        _=ReadLoopAsync(transport,owner,cancel,generation);
    }
    private async Task ReadLoopAsync(Stream stream,IDisposable owner,CancellationTokenSource cancel,int generation)
    {
        string reason="peer_closed";
        try
        {
            while(!cancel.IsCancellationRequested)
            {
                var packet=await FrameCodec.ReadAsync(stream,cancel.Token);
                if(packet is null)break;
                lock(_lifecycleGate)
                {
                    if(generation!=_generation)return;
                    long receivedAt = _milliseconds();
                    Interlocked.Exchange(ref _lastReceivedMs,receivedAt);
                    if(Incoming.Count>=512){reason="receive_queue_full";throw new InvalidDataException(reason);}
                    _receiveStamps.Add(packet, new(generation, receivedAt));
                    Incoming.Enqueue(packet);int depth=Incoming.Count;
                    if(depth>_receiveQueuePeak)Volatile.Write(ref _receiveQueuePeak,depth);
                }
            }
        }
        catch(Exception e) when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException or InvalidDataException)
        { if(reason!="receive_queue_full")reason=e is InvalidDataException?"invalid_frame":e is OperationCanceledException?"receive_cancelled":"receive_io_error"; }
        finally
        {
            try{owner.Dispose();}finally
            {
            lock(_lifecycleGate)
            {
                if(generation==_generation && !cancel.IsCancellationRequested)
                {Volatile.Write(ref _closeReason,reason);cancel.Cancel();Notices.Enqueue("连接已断开，状态与保存结果需重新向服务器确认");}
            }
            }
        }
    }
    public async Task SendAsync<T>(ushort opcode,T value)
    {
        Stream? stream;CancellationTokenSource? cancel;int generation;
        lock(_lifecycleGate){stream=_stream;cancel=_cancel;generation=_generation;}
        if(stream is null || cancel is null || cancel.IsCancellationRequested)return;
        bool writerHeld=false;
        try
        {
            await _sendLock.WaitAsync(cancel.Token);writerHeld=true;
            if(generation!=_generation||cancel.IsCancellationRequested)return;
            object? outgoing=value;if(value is Versioned v && string.IsNullOrEmpty(v.RequestId))outgoing=v with{RequestId=Guid.NewGuid().ToString("N")};
            await FrameCodec.WriteJsonAsync(stream,opcode,outgoing,cancel.Token);
            MarkSent(generation);
        }
        catch(Exception e) when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        {if(!cancel.IsCancellationRequested)CloseGeneration(generation,"send_io_error","发送失败，连接已关闭");}
        finally {if(writerHeld)_sendLock.Release();}
    }
    // Source-shaped binary payload; same connection generation, cancellation and
    // serialized writer as JSON. Profile/phase admission belongs to the owning
    // session. Copy caller-owned bytes before any asynchronous wait.
    public Task SendPacketAsync(Packet packet, CancellationToken scopeCancellation = default)
    {
        ArgumentNullException.ThrowIfNull(packet);
        byte[] frame=FrameCodec.Encode(packet.Opcode,packet.Payload);
        Stream? stream;CancellationTokenSource? cancel;int generation;
        lock(_lifecycleGate){stream=_stream;cancel=_cancel;generation=_generation;}
        return stream is null||cancel is null||cancel.IsCancellationRequested?Task.CompletedTask:
            SendPacketCoreAsync(stream,cancel,generation,frame,scopeCancellation);
    }
    // Optional internal observation. Completion means local socket write only,
    // never peer receipt/admission. The old public entry allocates no observer.
    internal enum BinaryWriteOutcome { SocketWriteCompleted, NotConnected, CancelledBeforeWrite, WriteFailed }
    internal Task SendPacketObservedAsync(Packet packet,CancellationToken scopeCancellation,Action<BinaryWriteOutcome> observer)
    {
        ArgumentNullException.ThrowIfNull(packet);
        byte[] frame=FrameCodec.Encode(packet.Opcode,packet.Payload);
        Stream? stream;CancellationTokenSource? cancel;int generation;
        lock(_lifecycleGate){stream=_stream;cancel=_cancel;generation=_generation;}
        if(stream is null||cancel is null||cancel.IsCancellationRequested)
        { ObserveBinaryWrite(observer,BinaryWriteOutcome.NotConnected);return Task.CompletedTask; }
        return SendPacketCoreAsync(stream,cancel,generation,frame,scopeCancellation,observer);
    }
    private static void ObserveBinaryWrite(Action<BinaryWriteOutcome>? observer,BinaryWriteOutcome outcome)
    { if(observer is not null)try{observer(outcome);}catch(Exception){} }
    private async Task SendPacketCoreAsync(Stream stream,CancellationTokenSource cancel,int generation,byte[] frame,CancellationToken scopeCancellation,Action<BinaryWriteOutcome>? observer=null)
    {
        bool writerHeld=false,writeStarted=false;
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancel.Token, scopeCancellation);
            await _sendLock.WaitAsync(linked.Token);writerHeld=true;
            if(generation!=_generation||cancel.IsCancellationRequested||scopeCancellation.IsCancellationRequested)
            {ObserveBinaryWrite(observer,BinaryWriteOutcome.CancelledBeforeWrite);return;}
            writeStarted=true;
            await stream.WriteAsync(frame,cancel.Token);MarkSent(generation);
            ObserveBinaryWrite(observer,BinaryWriteOutcome.SocketWriteCompleted);
        }
        catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        {
            // Scope cancellation is harmless only while waiting for the writer.
            // Started frames use connection cancellation alone, so later map
            // retirement cannot excuse a partial-frame failure. Close while
            // holding the shared writer: no queued JSON/binary/path frame may
            // start on this stream between failure and connection retirement.
            if(!cancel.IsCancellationRequested &&
                (writeStarted || e is not OperationCanceledException || !scopeCancellation.IsCancellationRequested))
                CloseGeneration(generation,"binary_send_io_error","二进制发送失败，连接已关闭");
            ObserveBinaryWrite(observer,!writeStarted&&e is OperationCanceledException?BinaryWriteOutcome.CancelledBeforeWrite:BinaryWriteOutcome.WriteFailed);
        }
        finally {if(writerHeld)_sendLock.Release();}
    }
    private readonly object _pathOrder=new();
    private Task _pathTail=Task.CompletedTask;
    // Preserve concrete shape and explicit FIFO among path commands/heartbeats.
    // SemaphoreSlim alone does not promise waiter order. Capture the connection
    // before queuing so a delayed old command can never enter a new connection.
    public Task SendPathAsync(PathWireMessage message)
    {
        var packet=PathMovementCodec.Encode(message);
        Stream? stream;CancellationTokenSource? cancel;int generation;
        lock(_lifecycleGate){stream=_stream;cancel=_cancel;generation=_generation;}
        if(stream is null||cancel is null||cancel.IsCancellationRequested)return Task.CompletedTask;
        lock(_pathOrder)return _pathTail=SendPathAfterAsync(_pathTail.IsCompletedSuccessfully?Task.CompletedTask:_pathTail,stream,cancel,generation,packet);
    }
    private async Task SendPathAfterAsync(Task prior,Stream stream,CancellationTokenSource cancel,int generation,Packet packet)
    {
        await prior;
        if(generation!=_generation||cancel.IsCancellationRequested)return;
        bool writerHeld=false;
        try
        {
            await _sendLock.WaitAsync(cancel.Token);writerHeld=true;
            if(generation==_generation&&!cancel.IsCancellationRequested)
            {
                await FrameCodec.WriteAsync(stream,packet.Opcode,packet.Payload,cancel.Token);
                MarkSent(generation);
            }
        }
        catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        {if(!cancel.IsCancellationRequested)CloseGeneration(generation,"path_send_io_error","路径发送失败，连接已关闭");}
        finally {if(writerHeld)_sendLock.Release();}
    }
    private void MarkSent(int generation)
    { lock(_lifecycleGate)if(generation==_generation)Interlocked.Exchange(ref _lastSentMs,_milliseconds()); }
    // Checking and closing share the same narrow gate as reconnect. An old send
    // fault cannot pass its check and then close a newly assigned socket.
    private void CloseGeneration(int generation,string reason,string notice)
    {
        lock(_lifecycleGate)
        {
            if(generation!=_generation)return;
            Volatile.Write(ref _closeReason,reason);Notices.Enqueue(notice);Disconnect(false);
        }
    }
    public void Disconnect(bool notify=true)
    {
        lock(_lifecycleGate)
        {
            Interlocked.Increment(ref _generation);
            try{_cancel?.Cancel();}
            finally
            {
                try{if(_transportOwner is not null)_transportOwner.Dispose();else _client?.Dispose();}
                finally{_cancel=null;_client=null;_stream=null;_transportOwner=null;while(Incoming.TryDequeue(out _)){}}
            }
            if(notify){Volatile.Write(ref _closeReason,"local_disconnect");Notices.Enqueue("已退出服务器");}
        }
    }
    public void Dispose()
    {
        Disconnect(false);
        // SemaphoreSlim.Dispose is unsafe while cancelled WaitAsync/Release
        // continuations are still unwinding. This private semaphore never opens
        // AvailableWaitHandle, so it owns no OS handle. Retired send tasks finish
        // against their captured cancelled connection, then GC reclaims it.
    }
}

public enum ReceiveQueueStatus { Empty, Packet, Closed, OwnerChanged }
public readonly record struct ConnectionReceiveLease(int Generation, bool CanDrain);
