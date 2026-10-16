using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Packet=Jianxia2.Shared.Packet;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
void Reject(Action a,string name){try{a();}catch(InvalidDataException){Check(true,name);return;}throw new Exception(name);}
foreach(uint key in new uint[]{0,65535})foreach(int v in new[]{int.MinValue,-1,0,1,int.MaxValue}){
 var p=TaskValueNotificationCodec.Encode(key,v);Check(TaskValueNotificationCodec.Decode(p)==new TaskValueNotification(key,v),"signed roundtrip "+key+":"+v);
 Check(FrameCodec.Encode(p.Opcode,p.Payload).Length==12,"12 byte mobile frame");}
Check(TaskValueNotificationCodec.Encode(65535,-1).Payload.SequenceEqual(new byte[]{255,255,0,0,255,255,255,255}),"exact U32key/I32 requested bytes");
Reject(()=>TaskValueNotificationCodec.Encode(65536,0),"invalid encoder key");
Reject(()=>TaskValueNotificationCodec.Decode(new(2800,[0,0,1,0,0,0,0,0])),"invalid received key");
foreach(int length in new[]{0,7,9})Reject(()=>TaskValueNotificationCodec.Decode(new(2800,new byte[length])),"strict payload length "+length);
Reject(()=>TaskValueNotificationCodec.Decode(new(80,new byte[8])),"mail never aliases NEW task");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("taskValue"),"old Auth default schema unchanged");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new ResumeRequest())).Contains("taskValue"),"old Resume default schema unchanged");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthResult())).Contains("taskValue"),"default AuthResult schema unchanged");
var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(40));
void Wait(MobileBootstrapClient c,Func<bool> done){long end=Environment.TickCount64+5000;while(!done()){c.Pump();if(Environment.TickCount64>end)throw new TimeoutException(c.Phase+":"+c.Failure);Thread.Sleep(1);}}
TcpClient Connect(MobileBootstrapClient c){var a=listener.AcceptTcpClientAsync();Check(c.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(),"actual TCP connect");return a.GetAwaiter().GetResult();}
Packet Read(TcpClient s)=>FrameCodec.ReadAsync(s.GetStream(),deadline.Token).GetAwaiter().GetResult()??throw new IOException("EOF");
void Send(TcpClient s,Packet p)=>s.GetStream().Write(FrameCodec.Encode(p.Opcode,p.Payload));
void Json<T>(TcpClient s,ushort op,T v)=>Send(s,new(op,WireJson.Encode(v)));
void World(TcpClient s,Jianxia2.MobileWorldProtocol.Packet p)=>Send(s,new(p.Opcode,p.Payload));
void Auth(MobileBootstrapClient c,TcpClient s,bool accepted,bool resume=false){string id=c.SendControl(resume?Op.AuthResume:Op.AuthLogin,resume?new ResumeRequest{Token="synthetic"}:new AuthRequest{Username="synthetic",Password="synthetic"});var request=Read(s);using(var j=JsonDocument.Parse(request.Payload))Check(j.RootElement.TryGetProperty("taskValueNotifications",out var flag)&&flag.GetBoolean(),"actual auth/resume requests capability");Json(s,Op.AuthResult,new AuthResult{RequestId=id,RuntimeMode=MobileBootstrapClient.ExpectedRuntimeMode,Success=true,TaskValueNotificationsAccepted=accepted});Wait(c,()=>c.Phase is MobileBootstrapPhase.Authenticated or MobileBootstrapPhase.Failed);}
void Notify(MobileBootstrapClient c,TcpClient s,uint k,int v){Send(s,TaskValueNotificationCodec.Encode(k,v));Wait(c,()=>c.TryGetReceivedTaskValue(k,out int got)&&got==v);}
try{
 using var c=new MobileBootstrapClient(monotonicMilliseconds:()=>0,enableTaskValueNotifications:true);
 using(var s=Connect(c)){
  Auth(c,s,true);Check(c.TaskValueNotificationsAccepted,"accepted actual auth generation");
  Check(!c.TryGetReceivedTaskValue(2913,out _),"missing remains unknown");
  string select=c.SendControl(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=77});Read(s);
  Notify(c,s,2913,0);Check(c.Phase==MobileBootstrapPhase.Selecting,"valid selecting owner receives before Ready");
  Json(s,Op.Result,new ActionResult{RequestId=select,RequestOpcode=Op.CharacterSelect,Success=true});
  var hero=ObjGuid.Create(77,11);var map=InstGuid.Create(1,25,1);
  World(s,MobileWorldCodec.EncodeLoadMap(new(hero,map,new(20,0,30,0))));Wait(c,()=>c.Phase==MobileBootstrapPhase.Loading);
  Notify(c,s,3123,-1);Check(c.TryGetReceivedTaskValue(2913,out int zero)&&zero==0,"known zero differs from unknown in Loading");
  Check(c.CompleteMapLoad(c.ScopeEpoch),"real map finish");Check(Read(s).Opcode==45,"actual45 writer");
  World(s,MobileWorldCodec.EncodeEnterMap(new(hero,map,new(20,0,30),new(0,0,1))));Wait(c,()=>c.Phase==MobileBootstrapPhase.InMap);
  World(s,MobileWorldCodec.EncodeLoadMap(new(hero,map,new(21,0,30,0))));Wait(c,()=>c.Phase==MobileBootstrapPhase.Loading);
  Check(c.TryGetReceivedTaskValue(3123,out int old)&&old==-1,"same Player lease map retirement preserves notifications");
  Notify(c,s,3123,8);Notify(c,s,3123,-3);Check(c.TryGetReceivedTaskValue(3123,out int last)&&last==-3,"last notification order, no inferred final server storage");
  string leave=c.SendControl(Op.CharacterLeave,new EmptyRequest());Read(s);Check(!c.TryGetReceivedTaskValue(3123,out _),"role retirement clears immediately");
  Send(s,TaskValueNotificationCodec.Encode(3123,9));Json(s,Op.Result,new ActionResult{RequestId=leave,RequestOpcode=Op.CharacterLeave,Success=true});Wait(c,()=>c.Phase==MobileBootstrapPhase.Authenticated);Check(!c.TryGetReceivedTaskValue(3123,out _),"in-flight retired role packet cannot refill");
  c.SendControl(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=78});Read(s);Notify(c,s,65535,int.MinValue);
  c.Disconnect();Check(!c.TaskValueNotificationsAccepted&&!c.TryGetReceivedTaskValue(65535,out _),"disconnect retires capability and character cache");
 }
 using(var s=Connect(c)){
  Auth(c,s,true,true);Check(c.TaskValueNotificationsAccepted&&!c.TryGetReceivedTaskValue(2913,out _),"new socket resume renegotiates but starts unknown");
  c.SendControl(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=77});Read(s);Notify(c,s,1,4);
  c.SendControl(Op.Logout,new EmptyRequest());Read(s);Check(!c.TaskValueNotificationsAccepted&&!c.TryGetReceivedTaskValue(1,out _),"logout immediately retires accepted owner");c.Disconnect();
 }
 using(var s=Connect(c)){Auth(c,s,false,true);Check(c.Phase==MobileBootstrapPhase.Failed&&c.Failure=="mobile_task_notification_capability_unsupported","successful auth without acceptance cannot enable gameplay");}
 using var legacy=new MobileBootstrapClient(monotonicMilliseconds:()=>0);
 using(var s=Connect(legacy)){string id=legacy.SendControl(Op.AuthLogin,new AuthRequest{Username="legacy",Password="synthetic"});Check(!Encoding.UTF8.GetString(Read(s).Payload).Contains("taskValue"),"disabled facade actual wire retains old schema");Json(s,Op.AuthResult,new AuthResult{RequestId=id,RuntimeMode=MobileBootstrapClient.ExpectedRuntimeMode,Success=true});Wait(legacy,()=>legacy.Phase==MobileBootstrapPhase.Authenticated);Send(s,TaskValueNotificationCodec.Encode(1,1));Wait(legacy,()=>legacy.Phase==MobileBootstrapPhase.Failed);Check(!legacy.TryGetReceivedTaskValue(1,out _),"unsolicited notification cannot fill old-profile cache");}
 Console.WriteLine($"FINALPASS {checks} task notification codec and real TCP client checks; synthetic peer, not GS setter execution");
}finally{listener.Stop();}
