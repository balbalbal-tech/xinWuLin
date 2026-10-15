using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;void Check(bool v,string n){checks++;if(!v)throw new Exception("ASSERT:"+n);}
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
foreach(bool fault in new[]{false})
{
 string save=Path.Combine(output,fault?"fault":"travel");var audience=MobileBootstrapAudience.GodotCanonicalCreatureRepeatedCrossMapAdmission;
 MobileBootstrapLaunch.PrepareSaveDirectory(save,audience,8);
 var clock=new TestClock();
 BusinessServerOptions Options(uint start=8)=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,AdventureNavigationPath:east,
  MobileBootstrap:new(projection,Audience:audience,MobileMapId:start,MobileNavigationPath:west));
 var host=new BusinessServer(Options(),clock);
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableCrossMap:true,monotonicMilliseconds:()=>0);
 NewMobileRuntimeRegistry? registry=null;NewMobileRuntimeHandle? handle=null;uint epoch=0;
 host.BeforeMobilePlayerPublishForTest=(r,h)=>{epoch++;if(fault&&epoch==2)throw new InvalidOperationException("target_publish_injected");registry=r;handle=h;};
 void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
 T Call<T>(ushort op,Versioned req)where T:Versioned {string id=client.SendControl(op,req);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;},"control"+op);return result!;}
 void Fence(){int n=client.ObservedOpcodes.Count(x=>x==Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>client.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"fence");}
 void Ready(){Check(client.CompleteMapLoad(client.ScopeEpoch),"45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"42/Hero");Fence();}
 New_CanonicalCreatureState.Snapshot? originalWest=null;
 uint id=0;string username="p"+Guid.NewGuid().ToString("N")[..16],password=Guid.NewGuid().ToString("N");
 try
 {
  host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");
  Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"auth");
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="跨图测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,"creation:"+created.Code);id=created.CharacterId;
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"selection");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"initial44");Ready();
  originalWest=host.CaptureOrdinaryCreature(8);var eastIdentity=host.CaptureOrdinaryCreature(25).CreationIdentity;var secondIdentity=host.CaptureOrdinaryCreature(25,24848).CreationIdentity;
  Check(!ReferenceEquals(secondIdentity,eastIdentity),"independent same-map creation identities");
  Check(originalWest.Configuration.SpawnId==45132&&originalWest.Configuration.PrototypeId==1797&&originalWest.Configuration.ModelId==4300&&originalWest.Direction==new Vector3f(0,0,-1),"map8 exact template and direction");
  foreach(uint from in fault?new uint[]{8}:new uint[]{8,25})
  {
   // Two NPCs plus Hero form three ordinals: two full six-visit cursor cycles
   // plus one boundary pair cover initial82 and subsequent85 for both NPCs.
   for(int n=0;n<14;n++){clock.Advance(56);host.PollMobileBootstrapOnce();Fence();}
   Until(()=>client.OrdinaryScope?.Registry.Count==(from==25?2:1),"current ordinary82");
   Check(client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(from==8?45132u:24849u,10)) is not null,"per-map known NPC only");
   if(from==25)
   {
    var first=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24849,10))!;
    var second=client.OrdinaryScope.Registry.FindController(ObjGuid.Create(24848,10))!;
    var state=host.CaptureOrdinaryCreature(25,24848);
    Check(state.Configuration.Name=="山河幻境接引人"&&state.Configuration.PrototypeId==1166&&state.Configuration.ModelId==4152&&state.Direction==new Vector3f(0,0,-1),"second exact original tuple");
    Check(!ReferenceEquals(first.CreationIdentity,second.CreationIdentity)&&first.AppliedHealthMessages>0&&second.AppliedHealthMessages>0,"distinct known82 and independent85 routes");
    var firstState=host.CaptureOrdinaryCreature();host.SetOrdinaryCreatureHealth(firstState.CreationIdentity,firstState.Revision,73,100);
    for(int n=0;n<8;n++){clock.Advance(56);host.PollMobileBootstrapOnce();Fence();}
    Check(host.CaptureOrdinaryCreature(25,24848).ResourceState.Hp==100&&host.CaptureOrdinaryCreature().ResourceState.Hp==73,"one private root mutation does not alias second root");
    host.RetireMobileBootstrapObject();Fence();
    Check(client.OrdinaryScope.Registry.Count==1&&!first.Alive&&ReferenceEquals(client.OrdinaryScope.Registry.FindController(ObjGuid.Create(24848,10)),second),"83 removes first only and preserves second controller");
    long count=second.AppliedHealthMessages;
    for(int n=0;n<8;n++){clock.Advance(56);host.PollMobileBootstrapOnce();Fence();}
    Check(second.AppliedHealthMessages>count,"remaining second continues qualified sample85");
   }
   var portal=MobileWalkPortal.ForMap(from);var nav=NavigationMesh.Load(from==8?west:east);
   var origin=registry!.CaptureMetric(handle!).State.Position;
   var destination=nav.Closest(new((float)portal.X,0,(float)portal.Z));
   Check(MetricPoint.Distance(new(destination.X,destination.Z),new(portal.X,portal.Z))<2,"portal reachable nav point");
   var route=nav.FindPath(new((float)origin.X,0,(float)origin.Z),destination);Check(route is not null,"actual nav route");
   var oldRegistry=registry;var oldHandle=handle;int old43=client.ObservedOpcodes.Count(x=>x==43);
   foreach(var point in route!)
   {
    if(!oldRegistry.IsLive(oldHandle!)||client.Phase!=MobileBootstrapPhase.InMap)break;
    var pos=oldRegistry.CaptureMetric(oldHandle!).State.Position;
    var packet=MobileWorldCodec.EncodeWalkRequest(new(epoch,new((float)pos.X,0,(float)pos.Z),new(0,0,1),new(point.X,0,point.Z),0,0,Array.Empty<Vector3f>()));
    client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(packet.Opcode,packet.Payload)).GetAwaiter().GetResult();Fence();
    for(int frame=0;frame<2000;frame++)
    {
     clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();
     if(!oldRegistry.IsLive(oldHandle!)||host.Store.WholeTransitionUnpublished||client.Phase!=MobileBootstrapPhase.InMap)break;
     var p=oldRegistry.CaptureMetric(oldHandle!).State.Position;
     if(MetricPoint.Distance(p,new(point.X,point.Z))<.001)break;
     if(frame==1999)throw new TimeoutException("movement target");
    }
   }
   if(fault)
   {
    Check(host.Store.WholeTransitionUnpublished,"post-save target publish fault latched");Check(!oldRegistry.IsLive(oldHandle!),"old root retired");
    Check(host.MobilePlayerLinkCount==0,"target lease retired");Check(host.Store.State.MobileMetricRecords[id].WorldPolicy==MobileMapDefinition.Resolve(25,true).WorldPolicy,"durable target live record");break;
   }
   Until(()=>client.Phase==MobileBootstrapPhase.Loading,"transition44");Check(client.ObservedOpcodes.Count(x=>x==43)==old43+1,"exact43");
   Check(client.Presentation.Map!.InstanceGuid.MapId==portal.TargetMapId,"target44 identity");Check(!oldRegistry.IsLive(oldHandle!),"old root retired");
   Check(registry!.CaptureMetric(handle!).State.Position==new MetricPoint(portal.TargetX,portal.TargetZ),"exact target arrival");
   var oldPacket=MobileWorldCodec.EncodeWalkRequest(new(epoch-1,new((float)origin.X,0,(float)origin.Z),new(0,0,1),new((float)origin.X,0,(float)origin.Z),0,0,Array.Empty<Vector3f>()));
   client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(oldPacket.Opcode,oldPacket.Payload)).GetAwaiter().GetResult();Fence();
   Check(client.Phase==MobileBootstrapPhase.Loading&&registry.InspectMetricQueue(handle!).PendingCount==0,"retired in-flight47 ignored only await45");Ready();
   Check(host.MobilePlayerLinkCount==1,"single current lease");
   Check(ReferenceEquals(host.CaptureOrdinaryCreature(8).CreationIdentity,originalWest!.CreationIdentity)&&ReferenceEquals(host.CaptureOrdinaryCreature(25).CreationIdentity,eastIdentity),"switch preserves both canonical identities");
   Check(ReferenceEquals(host.CaptureOrdinaryCreature(25,24848).CreationIdentity,secondIdentity),"switch preserves second canonical identity");
  }
 }
 finally
 {try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
  catch(InvalidOperationException e)when(fault&&host.Store.WholeTransitionUnpublished&&e.Message=="ordinary_unpublished_snapshot_shutdown"){Check(true,"fault shutdown refuses stale checkpoint");}}
 MobileBootstrapLaunch.PrepareSaveDirectory(save,audience,25);var reopened=new BusinessServer(Options(25),clock);
 try
 {
  uint expected=fault?25u:8u;var map=MobileMapDefinition.Resolve(expected,true);var record=reopened.Store.State.MobileMetricRecords[id];
  Check(MobileMetricStorePolicy.MapOf(record).MobileMapId==expected&&record.WorldPolicy==map.WorldPolicy&&record.PolicySha256==NewMobileMetricProfile.HashFor(map,true)&&record.Scene==map.SceneIdentity,"cold reopen durable target independent initial selector");
  host=reopened;host.BeforeMobilePlayerPublishForTest=(r,h)=>{registry=r;handle=h;};host.StartAsync().GetAwaiter().GetResult();
  Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"reconnect");
  Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"relogin");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"reselect");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"reopen44");
  Check(client.Presentation.Map!.InstanceGuid.MapId==expected&&registry!.CaptureMetric(handle!).WorldPolicy==map.WorldPolicy,"reopen actual44 runtime map");Ready();
 }
 finally{reopened.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
Console.WriteLine($"PASS {checks} actual TCP bounded two-NPC identity/sample/retirement checks");
