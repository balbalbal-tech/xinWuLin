using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

// Focused actual TCP + production sampler check; controlled clock, no renderer.
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
var root=Path.GetFullPath(args[0]);var maps=Path.GetFullPath(args[1]);var output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;void Check(bool value,string label){checks++;if(!value)throw new Exception("ASSERT:"+label);}
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var template=New_CanonicalCreatureState.ReadTemplate(Path.Combine(root,"server-business/Online/Adventure/Resources",New_CanonicalCreatureState.TemplateFile));
foreach(string scenario in new[]{"known","unknown","closing"})
{
 bool knownBeforeDeath=scenario!="unknown",repeated=true;
 var audience=repeated?MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission:MobileBootstrapAudience.GodotCanonicalCreatureAdmission;
 string save=Path.Combine(output,scenario);MobileBootstrapLaunch.PrepareSaveDirectory(save,audience);
 var clock=new TestClock();var host=new BusinessServer(new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection,Audience:audience)),clock);
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:repeated,enableOrdinaryCreature:true,monotonicMilliseconds:()=>0);
 var guid=ObjGuid.Create(24849,10);
 void Until(Func<bool> test,string name){long end=Environment.TickCount64+8000;while(true){client.Pump();if(test())return;if(Environment.TickCount64>end)throw new TimeoutException(name+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
 T Call<T>(ushort op,Versioned request)where T:Versioned
 {string id=client.SendControl(op,request);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;},"control "+op);return result!;}
 void Fence(){int n=client.ObservedOpcodes.Count(x=>x==Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>client.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"FIFO fence");}
 void Frame(){clock.Advance(56);host.PollMobileBootstrapOnce();Fence();}
 int Updates()=>client.ObservedOpcodes.Count(x=>x==85);
 New_OrdinaryObject Entry()=>client.OrdinaryScope!.Registry.FindController(guid)!;
 CreatureCreateBody Body()=>(CreatureCreateBody)Entry().Snapshot().Body;
 try
 {
  host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"TCP connect");
  Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="h"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"real authentication");
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="属性采样",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"real character creation");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"real selection");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map44");
  Frame();Check(Updates()==0&&client.OrdinaryScope!.Registry.Count==0,"unready has no85 or82");
  Check(host.InspectOrdinaryNpcRuntime().Completed==0,"no activation means no NPC heartbeat");
  Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"Hero admission");
  if(knownBeforeDeath){Frame();Frame();Check(client.OrdinaryScope!.Registry.Count==1,"initial discovery82");}
  var entry=knownBeforeDeath?Entry():null;int Deaths()=>client.ObservedOpcodes.Count(x=>x==171);
  var original=host.InspectOrdinaryNpcRuntime();
  Check(original.PoolResolvesSame&&original.SameFifo&&original.AttributeOwnerIsSelf&&original.Kind==0&&original.Flags==0&&original.QueueCount==0,"actual constructor root/FIFO/nonPlayer ownership");
  Check(knownBeforeDeath?original.Completed>0&&original.LastResult!.FullHeartbeatCompleted:original.Completed==0,"actual callback state before death");
  var c=host.CaptureOrdinaryCreature();host.SetOrdinaryCreatureHealth(c.CreationIdentity,c.Revision,0,120);
  Check(!host.CaptureOrdinaryCreature().IsDead&&Deaths()==0,"HP0 setter alone emits no171 or dead flag");
  if(scenario=="closing")
  {
   var lease=host.CaptureMobilePlayerSender(created.CharacterId);var gate=typeof(BusinessServer).GetField("_gate",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(host)!;
   var stop=(CancellationTokenSource)lease.Peer.GetType().GetField("Stop",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(lease.Peer)!;
   lock(gate)
   {
    lease.Peer.GetType().GetMethod("Close",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.Invoke(lease.Peer,null);
    Check(SpinWait.SpinUntil(()=>stop.IsCancellationRequested,TimeSpan.FromSeconds(2)),"actual Close sets Stop while finally waits for Host gate");
    Check(!lease.Retired,"closing lease has not yet reached finally retirement");
    clock.Advance(56);host.PollMobileBootstrapOnce();
    Check(host.InspectOrdinaryNpcRuntime().DeathNotifications==1,"closing receiver does not cancel the successful NPC event");
   }
   Until(()=>!client.Connection.Connected,"actual peer close");
   Check(Deaths()==0,"closing lease receives no171");
   var global=(CancellationTokenSource)typeof(BusinessServer).GetField("_stop",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(host)!;
   Check(!global.IsCancellationRequested,"normal closing receiver does not stop shared loop");
   continue;
  }
  Frame();var death=host.InspectOrdinaryNpcRuntime();var dead=host.CaptureOrdinaryCreature();
  Check(death.LastResult!.FullHeartbeatCompleted&&death.Action==5&&death.Counter18B0==0&&death.Duration==54,"actual command8 then first action5 callback at counter0");
  Check(dead.ResourceState.Hp==1&&dead.IsDead&&death.IsDead&&death.Flags==2&&!death.OwnsOccupancy,"source HP1 retains dead flag and removes actual owned overlay");
  var trace=death.LastResult.Prefix!.PrefixTrace.ToList();
  Check(trace.FindIndex(x=>x.PC==0x5afb01)>=0&&trace.FindIndex(x=>x.PC==0x5afb01)<trace.FindIndex(x=>x.PC==0x5bf1df),"source notification precedes first action5 callback");
  if(knownBeforeDeath)
  {
   Check(Deaths()==1&&Body().Unit.IsDead&&ReferenceEquals(entry,Entry())&&entry!.RefreshCount==0,"real171 marks same existing creation dead");
   Check(Body().Values64[3]==100,"171 does not change HP before later85");
  }
  else Check(Deaths()==0&&client.OrdinaryScope!.Registry.Count==0,"unknown observer gets no171");
  for(int i=0;i<8;i++)Frame();
  Check(Deaths()==(knownBeforeDeath?1:0)&&Body().Values64[3]==1&&Body().Unit.IsDead,"later samples85 or82 preserve death without repeated171");
  Check(!client.ObservedOpcodes.Contains((ushort)172),"no invented172 revive");
  Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"real leave");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"real reselect");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"new44");
  Check(ReferenceEquals(original.RootLifetime,host.InspectOrdinaryNpcRuntime().RootLifetime),"root persists across Hero selection");
  Check(client.CompleteMapLoad(client.ScopeEpoch),"new45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"newHero");for(int i=0;i<6&&client.OrdinaryScope!.Registry.Count==0;i++)Frame();Check(Body().Values64[3]==1&&Body().Unit.IsDead,"rediscovery82 reads HP1 with actual committed dead flag");
  Check(Deaths()==(knownBeforeDeath?1:0),"reselection does not replay old transition into new lease");
  host.RetireMobileBootstrapObject();host.RetireMobileBootstrapObject();Fence();int updates=Updates();for(int i=0;i<4;i++)Frame();Check(client.OrdinaryScope!.Registry.Count==0&&Updates()==updates,"actual83 removes source and suppresses future85");
 }
 finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
// Small source-route check: budget counts rejected linked nodes, self OR survives.
{
 var subject=new Jianxia2.Server.GS.MobileRegionSampling.StableSourceSubject(24849,0,()=>new(0,0,0,0,0,new(0,0,0,0,100)));
 var receivers=Enumerable.Range(1,101).Select(i=>new Jianxia2.Server.GS.MobileRegionSampling.SourceReceiver(i,i==1?24849u:999u,i==1?-1:1,i is >1 and <100)).ToArray();
 var sampler=new Jianxia2.Server.GS.MobileRegionSampling.StableCurrentRegionSampler(0,0,0,19,0,[subject],receivers);
 var accepted=Jianxia2.Server.GS.MobileRegionSampling.AcceptedCoreFrame.From(new(true,1),56);
 var seen=new List<int>();int during=-1;
 sampler.Visit(accepted,_=>throw new Exception("unexpected sample"),(s,_)=>{sampler.VisitOrdinaryCommandReceivers(s,r=>seen.Add(r.PlayerIndex));during=sampler.SharedCursor;});
 Check(seen.SequenceEqual(new[]{1,100}),"command budget100 counts filtered nodes and preserves self OR");
 Check(during==0&&sampler.SharedCursor==1,"command notification does not advance sampling cursor");
 bool refused=false;try{sampler.VisitOrdinaryCommandReceivers(subject,_=>{});}catch(InvalidOperationException){refused=true;}Check(refused,"no arbitrary command broadcast outside current NPC callback");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="three actual TCP cases: source command8 synchronous171, known/unknown, once, lease reselection, no172; no rendering"}));
