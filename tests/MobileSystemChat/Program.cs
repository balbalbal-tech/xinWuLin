using System.Net;
using System.Net.Sockets;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using FrameCodec=Jianxia2.Shared.FrameCodec;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
void Reject(Action action,string name){try{action();throw new Exception(name);}catch(ProtocolException){Check(true,name);}}
var packet=MobileWorldCodec.EncodeSystemAnnouncement("公告");
Check(packet.Opcode==75&&packet.Payload.SequenceEqual(new byte[]{1,0,0,0,0,6,0,0xe5,0x85,0xac,0xe5,0x91,0x8a}),"exact signed-channel/u32flags/String16 UTF8 wire");
Check(MobileWorldCodec.DecodeSystemAnnouncement(packet)=="公告","UTF8 roundtrip");
foreach(byte channel in new byte[]{0,2,255}){var b=(byte[])packet.Payload.Clone();b[0]=channel;Reject(()=>MobileWorldCodec.DecodeSystemAnnouncement(new(75,b)),"unsupported signed channel "+channel);}
foreach(uint flags in new uint[]{1,0x10000,0x20000,0x80000000}){var b=(byte[])packet.Payload.Clone();System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(1),flags);Reject(()=>MobileWorldCodec.DecodeSystemAnnouncement(new(75,b)),"unsupported flag "+flags);}
Reject(()=>MobileWorldCodec.DecodeSystemAnnouncement(new(75,[1,0,0,0,0,1,0,255])),"invalid UTF8");
Reject(()=>MobileWorldCodec.DecodeSystemAnnouncement(new(75,[1,0,0,0,0,1,0,0])),"embedded NUL");
Reject(()=>MobileWorldCodec.DecodeSystemAnnouncement(new(75,[1,0,0,0,0,0,0])),"empty finite text");
Reject(()=>MobileWorldCodec.DecodeSystemAnnouncement(new(75,[..packet.Payload,0])),"format or trailing args rejected");
Reject(()=>MobileWorldCodec.DecodeSystemAnnouncement(new(75,packet.Payload[..^1])),"truncated UTF8 payload");
Reject(()=>MobileWorldCodec.EncodeSystemAnnouncement("\ud800"),"unpaired surrogate");
Reject(()=>MobileWorldCodec.EncodeSystemAnnouncement("A\0B"),"encoder NUL");
Reject(()=>MobileWorldCodec.EncodeSystemAnnouncement(new string('x',65536)),"String16 overflow");
Reject(()=>MobileWorldCodec.EncodeSystemAnnouncement("公告",new(MaxStringBytes:5)),"configured UTF8 string bound");
var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
long now=100;
using var client=new MobileBootstrapClient(monotonicMilliseconds:()=>now);
void Wait(Func<bool> done){long end=Environment.TickCount64+5000;while(!done()){client.Pump();if(Environment.TickCount64>end)throw new TimeoutException(client.Phase+":"+client.Failure);Thread.Sleep(1);}}
TcpClient Connect(){var accept=listener.AcceptTcpClientAsync();Check(client.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(),"actual loopback connect");return accept.GetAwaiter().GetResult();}
void Deliver(TcpClient peer,Packet p)=>peer.GetStream().Write(FrameCodec.Encode(p.Opcode,p.Payload));
try
{
 using(var peer=Connect())
 {
  Deliver(peer,packet);Wait(()=>client.SystemAnnouncements.Count==1);
  Check(client.Phase==MobileBootstrapPhase.Connected&&client.SystemAnnouncements[0]=="公告","actual FIFO receiver before hero admits server text");
  var first=client.SystemAnnouncementSnapshot;
  Check(first.NowMilliseconds==100&&first.Entries.Single() is {Sequence:1,ReceivedMilliseconds:100,Text:"公告"},"source clock metadata");
  now=200;Deliver(peer,packet);Wait(()=>client.SystemAnnouncements.Count==2);
  var duplicate=client.SystemAnnouncementSnapshot;Check(duplicate.Entries[1].Sequence==2&&duplicate.Entries[1].ReceivedMilliseconds==200&&duplicate.Entries[0].Text==duplicate.Entries[1].Text,"duplicate text retains distinct receive event");
  Check(first.Entries.Count==1,"structured snapshot immutable");
  for(int i=0;i<65;i++){Deliver(peer,MobileWorldCodec.EncodeSystemAnnouncement("n"+i));Wait(()=>client.SystemAnnouncements[^1]=="n"+i);}
  Check(client.SystemAnnouncements.Count==64&&client.SystemAnnouncements[0]=="n1"&&client.SystemAnnouncements[^1]=="n64","bounded chronological cache");
  client.Disconnect();Check(client.SystemAnnouncementSnapshot.Entries.Count==0,"disconnect retires structured entries");Check(client.SystemAnnouncements.Count==0,"disconnect retires cache");
 }
 using(var fresh=Connect())
 {
  Check(client.SystemAnnouncements.Count==0,"new socket starts empty");Deliver(fresh,MobileWorldCodec.EncodeSystemAnnouncement("新连接"));Wait(()=>client.SystemAnnouncements.Count==1);
  Check(client.SystemAnnouncements.Single()=="新连接","new owner receives only fresh text");
  Check(client.SystemAnnouncementSnapshot.Entries.Single().Sequence==1,"new connection sequence starts fresh");
  Deliver(fresh,new(75,[2,0,0,0,0,1,0,65]));Wait(()=>client.Phase==MobileBootstrapPhase.Failed);
  Check(client.SystemAnnouncements.Count==0,"unknown channel fails current connection and retires cache");
 }
 using(var overflow=Connect())
 {
  _=client.SystemAnnouncementSnapshot; // Admit the new generation before the exhaustion injection.
  typeof(MobileBootstrapClient).GetField("_systemAnnouncementSequence",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.SetValue(client,long.MaxValue);
  Deliver(overflow,packet);Wait(()=>client.Phase==MobileBootstrapPhase.Failed);
  Check(client.SystemAnnouncementSnapshot.Entries.Count==0,"sequence exhaustion fails closed without wrap");
 }
 Console.WriteLine($"FINALPASS {checks} mobile75 codec and actual loopback receiver checks");
}
finally{listener.Stop();}
