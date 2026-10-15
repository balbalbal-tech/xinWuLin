using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
int count=0;void Check(bool value,string name){if(!value)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
using var client=new MobileBootstrapClient(enableNativeClock:true);var clock=client.NativeClock;clock.Bind(client.ConnectionGeneration);
var type=typeof(MobileBootstrapClient);const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
var receive=type.GetMethod("HandleWorld",flags)!;
var wire=MobileWorldCodec.EncodeSystemTime(new(-28800,86401));
Check(wire.Opcode==5&&Convert.ToHexString(wire.Payload)=="808FFFFF8151010000000000","original5 golden signedI32/I64 twelve bytes");
receive.Invoke(client,[wire]);Check(clock.SystemTime==new MobileSystemTime(-28800,86401),"actual5 handler retains raw signed values");
Check(clock.ServerTimezoneOffset==TimeSpan.FromHours(8)&&clock.StartServerDayUnixSeconds==57600,"negative source timezone yields positive display offset and original day boundary");
Check(clock.LastServerUnixMilliseconds is null&&!clock.Pending,"5 does not manufacture a pong");
clock.TryPing(client.ConnectionGeneration,1001);receive.Invoke(client,[wire]);Check(clock.Pending&&clock.PongCount==0,"5 does not acknowledge outstanding3");
type.GetMethod("RetireMapScope",flags)!.Invoke(client,null);Check(clock.SystemTime is not null&&clock.Pending,"map retirement preserves connection-owned5 and ping");
var before=clock.SystemTime;
try{receive.Invoke(client,[new Packet(5,wire.Payload.Concat(new byte[]{0}).ToArray())]);throw new Exception("trailing accepted");}catch(TargetInvocationException e)when(e.InnerException is ProtocolException){Check(clock.SystemTime==before,"trailing byte rejects before state write");}
Check(!clock.ApplySystemTime(client.ConnectionGeneration+1,new(0,0))&&clock.SystemTime==before,"stale connection cannot overwrite state");
receive.Invoke(client,[MobileWorldCodec.EncodeSystemTime(new(0,-1))]);Check(clock.StartServerDayUnixSeconds==0,"negative timestamp preserves signed remainder rather than floor");
receive.Invoke(client,[MobileWorldCodec.EncodeSystemTime(new(int.MinValue,long.MinValue))]);Check(clock.ServerTimezoneOffset==new TimeSpan((long)int.MinValue*10_000_000L),"original I32 negation wraps before widening");
clock.Bind(9);Check(clock.SystemTime is null&&clock.StartServerDayUnixSeconds is null&&clock.ServerTimezoneOffset is null,"new connection clears prior system metadata");
clock.ApplySystemTime(9,new(0,100));clock.Retire();Check(!clock.Active&&clock.SystemTime is null&&!clock.ApplySystemTime(9,new(0,200)),"disconnect retirement rejects old callback");
Console.WriteLine($"PASS {count} system time5 checks");
