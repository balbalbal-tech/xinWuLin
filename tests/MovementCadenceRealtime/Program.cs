using System.Text.Json;
using System.Diagnostics;
using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using Jianxia2.Client.World;
OnlineState Seed()
{
    var state = new OnlineState { NextCharacterId = 2 };
    state.Characters[1] = new(1, "movement-test", "步行回归", AdventureInitialPolicy.ProvenanceKind,
        AdventureInitialPolicy.Provenance, []);
    state.AdventurePlayers[1] = AdventureInitialPolicy.NewPlayer(1, DateTimeOffset.UnixEpoch, 1011, "male");
    state.Accounts["movement-test"] = new() { Username = "movement-test", Salt = Convert.ToBase64String(new byte[16]), PasswordHash = Convert.ToBase64String(new byte[32]) };
    string nonce = new('a', 64);
    state.AdventureCreations[AdventureInitialPolicy.CreationKey("movement-test", nonce)] = new()
    {
        Account = "movement-test", NonceSha256 = nonce, RequestSha256 = AdventureInitialPolicy.RequestDigest("步行回归", 1011, "male"),
        Name = "步行回归", CharacterId = 1, CharacterGeneration = 1, AppearanceId = 1011, Gender = "male",
        PolicyId = AdventureInitialPolicy.Id, PolicySha256 = AdventureInitialPolicy.Sha256, CreatedUtc = DateTimeOffset.UnixEpoch
    };
    var position = state.AdventurePlayers[1].Position;
    state.Gameplay.Actors[1] = new()
    {
        Id = 1, Generation = 1, Revision = 1, Map = position.Map, X = position.ScriptX, Y = position.ScriptY,
        Level = 1, Potential = 0, Skills = [], Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = [] },
        Travel = new() { FightState = 0, PartyId = null, InteractionDomain = "owned-npc-only" }
    };
    return state;
}
string root=Path.GetFullPath(args[0]);
var nav=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
var results=new List<object>();var traces=new List<object>();
foreach(bool disk in new[]{false,true}){
 var state=Seed();var clock=new TraceClock();int saves=0;double saveMs=0;string file=Path.Combine(Path.GetTempPath(),"movement-real-probe-"+Guid.NewGuid()+".json");
 void Save(){long begin=Stopwatch.GetTimestamp();if(disk){BusinessStore.Validate(state);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json);using(var f=new FileStream(file+".tmp",FileMode.Create,FileAccess.Write,FileShare.None)){f.Write(bytes);f.Flush(true);}File.Move(file+".tmp",file,true);}saves++;saveMs+=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;}
 var svc=new AdventureMovementService(state,nav,Save,_=>null,clock);var binding=svc.Bind(1,10);var target=AdventureNavigation.Npcs.Single(n=>n.Key=="li-feng-shou").Position;
 var reply=svc.Move(1,10,new AdventureMoveRequest{RequestId=Guid.NewGuid().ToString("N"),CharacterId=1,CharacterGeneration=binding.CharacterGeneration,Session=binding.Session,PolicyId=binding.PolicyId,PolicyVersion=binding.PolicyVersion,Sequence=1,TargetX=target.X,TargetZ=target.Z});if(!reply.Accepted)throw new Exception(reply.Code);
 var flags=BindingFlags.NonPublic|BindingFlags.Instance;var scheduled=typeof(AdventureMovementService).GetField("_lastScheduledTick",flags)!;var checkpoint=typeof(AdventureMovementService).GetField("_lastCheckpointAttempt",flags)!;
 var ticks=new List<(double time,Vec3 point,bool moving)>();int gateSchedule=0,gateCheckpoint=0;long start=Stopwatch.GetTimestamp(),previous=start;double distance=0;HashSet<uint> online=[1];
 using(var timer=new PeriodicTimer(TimeSpan.FromMilliseconds(100))){for(int i=0;i<80;i++){await timer.WaitForNextTickAsync();var before=state.AdventurePlayers[1].Position;long oldScheduled=(long)scheduled.GetValue(svc)!;long? oldCheckpoint=(long?)checkpoint.GetValue(svc);clock.Calls.Clear();long wall=Stopwatch.GetTimestamp();var changed=svc.Tick(online);long actual=clock.Calls[0];double sd=clock.GetElapsedTime(oldScheduled,actual).TotalMilliseconds;double cd=oldCheckpoint.HasValue?clock.GetElapsedTime(oldCheckpoint.Value,actual).TotalMilliseconds:double.PositiveInfinity;string gate="advance";if(changed.Count==0){if(sd<100-1e-6){gate="schedule";gateSchedule++;}else if(cd<100-1e-6){gate="checkpoint";gateCheckpoint++;}else gate="other";}
 var current=svc.State(1,10)!;double step=AdventureNavigation.Distance(AdventureNavigation.Project(before),current.Position);distance+=step;double t=Stopwatch.GetElapsedTime(start,wall).TotalSeconds;
 double publishTime=Stopwatch.GetElapsedTime(start).TotalSeconds;
 if(step>0)ticks.Add((publishTime,current.Position,current.Moving));traces.Add(new{disk,index=i,time=t,publishTime,callbackMs=Stopwatch.GetElapsedTime(previous,wall).TotalMilliseconds,scheduleElapsedMs=sd,checkpointElapsedMs=double.IsFinite(cd)?cd:(double?)null,gate,step,position=current.Position,moving=current.Moving});previous=wall;
 }}
 var m=new BufferedActorMotion(4);var spawn=AdventureNavigation.Project(AdventureInitialPolicy.Spawn);m.Reset(new(spawn.X,spawn.Y,spawn.Z),false);int consumed=0,starved=0,frames=0;for(int f=0;f<480;f++){double t=f/60d;while(consumed<ticks.Count&&ticks[consumed].time<=t){var s=ticks[consumed++];m.Push(new(s.point.X,s.point.Y,s.point.Z),s.moving);}m.Step(1/60d);if(t>1){frames++;if(!m.IsMoving)starved++;}}
 results.Add(new{disk,callbacks=80,advances=ticks.Count,gateSchedule,gateCheckpoint,saves,totalDistance=distance,averageSpeed=distance/8d,saveMs,renderIdleFramesAfterWarmup=starved,renderFramesAfterWarmup=frames,renderIdleFraction=(double)starved/frames,scope="actual production service DLL, real PeriodicTimer, optional whole-state fsync/replace; replay actual samples in production helper; not full BusinessServer/TCP"});if(File.Exists(file))File.Delete(file);
}
File.WriteAllText(Path.Combine(Path.GetDirectoryName(typeof(TraceClock).Assembly.Location)!,"REALTIME_RESULT.json"),JsonSerializer.Serialize(new{results,traces},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(results,new JsonSerializerOptions{WriteIndented=true}));
sealed class TraceClock:TimeProvider{public List<long> Calls=new();public override long TimestampFrequency=>Stopwatch.Frequency;public override long GetTimestamp(){long s=Stopwatch.GetTimestamp();Calls.Add(s);return s;}}
