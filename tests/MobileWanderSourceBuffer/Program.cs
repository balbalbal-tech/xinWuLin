using System.Diagnostics;
using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}Check(rejected,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",output,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-manual-level-up","true","--ordinary-growth-data",args[3],"--ordinary-growth-experience-data",args[4],"--mobile-starter-261","true","--starter-story-data",args[5],"--mobile-combat-practice","true","--mobile-combat-wander","true"];
MobileBootstrapOptions Parse(string[] options)=>MobileBootstrapLaunch.Parse(options)??throw new InvalidOperationException("CLI not parsed");
Check(!Parse(cli).EnableSourceMovementBuffer,"default single Wander writer remains immediate");
var flags=new[]{"--mobile-source-loop","true","--mobile-source-movement-buffer","true"};
Check(Parse([..cli,..flags]) is{EnableSourceMovementBuffer:true,EnableSourceLoop:true,MobileMapId:25},"existing flag admits exact single-Wander portal profile");
Check(Parse([..cli,..flags,"--mobile-map","8"]).MobileMapId==8,"same bounded profile permits existing map8 saved selection");
Reject(()=>Parse([..cli,"--mobile-source-movement-buffer","true"]),"buffer still requires source-loop");
Reject(()=>Parse([..cli,..flags,"--mobile-combat-density","true"]),"density outside initial buffer scope");
Reject(()=>Parse([..cli,..flags,"--mobile-combat-density","true","--mobile-combat-field","true"]),"field outside initial buffer scope");
Reject(()=>Parse([..cli,..flags,"--mobile-combat-retaliation","true","--mobile-combat-chase","true"]),"chase cannot borrow autonomous Wander provenance");
string[] oldCli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.NpcWalkDemoProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",output,"--adventure-navigation",east,..flags];
Check(Parse(oldCli).Audience==MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission,"original walk-demo flag profile remains admitted");
var guid=ObjGuid.Create(28732,10);
foreach(bool buffered in new[]{false,true})
{
 string mode=buffered?"buffered":"default",save=Path.Combine(output,mode);
 MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
 var options=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
  EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatWander:true,EnableSourceLoop:true,EnableSourceMovementBuffer:buffered);
 var host=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,
  OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],MobileBootstrap:options));
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatWander:true);
 AttributeCaptureProxy? relay=null;long lastPump=Stopwatch.GetTimestamp();
 object? Field(string name)=>typeof(BusinessServer).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host);
 void Diagnostic()
 {
  Console.WriteLine($"DIAGNOSTIC {mode} phase={client.Phase} failure={client.Failure} admission={host.MobileAdmissionDiagnostics} core={host.MobileBootstrapDiagnostics} source={host.MobileSourceLoopDiagnostics}");
  var b=host.InspectSourceMovementBuffer();Console.WriteLine($"DIAGNOSTIC buffer enabled={b.Enabled} main={b.Main} outer={b.Outer} toggle={b.Toggle}");foreach(var peer in b.Peers)Console.WriteLine("DIAGNOSTIC "+peer);
  if(Field("_mobileWanderClocks") is System.Collections.IDictionary clocks&&clocks.Contains(28732u)&&clocks[28732u] is{} c)
   foreach(var f in c.GetType().GetFields(BindingFlags.Instance|BindingFlags.NonPublic))Console.WriteLine($"DIAGNOSTIC wander {f.Name}={f.GetValue(c)}");
  if(Field("_mobileLoop") is Task loop)Console.WriteLine($"DIAGNOSTIC loop={loop.Status} exception={loop.Exception}");
  if(relay is not null)Console.WriteLine("DIAGNOSTIC observed="+string.Join(',',relay.Attributes.Select(p=>p.Opcode)));
 }
 void Until(Func<bool> done,string label,int seconds=15)
 {
  long end=Environment.TickCount64+seconds*1000;
  while(true)
  {
   long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;
   client.Pump();client.AdvanceRepeated(dt);client.OrdinaryScope?.AdvanceStopCorrections((float)dt);
   if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Field("_mobileLoop") is Task{IsFaulted:true}||Environment.TickCount64>end)
   {Diagnostic();throw new TimeoutException(mode+":"+label);}
   if(done())return;Thread.Sleep(2);
  }
 }
 T Call<T>(ushort op,Versioned request)where T:Versioned
 {
  string id=client.SendControl(op,request);T? value=null;
  Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;
 }
 void Enter()
 {
  Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),mode+" actual45");
  Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"82/56");
  client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));
  Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted,"actual56/57 movement readiness");
 }
 Jianxia2.Shared.Packet[] Movement()=>relay!.Attributes.Where(p=>p.Opcode is 215 or 217&&new PacketReader(p.Payload).Guid()==guid).ToArray();
 try
 {
  host.StartAsync().GetAwaiter().GetResult();relay=new AttributeCaptureProxy(host.Port);
  Check(client.ConnectAsync("127.0.0.1",relay.Port).GetAwaiter().GetResult(),mode+" actual TCP connect");
  var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="wanderbuf"+Guid.NewGuid().ToString("N")[..10],Password=Guid.NewGuid().ToString("N")});
  Check(auth.Success,mode+" unchanged authentication");
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=buffered?"巡游乙":"巡游甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,mode+" real fresh role without fake learned skill");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,mode+" real selection");Enter();
  Check(client.EnteredMap!.InstanceGuid.MapId==25&&client.CanUseCombatWander,mode+" existing map25 and Wander capability");
  var before=host.MobileBootstrapDiagnostics;var drainOwner=Field("_mobileMovementDrain");
  var portal=MobileWalkPortal.ForMap(25);var nav=NavigationMesh.Load(east);var origin=client.RepeatedPath!.Motion.Position;
  var endpoint=nav.Closest(new((float)portal.X,0,(float)portal.Z));
  var route=nav.FindPath(new(origin.X,0,origin.Z),endpoint)??throw new InvalidOperationException("actual portal navigation route missing");
  Check(route.Count>0&&Math.Pow(endpoint.X-portal.X,2)+Math.Pow(endpoint.Z-portal.Z,2)<=MobileWalkPortal.ActivationRadius*MobileWalkPortal.ActivationRadius,mode+" original nav route reaches real portal area");
  foreach(var point in route)
  {
   if(client.Phase==MobileBootstrapPhase.Loading)break;
   var path=client.RepeatedPath!;var current=path.Motion.Position;
   if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;
   Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),mode+" actual47 clear-segment portal route");
   Until(()=>client.Phase==MobileBootstrapPhase.Loading||!path.Motion.Moving&&client.MovementWritesCompleted,"real segment/49 or portal arrival",60);
   if(client.Phase==MobileBootstrapPhase.Loading)break;
   long pong=client.NativeClock.PongCount;
   Until(()=>client.Phase==MobileBootstrapPhase.Loading||client.NativeClock.PongCount>pong&&!client.NativeClock.Pending,"actual3/4 FIFO between route segments");
  }
  Until(()=>client.Phase==MobileBootstrapPhase.Loading,"real portal arrival",60);Enter();
  Check(client.EnteredMap!.InstanceGuid.MapId==8&&host.MobileBootstrapDiagnostics.Accepted>before.Accepted&&ReferenceEquals(drainOwner,Field("_mobileMovementDrain")),mode+" portal retains accepted clock/global drain owner");
  Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual28732 create82");
  var scope=client.OrdinaryScope!;var entity=scope.Registry.FindController(guid)!;var creation=entity.CreationIdentity;
  var initial=host.CaptureOrdinaryCreature(8,28732);long acceptedBefore=host.MobileBootstrapDiagnostics.Accepted;
  Until(()=>Movement().Any(p=>p.Opcode==215),"natural single-Wander215",90);
  var moving=host.CaptureOrdinaryCreature(8,28732);
  Check(ReferenceEquals(initial.CreationIdentity,moving.CreationIdentity)&&moving.Revision>initial.Revision&&moving.Position!=initial.Position,mode+" real source motion/revision retains current creation");
  Until(()=>{var observed=Movement();int start=Array.FindIndex(observed,p=>p.Opcode==215);return start>=0&&observed.Skip(start+1).Any(p=>p.Opcode==217);},"natural arrival217 after actual215",30);
  Until(()=>!host.CaptureOrdinaryCreature(8,28732).Move.IsMoving&&entity.StopTarget is not null&&!entity.PathMoving,"client natural arrival consumed");
  var observedMovement=Movement();int beginIndex=Array.FindIndex(observedMovement,p=>p.Opcode==215);
  // A shorter earlier command2 may legitimately arrive in the same accepted
  // frame and publish only an unproved217. Do not invent a missing215 for it.
  Check(observedMovement.Take(beginIndex).All(p=>p.Opcode==217),mode+" any earlier same-frame arrivals remain ordinary217");
  var packets=observedMovement.Skip(beginIndex).ToArray();Check(packets.Select(p=>p.Opcode).SequenceEqual(new ushort[]{215,217}),mode+" actual215 then natural217 once without replay");
  Console.WriteLine($"OBSERVED {mode} earlierUnprovedArrivalCount={beginIndex}");
  Check(scope.Current(entity)&&ReferenceEquals(entity.CreationIdentity,creation)&&!entity.Snapshot().Body.Unit.IsDead,mode+" packet consumption preserves same live creation");
  var stopReader=new PacketReader(packets[1].Payload);Check(stopReader.Guid()==guid,mode+" exact stop UID");var stopPoint=stopReader.Vec3();var stopDirection=stopReader.Vec3();stopReader.EnsureEnd();
  var actual=host.CaptureOrdinaryCreature(8,28732);Check(Math.Abs(actual.Position.X-stopPoint.X)<.0001&&Math.Abs(actual.Position.Z-stopPoint.Z)<.0001,mode+" stop publishes actual post-sync snapshot");
  Until(()=>client.NativeClock.PongCount>0&&!client.NativeClock.Pending,"unchanged3/4");
  var buffer=host.InspectSourceMovementBuffer();
  if(buffered)
  {
   Until(()=>host.InspectSourceMovementBuffer().Peers.Single().Written==1,"actual source frame write completed");buffer=host.InspectSourceMovementBuffer();var peer=buffer.Peers.Single();
   Check(peer.Admitted==1&&peer.HeldAtAdmission==1&&peer.Written==1,"only proved215 enters held lane; arrival217 is immediate");
   Check(buffer.Main>0&&buffer.Main>=buffer.Outer&&buffer.Main<=buffer.Outer+1&&buffer.Toggle==(byte)(buffer.Outer&1),"one global accepted main/normal outer sequence");
   Check(peer.ReleasedAtOpportunity+peer.ReleasedByBarrier==1&&!peer.Closed&&peer.PeakFrames<=64&&peer.ReservedBytes<=1048576,"existing shared capacity/release accounting retained");
   Console.WriteLine($"OBSERVED {mode} main={buffer.Main} outer={buffer.Outer} toggle={buffer.Toggle} admitted={peer.Admitted} written={peer.Written} opportunity={peer.ReleasedAtOpportunity} barrier={peer.ReleasedByBarrier} peak={peer.PeakFrames}");
  }
  else Check(!buffer.Enabled&&buffer.Main==0&&buffer.Outer==0&&buffer.Peers.Single().Admitted==0,"buffer off preserves immediate writer and no drain clock");
  Console.WriteLine($"OBSERVED {mode} acceptedStart={acceptedBefore} acceptedEnd={host.MobileBootstrapDiagnostics.Accepted} end=({actual.Position.X:R},{actual.Position.Z:R}) stopDirection={stopDirection} source={host.MobileSourceLoopDiagnostics}");
 }
 finally{client.Dispose();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{relay?.Dispose();}}
 Check(true,mode+" actual socket/writer/source-loop cancellation joined");
}
Console.WriteLine($"FINALPASS {checks} one natural28732 route per buffer mode; no forced schedule, RNG override, combat or remote-combat combination");
