using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;

if(args.Length!=1)throw new ArgumentException("fresh-output");
string output=Path.GetFullPath(args[0]);if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
var checks=new List<string>();
void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks.Add(name);Console.WriteLine("PASS "+name);}
void Until(Func<bool> test){long end=Environment.TickCount64+10000;while(!test()){if(Environment.TickCount64>end)throw new TimeoutException();Thread.Sleep(1);}}
(GameConnection,TcpListener,TcpClient) Open(GameConnection? reuse=null){
 var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var connection=reuse??new GameConnection();var accept=listener.AcceptTcpClientAsync();
 if(!connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult())throw new IOException("connect");
 return(connection,listener,accept.GetAwaiter().GetResult());
}
void Send(TcpClient peer,params int[] values){foreach(int v in values)FrameCodec.WriteAsync(peer.GetStream(),65000,BitConverter.GetBytes(v)).GetAwaiter().GetResult();}
bool Filter(Exception e)=>e is System.Text.Json.JsonException or IOException or InvalidDataException or ArgumentException or InvalidOperationException;
using(var idle=new GameConnection()){
 int closed=0,handled=0;var r=ConnectionReceiveDispatcher.Drain(idle,()=>true,_=>handled++,()=>closed++);
 Check(r.Stop==ReceiveDrainStop.Idle&&r.Packets==0&&handled==0&&closed==0,"initial idle never reports disconnect");
}
foreach(bool bounded in new[]{true,false}){
 var (c,l,p)=Open();using(c)using(l)using(p){
  Send(p,Enumerable.Range(0,83).ToArray());Until(()=>c.Incoming.Count==83);var seen=new List<int>();int closed=0;
  var r=ConnectionReceiveDispatcher.Drain(c,()=>true,q=>seen.Add(BitConverter.ToInt32(q.Payload)),()=>closed++,maximumPackets:bounded?80:null);
  Check(r.Packets==(bounded?80:83)&&seen.SequenceEqual(Enumerable.Range(0,bounded?80:83)),"FIFO and original budget "+bounded);
  Check(r.Stop==(bounded?ReceiveDrainStop.Budget:ReceiveDrainStop.Empty)&&c.Incoming.Count==(bounded?3:0)&&closed==0,"normal live drain preserves remainder "+bounded);
  if(bounded){r=ConnectionReceiveDispatcher.Drain(c,()=>true,q=>seen.Add(BitConverter.ToInt32(q.Payload)),()=>closed++,maximumPackets:80);Check(r.Packets==3&&r.Stop==ReceiveDrainStop.Empty&&seen.SequenceEqual(Enumerable.Range(0,83)),"next frame consumes exact remaining3");}
  r=ConnectionReceiveDispatcher.Drain(c,()=>true,_=>throw new Exception("not invoked"),()=>closed++,maximumPackets:0);
  Check(r.Stop==ReceiveDrainStop.Budget&&r.Packets==0&&closed==0,"zero budget never consumes "+bounded);
 }
}
foreach(string fault in new[]{"eof","invalid-frame","truncated-frame"})foreach(bool before in new[]{true,false}){
 var(c,l,p)=Open();using(c)using(l)using(p){
  Send(p,1,2);Until(()=>c.Incoming.Count==2);var seen=new List<int>();int closed=0;
  void Fault(){
   if(fault=="invalid-frame")p.GetStream().Write(Convert.FromHexString("00000000"));
   if(fault=="truncated-frame")p.GetStream().Write(Convert.FromHexString("0900FE0001"));
   if(fault!="invalid-frame")p.Client.Shutdown(SocketShutdown.Both);
   Until(()=>!c.Notices.IsEmpty);
  }
  if(before)Fault();
  var r=ConnectionReceiveDispatcher.Drain(c,()=>true,q=>{seen.Add(BitConverter.ToInt32(q.Payload));if(!before&&seen.Count==1)Fault();},()=>{closed++;while(c.Notices.TryDequeue(out _)){}c.Disconnect(false);},maximumPackets:80);
  Check(r.Stop==ReceiveDrainStop.Closed&&r.Packets==(before?0:1)&&closed==1,"closure boundary stop "+fault+" before="+before);
  Check(seen.SequenceEqual(before?Array.Empty<int>():new[]{1})&&c.Incoming.IsEmpty,"no queued packet crosses close "+fault+" before="+before);
  r=ConnectionReceiveDispatcher.Drain(c,()=>true,_=>throw new Exception("not invoked"),()=>closed++);
  Check(r.Stop==ReceiveDrainStop.Idle&&closed==1,"closed presentation not repeated each frame "+fault+" before="+before);
 }
}
foreach(string error in new[]{"none","invalid-operation","invalid-data"}){
 var(c,l,p)=Open();using(c)using(l)using(p){
  Send(p,1,2);Until(()=>c.Incoming.Count==2);int handled=0,closed=0,rejected=0;TcpListener? nextListener=null;TcpClient? nextPeer=null;
  var r=ConnectionReceiveDispatcher.Drain(c,()=>true,q=>{
   handled++;var next=Open(c);nextListener=next.Item2;nextPeer=next.Item3;Send(nextPeer,99);Until(()=>c.Incoming.Count==1);
   if(error=="invalid-operation")throw new InvalidOperationException("old owner error");
   if(error=="invalid-data")throw new InvalidDataException("old owner error");
  },()=>{closed++;c.Disconnect(false);},maximumPackets:80,rejected:_=>{rejected++;c.Disconnect(false);},rejectException:Filter);
  Check(r.Stop==ReceiveDrainStop.OwnerChanged&&r.Packets==1&&handled==1,"same-object replacement retires old drain "+error);
  Check(closed==0&&rejected==0&&c.Connected&&c.Incoming.Count==1,"replacement queue survives old callback and error "+error);
  int value=0;r=ConnectionReceiveDispatcher.Drain(c,()=>true,q=>value=BitConverter.ToInt32(q.Payload),()=>closed++);
  Check(r.Stop==ReceiveDrainStop.Empty&&r.Packets==1&&value==99,"next invocation owns new queue "+error);
  nextPeer!.Dispose();nextListener!.Stop();
 }
}
foreach(string error in new[]{"invalid-operation","invalid-data"}){
 var(c,l,p)=Open();using(c)using(l)using(p){
  Send(p,1,2);Until(()=>c.Incoming.Count==2);int prefix=0,rejected=0;
  var r=ConnectionReceiveDispatcher.Drain(c,()=>true,q=>{prefix=BitConverter.ToInt32(q.Payload);if(error=="invalid-operation")throw new InvalidOperationException();throw new InvalidDataException();},()=>throw new Exception("wrong close callback"),maximumPackets:80,rejected:_=>{rejected++;c.Disconnect(false);},rejectException:Filter);
  Check(r.Stop==ReceiveDrainStop.Rejected&&r.Packets==1&&prefix==1&&rejected==1,"current-owner exception consumes one slot and rejects "+error);
  Check(!c.Connected&&c.Incoming.IsEmpty,"current-owner rejection clears later frames "+error);
 }
}
{
 var(c,l,p)=Open();using(c)using(l)using(p){
  var old=c.CaptureReceiveLease();var next=Open(c);using var nl=next.Item2;using var np=next.Item3;Send(np,99);Until(()=>c.Incoming.Count==1);
  Check(c.TakeIncoming(out var stolen,old.Generation)==ReceiveQueueStatus.OwnerChanged&&stolen is null&&c.Incoming.Count==1,"lease generation checked atomically with dequeue");
  var current=c.CaptureReceiveLease();Check(c.TakeIncoming(out var good,current.Generation)==ReceiveQueueStatus.Packet&&BitConverter.ToInt32(good!.Payload)==99,"fresh transport lease receives new packet");
 }
}
{
 var(c,l,p)=Open();using(c)using(l)using(p){
  Send(p,1);Until(()=>c.Incoming.Count==1);int closed=0,handled=0;
  // Explicit unit-state fixture for the pending-connect branch, not a claim
  // that a real TCP connect was stalled. Socket framing tests above are real.
  var reason=typeof(GameConnection).GetField("_closeReason",BindingFlags.NonPublic|BindingFlags.Instance)!;reason.SetValue(c,"connecting");
  var r=ConnectionReceiveDispatcher.Drain(c,()=>true,_=>handled++,()=>closed++);
  Check(r.Stop==ReceiveDrainStop.Idle&&c.Incoming.Count==1&&closed==0&&handled==0,"connecting branch neither consumes nor disconnects");
  reason.SetValue(c,"connected");r=ConnectionReceiveDispatcher.Drain(c,()=>true,_=>handled++,()=>closed++);
  Check(r.Packets==1&&handled==1&&closed==0,"connected branch resumes ordinary dispatch");
 }
}
{
 var(c,l,p)=Open();using(c)using(l)using(p){
  Send(p,1,2);Until(()=>c.Incoming.Count==2);bool current=true;int handled=0,closed=0;
  var r=ConnectionReceiveDispatcher.Drain(c,()=>current,_=>{handled++;current=false;},()=>closed++);
  Check(r.Stop==ReceiveDrainStop.OwnerChanged&&handled==1&&closed==0&&c.Incoming.Count==1,"business owner replacement stops without altering its recovery policy");
 }
}
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks=checks.Count,passed=checks,kind="production dispatcher with real loopback frames; no Godot UI execution"},new JsonSerializerOptions{WriteIndented=true}));
