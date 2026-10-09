using System.Collections.Concurrent;
using System.Net.Sockets;
using Jianxia2.Shared;
namespace Jianxia2.Client.Networking;

/// <summary>A real bounded TCP connection. All Godot state changes happen when the main thread drains these queues.</summary>
public sealed class GameConnection : IDisposable
{
    private TcpClient? _client;
    private CancellationTokenSource? _cancel;
    private readonly SemaphoreSlim _sendLock=new(1,1);
    private int _generation;
    public readonly ConcurrentQueue<Packet> Incoming=new();
    public readonly ConcurrentQueue<string> Notices=new();
    public bool Connected=>_client?.Connected==true && _cancel is {IsCancellationRequested:false};
    public async Task<bool> ConnectAsync(string host,int port)
    {
        Disconnect(false);
        var generation=Interlocked.Increment(ref _generation);
        var client=new TcpClient {NoDelay=true};
        var cancel=new CancellationTokenSource();
        _client=client;_cancel=cancel;
        try
        {
            await client.ConnectAsync(host,port,cancel.Token).AsTask().WaitAsync(TimeSpan.FromSeconds(8),cancel.Token);
            if(generation!=_generation){client.Dispose();return false;}
            _=ReadLoopAsync(client,cancel,generation);
            return true;
        }
        catch(Exception e) when(e is SocketException or IOException or OperationCanceledException or TimeoutException)
        {
            if(generation==_generation){Notices.Enqueue("连接失败，请确认本地服务端已启动");Disconnect(false);}
            return false;
        }
    }
    private async Task ReadLoopAsync(TcpClient client,CancellationTokenSource cancel,int generation)
    {
        try
        {
            while(!cancel.IsCancellationRequested)
            {
                var packet=await FrameCodec.ReadAsync(client.GetStream(),cancel.Token);
                if(packet is null)break;
                if(generation==_generation){if(Incoming.Count>=512)throw new InvalidDataException("receive_queue_full");Incoming.Enqueue(packet);}
            }
        }
        catch(Exception e) when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException or InvalidDataException) { }
        finally
        {
            client.Dispose();
            if(generation==_generation && !cancel.IsCancellationRequested)
            {cancel.Cancel();Notices.Enqueue("连接已断开，角色进度已由服务端保存");}
        }
    }
    public async Task SendAsync<T>(ushort opcode,T value)
    {
        var client=_client;var cancel=_cancel;
        if(client is null || cancel is null || cancel.IsCancellationRequested)return;
        try
        {
            await _sendLock.WaitAsync(cancel.Token);
            try {object? outgoing=value;if(value is Versioned v && string.IsNullOrEmpty(v.RequestId))outgoing=v with{RequestId=Guid.NewGuid().ToString("N")};await FrameCodec.WriteJsonAsync(client.GetStream(),opcode,outgoing,cancel.Token);}
            finally {_sendLock.Release();}
        }
        catch(Exception e) when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        {if(!cancel.IsCancellationRequested){Notices.Enqueue("发送失败，连接已关闭");Disconnect(false);}}
    }
    private readonly object _pathOrder=new();
    private Task _pathTail=Task.CompletedTask;
    // Preserve concrete shape and explicit FIFO among path commands/heartbeats.
    // SemaphoreSlim alone does not promise waiter order. Capture the connection
    // before queuing so a delayed old command can never enter a new connection.
    public Task SendPathAsync(PathWireMessage message)
    {
        var packet=PathMovementCodec.Encode(message);
        var client=_client;var cancel=_cancel;int generation=_generation;
        if(client is null||cancel is null||cancel.IsCancellationRequested)return Task.CompletedTask;
        lock(_pathOrder)return _pathTail=SendPathAfterAsync(_pathTail.IsCompletedSuccessfully?Task.CompletedTask:_pathTail,client,cancel,generation,packet);
    }
    private async Task SendPathAfterAsync(Task prior,TcpClient client,CancellationTokenSource cancel,int generation,Packet packet)
    {
        await prior;
        if(generation!=_generation||cancel.IsCancellationRequested)return;
        try
        {
            await _sendLock.WaitAsync(cancel.Token);
            try
            {
                if(generation==_generation&&!cancel.IsCancellationRequested)
                    await FrameCodec.WriteAsync(client.GetStream(),packet.Opcode,packet.Payload,cancel.Token);
            }
            finally{_sendLock.Release();}
        }
        catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
        {if(generation==_generation&&!cancel.IsCancellationRequested){Notices.Enqueue("路径发送失败，连接已关闭");Disconnect(false);}}
    }
    public void Disconnect(bool notify=true)
    {
        Interlocked.Increment(ref _generation);
        _cancel?.Cancel();_client?.Dispose();_cancel=null;_client=null;
        while(Incoming.TryDequeue(out _)){}
        if(notify)Notices.Enqueue("已退出服务器");
    }
    public void Dispose(){Disconnect(false);_sendLock.Dispose();}
}
