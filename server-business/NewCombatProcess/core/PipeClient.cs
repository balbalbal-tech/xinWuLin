using System.Diagnostics;

namespace XinWuLin.NewCombatProcess;

/// <summary>One sequential client of its own child process. No listening socket or external-agent connection.</summary>
public sealed class PipeClient : IDisposable
{
    private readonly Process child;
    private readonly SemaphoreSlim serial=new(1,1);
    private readonly Task<string> errors;
    private bool unavailable;
    public int ProcessId=>child.Id;
    public int? ExitCode=>child.HasExited?child.ExitCode:null;
    private PipeClient(Process process){child=process;errors=child.StandardError.ReadToEndAsync();}
    public static PipeClient Start(string dotnetExecutable,string applicationDll,string existingOwnedParent,params string[] testArguments)
    {
        var start=new ProcessStartInfo(dotnetExecutable){UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};
        start.ArgumentList.Add(applicationDll);start.ArgumentList.Add("serve");start.ArgumentList.Add(existingOwnedParent);
        foreach(string value in testArguments)start.ArgumentList.Add(value);
        return new(Process.Start(start)??throw new IOException("service_start_failed"));
    }
    public async Task<Reply?> Exchange(Request request,int timeoutMilliseconds=5000)
    {
        if(!Protocol.ShapeValid(request)||timeoutMilliseconds is <1 or >10000)throw new ArgumentException("client_request_or_timeout");
        await serial.WaitAsync();
        try
        {
            if(unavailable||child.HasExited)return null;
            using var timeout=new CancellationTokenSource(timeoutMilliseconds);
            try
            {
                await Protocol.WriteLine(child.StandardInput.BaseStream,request,Protocol.MaximumRequestBytes,timeout.Token);
                byte[]? bytes=await Protocol.ReadLine(child.StandardOutput.BaseStream,Protocol.MaximumReplyBytes,timeout.Token);
                if(bytes is null)throw new EndOfStreamException("service_closed_without_reply");
                Reply reply=Protocol.Decode<Reply>(bytes,Protocol.MaximumReplyBytes);
                if(!Protocol.ReplyMatches(request,reply))throw new InvalidDataException("reply_identity_mismatch");
                return reply;
            }
            catch(Exception e) when(e is IOException or OperationCanceledException or System.Text.Json.JsonException or ArgumentException)
            {unavailable=true;if(!child.WaitForExit(200))StopChild();return null;}
        }
        finally{serial.Release();}
    }
    private void StopChild()
    {
        try{if(!child.HasExited){child.Kill(true);child.WaitForExit(2000);}}
        catch(InvalidOperationException){ }
    }
    public async Task<string> ErrorText()=>await errors;
    public void Dispose()
    {
        unavailable=true;
        try{if(!child.HasExited){child.StandardInput.Close();if(!child.WaitForExit(1000))StopChild();}}
        finally{child.Dispose();serial.Dispose();}
    }
}
