using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using System.Text.Json;
if(args.Length!=4)throw new ArgumentException("root maps output port required");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);int port=int.Parse(args[3]);Directory.CreateDirectory(output);
string R(string name)=>Path.Combine(root,"server-business/Online",name,"Resources");
var time=new GuiOffsetTime();
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,"private-save"),maps,port,
 AdventureNavigationPath:Path.Combine(R("Adventure"),"quanzhou-navigation.json.gz"),StarterStoryRoot:R("StarterStory"),StarterStoryEnabled:true,CityTourRoot:R("CityTour"),
 StarterTrainingRoot:R("StarterTraining"),StarterTownRoot:R("StarterTown"),StarterTownTeacherGuardPolicy:"new-local-teacher-anti-enthrallment0-v1",NoviceHuntingRoot:R("NoviceHunting"),OrdinaryCraftingRoot:R("OrdinaryCrafting"),
 OrdinaryGrowthRoot:Path.Combine(root,"server-business/ModernLua/data/player-growth"),OrdinaryGrowthExperienceRoot:Path.Combine(root,"server-business/Online/WantedCombat/ExperienceSources"),ActiveSkillQaEnabled:true,OrdinaryCombatEnabled:true,OrdinaryStorageEnabled:true,
 AdventurePathEnabled:true,FactionTravelEnabled:true,ShaolinNavigationPath:Path.Combine(R("FactionTravel"),"shaolin-navigation.json.gz")),time);
// Test-only deterministic delay at the real outbound FIFO. Payloads are not
// manufactured or changed, and traces record only opcode counts, never auth data.
var counts=new Dictionary<ushort,int>();object pauseLock=new();string pendingPause="";int dropCommitReply=0;
host.BeforeHandle=packet=>
{
 string drop=Path.Combine(output,"drop-next-commit-ack");
 if(packet.Opcode==FactionTravelOp.Commit&&File.Exists(drop)){File.Delete(drop);Interlocked.Exchange(ref dropCommitReply,1);}
 string expire=Path.Combine(output,"expire-next-resume");
 if(packet.Opcode==Op.AuthResume&&File.Exists(expire)){File.Delete(expire);time.Advance(TimeSpan.FromHours(2)+TimeSpan.FromMinutes(1));File.WriteAllText(Path.Combine(output,"resume-ticket-expired"),"test_clock_advanced");}
 counts[packet.Opcode]=counts.GetValueOrDefault(packet.Opcode)+1;
 string trace=Path.Combine(output,"trace.json");File.WriteAllText(trace+".tmp",JsonSerializer.Serialize(new{counts}));File.Move(trace+".tmp",trace,true);
 string arm=Path.Combine(output,"arm-travel-reply");if(!File.Exists(arm))return;
 string spec=File.ReadAllText(arm);var parts=spec.Split(':');
 if(parts.Length!=2||!ushort.TryParse(parts[0],out var op)||packet.Opcode!=op)return;
 lock(pauseLock){if(pendingPause.Length==0){pendingPause=parts[1];File.Delete(arm);}}
};
host.BeforeOutboundWriteForTest=async(op,cancel)=>
{
 if(op!=FactionTravelOp.Reply)return;
 if(Interlocked.Exchange(ref dropCommitReply,0)==1){File.WriteAllText(Path.Combine(output,"dropped-commit-ack"),"real_reply_discarded_before_socket_write");throw new IOException("isolated_test_lost_commit_ack");}
 string name;
 lock(pauseLock){name=pendingPause;pendingPause="";}
 if(name.Length==0)return;
 File.WriteAllText(Path.Combine(output,"paused-"+name),"actual_travel_reply_fifo");
 while(!File.Exists(Path.Combine(output,"release-"+name)))await Task.Delay(20,cancel);
};
await host.StartAsync();File.WriteAllText(Path.Combine(output,"host-ready.json"),JsonSerializer.Serialize(new{port=host.Port}));
while(!File.Exists(Path.Combine(output,"stop.request")))await Task.Delay(100);

sealed class GuiOffsetTime:TimeProvider
{
 private long _offsetTicks;
 internal void Advance(TimeSpan duration)=>Interlocked.Add(ref _offsetTicks,duration.Ticks);
 public override long TimestampFrequency=>TimeProvider.System.TimestampFrequency;
 public override long GetTimestamp()=>TimeProvider.System.GetTimestamp()+(long)(Interlocked.Read(ref _offsetTicks)/(double)TimeSpan.TicksPerSecond*TimestampFrequency);
 public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UtcNow.AddTicks(Interlocked.Read(ref _offsetTicks));
}
