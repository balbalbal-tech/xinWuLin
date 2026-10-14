using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using static Assertions;
internal static class BoundaryTests
{
 static void Set(object o,string field,object value)=>o.GetType().GetField(field,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(o,value);
 internal static async Task Run(BusinessServerOptions options,Wire wire,uint character,MetricNavigation nav)
 {
  var clock=new TestClock();var host=new BusinessServer(options,clock);await host.StartAsync();await wire.Connect(host);Check((await wire.Authenticate(false)).Success,"boundary actual login");NewMobileRuntimeHandle? old=null;
  for(int test=0;test<7;test++)
  {
   wire.Observed.Clear();Check((await wire.Select(character)).Success,"boundary select "+test);await wire.Ready();await wire.Until(()=>wire.Observed.Any(p=>p.Opcode==56));var speed=MobileWorldCodec.DecodeSpeedSettings(new(56,wire.Observed.Last(p=>p.Opcode==56).Payload));var handle=host.MobileAdmissionDiagnostics.Handle!;var reg=(NewMobileRuntimeRegistry)Read(host,"_mobileRegistry")!;
   if(old is not null){bool rejected=false;try{reg.EnqueueMetricStop(old,speed.SpeedEpoch);}catch(InvalidOperationException){rejected=true;}Check(rejected,"stale selected handle rejected after slot reuse");}
   var traceLease=host.CaptureMobilePlayerSender(character);
   var boundaryTrace=new List<object>();
   void Trace(string stage)
   {
    lock(Read(host,"_gate")!)
    {
     var peer=traceLease.Peer;var scope=Read(peer,"MobileWorld");
     boundaryTrace.Add(new{test,stage,clientConnected=wire.Connection.Connected,clientReason=wire.Connection.CloseReason,
      peerPresent=((System.Collections.IDictionary)Read(host,"_peers")!).Contains(traceLease.PeerId),
      stopCancelled=((CancellationTokenSource)Read(peer,"Stop")!).IsCancellationRequested,
      exactScopeHeld=ReferenceEquals(scope,traceLease.Selection),runtimeLive=reg.IsLive(handle),leaseRetired=traceLease.Retired,
      selectionRuntimeCleared=Read(traceLease.Selection,"Runtime") is null,
      exactLinkHeld=ReferenceEquals(((MobilePlayerSenderLease?[])Read(host,"_mobilePlayerLinks")!)[traceLease.Link],traceLease)});
    }
   }
   var snap=reg.CaptureMetric(handle);var p=snap.State.Position;
   if(test==0)
   {
    Check(!reg.EnqueueMetricWalk(handle,speed.SpeedEpoch,new(double.NaN,0)).Accepted&&!reg.EnqueueMetricWalk(handle,speed.SpeedEpoch,new(100001,0)).Accepted,"nonfinite/domain enqueue no FIFO");Check(reg.Capture(handle).Root.QueueCount==0,"failed input no metadata FIFO");
    MetricRoute? corner=null;for(int x=20;x<=150&&corner is null;x+=5)for(int z=20;z<=110;z+=5)if(nav.TryPlan(p,new(x,z),out var candidate,out _)&&candidate!.Waypoints.Count>1&&candidate.Length<80){corner=candidate;break;}
    Check(corner is not null,"real multiwaypoint route available");Check(reg.EnqueueMetricWalk(handle,speed.SpeedEpoch,corner!.Destination).Accepted,"trusted direct registry corner route actual FIFO");
    int frames=0;var previous=p;double total=0;while(frames<1000){if(host.MobileAdmissionDiagnostics.Heartbeats>0)clock.Advance(56);host.PollMobileBootstrapOnce();frames++;Check(host.MobileAdmissionDiagnostics.LastFailure is null,"corner source callback:"+host.MobileAdmissionDiagnostics.LastFailure);var s=reg.CaptureMetric(handle);Check(MetricPoint.Distance(previous,s.State.Position)<=4d/18+1e-9,"corner frame shared budget");previous=s.State.Position;total+=4d/18;if(!s.State.Moving){Check(s.State.Position==corner.Destination,"corner route exact endpoint");break;}}
    Check(frames==(int)Math.Ceiling(corner.Length/(4d/18))||Math.Abs(total-corner.Length)<1e-8,"corner route frame budget count");
   }
   else if(test==6)
   {
    var entries=(Array)Read(reg,"roots")!;var owner=Read(entries.GetValue(1)!,"Authority")!;var ledger=(System.Collections.IDictionary)Read(owner,"metricLedger")!;var entriesSaved=new List<System.Collections.DictionaryEntry>();for(int n=0;n<5;n++){ledger.Clear();Set(owner,"metricPathUsed",false);Check(reg.EnqueueMetricWalk(handle,speed.SpeedEpoch,new(p.X+.5,p.Z)).Accepted,"trusted saturation enqueue "+n);foreach(System.Collections.DictionaryEntry e in ledger)entriesSaved.Add(e);}ledger.Clear();foreach(var e in entriesSaved)ledger.Add(e.Key,e.Value);
    Set(owner,"metricPathUsed",false);Check(!reg.EnqueueMetricWalk(handle,speed.SpeedEpoch,new(p.X+.5,p.Z)).Accepted,"saturated/ledger pending refuses sixth");Check(ledger.Count==5&&reg.Capture(handle).Root.QueueCount==5,"same actual five-entry FIFO metadata");
    for(int n=4;n>=0;n--){clock.Advance(56);host.PollMobileBootstrapOnce();if(n>0){Check(host.MobileAdmissionDiagnostics.LastFailure is null,"saturated actual source heartbeat:"+host.MobileAdmissionDiagnostics.LastFailure);Check(reg.Capture(handle).Root.QueueCount==n&&ledger.Count==n,"one pop cleans metadata including discarded commands "+n);}else Check(host.MobileAdmissionDiagnostics.LastFailure=="metric_overlapping_intent_unsupported"&&!reg.IsLive(handle)&&ledger.Count==0,"forced overlapping final pop refuses and retired ledger empty");}
   }
   else
   {
    var ack=MobileWorldCodec.EncodeSpeedAcknowledgment(new(speed.SpeedEpoch,test==1?speed.AckKey+1:speed.AckKey));await wire.Connection.SendPacketAsync(new(57,ack.Payload));
    if(test!=1)
    {
     Packet bad=test switch {
      2=>MobileWorldCodec.EncodeStopRequest(new(speed.SpeedEpoch,new(0,0,0),new(0,0,1),true)),
      3=>MobileWorldCodec.EncodeWalkRequest(new(speed.SpeedEpoch+1,new(0,0,0),new(0,0,1),new((float)p.X,0,(float)p.Z),0,0,[])),
      4=>MobileWorldCodec.EncodeWalkRequest(new(speed.SpeedEpoch,new(0,1,0),new(0,0,1),new((float)p.X,0,(float)p.Z),0,0,[])),
      _=>new Packet(47,[0])};
     await wire.Connection.SendPacketAsync(new(bad.Opcode,bad.Payload));
    }
    try
    {
     await wire.Until(()=>!wire.Connection.Connected);Trace("client-closed-before-poll");
     clock.Advance(56);host.PollMobileBootstrapOnce();Trace("after-original-poll-before-immediate-assert");
     Check(!reg.IsLive(handle),"invalid epoch/offmesh/mirror/truncation closes and retires");
    }
    finally {foreach(var item in boundaryTrace)Console.WriteLine("BOUNDARY_TRACE "+System.Text.Json.JsonSerializer.Serialize(item));}
    await wire.Connect(host);Check((await wire.Authenticate(false)).Success,"reconnect after invalid input");
   }
   if(reg.IsLive(handle))Check((await wire.Leave()).Success,"boundary leave");old=handle;
  }
  Group("trusted registry corner/FIFO diagnostics plus authenticated invalid scope inputs");try{await host.DisposeAsync();}catch(InvalidOperationException e)when(e.Message=="ordinary_unpublished_snapshot_shutdown"){Check(true,"expected injected overlap frozen shutdown");}
 }
}
