using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Networking.MobileBootstrap;
int n=0;void Check(bool value,string name){if(!value)throw new Exception(name);n++;Console.WriteLine("PASS "+name);}
using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();int port=((IPEndPoint)listener.LocalEndpoint).Port;
using var client=new MobileBootstrapClient();
async Task Eof(bool drainNotice)
{
    var accept=listener.AcceptTcpClientAsync();Check(await client.ConnectAsync("127.0.0.1",port),"actual TCP connects");using var peer=await accept;
    Check(client.Failure=="","new connection clears old failure");peer.Close();
    var end=DateTime.UtcNow.AddSeconds(5);
    while(client.Connection.CloseReason!="peer_closed"&&DateTime.UtcNow<end)await Task.Delay(5);
    if(drainNotice)while(client.Connection.Notices.TryDequeue(out _)){}
    client.Pump();Check(client.Phase==MobileBootstrapPhase.Disconnected&&client.Failure=="peer_closed",drainNotice?"closed queue path preserves actual EOF reason":"notice path preserves actual EOF reason");
}
await Eof(false);await Eof(true);
var accepted=listener.AcceptTcpClientAsync();Check(await client.ConnectAsync("127.0.0.1",port),"reconnect before explicit local disconnect");using var live=await accepted;client.Disconnect();Check(client.Failure==""&&client.Phase==MobileBootstrapPhase.Disconnected,"explicit local disconnect does not invent transport failure");
Console.WriteLine($"PASS {n} transport reason checks");
