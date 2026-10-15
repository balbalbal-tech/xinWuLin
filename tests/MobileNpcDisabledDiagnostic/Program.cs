using Jianxia2.BusinessHost;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using System.Net.Sockets;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),EnableBoundedPortalLifetimeTransfer:true)),clock);
var normal=Console.Out;var errors=Console.Error;var log=new StringWriter();var closeLog=new StringWriter();int count=0;
void Check(bool value,string name){if(!value)throw new Exception(name);count++;}
Console.SetOut(TextWriter.Synchronized(log));Console.SetError(TextWriter.Synchronized(closeLog));
try{
 host.StartAsync().GetAwaiter().GetResult();
 using var client=new TcpClient();client.Connect("127.0.0.1",host.Port);
 var request=MobileWorldCodec.EncodeNpcMainRequest(new(ObjGuid.Create(24860,10),987654321));
 FrameCodec.WriteAsync(client.GetStream(),request.Opcode,request.Payload).GetAwaiter().GetResult();
 var read=FrameCodec.ReadAsync(client.GetStream());long until=Environment.TickCount64+8000;
 while(!read.IsCompleted&&Environment.TickCount64<until){clock.Advance(56);host.PollMobileBootstrapOnce();Thread.Yield();}
 Check(read.IsCompleted,"peer must close");Check(read.GetAwaiter().GetResult() is null,"EOF without new protocol response");
 host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 string text=log.ToString();Check(text.Split("NPC RPC request rejected:").Length==2,"exactly one disabled diagnostic");
 Check(text.Contains("--mobile-npc-dialogue-test true")&&text.Contains("MobileNpcDialogueTest=true"),"actionable server setting");
 Check(!text.Contains("987654321")&&!text.Contains("24860"),"payload identifiers not logged");
 Check(closeLog.ToString().Contains("reason=ProtocolInvalid"),"original close reason preserved");
}finally{Console.SetOut(normal);Console.SetError(errors);host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {count} default-off real TCP diagnostic checks");
