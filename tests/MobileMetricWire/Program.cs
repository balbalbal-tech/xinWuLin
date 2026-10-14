using System.Text.Json;
using System.Buffers.Binary;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
using Packet=Jianxia2.MobileWorldProtocol.Packet;
long checks=0;void Check(bool v,string s){checks++;if(!v)throw new Exception(s);}void Reject(Action action,string name){bool no=false;try{action();}catch(Exception e)when(e is ProtocolException or InvalidDataException or InvalidOperationException){no=true;}Check(no,name);}
var doc=JsonDocument.Parse(File.ReadAllText(args[0]));int fixtures=0;
foreach(var f in doc.RootElement.GetProperty("cases").EnumerateArray())
{
 ushort op=f.GetProperty("opcode").GetUInt16();bool inbound=f.GetProperty("direction").GetString()=="ClientToServer";
 Func<Packet,Packet>? round=(op,inbound) switch {
 (47,true)=>p=>MobileWorldCodec.EncodeWalkRequest(MobileWorldCodec.DecodeWalkRequest(p)),
 (49,true)=>p=>MobileWorldCodec.EncodeStopRequest(MobileWorldCodec.DecodeStopRequest(p)),
 (49,false)=>p=>MobileWorldCodec.EncodeStopNotification(MobileWorldCodec.DecodeStopNotification(p)),
 (56,false)=>p=>MobileWorldCodec.EncodeSpeedSettings(MobileWorldCodec.DecodeSpeedSettings(p)),
 (57,true)=>p=>MobileWorldCodec.EncodeSpeedAcknowledgment(MobileWorldCodec.DecodeSpeedAcknowledgment(p)),_=>null};
 if(round is null)continue;var bytes=Convert.FromHexString(f.GetProperty("payloadHex").GetString()!);var packet=new Packet(op,bytes);
 Check(round(packet).Payload.SequenceEqual(bytes),"source fixture roundtrip "+f.GetProperty("name"));fixtures++;
 Reject(()=>round(new(op,[..bytes,0])),"trailing byte rejected");for(int n=0;n<bytes.Length;n++)Reject(()=>round(new(op,bytes[..n])),"truncation "+n);
}
Check(fixtures==5,"all five source wire directions");
var zero=new Vector3f(0,0,0);var dir=new Vector3f(0,0,1);
foreach(float bad in new[]{float.NaN,float.PositiveInfinity,float.NegativeInfinity})
{
 Reject(()=>MobileWorldCodec.EncodeSpeedSettings(new(1,2,bad)),"nonfinite speed");
 Reject(()=>MobileWorldCodec.EncodeWalkRequest(new(1,new(bad,0,0),dir,zero,0,0,[])),"nonfinite report");
 Reject(()=>MobileWorldCodec.EncodeWalkRequest(new(1,zero,dir,new(0,0,bad),0,0,[])),"nonfinite target");
}
Reject(()=>MobileWorldCodec.EncodeWalkRequest(new(1,zero,dir,zero,0,uint.MaxValue,[])),"path index overflow");
Reject(()=>MobileWorldCodec.EncodeWalkRequest(new(1,zero,dir,zero,0,0,new Vector3f[4097])),"points cap");
var stop=MobileWorldCodec.EncodeStopRequest(new(1,zero,dir,false));stop.Payload[^1]=2;Check(MobileWorldCodec.DecodeStopRequest(stop).IsKeepServerMoving,"nonzero boolean keeps server moving, never translated to ordinary stop");
var nav=MobileOnePathState.LoadNavigation(args[1]);
var origin=new Vector3f(75.316f,0,78.8006f);Check(nav.Contains(origin.X,origin.Z),"real nav origin");
Vector3f target=default;bool found=false;foreach(var t in new[]{new Vector3f(origin.X+2,0,origin.Z),new Vector3f(origin.X,0,origin.Z+2),new Vector3f(origin.X-2,0,origin.Z)})if(nav.ContainsSegment(new(origin.X,0,origin.Z),new(t.X,0,t.Z))){target=t;found=true;break;}
Check(found,"actual clear segment");var hero=ObjGuid.Create(123,11);var state=new MobileOnePathState(hero,origin,dir);state.SetNavigation(nav);
Check(!state.CanClick&&state.TryWalk(target) is null,"click disabled before speed");var ack=state.Install(new(17,27,4));Check(!state.CanClick&&!state.Ready,"install before acknowledgment gate");
Check(MobileWorldCodec.DecodeSpeedAcknowledgment(ack)==new MobileSpeedAcknowledgment(17,27),"exact acknowledgment");state.AcknowledgmentQueued();Check(state.CanClick,"queued ack enables click");
var walk=state.TryWalk(target);Check(walk is not null&&!state.CanClick&&state.TryWalk(target) is null,"one path per selection");state.Advance(1d/18);Check(state.Motion.Moving,"prediction advances only local presentation");
var terminal=new MobileStopNotification(hero,17,target,dir);state.ApplyStop(terminal);Check(state.Finished&&!state.Motion.Moving&&!state.CanClick&&state.RequestStop() is null,"terminal no echo/reopen");state.ApplyStop(terminal);
state.Retire();Reject(()=>state.AcknowledgmentQueued(),"retired queued callback rejects");Reject(()=>state.ApplyStop(terminal),"retired terminal rejects");
using var defaults=new MobileBootstrapClient();Check(!defaults.EnableOnePath&&defaults.OnePath is null,"static default unchanged");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,fixtures,scope="wire fixture and standalone production one-path state; not authenticated host or renderer"}));
