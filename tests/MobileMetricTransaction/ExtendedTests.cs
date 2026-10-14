using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using static Assertions;
internal static class ExtendedTests
{
 internal static async Task Run(BusinessServerOptions options,string output,Wire wire,uint character)
 {
  string save=Path.Combine(options.SaveDirectory,"business-world.json");
  var node=JsonNode.Parse(File.ReadAllText(save))!;node["AdventurePlayers"]![character.ToString()]!["Hp"]=73;node["MobileMetricRecords"]![character.ToString()]!["Resources"]!["Hp"]=73;
  string nonzero=Path.Combine(output,"hp73");Directory.CreateDirectory(nonzero);File.WriteAllText(Path.Combine(nonzero,"business-world.json"),node.ToJsonString());
  var clock=new TestClock();
  await using(var host=new BusinessServer(options with{SaveDirectory=nonzero},clock))
  {
   await host.StartAsync();await wire.Connect(host);Check((await wire.Authenticate(false)).Success,"HP73 persisted auth");Check((await wire.Select(character)).Success,"HP73 bounded record selects without reset");await wire.Ready();
   var handle=host.MobileAdmissionDiagnostics.Handle!;var registry=(NewMobileRuntimeRegistry)Read(host,"_mobileRegistry")!;var start=registry.CaptureMetric(handle);Check(start.Resources.Hp==73,"readmit HP73 no heal");
   var players=(Array)Read(registry,"players")!;Check(players.Length==2&&players.GetValue(0) is null&&ReferenceEquals(players.GetValue(1),registry.Inspect(handle).PlayerLifetime),"actual null slot0 sentinel and actual player1");
   for(int frame=1;frame<=10800;frame++)
   {
    if(frame>1)clock.Advance(56);var before=registry.CaptureMetric(handle);host.PollMobileBootstrapOnce();var d=host.MobileAdmissionDiagnostics;Check(d.Live&&d.LastFailure is null,"10800 live frame "+frame+":"+d.LastFailure);var s=registry.CaptureMetric(handle);
    Check(d.LastFrame==frame&&d.Heartbeats==frame&&d.SampleReads==frame,"source Breathe one frame same sample subject "+frame);
    Check(s.Resources.Counter18D4==start.Resources.Counter18D4-frame/180,"R18 source counter cadence "+frame);
    Check(host.MobileLastSampleCounter18D4==before.Resources.Counter18D4,"sample before callback "+frame);
    Check(s.Resources.Hp>=73&&s.Resources.Hp<=100&&s.State.Position==start.State.Position,"bounded source regen with stationary canonical "+frame);
    Check(host.Store.State.MobileMetricRecords[character].Resources.ToRuntime()==s.Resources,"durable maintenance counters "+frame);
    if(frame==1){Check(s.Resources.Hp==73,"first callback did not normalize HP73");long count=d.Heartbeats;host.PollMobileBootstrapOnce();Check(host.MobileAdmissionDiagnostics.Heartbeats==count,"same-time rejected Breathe no callback");}
    if(frame is 8 or 9 or 18 or 36 or 108 or 180 or 10800)File.WriteAllText(Path.Combine(output,"cadence-"+frame+".json"),JsonSerializer.Serialize(new{frame,s.Resources,tail=host.MobileLastMetricHeartbeatResult!.Heartbeat.TailTrace}));
    if(frame%1000==0)Console.WriteLine("PROGRESS accepted durable metric frame "+frame);
   }
  }
  Group("HP73 restore source Breathe durable frames1..10800");
  foreach(int failFrame in new[]{1,180})
  {
   string failure=Path.Combine(output,"failure-"+failFrame);Directory.CreateDirectory(failure);File.Copy(save,Path.Combine(failure,"business-world.json"));var fc=new TestClock();
   var host=new BusinessServer(options with{SaveDirectory=failure},fc);await host.StartAsync();await wire.Connect(host);Check((await wire.Authenticate(false)).Success,"failure auth");Check((await wire.Select(character)).Success,"failure select");await wire.Ready();await wire.Until(()=>wire.Observed.Any(p=>p.Opcode==56));var speed=MobileWorldCodec.DecodeSpeedSettings(new(56,wire.Observed.Last(p=>p.Opcode==56).Payload));var ack=MobileWorldCodec.EncodeSpeedAcknowledgment(new(speed.SpeedEpoch,speed.AckKey));await wire.Connection.SendPacketAsync(new(57,ack.Payload));
   var handle=host.MobileAdmissionDiagnostics.Handle!;var reg=(NewMobileRuntimeRegistry)Read(host,"_mobileRegistry")!;
   for(int f=1;f<failFrame;f++){if(f>1)fc.Advance(56);host.PollMobileBootstrapOnce();Check(host.MobileAdmissionDiagnostics.LastFailure is null,"pre-failure idle");}
   var before=reg.CaptureMetric(handle);var p=before.State.Position;var req=MobileWorldCodec.EncodeWalkRequest(new(speed.SpeedEpoch,new((float)p.X,0,(float)p.Z),new(0,0,1),new((float)(p.X+.05),0,(float)p.Z),0,0,[]));await wire.Connection.SendPacketAsync(new(47,req.Payload));await wire.Until(()=>reg.Capture(handle).Root.QueueCount==1);
   string disk=Path.Combine(failure,"business-world.json"),hash=Sha(disk);int stops=wire.Observed.Count(x=>x.Opcode==49);long beats=host.MobileAdmissionDiagnostics.Heartbeats;
   host.Store.BeforeReplace=()=>throw new IOException("injected metric durable failure");if(failFrame>1)fc.Advance(56);host.PollMobileBootstrapOnce();host.Store.BeforeReplace=null;
   var result=host.MobileLastMetricHeartbeatResult;Check(result is not null&&result.Heartbeat.FullHeartbeatCompleted&&result.Events.Any(e=>e.Kind=="stopped"),"source stages completed terminal before failed save");Check(result!.Snapshot.State.Position!=before.State.Position,"retained prior action in diagnostic after failed save");if(failFrame==180)Check(result.Snapshot.Resources.Counter18D4==before.Resources.Counter18D4-1,"retained maintenance decrement before failed save");
   Check(!reg.IsLive(handle)&&host.MobileAdmissionDiagnostics.LastFailure is not null,"save failure freezes retires authority");Check(Sha(disk)==hash,"last durable bytes unchanged on failed replacement");
   fc.Advance(1000);host.PollMobileBootstrapOnce();Check(host.MobileAdmissionDiagnostics.Heartbeats==beats+1,"no next callback after save failure");await Task.Delay(40);wire.Pump();Check(wire.Observed.Count(x=>x.Opcode==49)==stops,"no terminal49 after failed save");
   File.WriteAllText(Path.Combine(output,"failure-proof-"+failFrame+".json"),JsonSerializer.Serialize(new{frame=failFrame,hash,result.Snapshot,result.Events,failure=host.MobileAdmissionDiagnostics.LastFailure}));wire.Observed.Clear();try{await host.DisposeAsync();}catch(InvalidOperationException e)when(e.Message=="ordinary_unpublished_snapshot_shutdown"){Check(true,"expected frozen shutdown refuses ordinary save");}
  }
  Group("action and maintenance save failure retained stages freeze no49");
 }
}
