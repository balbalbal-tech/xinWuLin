using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet=Jianxia2.MobileWorldProtocol.Packet;
int checks=0;void Check(bool yes,string name){if(!yes)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
var type=typeof(MobileBootstrapClient);var hero=ObjGuid.Create(77,11);var instance=InstGuid.Create(1,25,1);
void Set(MobileBootstrapClient c,string name,object v)=>type.GetProperty(name,flags)!.SetValue(c,v);
void Mount(MobileBootstrapClient c)
{
 var owner=Activator.CreateInstance(type.GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!,flags,null,[c.InstanceId,c.ConnectionGeneration,c.AuthenticationGeneration,hero],null)!;type.GetField("_worldOwner",flags)!.SetValue(c,owner);
 Set(c,"EnteredMap",new PlayerEnterMap(hero,instance,default,new(0,0,1)));Set(c,"Phase",MobileBootstrapPhase.InMap);
 var b=new HeroCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=instance,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){Name="hero",CreateConfigId=1011}};b.Values32[4]=1;b.Values64[3]=80;b.Values64[4]=100;
 type.GetMethod("HandleWorld",flags)!.Invoke(c,[MobileWorldCodec.EncodeCreateObject(new(hero,b),hero)]);
}
Packet Aura(ushort op){if(op==84){byte[] mask=new byte[5];mask[1]=32;return AttributeCodec.Encode(new(84,hero,ObjectPropertyType.Hero,[new(13,32)],mask));}return AttributeCodec.Encode(new(86,hero,ObjectPropertyType.Hero,[new(13,64)]));}
void Send(TcpClient peer,params Packet[] packets){foreach(var p in packets)peer.GetStream().Write(FrameCodec.Encode(p.Opcode,p.Payload));}
void Queued(MobileBootstrapClient c,int count){Check(SpinWait.SpinUntil(()=>c.Connection.Incoming.Count>=count,TimeSpan.FromSeconds(3)),"actual socket reader queues full framed batch");}
foreach(bool repeated in new[]{false,true})foreach(ushort leaveOp in new[]{Op.CharacterLeave,Op.Logout})
{
 using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();using var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOnePath:!repeated,enableRepeatedPath:repeated);
 Check(c.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(),"connect real loopback transport");using var peer=listener.AcceptTcpClient();Mount(c);var old=c.HeroAttributes!;
 // Already received and still in FIFO when user retires the selection.
 Send(peer,Aura(84),Aura(86));Queued(c,2);string id=c.SendControl(leaveOp,new EmptyRequest());
 Check(c.Phase==MobileBootstrapPhase.Leaving&&!old.Active&&c.HeroAttributes is null,"actual leave/logout retires overlay before draining queued aura");
 c.Pump();Check(c.Phase==MobileBootstrapPhase.Leaving&&c.Failure==""&&c.Connection.Connected,"Pump ignores only old enabled84/86 during Leaving");
 Check(c.HeroAttributes is null&&c.Objects.Count==0&&c.RepeatedPath is null&&c.OnePath is null,"late aura cannot resurrect any retired state");
 Send(peer,new Packet(Op.Result,WireJson.Encode(new ActionResult{RequestId=id,RequestOpcode=leaveOp,Success=true})));Queued(c,1);c.Pump();
 Check(c.Phase==(leaveOp==Op.Logout?MobileBootstrapPhase.Connected:MobileBootstrapPhase.Authenticated)&&c.Failure=="","matching result completes lifecycle normally after queued aura");
}
foreach(ushort opcode in new ushort[]{87,65500})
{
 using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();using var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true);
 c.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult();using var peer=listener.AcceptTcpClient();Mount(c);c.SendControl(Op.CharacterLeave,new EmptyRequest());
 var packet=opcode==87?AttributeCodec.Encode(new(87,hero,ObjectPropertyType.Hero,[new(3,40)])):new Packet(opcode,[]);
 Send(peer,packet);Queued(c,1);c.Pump();Check(c.Phase==MobileBootstrapPhase.Failed,"unsupported87 and unknown opcode remain rejected while Leaving");
}
// A static nonmovement profile did not gain84/86 by this addition.
using(var listener=new TcpListener(IPAddress.Loopback,0))
{
 listener.Start();using var c=new MobileBootstrapClient(requireGodotPresentation:true);c.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult();using var peer=listener.AcceptTcpClient();Set(c,"Phase",MobileBootstrapPhase.InMap);c.SendControl(Op.CharacterLeave,new EmptyRequest());Send(peer,Aura(86));Queued(c,1);c.Pump();Check(c.Phase==MobileBootstrapPhase.Failed,"nonmovement profile still rejects unsupported86");
}
Console.WriteLine($"PASS {checks} leaving aura checks");
