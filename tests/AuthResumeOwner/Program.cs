using Packet = Jianxia2.Shared.Packet;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using System.Net.Sockets;
using System.Text.Json;

if(args.Length is <3 or >4)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
int checks=0,sequence=0;bool baseline=args.Length==4&&args[3]=="baseline";
var sockets=new List<TcpClient>();var unexpected=new List<(TcpClient Client,Packet Packet)>();
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;Console.WriteLine("PASS "+name);}
void Wait(Func<bool> done,string label){long end=Environment.TickCount64+10000;while(!done()){clock.Advance(56);host.PollMobileBootstrapOnce();if(Environment.TickCount64>end)throw new TimeoutException(label);Thread.Sleep(1);}}
TcpClient Connect(){var c=new TcpClient();c.Connect("127.0.0.1",host.Port);sockets.Add(c);return c;}
string Send(TcpClient c,ushort op,Versioned request){string id="r"+(++sequence);c.GetStream().Write(FrameCodec.Encode(op,JsonSerializer.SerializeToUtf8Bytes(request with{RequestId=id},request.GetType(),WireJson.Options)));return id;}
Packet Receive(TcpClient c,string id)
{
 using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(10));
 while(true){var read=FrameCodec.ReadAsync(c.GetStream(),timeout.Token);Wait(()=>read.IsCompleted,"reply "+id);var packet=read.GetAwaiter().GetResult()??throw new EndOfStreamException();
 if(packet.Opcode>=1000){using var json=JsonDocument.Parse(packet.Payload);if(json.RootElement.TryGetProperty("requestId",out var key)&&key.GetString()==id)return packet;}
 unexpected.Add((c,packet));}
}
T Call<T>(TcpClient c,ushort op,Versioned request)where T:Versioned => WireJson.Decode<T>(Receive(c,Send(c,op,request)).Payload);
var handles=new List<(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();host.BeforeMobilePlayerPublishForTest=(r,h)=>handles.Add((r,h));
var blockedWrite=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var releaseWrite=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
string? heldPing=null;
try
{
 host.StartAsync().GetAwaiter().GetResult();var old=Connect();string username="r"+Guid.NewGuid().ToString("N")[..16],password=Guid.NewGuid().ToString("N");
 var auth=Call<AuthResult>(old,Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success,"real registration");
 var created=Call<AdventureCreateResult>(old,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="续接甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"real character created");uint role=created.CharacterId;
 Check(Call<ActionResult>(old,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=role}).Success,"first live lease selected");var first=handles.Single();
 var fresh=Connect();Check(!Call<AuthResult>(fresh,Op.AuthResume,new ResumeRequest{Token=new string('x',40)}).Success,"invalid resume rejected");
 Check(Call<CharacterListResult>(old,Op.CharacterList,new EmptyRequest()).Characters.Any(x=>x.Id==role),"failed resume preserves original authentication");first.Registry.Capture(first.Handle);
 if(!baseline)
 {
  host.BeforeOutboundWriteForTest=(op,ct)=>{if(op!=Op.Pong)return Task.CompletedTask;blockedWrite.TrySetResult();return releaseWrite.Task.WaitAsync(ct);};
  heldPing=Send(old,Op.Ping,new EmptyRequest());Wait(()=>blockedWrite.Task.IsCompleted,"queued original reply held before actual write");
 }
 Check(Call<AuthResult>(fresh,Op.AuthResume,new ResumeRequest{Token=auth.Token}).Success,"same-ticket fresh socket resume succeeds");
 releaseWrite.TrySetResult();host.BeforeOutboundWriteForTest=null;
 if(baseline)
 {
  Check(Call<ActionResult>(old,Op.Logout,new EmptyRequest()).Success,"old socket logout accepted");
  Packet response=Receive(fresh,Send(fresh,Op.CharacterList,new EmptyRequest()));
  Check(response.Opcode==Op.Result&&WireJson.Decode<ActionResult>(response.Payload).Error=="session_expired_or_revoked","REPRO old logout revokes fresh resumed ticket");
  Console.WriteLine($"BASELINEPASS {checks} actual TCP checks");return;
 }
 try{first.Registry.Capture(first.Handle);throw new Exception("old lease remained live");}catch(InvalidOperationException){Check(true,"resume retires prior live lease before new selection");}
 Check(!Call<ActionResult>(old,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=role}).Success,"replaced peer cannot select without new authentication");
 Check(!unexpected.Any(x=>ReferenceEquals(x.Client,old)&&x.Packet.Opcode==Op.Pong&&WireJson.Decode<ActionResult>(x.Packet.Payload).RequestId==heldPing),"pre-transfer queued connection reply discarded");
 Check(Call<ActionResult>(old,Op.Logout,new EmptyRequest()).Success,"replaced peer logout is harmless");
 Check(Call<CharacterListResult>(fresh,Op.CharacterList,new EmptyRequest()).Characters.Any(x=>x.Id==role),"old logout cannot revoke new owner ticket");
 Check(Call<ActionResult>(fresh,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=role}).Success,"fresh owner selects exactly one replacement lease");Check(handles.Count==2,"only two genuine admissions");
 var other=Connect();var separate=Call<AuthResult>(other,Op.AuthLogin,new AuthRequest{Username=username,Password=password});Check(separate.Success&&separate.Token!=auth.Token,"same-account independent ticket");
 Check(Call<CharacterListResult>(fresh,Op.CharacterList,new EmptyRequest()).Characters.Count==1,"separate login does not revoke existing ticket");
 Check(Call<ActionResult>(other,Op.Logout,new EmptyRequest()).Success,"separate ticket logout");Check(Call<CharacterListResult>(fresh,Op.CharacterList,new EmptyRequest()).Characters.Count==1,"separate logout preserves resumed owner");
 Check(Call<ActionResult>(fresh,Op.Logout,new EmptyRequest()).Success,"current owner explicit logout");
 var denied=Connect();Check(!Call<AuthResult>(denied,Op.AuthResume,new ResumeRequest{Token=auth.Token}).Success,"current logout revokes token");
 int replaced=unexpected.Count(x=>ReferenceEquals(x.Client,old)&&x.Packet.Opcode==Op.Result&&WireJson.Decode<ActionResult>(x.Packet.Payload).Error=="session_replaced");Check(replaced==1,"exactly one replacement notification");
 Console.WriteLine($"FINALPASS {checks} real overlapping TCP session owner checks");
}
finally{releaseWrite.TrySetResult();foreach(var socket in sockets)socket.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
