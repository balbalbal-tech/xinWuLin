using System.Diagnostics;
using System.Text;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldProcess;

namespace XinWuLin.NewCombatWorldClient;

public sealed class WorldPipeClient:IDisposable
{
    private readonly object gate=new();private readonly Process process;private readonly Task<string> stderr;
    private bool broken,disposed;
    public WorldSnapshot Welcome{get;}
    public int ProcessId=>process.Id;
    private WorldPipeClient(Process child)
    {
        process=child;stderr=process.StandardError.ReadToEndAsync();
        var hello=Read();if(hello.Protocol!=WorldWire.Protocol||hello.RequestId!=Guid.Empty||hello.Kind!=WorldReplyKind.Snapshot||hello.Current is null||hello.Receipt is not null)
            throw new InvalidDataException("world_service_hello");Welcome=hello.Current;
    }
    public static WorldPipeClient Start(string dotnetPath,string appDll,string exactWorldPath,string? witness=null)
    {
        var psi=new ProcessStartInfo(Path.GetFullPath(dotnetPath)){RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        foreach(string a in new[]{Path.GetFullPath(appDll),"open",Path.GetFullPath(exactWorldPath)})psi.ArgumentList.Add(a);if(witness is not null)psi.ArgumentList.Add(Path.GetFullPath(witness));
        var child=Process.Start(psi)??throw new IOException("world_service_start_failed");
        try{return new(child);}catch{try{child.StandardInput.Close();if(!child.WaitForExit(1000))child.Kill(true);}finally{child.Dispose();}throw;}
    }
    private WorldReply Read()
    {
        string? line=process.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult();
        if(line is null)throw new IOException("world_service_pipe_closed");
        return WorldWire.Decode<WorldReply>(Encoding.UTF8.GetBytes(line),WorldWire.MaximumReplyBytes);
    }
    public WorldReply Exchange(WorldRequest request)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);if(broken)throw new IOException("world_pipe_requires_reconnect");
            try
            {
                byte[] bytes=WorldWire.Encode(request);if(bytes.Length>WorldWire.MaximumRequestBytes)throw new InvalidDataException("world_request_size");
                process.StandardInput.WriteLine(Encoding.UTF8.GetString(bytes));process.StandardInput.Flush();var reply=Read();
                if(reply.Protocol!=WorldWire.Protocol||reply.RequestId!=request.RequestId)throw new InvalidDataException("world_reply_identity");return reply;
            }
            catch{broken=true;throw;}
        }
    }
    public void Dispose()
    {
        lock(gate)
        {
            if(disposed)return;disposed=true;
            try{process.StandardInput.Close();if(!process.WaitForExit(1000)){process.Kill(true);process.WaitForExit(1000);}if(stderr.IsCompleted)_=stderr.GetAwaiter().GetResult();}
            catch(IOException){}catch(InvalidOperationException){}finally{process.Dispose();}
        }
    }
}
