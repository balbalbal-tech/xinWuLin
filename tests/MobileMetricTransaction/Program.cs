using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.Actors;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using static Assertions;
if(args.Length!=3)throw new ArgumentException("root maps output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");var nav=MetricNavigation.Load(navPath);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),Path.Combine(output,"private-save"),maps,0,AdventureNavigationPath:navPath,MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroMetricAdmission));
var clock=new TestClock();using var wire=new Wire();uint character;MetricPoint durable=default;NewMobileResourceState? savedResources=null;
await using(var host=new BusinessServer(options,clock))
{
 await host.StartAsync();await wire.Connect(host);Check((await wire.Authenticate()).Success,"authenticated TCP register");var created=await wire.Create("度量验收");Check(created.Accepted&&created.Saved,"real create durable");character=created.CharacterId;
 for(int routeCase=0;routeCase<7;routeCase++)
 {
  Check((await wire.Select(character)).Success,"real select "+routeCase);await wire.Ready();await wire.Until(()=>wire.Observed.Any(p=>p.Opcode==56));
  var settingsPacket=wire.Observed.Last(p=>p.Opcode==56);var speed=MobileWorldCodec.DecodeSpeedSettings(new(56,settingsPacket.Payload));Check(speed.Speed==4&&speed.SpeedEpoch!=0,"actual56 speed4");
  var ack=MobileWorldCodec.EncodeSpeedAcknowledgment(new(speed.SpeedEpoch,speed.AckKey));await wire.Connection.SendPacketAsync(new(ack.Opcode,ack.Payload));
  var handle=host.MobileAdmissionDiagnostics.Handle!;var registry=(NewMobileRuntimeRegistry)Read(host,"_mobileRegistry")!;var initial=registry.CaptureMetric(handle);var inspect=registry.Inspect(handle);var held=(Recovered_NpcFreshConstruction)inspect.RootLifetime;
  Check(inspect.PlayerSlot==1&&inspect.PlayerPoolResolvesSame&&inspect.RootPoolResolvesSame,"actual slot1 sentinel allocation and references");Check(inspect.Hp==100,"HP actual unchanged");Check(registry.Capture(handle).Root.QueueCount==0,"same real FIFO initially empty");var diagnostic=registry.Capture(handle);Check(!diagnostic.Root.Location.IsKnown&&!diagnostic.Root.Context.IsKnown&&diagnostic.World.Map==-1&&diagnostic.World.RegionCount==0&&diagnostic.World.CopyOverlay(0x1170).All(x=>x is null),"native spatial diagnostic unavailable not fake occupancy");
  Check(!registry.EnqueueMetricWalk(handle,speed.SpeedEpoch+1,initial.State.Position).Accepted,"stale epoch refused before enqueue");
  MetricPoint from=initial.State.Position;MetricPoint target=routeCase switch {0=>new(from.X+4,from.Z),1=>new(from.X,from.Z+4),2=>new(from.X-2.82842712474619,from.Z-2.82842712474619),4=>from,5=>from,_=>new(from.X+4,from.Z)};
  Check(nav.ContainsSegment(from,target),"test real clear segment "+routeCase);Check(nav.TryPlan(from,target,out var planned,out _),"real nav planning");target=planned!.Destination;
  var request=MobileWorldCodec.EncodeWalkRequest(new(speed.SpeedEpoch,new(999,0,999),new(0,0,1),new((float)target.X,0,(float)target.Z),0,0,[new(999,0,999)]));
  int oldStops=wire.Observed.Count(p=>p.Opcode==49);await wire.Connection.SendPacketAsync(new(request.Opcode,request.Payload));await wire.Until(()=>registry.Capture(handle).Root.QueueCount==1);
  Check(registry.CaptureMetric(handle).State.Position==from,"untrusted reported P ignored and queue no movement");
  Check(ReferenceEquals(registry.Inspect(handle).FifoLifetime,inspect.FifoLifetime),"input actual same held FIFO");
  if(routeCase==6){var stopEarly=MobileWorldCodec.EncodeStopRequest(new(speed.SpeedEpoch,new(0,0,0),new(0,0,1),false));await wire.Connection.SendPacketAsync(new(49,stopEarly.Payload));await wire.Until(()=>registry.Capture(handle).Root.QueueCount==2);}
  int frames=0;double distance=0;MetricPoint previous=from;bool sentStop=false;while(frames<30)
  {
   if(host.MobileAdmissionDiagnostics.Heartbeats>0)clock.Advance(56);host.PollMobileBootstrapOnce();frames++;
   var d=host.MobileAdmissionDiagnostics;Check(d.LastFailure is null,"metric frame failure:"+d.LastFailure);Check(d.Live,"metric stays live");var result=host.MobileLastMetricHeartbeatResult!;var snap=registry.CaptureMetric(handle);
   Check(result.Heartbeat.Disposition==FiniteHeartbeatDisposition.SourceReturned&&result.Heartbeat.BoundaryPc==0x5aaec4,"full source maintenance tail");
   var sourceState=registry.Capture(handle).Root;Check(sourceState.Action140.IsKnown&&sourceState.Action140.Value==(snap.State.Moving?1:0),"source action matches canonical route moving");Check(result.Heartbeat.TailTrace.Any(t=>t.Operation.StartsWith("NEW.metric-world")),"truthful owned metric-world tail");double step=MetricPoint.Distance(previous,snap.State.Position);if(step>0||((routeCase is 3 or 6)&&frames>1))Check((sourceState.Flags1448.Value&0x1000000)!=0,"sticky source movement bit survives stop and is not Moving truth");distance+=step;if(frames<=17&&routeCase<3)Check(Math.Abs(step-4d/18)<1e-10,"axis independent full callback budget");if(frames==18&&planned.Length>=4&&routeCase<3)Check(Math.Abs(distance-4)<1e-9,"18 actual callbacks distance4");Check(step<=4d/18+1e-10,"shared callback speed4/18");
   Check(ReferenceEquals(registry.Inspect(handle).RootLifetime,held)&&ReferenceEquals(registry.Inspect(handle).FifoLifetime,inspect.FifoLifetime),"same root FIFO callback lifetime");
   Check(snap.Resources.Hp==100&&snap.Resources.MaxHp==100,"resource maintenance preserved");
   Check(host.Store.State.MobileMetricRecords[character].XBits==MobileMetricStorePolicy.Bits(snap.State.Position.X)&&host.Store.State.MobileMetricRecords[character].ZBits==MobileMetricStorePolicy.Bits(snap.State.Position.Z),"durable binary64 each callback");
   Check(host.Store.State.AdventurePlayers[character].Position==MobileMetricStorePolicy.Mirror(snap.State.Position),"combined business mirror");
   if(frames==1){Check(registry.Capture(handle).Root.QueueCount==(routeCase==6?1:0),"actual source pop");Check(result.Events.Any(e=>e.Kind=="established"&&e.Position==from),"establishment event before movement callback");Check(routeCase==5?step==0:routeCase==4?step<.006:step>0,"exact first selected callback moved or zero-length arrival");File.WriteAllText(Path.Combine(output,$"first-{routeCase}.json"),JsonSerializer.Serialize(new{result.Snapshot,result.Events,result.Heartbeat.TailTrace},new JsonSerializerOptions{WriteIndented=true}));}
   if(routeCase==3&&frames==3){var stop=MobileWorldCodec.EncodeStopRequest(new(speed.SpeedEpoch,new(888,0,888),new(0,0,1),false));await wire.Connection.SendPacketAsync(new(stop.Opcode,stop.Payload));await wire.Until(()=>registry.Capture(handle).Root.QueueCount==1);sentStop=true;}
   if(!snap.State.Moving){Check(routeCase is 3 or 6?snap.State.Position==previous:snap.State.Position==target,"authoritative exact stop/arrival");durable=snap.State.Position;savedResources=snap.Resources;break;}previous=snap.State.Position;
  }
  Check(frames<30,"bounded arrival");if(routeCase<3)Check(Math.Abs(distance-planned.Length)<1e-8,"equal route total distance");Check(routeCase!=3||sentStop,"explicit queued stop");
  await wire.Until(()=>wire.Observed.Count(p=>p.Opcode==49)>oldStops);Check(wire.Observed.Count(p=>p.Opcode==49)==oldStops+1,"exactly one terminal49");var terminal=MobileWorldCodec.DecodeStopNotification(new(49,wire.Observed.Last(p=>p.Opcode==49).Payload));Check(terminal.HeroGuid.Uid==character&&terminal.SpeedEpoch==speed.SpeedEpoch&&terminal.Position==new Vector3f((float)durable.X,0,(float)durable.Z),"terminal full selected identity actual durable position");
  Check(!wire.Observed.Any(p=>p.Opcode is 47 or 48),"no owner walk echo/perframe48");Check(!registry.EnqueueMetricWalk(handle,speed.SpeedEpoch,from).Accepted,"one path selected lifetime restriction");
  Check((await wire.Leave()).Success&&!registry.IsLive(handle),"leave retires exact runtime");wire.Observed.Clear();
  Group("actual TCP route "+routeCase+" frames="+frames);
 }
}
await using(var reopened=new BusinessServer(options,new TestClock()))
{
 await reopened.StartAsync();await wire.Connect(reopened);Check((await wire.Authenticate(false)).Success,"persisted login");Check((await wire.Select(character)).Success,"persisted select");var registry=(NewMobileRuntimeRegistry)Read(reopened,"_mobileRegistry")!;var snap=registry.CaptureMetric(reopened.MobileAdmissionDiagnostics.Handle!);
 Check(BitConverter.DoubleToInt64Bits(snap.State.Position.X)==BitConverter.DoubleToInt64Bits(durable.X)&&BitConverter.DoubleToInt64Bits(snap.State.Position.Z)==BitConverter.DoubleToInt64Bits(durable.Z),"restart exact canonical binary64");Check(!snap.State.Moving&&snap.Resources==savedResources,"interrupted path policy idle resources counters preserved");
}
Group("durable reopen exact canonical resources");await ExtendedTests.Run(options,output,wire,character);await BoundaryTests.Run(options,wire,character,nav);File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status="PASS",assertions=Count,groups=Groups},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",assertions=Count,groups=Groups.Count}));
