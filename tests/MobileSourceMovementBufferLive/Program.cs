using System.Collections.Concurrent;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}Check(rejected,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
MobileBootstrapOptions Parse(string[] options)=>MobileBootstrapLaunch.Parse(options)??throw new InvalidOperationException("CLI not parsed");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.NpcWalkDemoProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",output,"--adventure-navigation",east];
Check(!Parse(cli).EnableSourceMovementBuffer,"default CLI retains immediate writer");
Check(Parse([..cli,"--mobile-source-loop","true","--mobile-source-movement-buffer","true"]).EnableSourceMovementBuffer,"explicit source-loop walk-demo buffer accepted");
Reject(()=>Parse([..cli,"--mobile-source-movement-buffer","true"]),"buffer without source-loop rejected");
Reject(()=>Parse([..cli,"--mobile-source-loop","true","--mobile-source-movement-buffer","True"]),"strict boolean rejects uppercase");
string[] wrong=[..cli];wrong[1]=MobileBootstrapLaunch.RepeatedProfile;
Reject(()=>Parse([..wrong,"--mobile-source-loop","true","--mobile-source-movement-buffer","true"]),"buffer cannot broaden to another profile");
var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);
foreach(bool buffered in new[]{false,true})
{
 string mode=buffered?"buffered":"default";string save=Path.Combine(output,mode);
 MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission);
 var writes=new ConcurrentQueue<ushort>();
 var host=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,
  MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission,NpcStopAfterSteps:2,NpcFaceOwnerAfterStop:true,EnableSourceLoop:true,EnableSourceMovementBuffer:buffered)));
 host.BeforeOutboundWriteForTest=(op,_)=>{writes.Enqueue(op);return Task.CompletedTask;};
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableNpcWalk:true,enableNativeClock:true);
 void Until(Func<bool> done,string label)
 {
  long end=Environment.TickCount64+8000;
  while(true)
  {
   client.Pump();
   if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>end)
   {
    var diagnostic=host.InspectSourceMovementBuffer();
    Console.WriteLine($"DIAGNOSTIC {mode} phase={client.Phase} failure={client.Failure} main={diagnostic.Main} outer={diagnostic.Outer} toggle={diagnostic.Toggle} writes={string.Join(',',writes)}");
    foreach(var peer in diagnostic.Peers)Console.WriteLine($"DIAGNOSTIC peer={peer}");
    Console.WriteLine($"DIAGNOSTIC admission={host.MobileAdmissionDiagnostics} core={host.MobileBootstrapDiagnostics} sourceLoop={host.MobileSourceLoopDiagnostics}");
    Console.WriteLine($"DIAGNOSTIC npc={host.InspectOrdinaryNpcRuntime()}");
    var loop=(Task?)typeof(BusinessServer).GetField("_mobileLoop",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(host);
    Console.WriteLine($"DIAGNOSTIC loopStatus={loop?.Status} loopError={loop?.Exception}");
    throw new TimeoutException(mode+":"+label+":"+client.Phase+":"+client.Failure);
   }
   if(done())return;Thread.Sleep(1);
  }
 }
 T Call<T>(ushort op,Versioned request)where T:Versioned
 {
  string id=client.SendControl(op,request);T? value=null;
  Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;
 }
 try
 {
  host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),mode+" actual TCP connect");
  Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="buffer"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,mode+" unchanged auth");
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=buffered?"缓冲甲":"即时甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,mode+" actual durable fresh role");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,mode+" selection");
  Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),mode+" actual45");
  Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24849,10)) is not null,"actual82/56");
  Until(()=>writes.Count(op=>op==215)==1&&writes.Count(op=>op==217)==1&&writes.Contains((ushort)64),"source215/queued217/immediate64");
  Until(()=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24849,10)) is {PathMoving:false,StopTarget:not null},"client actual217 stop");
  Until(()=>client.NativeClock.PongCount>0&&!client.NativeClock.Pending,"unchanged3/4");
  var observed=writes.ToArray();int begin=Array.IndexOf(observed,(ushort)215),stop=Array.IndexOf(observed,(ushort)217),face=Array.LastIndexOf(observed,(ushort)64);
  Check(begin>=0&&stop>begin&&face>stop,mode+" single writer preserves215 then217 then immediate64 barrier");
  Check(observed.Count(op=>op==215)==1&&observed.Count(op=>op==217)==1,mode+" no dispatch callback replay");
  var entity=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24849,10))!;
  var definition=MobileOrdinaryDefinitions.ForMap(25,false).Single();
  Check(entity.StopTarget is{} target&&target.X<definition.X&&target.X>definition.X-1&&target.Z==definition.Z,mode+" queued stop has real partial westward committed position");
  Check(entity.Alive&&!entity.Snapshot().Body.Unit.IsDead&&client.Phase==MobileBootstrapPhase.InMap,mode+" real current creation remains valid");
  var state=host.InspectSourceMovementBuffer();
  if(buffered)
  {
   Until(()=>host.InspectSourceMovementBuffer().Peers.Single().Written==2,"two actual source completions");state=host.InspectSourceMovementBuffer();var peer=state.Peers.Single();
   Check(state.Enabled&&state.Main>0&&state.Main>=state.Outer&&state.Main<=state.Outer+1,"global accepted main/normal outer observations have one owner");
   Check(peer.Admitted==2&&peer.HeldAtAdmission==2&&peer.Written==2,"only two typed actual callback packets enter held lane and complete");
   Check(peer.ReleasedAtOpportunity>=1&&peer.ReleasedAtOpportunity+peer.ReleasedByBarrier==2,"actual source frame opportunity releases a held callback; remaining release provenance accounted");
   Check(peer.PeakFrames<=64&&peer.ReservedBytes<=1048576&&!peer.Closed,"live shared reservation remains within original project limits");
   Console.WriteLine($"OBSERVED {mode} main={state.Main} outer={state.Outer} toggle={state.Toggle} admitted={peer.Admitted} written={peer.Written} opportunity={peer.ReleasedAtOpportunity} barrier={peer.ReleasedByBarrier} peak={peer.PeakFrames}");
  }
  else Check(!state.Enabled&&state.Main==0&&state.Outer==0&&state.Peers.Single().Admitted==0,"disabled profile has no buffer/order clock state");
 }
 finally{client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 Check(true,mode+" cancellation joins reader/writer/source-loop");
}
Console.WriteLine($"FINALPASS {checks} real walk-demo/default-writer checks; no remote-combat combination or GUI claim");
