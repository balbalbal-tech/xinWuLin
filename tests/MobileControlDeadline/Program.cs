using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
var watch=new MobileControlDeadline();
watch.Begin("first",0);Check(!watch.IsExpired(119999),"deadline early");Check(watch.IsExpired(120000),"deadline exact");
watch.Complete("first");Check(!watch.IsExpired(120001),"matched completion cancels");
watch.Begin("retired",0);watch.Clear();Check(!watch.IsExpired(120001),"retirement clears");
await Probe(false);await Probe(true);
Console.WriteLine($"PASS {checks} checks: real TCP matched Pongs cannot extend unanswered control; completed control stays live.");
async Task Probe(bool answer)
{
    long now=0;
    using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
    using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(15));
    using var client=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>now);
    var accepting=listener.AcceptTcpClientAsync(stop.Token).AsTask();
    Check(await client.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"connect");
    using var peer=await accepting;var stream=peer.GetStream();
    int pongCount=0;
    var server=Task.Run(async()=>
    {
        try
        {
            while(!stop.IsCancellationRequested)
            {
                var p=await FrameCodec.ReadAsync(stream,stop.Token);if(p is null)break;
                if(p.Opcode==Op.AuthLogin)
                {
                    var request=WireJson.Decode<AuthRequest>(p.Payload);
                    if(answer)await FrameCodec.WriteJsonAsync(stream,Op.AuthResult,new AuthResult{RequestId=request.RequestId,Success=false,RuntimeMode=MobileBootstrapClient.ExpectedRuntimeMode},stop.Token);
                }
                else if(p.Opcode==Op.Ping)
                {
                    var request=WireJson.Decode<EmptyRequest>(p.Payload);
                    Interlocked.Increment(ref pongCount);
                    await FrameCodec.WriteJsonAsync(stream,Op.Pong,new ActionResult{RequestId=request.RequestId,RequestOpcode=Op.Ping,Success=true},stop.Token);
                }
            }
        }
        catch(Exception e)when(e is OperationCanceledException or System.IO.IOException or SocketException){}
    });
    client.SendControl(Op.AuthLogin,new AuthRequest{Username="test",Password="test"});
    async Task Receive()
    {
        var deadline=Environment.TickCount64+3000;
        while(client.Connection.Incoming.IsEmpty && Environment.TickCount64<deadline)await Task.Delay(1,stop.Token);
        Check(!client.Connection.Incoming.IsEmpty,"server reply queued");client.Pump();
    }
    if(answer)await Receive();
    for(int i=1;i<120;i++){now=i*1000;client.Pump();await Receive();}
    Check(Volatile.Read(ref pongCount)==119,"real matched pong count");
    now=120000;client.Pump();
    Check(answer?client.Phase!=MobileBootstrapPhase.Failed:client.Phase==MobileBootstrapPhase.Failed && client.Failure=="mobile_control_response_timeout", "unanswered control deadline despite Pongs");
    client.Disconnect();stop.Cancel();await server;
}
