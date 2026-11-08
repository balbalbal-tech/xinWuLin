using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Jianxia2.Shared;
namespace Jianxia2.Client.Networking;

/// <summary>A real bounded TCP connection. All Godot state changes happen when the main thread drains these queues.</summary>
public sealed partial class GameConnection : IDisposable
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
            // Weak provenance remains for explicit post-dequeue dispatch fences; no strong packet retention.
            return ReceiveQueueStatus.Packet;
        }
    }
    public async Task<bool> ConnectAsync(string host,int port)
    {
        int generation;TcpClient client;CancellationTokenSource cancel;Stream connectedStream;IDisposable connectedOwner;GenerationWrites writes;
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
                _writes=writes=new GenerationWrites(generation,connectedStream,cancel,client);
            }
            _=ReadLoopAsync(connectedStream,connectedOwner,cancel,generation,writes);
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
        CancellationTokenSource cancel;int generation;IDisposable owner;GenerationWrites writes;
        lock(_lifecycleGate)
        {
            lock(_ownedStreams){if(_ownedStreams.TryGetValue(transport,out _))throw new InvalidOperationException("transport_already_owned");_ownedStreams.Add(transport,new object());}
            try{if(!transport.CanRead||!transport.CanWrite)throw new ArgumentException("duplex_transport_required");}catch{transport.Dispose();throw;}
            owner=new OwnedTransportOwner(transport);
            try{Disconnect(false);}catch{owner.Dispose();throw;}generation=Interlocked.Increment(ref _generation);
            _transportOwner=owner;_stream=transport;_client=null;cancel=new CancellationTokenSource();_cancel=cancel;
            _writes=writes=new GenerationWrites(generation,transport,cancel,null);
            while(Notices.TryDequeue(out _)){}
            Interlocked.Exchange(ref _lastSentMs,-1);Interlocked.Exchange(ref _lastReceivedMs,-1);
            Volatile.Write(ref _receiveQueuePeak,0);Volatile.Write(ref _closeReason,"connected");
        }
        _=ReadLoopAsync(transport,owner,cancel,generation,writes);
    }
    private async Task ReadLoopAsync(Stream stream,IDisposable owner,CancellationTokenSource cancel,int generation,GenerationWrites writes)
    {
        string reason="receive_cancelled";bool cleanEof=false;
        try
        {
            while(!cancel.IsCancellationRequested)
            {
                var packet=await FrameCodec.ReadAsync(stream,cancel.Token);
                if(packet is null){reason="peer_closed";cleanEof=true;break;}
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
            try{owner.Dispose();}catch(Exception){reason="receive_owner_dispose_failed";cleanEof=false;}finally
            {
            lock(_lifecycleGate)
            {
                CompleteReader(writes,reason,cleanEof);
                if(generation==_generation && !cancel.IsCancellationRequested)
                {Volatile.Write(ref _closeReason,reason);cancel.Cancel();Notices.Enqueue("连接已断开，状态与保存结果需重新向服务器确认");}
            }
            }
        }
    }
    public async Task SendAsync<T>(ushort opcode,T value)
    {
        var w=AdmitWrite();if(w is null)return;
        bool writerHeld=false,success=false;
        try
        {
            await _sendLock.WaitAsync(w.Cancel.Token);writerHeld=true;
            if(w.Generation!=_generation||w.Cancel.IsCancellationRequested)return;
            object? outgoing=value;if(value is Versioned v && string.IsNullOrEmpty(v.RequestId))outgoing=v with{RequestId=Guid.NewGuid().ToString("N")};
            await FrameCodec.WriteJsonAsync(w.Stream,opcode,outgoing,w.Cancel.Token);
            MarkSent(w.Generation);success=true;
        }
        catch(Exception e) when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        {MarkWriteFailure(w,"json_write_failed");if(!w.Cancel.IsCancellationRequested)CloseGeneration(w.Generation,"send_io_error","发送失败，连接已关闭");}
        finally {if(writerHeld)_sendLock.Release();CompleteWrite(w,success);}
    }
    // Register before encoding or asynchronous queueing: close includes ALL writers.
    public Task SendPacketAsync(Packet packet, CancellationToken scopeCancellation = default)
    {
        GenerationWrites? w;
        try{w=AdmitWrite();}catch(ConnectionClosingException e){return Task.FromException(e);}
        if(w is null){ArgumentNullException.ThrowIfNull(packet);_=FrameCodec.Encode(packet.Opcode,packet.Payload);return Task.CompletedTask;}
        try{ArgumentNullException.ThrowIfNull(packet);var frame=FrameCodec.Encode(packet.Opcode,packet.Payload);return SendPacketCoreAsync(w,frame,scopeCancellation);}
        catch{CompleteWrite(w,false);throw;}
    }
    internal enum BinaryWriteOutcome { SocketWriteCompleted, NotConnected, CancelledBeforeWrite, WriteFailed, Closing }
    internal Task SendPacketObservedAsync(Packet packet,CancellationToken scopeCancellation,Action<BinaryWriteOutcome> observer)
    {
        GenerationWrites? w;
        try{w=AdmitWrite();}catch(ConnectionClosingException){ObserveBinaryWrite(observer,BinaryWriteOutcome.Closing);return Task.CompletedTask;}
        if(w is null){ArgumentNullException.ThrowIfNull(packet);_=FrameCodec.Encode(packet.Opcode,packet.Payload);ObserveBinaryWrite(observer,BinaryWriteOutcome.NotConnected);return Task.CompletedTask;}
        try{ArgumentNullException.ThrowIfNull(packet);var frame=FrameCodec.Encode(packet.Opcode,packet.Payload);return SendPacketCoreAsync(w,frame,scopeCancellation,observer);}
        catch{CompleteWrite(w,false);ObserveBinaryWrite(observer,BinaryWriteOutcome.WriteFailed);throw;}
    }
    private static void ObserveBinaryWrite(Action<BinaryWriteOutcome>? observer,BinaryWriteOutcome outcome)
    { if(observer is not null)try{observer(outcome);}catch(Exception){} }
    private async Task SendPacketCoreAsync(GenerationWrites w,byte[] frame,CancellationToken scopeCancellation,Action<BinaryWriteOutcome>? observer=null)
    {
        bool writerHeld=false,writeStarted=false,success=false;
        try
        {
            using var linked=CancellationTokenSource.CreateLinkedTokenSource(w.Cancel.Token,scopeCancellation);
            await _sendLock.WaitAsync(linked.Token);writerHeld=true;
            if(w.Generation!=_generation||w.Cancel.IsCancellationRequested||scopeCancellation.IsCancellationRequested)
            {ObserveBinaryWrite(observer,BinaryWriteOutcome.CancelledBeforeWrite);return;}
            writeStarted=true;
            await w.Stream.WriteAsync(frame,w.Cancel.Token);MarkSent(w.Generation);success=true;
            ObserveBinaryWrite(observer,BinaryWriteOutcome.SocketWriteCompleted);
        }
        catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        {
            MarkWriteFailure(w,"binary_write_failed_or_cancelled");
            if(!w.Cancel.IsCancellationRequested&&(writeStarted||e is not OperationCanceledException||!scopeCancellation.IsCancellationRequested))
                CloseGeneration(w.Generation,"binary_send_io_error","二进制发送失败，连接已关闭");
            ObserveBinaryWrite(observer,!writeStarted&&e is OperationCanceledException?BinaryWriteOutcome.CancelledBeforeWrite:BinaryWriteOutcome.WriteFailed);
        }
        finally{if(writerHeld)_sendLock.Release();CompleteWrite(w,success);}
    }
    private readonly object _pathOrder=new();
    // Preserve FIFO and register before Encode / waiting on a prior path task.
    public Task SendPathAsync(PathWireMessage message)
    {
        GenerationWrites? w;
        try{w=AdmitWrite();}catch(ConnectionClosingException e){return Task.FromException(e);}
        if(w is null){_=PathMovementCodec.Encode(message);return Task.CompletedTask;}
        try
        {
            var packet=PathMovementCodec.Encode(message);
            lock(_pathOrder)return w.PathTail=SendPathAfterAsync(w.PathTail,w,packet);
        }
        catch{CompleteWrite(w,false);throw;}
    }
    private async Task SendPathAfterAsync(Task prior,GenerationWrites w,Packet packet)
    {
        bool writerHeld=false,success=false;
        try
        {
            await prior;
            if(w.Generation!=_generation||w.Cancel.IsCancellationRequested)return;
            await _sendLock.WaitAsync(w.Cancel.Token);writerHeld=true;
            if(w.Generation==_generation&&!w.Cancel.IsCancellationRequested)
            {await FrameCodec.WriteAsync(w.Stream,packet.Opcode,packet.Payload,w.Cancel.Token);MarkSent(w.Generation);success=true;}
        }
        catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        {MarkWriteFailure(w,"path_write_failed");if(!w.Cancel.IsCancellationRequested)CloseGeneration(w.Generation,"path_send_io_error","路径发送失败，连接已关闭");}
        finally{if(writerHeld)_sendLock.Release();CompleteWrite(w,success);}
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
            RetireGracefulGeneration();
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
