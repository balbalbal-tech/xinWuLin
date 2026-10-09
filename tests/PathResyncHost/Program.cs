using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
if(args.Length!=4)throw new ArgumentException("root maps output port required");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);int port=int.Parse(args[3]);
Directory.CreateDirectory(output);bool armed=false,resetSent=false;int paused=0;var time=new OffsetTime();
var events=new List<object>();
void WriteTrace(){string p=Path.Combine(output,"trace.json");File.WriteAllText(p+".tmp",JsonSerializer.Serialize(new{paused,events}));File.Move(p+".tmp",p,true);}
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,"private-save"),maps,port,
 AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),AdventurePathEnabled:true),time);
host.BeforeHandle=p=>{if(p.Opcode==Op.Ping&&p.Json<EmptyRequest>().RequestId=="pose_expire_lease"){armed=true;time.Advance(6000);}
 if(p.Opcode is >=PathMovementOp.Negotiate and <=PathMovementOp.HeartbeatAck){events.Add(new{opcode=p.Opcode,id=p.Json<Versioned>().RequestId});WriteTrace();}};
host.BeforeOutboundWriteForTest=async(op,ct)=>
{
 if(op==PathMovementOp.Reset&&armed)resetSent=true;
 if(op!=AdventureOp.World||!armed||!resetSent)return;armed=false;paused++;WriteTrace();
 File.WriteAllText(Path.Combine(output,"paused"),"post_reset_world");
 while(!File.Exists(Path.Combine(output,"release")))await Task.Delay(20,ct);
};
await host.StartAsync();File.WriteAllText(Path.Combine(output,"ready"),"ready");
while(!File.Exists(Path.Combine(output,"stop")))await Task.Delay(25);
WriteTrace();

sealed class OffsetTime:TimeProvider
{
 private long _milliseconds;
 internal void Advance(long value)=>Interlocked.Add(ref _milliseconds,value);
 public override long TimestampFrequency=>TimeProvider.System.TimestampFrequency;
 public override long GetTimestamp()=>TimeProvider.System.GetTimestamp()+checked(Interlocked.Read(ref _milliseconds)*TimestampFrequency/1000);
 public override DateTimeOffset GetUtcNow()=>TimeProvider.System.GetUtcNow().AddMilliseconds(Interlocked.Read(ref _milliseconds));
}
