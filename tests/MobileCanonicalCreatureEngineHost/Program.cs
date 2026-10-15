using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.WalkStep;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost;

// Local test-process controller only. The actual Host TCP protocol is unchanged.
// No auth/character/gameplay fields are injected into either client or server.
bool repeated=args.Length==4&&args[3]=="--ordinary-repeated";
if(args.Length!=3&&!repeated)throw new ArgumentException("root maps fresh-output [--ordinary-repeated]");
var audience=repeated?MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission:MobileBootstrapAudience.GodotCanonicalCreatureAdmission;
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh-output required");Directory.CreateDirectory(output);
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,audience);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
 AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),
 MobileBootstrap:new(projection,Audience:audience));
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
await using var host=new BusinessServer(options); // Real TimeProvider/System PeriodicTimer.
await host.StartAsync();var original=host.CaptureOrdinaryCreature();
object? Field(object owner,string name)=>owner.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance)!.GetValue(owner);
object State()
{
 // Test-only readback under the actual Host gate. This never changes position,
 // queue, speed, Ready or time, and creates no new game/network command.
 lock(Field(host,"_gate")!)
 {
  var s=host.CaptureOrdinaryCreature();var diagnostics=host.MobileAdmissionDiagnostics;object? hero=null;
  if(diagnostics.Live&&diagnostics.Handle is{} handle)
  {
   var registry=(NewMobileRuntimeRegistry)Field(host,"_mobileRegistry")!;var metric=registry.CaptureMetric(handle);
   var lease=((MobilePlayerSenderLease?[])Field(host,"_mobilePlayerLinks")!).SingleOrDefault(x=>x is not null&&ReferenceEquals(x.Runtime,handle));
   bool ready=lease is not null&&(bool)Field(lease.Selection,"Ready")!;
   bool leaseLive=lease is not null&&!lease.Retired&&registry.IsPlayerConnectionCurrent(handle,lease,lease.Link);
   bool closing=lease is not null&&((CancellationTokenSource)Field(lease.Peer,"Stop")!).IsCancellationRequested;
   hero=new{characterId=handle.Input.CharacterId,selectionEpoch=handle.Input.SelectionEpoch,live=true,ready,leaseLive,closing,
    policy=metric.PolicyId,position=new{x=metric.State.Position.X,z=metric.State.Position.Z},direction=new{x=metric.State.Facing.X,z=metric.State.Facing.Z},
    moving=metric.State.Moving,queueCount=registry.Capture(handle).Root.QueueCount,acceptedHeartbeats=diagnostics.Heartbeats,lastAcceptedFrame=diagnostics.LastFrame};
  }
  return new{policy=New_CanonicalCreatureState.Policy,revision=s.Revision,hp=s.ResourceState.Hp,maxHp=s.ResourceState.MaxHp,dead=s.IsDead,live=s.Live,
   position=new{x=s.Configuration.X,y=s.Configuration.Y,z=s.Configuration.Z},createdTimestamp=s.CreatedTimestamp,
   sameCreation=ReferenceEquals(original.CreationIdentity,s.CreationIdentity),hero};
 }
}
void Emit(string prefix,object value){Console.WriteLine(prefix+JsonSerializer.Serialize(value,json));Console.Out.Flush();}
Emit("ENGINE_HOST_READY ",new{port=host.Port,profile=repeated?MobileBootstrapLaunch.OrdinaryCreatureRepeatedProfile:MobileBootstrapLaunch.OrdinaryCreatureProfile,state=State()});
using var deadline=new CancellationTokenSource(TimeSpan.FromMinutes(4));
while(true)
{
 string? line=await Console.In.ReadLineAsync(deadline.Token);if(line is null)throw new EndOfStreamException("explicit stop command required");
 Command? command=null;
 try
 {
  if(line.Length>1024)throw new InvalidDataException("command too long");
  command=JsonSerializer.Deserialize<Command>(line,json)??throw new InvalidDataException("missing command");
  if(string.IsNullOrWhiteSpace(command.Id)||command.Id.Length>64)throw new InvalidDataException("bounded command id required");
  if(command.Op=="stop"){Emit("CONTROL_RESULT ",new{id=command.Id,status="OK",state=State()});break;}
  if(command.Op=="health")
   host.SetOrdinaryCreatureHealth(original.CreationIdentity,command.ExpectedRevision??throw new InvalidDataException("expectedRevision required"),command.Hp??throw new InvalidDataException("hp required"),command.MaxHp??throw new InvalidDataException("maxHp required"));
  else if(command.Op=="retire")
  {
   if(host.CaptureOrdinaryCreature().Revision!=command.ExpectedRevision)throw new InvalidOperationException("stale retire test transaction");
   host.RetireMobileBootstrapObject();
  }
  else if(command.Op!="capture")throw new InvalidDataException("unsupported local test command");
  Emit("CONTROL_RESULT ",new{id=command.Id,status="OK",state=State()});
 }
 catch(Exception error)when(error is InvalidDataException or InvalidOperationException or ArgumentOutOfRangeException or JsonException)
 {Emit("CONTROL_RESULT ",new{id=command?.Id,status="ERROR",error=error.Message,state=State()});}
}
sealed record Command(string Id,string Op,long? ExpectedRevision=null,long? Hp=null,long? MaxHp=null);
