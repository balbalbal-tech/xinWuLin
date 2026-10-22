using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Shared;
// Test-only transparent TCP observer. Never retains auth, tokens, menu sessions,
// account names or passwords; only sanitized actual starter-reply fields.
internal sealed class StarterReplyWireProbe : IDisposable
{
 private readonly TcpListener listener=new(IPAddress.Loopback,0);
 private readonly CancellationTokenSource stop=new();
 private readonly Task run;private TcpClient? client,server;
 internal int Port=>((IPEndPoint)listener.LocalEndpoint).Port;
 internal StarterReplyWireProbe(int port){listener.Start();run=Run(port);}
 private async Task Run(int port)
 {
  try{
   client=await listener.AcceptTcpClientAsync(stop.Token);server=new();await server.ConnectAsync(IPAddress.Loopback,port,stop.Token);
   async Task Copy(NetworkStream from,NetworkStream to,bool upload){while(true){var p=await FrameCodec.ReadAsync(from,stop.Token);if(p is null)return;
    if(!upload&&p.Opcode==StarterStoryOp.Reply){var r=p.Json<StarterStoryReply>();Console.WriteLine("SAFE_ACTUAL_STARTER_REPLY "+JsonSerializer.Serialize(new{r.RequestOpcode,r.Accepted,r.Saved,r.Code,r.TaskFlowVersion,r.TaskFlowCatalogIdentity,State=r.State is null?null:new{r.State.CharacterId,r.State.Generation,r.State.Revision,r.State.SourceCatalogSha256,Tasks=r.State.Tasks.Select(t=>new{t.TaskId,t.CanAccept,t.CanFinish,t.AcceptCode,t.FinishCode}),TaskItemReceiptsNull=r.State.TaskItemReceipts is null}}));}
    await FrameCodec.WriteAsync(to,p.Opcode,p.Payload,stop.Token);
   }}
   var a=Copy(client.GetStream(),server.GetStream(),true);var b=Copy(server.GetStream(),client.GetStream(),false);
   try{await await Task.WhenAny(a,b);}finally{stop.Cancel();client.Dispose();server.Dispose();try{await Task.WhenAll(a,b);}catch(Exception e)when(e is OperationCanceledException or IOException or ObjectDisposedException&&stop.IsCancellationRequested){}}
  }catch(Exception e)when(e is OperationCanceledException or ObjectDisposedException or SocketException&&stop.IsCancellationRequested){}
 }
 public void Dispose(){stop.Cancel();listener.Stop();client?.Dispose();server?.Dispose();run.GetAwaiter().GetResult();stop.Dispose();}
}
