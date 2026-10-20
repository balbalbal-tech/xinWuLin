using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.IdleContinuation;
using Jianxia2.Server.GS.HeartbeatMaintenance;
using Jianxia2.Shared;
if(args is ["proof",var file]){var state=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(file),BusinessStore.Json)!;RootWeaponProofTests.Run(state,state.Characters.Keys.First());return;}
if(args is ["pair"]){RootWeaponPairTests.Run();return;}
if(args.Length is <3 or >5)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0;string mode=args.Length>3?args[3]:"normal";bool expectedRecovery=false;
EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observedError=(_,e)=>
{
 if(e.Exception is InvalidDataException or InvalidOperationException or ProtocolException&&(e.Exception.Message.StartsWith("mobile_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("support_",StringComparison.Ordinal)||e.Exception.Message.StartsWith("root_medicine_",StringComparison.Ordinal)))
 {Console.WriteLine("OBSERVED_EXCEPTION "+e.Exception.Message+" "+e.Exception.StackTrace);}
};
AppDomain.CurrentDomain.FirstChanceException+=observedError;


void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;AuthRequest? observedAuth=null;
host.BeforeHandle=p=>{if(p.Opcode==Op.AuthRegister)observedAuth=WireJson.Decode<AuthRequest>(p.Payload);};
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);
  if(label=="real stopped2m menu"&&client.RootWeaponSupply.Error.Length>0)throw new Exception("menu_denied:"+client.RootWeaponSupply.Error);
  if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.BladeRootEnduranceError+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
  if(done())return;Thread.Sleep(2);
 }
}
T Call<T>(ushort op,Versioned request)where T:Versioned
{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"control"+op);return value!;}
void Enter(bool select)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual role selection");
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null,"82/56");
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=client.BladeRootEnduranceState?.StateSequence??0;Check(client.RequestBladeRootEnduranceState(),"read-only2960");Until(()=>client.BladeRootEnduranceState?.StateSequence>before&&!client.BladeRootEndurancePending,"new2961");}
void WalkTo(float x,float z,bool portal=false)
{
 var path=client.RepeatedPath!;uint map=client.EnteredMap!.InstanceGuid.MapId;string navFile=map==8?west:east;
 var nav=NavigationMesh.Load(navFile);var metricNav=MetricNavigation.Load(navFile,MobileMapDefinition.Resolve(map,true));var before=Actual();
 var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new(x,0,z))??throw new Exception("whole route unavailable");
 Check(ActualIdle()&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"whole47 actual-origin navigation");
 ulong walkToken=checked(before.Queue.LastToken+1);var old=owners[character];bool portalReady=false;
 if(portal)host.BeforeBoundedPortalCommitForTest=()=>portalReady=old.Registry.IsMetricSpatialTransferReady(old.Handle)&&old.Registry.InspectMetricQueue(old.Handle).PendingCount==0;
 Check(client.RequestRepeatedPath(new(x,0,z)),"one actual47 whole path");
 if(portal){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal43/44",65);host.BeforeBoundedPortalCommitForTest=null;Check(portalReady,"real portal idle/FIFO gate");return;}
 Until(()=>client.MovementWritesCompleted&&Actual().Queue.LastToken>=walkToken,"47 accepted",65);
 Until(()=>!path.Motion.Moving&&client.MovementWritesCompleted&&Actual().Queue.LastToken>walkToken&&ActualIdle(),"actual49 stop token and completed current",65);
 Console.WriteLine($"ROUTE map={map} points={route.Count} actual={Actual().State.Position} local={path.Motion.Position} remaining={MetricPoint.Distance(Actual().State.Position,new(x,z)):R}");
}
void Equip(uint type)
{
 Until(()=>!client.BladeRootEndurancePending,"fresh accepted inventory qualification");
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==type)),"actual98 equip "+type);
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{Approved:true} w}&&w.Type==type&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment qualification "+type);
}
string Json(object value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
void VerifyLegacyCapCold()
{
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"leave before old-capability check");client.Disconnect();
 using var legacy=new GameConnection();Check(legacy.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old-capability real TCP");
 var observed=new List<ushort>();
 T ReadRaw<T>(ushort opcode) where T:Versioned
 {
  long end=Environment.TickCount64+5000;
  while(Environment.TickCount64<end)
  {
   while(legacy.Incoming.TryDequeue(out var packet)){observed.Add(packet.Opcode);if(packet.Opcode==opcode)return WireJson.Decode<T>(packet.Payload);}
   Thread.Sleep(2);
  }
  throw new Exception("old capability reply timeout"+opcode+":"+legacy.CloseReason);
 }
 legacy.SendAsync(Op.AuthLogin,observedAuth! with{RequestId=Guid.NewGuid().ToString("N"),RootWeaponSupplySha256=null}).GetAwaiter().GetResult();
 var accepted=ReadRaw<AuthResult>(Op.AuthResult);Check(accepted.Success&&accepted.RootWeaponSupplySha256 is null,"old nullable capability remains unexpanded");
 legacy.SendAsync(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).GetAwaiter().GetResult();
 var rejected=ReadRaw<ActionResult>(Op.Result);Check(!rejected.Success&&rejected.Error=="root_weapon_supply_capability_required","cold five selection named capability refusal");
 Check(!observed.Any(op=>op is 44 or 82 or 102 or 417),"old capability rejects before any hero/map/new-item/appearance publication");
 // Same transport numbers do not permit falling through to old CombatTest DTO.
 legacy.SendAsync((ushort)2700,new EmptyRequest()).GetAwaiter().GetResult();long end=Environment.TickCount64+5000;
 while(legacy.Connected&&Environment.TickCount64<end)Thread.Sleep(2);
 while(legacy.Incoming.TryDequeue(out var packet))observed.Add(packet.Opcode);
 Check(!legacy.Connected&&!observed.Contains((ushort)2703),"unnegotiated Root control refuses without legacy schema fallback");
}

try
{
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"actual loopback TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.RootWeaponSupplySha256==MobileRootWeaponSupplyContract.Sha256,"exact independent nullable capability");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="兵器"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"ordinary fresh character");character=created.CharacterId;Enter(true);Refresh();
 Check(client.EquipmentState!.Items.Count==3&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is null,"old three items no automatic grant");
 WalkTo(74.416f,78.4823f);Refresh();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24849,10)) is not null,"real known supplier24849");
 string casts=Json(host.Store.State.MobileTumoCasts![character]),combat=Json(host.Store.State.MobileBladeRootCombats![character]),metric=Json(host.Store.State.MobileMetricRecords[character]);
 long actor=host.Store.State.Gameplay.Actors[character].Revision,player=host.Store.State.AdventurePlayers[character].Revision,owner=host.Store.State.MobileTumoWeapons![character].Revision;
 Check(client.TryOpenRootWeaponSupply(24849),"explicit realNPC state/open queued");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.ContactToken.Length==64,"real stopped2m menu");
 player=host.Store.State.AdventurePlayers[character].Revision;metric=Json(host.Store.State.MobileMetricRecords[character]);
 Check(client.EquipmentState.Items.Count==3&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is null,"state/open never grants");
 // Capture the exact transaction, not wall-clock-separated state: an actual
 // source heartbeat can legitimately advance its four internal counters.
 string? transactionBefore=null,transactionAfter=null;long transactionPlayer=0;
 string Semantic(OnlineState state)=>Json(new{Metric=state.MobileMetricRecords[character],Casts=state.MobileTumoCasts![character],Combat=state.MobileBladeRootCombats![character]});
 host.BeforeHandle=packet=>
 {
  if(packet.Opcode!=2702)return;host.BeforeHandle=null;
  transactionBefore=Semantic(host.Store.State);transactionPlayer=host.Store.State.AdventurePlayers[character].Revision;
  if(mode=="before")host.Store.BeforeReplace=()=>{host.Store.BeforeReplace=null;throw new IOException("TEST definite before replace");};
  else host.Store.AfterWholeTransitionReplace=()=>
  {
   host.Store.AfterWholeTransitionReplace=null;
   transactionAfter=Semantic(JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(save,"business-world.json")),BusinessStore.Json)!);
   if(mode=="after")throw new IOException("TEST durable after replace before publication");
  };
 };
 int start=wire.Observations.Count;
 Check(client.TryGrantRootWeapons(),"explicit pair grant queued");
 if(mode=="before")
 {
  Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Error.Length>0,"definite failure reply");
  Check(client.RootWeaponSupply.Error=="root_weapon_supply_save_failed"&&client.EquipmentState.Items.Count==3&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is null,"before-replace failure leaves live three and named failure");
  Check(JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(save,"business-world.json")),BusinessStore.Json)!.MobileTumoWeapons![character].RootWeaponExtension is null&&!wire.Observations.Skip(start).Any(o=>!o.Upload&&o.Packet.Opcode==102),"before-replace disk three and zero102");
  Check(!host.Store.WholeTransitionUnpublished&&!host.Store.HasPreparedWholeHold,"definite failure releases only its own whole hold");
  mode="retry";Check(client.TryOpenRootWeaponSupply(24849),"fresh menu after definite failure");Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.CanGrant==true,"reopened after definite failure");
  host.BeforeHandle=packet=>{if(packet.Opcode!=2702)return;host.BeforeHandle=null;transactionBefore=Semantic(host.Store.State);transactionPlayer=host.Store.State.AdventurePlayers[character].Revision;host.Store.AfterWholeTransitionReplace=()=>{host.Store.AfterWholeTransitionReplace=null;transactionAfter=Semantic(JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(save,"business-world.json")),BusinessStore.Json)!);};};
  start=wire.Observations.Count;Check(client.TryGrantRootWeapons(),"explicit retry after new menu");
 }
 if(mode=="after")
 {
  long until=Environment.TickCount64+10000;while(client.Connection.Connected&&Environment.TickCount64<until)Thread.Sleep(2);
  Check(!client.Connection.Connected&&host.Store.WholeTransitionUnpublished,"after-replace enters explicit global recovery");
  Check(client.EquipmentState.Items.Count==3&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is null,"after-replace keeps live/client three unpublished");
  Check(JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(save,"business-world.json")),BusinessStore.Json)!.MobileTumoWeapons![character].RootWeaponExtension is not null&&!wire.Observations.Skip(start).Any(o=>!o.Upload&&o.Packet.Opcode is 102 or 2703),"after-replace disk five with no wire success");
  Check(transactionBefore==transactionAfter,"after-replace durable transaction resources/cast/Gas/RNG exact");
  expectedRecovery=true;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();throw new Exception("recovery shutdown not explicit");}catch(InvalidOperationException e)when(e.Message=="ordinary_unpublished_snapshot_shutdown"){Check(true,"unpublished shutdown refuses stale checkpoint");}
  wire.Dispose();wire=null;host=NewHost();expectedRecovery=false;
  Check(host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is not null,"cold recovery validates complete durable pair");
  host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"recovery TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"recovery login");Enter(true);Refresh();
  Check(client.EquipmentState!.Items.Count==5&&!wire.Observations.Any(o=>!o.Upload&&o.Packet.Opcode==102),"recovery hero five without duplicate102 grant");
  Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"summary.json"),Json(new{passed=true,checks,mode,transport="actual loopback TCP and production client",originalGsExecuted=false}));Console.WriteLine("FINALPASS "+checks);return;
 }
 Until(()=>!client.RootWeaponSupply.Pending&&client.RootWeaponSupply.Value?.HasExtension==true,"whole pair receipt");
 Check(client.EquipmentState.Items.Count==5&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension is not null,"ordinary inventory three to five");
 var emitted=wire.Observations.Skip(start).Where(o=>!o.Upload&&o.Packet.Opcode is 102 or 2703).Select(o=>o.Packet.Opcode).ToArray();
 Check(emitted.SequenceEqual(new ushort[]{102,102,2703}),"two original102 then typed final2703");
 Check(transactionBefore is not null&&transactionAfter==transactionBefore,"exact transaction leaves complete metric/resources/casts/Gas/RNG unchanged");
 Check(host.Store.State.Gameplay.Actors[character].Revision==actor&&host.Store.State.MobileTumoWeapons![character].RootWeaponExtension!.Grant.PlayerRevisionAfter==host.Store.State.MobileTumoWeapons[character].RootWeaponExtension!.Grant.PlayerRevisionBefore+1&&host.Store.State.MobileTumoWeapons[character].RootWeaponExtension!.Grant.PlayerRevisionBefore==transactionPlayer&&host.Store.State.MobileTumoWeapons![character].Revision==owner+1,"owner/player increments only once, actor untouched");
 Equip(1009);Equip(1006);Equip(1010);Equip(1001);
 Check(client.RootWeaponSupply.Value?.Items.Select(i=>i.SourceInstanceId).Order().SequenceEqual(new long[]{1,2,3,8,9})==true,"fixed8/9 reserves medicine4..7");
 if(mode=="negative")
 {
  var grantPacket=wire.Observations.First(o=>o.Upload&&o.Packet.Opcode==2702).Packet;int replayStart=wire.Observations.Count;
  string grantBefore=Json(host.Store.State.MobileTumoWeapons![character]);
  client.Connection.SendPacketAsync(grantPacket).GetAwaiter().GetResult();long replayEnd=Environment.TickCount64+5000;
  while(!wire.Observations.Skip(replayStart).Any(o=>!o.Upload&&o.Packet.Opcode==2703)&&Environment.TickCount64<replayEnd)Thread.Sleep(2);
  var replayRows=wire.Observations.Skip(replayStart).Where(o=>!o.Upload&&o.Packet.Opcode is 102 or 2703).ToArray();
  Check(replayRows.Length==1&&replayRows[0].Packet.Opcode==2703,"committed raw request replay sends exactly final, zero102");
  var replay=WireJson.Decode<MobileRootWeaponSupplyReply>(replayRows[0].Packet.Payload);
  Check(replay.Accepted&&replay.WasReplay&&replay.Grant is not null&&Json(host.Store.State.MobileTumoWeapons[character])==grantBefore,"committed replay retains exact receipt and owner no duplicate");
  long facadeEnd=Environment.TickCount64+3000;while(client.Phase is not (MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)&&Environment.TickCount64<facadeEnd){client.Pump();Thread.Sleep(2);}
  Check(client.Phase==MobileBootstrapPhase.Failed&&client.Failure.Contains("root_weapon_supply_unsolicited_reply"),"unsolicited replay remains fail-closed in production facade");
 }
 else Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"ordinary leave");
 string exact=Json(host.Store.State);
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();if(mode=="negative")exact=Json(JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(save,"business-world.json")),BusinessStore.Json)!);wire.Dispose();wire=null;host=NewHost();Check(Json(host.Store.State)==exact,"cold whole state exact, no auto regrant");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold real TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold login");Enter(true);Refresh();
 Check(client.EquipmentState!.Items.Count==5&&!wire.Observations.Any(o=>!o.Upload&&o.Packet.Opcode==102),"cold five from actual hero inventory without102 regrant");
 if(mode=="negative")VerifyLegacyCapCold();
 Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"summary.json"),Json(new{passed=true,checks,transport="actual loopback TCP and production client",originalGsExecuted=false}));Console.WriteLine("FINALPASS "+checks);
}
catch(Exception error){Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"failure.txt"),error.ToString());Console.WriteLine("FAILURE_SUPPLY "+Json(client.RootWeaponSupply));Environment.ExitCode=1;}
finally
{
 if(wire is not null){Directory.CreateDirectory(output);File.WriteAllLines(Path.Combine(output,"wire.jsonl"),wire.Observations.Where(o=>o.Packet.Opcode is 102 or 2700 or 2701 or 2702 or 2703 or 98 or 99 or 106 or 417).Select(o=>JsonSerializer.Serialize(new{o.Upload,o.Timestamp,o.Packet.Opcode,payload=Convert.ToBase64String(o.Packet.Payload)})));}
 AppDomain.CurrentDomain.FirstChanceException-=observedError;client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(InvalidOperationException e)when(expectedRecovery&&e.Message=="ordinary_unpublished_snapshot_shutdown"){}finally{wire?.Dispose();}
}
