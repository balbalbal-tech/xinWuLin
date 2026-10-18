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
string[] density=["--mobile-combat-density","true","--mobile-combat-density-wander","true"];
string[] field=[..density,"--mobile-combat-field","true","--mobile-combat-field-wander","true"];
Check(Parse([..cli,..flags,..density]).EnableCombatDensityWander,"existing three-target Wander tier admitted");
Check(Parse([..cli,..flags,..field]).EnableCombatFieldWander,"existing29-target Wander tier admitted");
Reject(()=>Parse([..cli,..flags,"--mobile-combat-density","true"]),"partial density flags rejected");
Reject(()=>Parse([..cli,..flags,..density,"--mobile-combat-field","true"]),"partial field flags rejected");
Reject(()=>Parse([..cli,..flags,"--mobile-combat-retaliation","true","--mobile-combat-chase","true"]),"chase cannot borrow autonomous Wander provenance");
string[] oldCli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.NpcWalkDemoProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",output,"--adventure-navigation",east,..flags];
Check(Parse(oldCli).Audience==MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission,"original walk-demo flag profile remains admitted");
var definitions=MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,true).Where(d=>d.PrototypeId==1183&&d.ModelId==4058).ToArray();
var targetIds=definitions.Select(d=>d.SpawnId).ToHashSet();
Check(definitions.Length==29&&targetIds.Count==29,"existing exact29 definition identities retained");
foreach(bool buffered in new[]{false,true})
{
 string mode=buffered?"buffered":"default",save=Path.Combine(output,mode);
 MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
 var options=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
  EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatWander:true,EnableCombatDensity:true,EnableCombatDensityWander:true,EnableCombatField:true,EnableCombatFieldWander:true,EnableSourceLoop:true,EnableSourceMovementBuffer:buffered);
 var host=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,
  OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],MobileBootstrap:options));
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatWander:true,enableCombatDensity:true,enableCombatDensityWander:true,enableCombatField:true,enableCombatFieldWander:true);
 AttributeCaptureProxy? relay=null;long lastPump=Stopwatch.GetTimestamp();
 object? Field(string name)=>typeof(BusinessServer).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host);
 void Diagnostic()
 {
  Console.WriteLine($"DIAGNOSTIC {mode} phase={client.Phase} failure={client.Failure} admission={host.MobileAdmissionDiagnostics} core={host.MobileBootstrapDiagnostics} source={host.MobileSourceLoopDiagnostics}");
  var b=host.InspectSourceMovementBuffer();Console.WriteLine($"DIAGNOSTIC buffer enabled={b.Enabled} main={b.Main} outer={b.Outer} toggle={b.Toggle}");foreach(var peer in b.Peers)Console.WriteLine("DIAGNOSTIC "+peer);
  if(Field("_mobileWanderClocks") is System.Collections.IDictionary clocks)
   foreach(System.Collections.DictionaryEntry pair in clocks)
    if(pair.Value is{} c)foreach(var f in c.GetType().GetFields(BindingFlags.Instance|BindingFlags.NonPublic))Console.WriteLine($"DIAGNOSTIC wander uid={pair.Key} {f.Name}={f.GetValue(c)}");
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
 Jianxia2.Shared.Packet[] Movement()=>relay!.Attributes.Where(p=>p.Opcode is 215 or 217&&targetIds.Contains(new PacketReader(p.Payload).Guid().Uid)).ToArray();
 try
 {
  host.StartAsync().GetAwaiter().GetResult();relay=new AttributeCaptureProxy(host.Port);
  Check(client.ConnectAsync("127.0.0.1",relay.Port).GetAwaiter().GetResult(),mode+" actual TCP connect");
  var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="fieldbuf"+Guid.NewGuid().ToString("N")[..10],Password=Guid.NewGuid().ToString("N")});
  Check(auth.Success,mode+" unchanged authentication");
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=buffered?"群游乙":"群游甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,mode+" real fresh role without fake learned skill");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,mode+" real selection");Enter();
  Check(client.EnteredMap!.InstanceGuid.MapId==25&&client.CanUseCombatWander,mode+" existing map25 and Wander capability");
  var before=host.MobileBootstrapDiagnostics;var drainOwner=Field("_mobileMovementDrain");
  var initial=targetIds.ToDictionary(uid=>uid,uid=>host.CaptureOrdinaryCreature(8,uid));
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
  Until(()=>client.OrdinaryScope is{} current&&targetIds.All(uid=>current.Registry.FindController(ObjGuid.Create(uid,10)) is{} e&&current.Current(e)),"actual29 current create82");
  var scope=client.OrdinaryScope!;var creations=targetIds.ToDictionary(uid=>uid,uid=>scope.Registry.FindController(ObjGuid.Create(uid,10))!.CreationIdentity);
  Check(client.CanUseCombatFieldWander&&creations.Count==29,mode+" existing FieldWander negotiation and29 current objects");
  long acceptedBefore=host.MobileBootstrapDiagnostics.Accepted;
  uint[] Completed(Jianxia2.Shared.Packet[] observed)=>observed.GroupBy(p=>new PacketReader(p.Payload).Guid().Uid)
   .Where(g=>g.Any(p=>p.Opcode==215)&&g.Last().Opcode==217&&!host.CaptureOrdinaryCreature(8,g.Key).Move.IsMoving&&scope.Registry.FindController(ObjGuid.Create(g.Key,10)) is {PathMoving:false,StopTarget:not null}).Select(g=>g.Key).ToArray();
  Until(()=>{var done=Completed(Movement());return done.Length>=2&&done.Any(uid=>uid!=28732);},"two distinct natural actual215-to217 roots",90);
  Until(()=>client.NativeClock.PongCount>0&&!client.NativeClock.Pending,"unchanged3/4");
  var buffer=host.InspectSourceMovementBuffer();var packets=Movement();
  if(buffered)
  {
   Until(()=>{buffer=host.InspectSourceMovementBuffer();packets=Movement();var peer=buffer.Peers.Single();return peer.Admitted==peer.Written&&peer.Written==packets.Count(p=>p.Opcode==215);},"actual proved source prefix reaches TCP capture");
   var peer=buffer.Peers.Single();
   Check(peer.Admitted>=2&&peer.HeldAtAdmission==peer.Admitted&&peer.Written==packets.Count(p=>p.Opcode==215),"only proved starts enter held lane across actual NPC owners");
   Check(buffer.Main>0&&buffer.Main>=buffer.Outer&&buffer.Main<=buffer.Outer+1&&buffer.Toggle==(byte)(buffer.Outer&1),"one global accepted main/normal outer sequence across all roots");
   Check(peer.ReleasedAtOpportunity+peer.ReleasedByBarrier==peer.Admitted&&!peer.Closed&&peer.PeakFrames<=64&&peer.ReservedBytes<=1048576,"shared64/1MiB including inflight remains unchanged");
   Console.WriteLine($"OBSERVED {mode} main={buffer.Main} outer={buffer.Outer} toggle={buffer.Toggle} admitted={peer.Admitted} written={peer.Written} opportunity={peer.ReleasedAtOpportunity} barrier={peer.ReleasedByBarrier} peak={peer.PeakFrames}");
  }
  else Check(!buffer.Enabled&&buffer.Main==0&&buffer.Outer==0&&buffer.Peers.Single().Admitted==0,"buffer off preserves immediate writer and no drain clock");
  var completed=Completed(packets);Check(completed.Length>=2&&completed.Any(uid=>uid!=28732),mode+" two actual completed roots include non28732");
  foreach(uint uid in completed.Take(2))
  {
   var guid=ObjGuid.Create(uid,10);var entity=scope.Registry.FindController(guid)!;var actual=host.CaptureOrdinaryCreature(8,uid);var prior=initial[uid];
   Check(ReferenceEquals(prior.CreationIdentity,actual.CreationIdentity)&&actual.Revision>prior.Revision&&actual.Position!=prior.Position,mode+$" uid{uid} actual source movement/revision preserves root");
   Check(scope.Current(entity)&&ReferenceEquals(creations[uid],entity.CreationIdentity)&&!entity.Snapshot().Body.Unit.IsDead,mode+$" uid{uid} current client creation retained");
   var own=packets.Where(p=>new PacketReader(p.Payload).Guid()==guid).ToArray();int start=Array.FindIndex(own,p=>p.Opcode==215);
   Check(start>=0&&Array.FindIndex(own,start+1,p=>p.Opcode==217)>start,mode+$" uid{uid} actual215 precedes actual arrival217");
   var reader=new PacketReader(own.Last(p=>p.Opcode==217).Payload);_ =reader.Guid();var position=reader.Vec3();_ =reader.Vec3();reader.EnsureEnd();
   Check(Math.Abs(actual.Position.X-position.X)<.0001&&Math.Abs(actual.Position.Z-position.Z)<.0001,mode+$" uid{uid} stop uses actual post-sync position");
   Console.WriteLine($"OBSERVED {mode} uid={uid} start215={own.Count(p=>p.Opcode==215)} stop217={own.Count(p=>p.Opcode==217)} position=({actual.Position.X:R},{actual.Position.Z:R})");
  }
  Check(targetIds.All(uid=>{var e=scope.Registry.FindController(ObjGuid.Create(uid,10));return e is not null&&scope.Current(e)&&ReferenceEquals(creations[uid],e.CreationIdentity);}),mode+" all29 remain current without reconstruction");
  Console.WriteLine($"OBSERVED {mode} observedMovingUids={string.Join(',',packets.Where(p=>p.Opcode==215).Select(p=>new PacketReader(p.Payload).Guid().Uid).Distinct())} completedUids={string.Join(',',completed)} acceptedStart={acceptedBefore} acceptedEnd={host.MobileBootstrapDiagnostics.Accepted} source={host.MobileSourceLoopDiagnostics}");
 }
 finally{client.Dispose();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{relay?.Dispose();}}
 Check(true,mode+" actual socket/writer/source-loop cancellation joined");
}
Console.WriteLine($"FINALPASS {checks} bounded Field29 with two actual natural roots per buffer mode; no forced schedule, RNG override, simultaneous29 or combat combination");
