using Jianxia2.MobileAttributeProtocol;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
foreach(bool fault in new[]{false,true})
{
 string save=Path.Combine(output,fault?"replace-fault":"success");
 MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
 var clock=new TestClock();long ms=0;uint character=0;
 string username="grow"+Guid.NewGuid().ToString("N")[..10],password=Guid.NewGuid().ToString("N");
 BusinessServerOptions Options()=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
  AdventureNavigationPath:navigation,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
  MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
   EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true));
 MobileBootstrapClient Client()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
  enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true);
 using var client=Client();using var witness=Client();
 var host=new BusinessServer(Options(),clock);AttributeCaptureProxy? capture=null;
 NewMobileRuntimeRegistry? registry=null;NewMobileRuntimeHandle? handle=null;
 host.BeforeMobilePlayerPublishForTest=(r,h)=>{registry=r;handle=h;};
 void Until(Func<bool> done,string label){long end=Environment.TickCount64+12000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();witness.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
 T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
 void Fence(){Until(()=>!client.NativeClock.Pending,"clock idle");long count=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>count,"native3/4 FIFO");}
 void Ready(){Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"select actual role");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.CanUseStarter261,"82/56 actual role and24849");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(navigation));Fence();}
 void Story(Func<bool> submit,ushort opcode){Check(submit(),"facade submission "+opcode);Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"2107 "+opcode);Check(client.Starter261.Reply is {Accepted:true,Saved:true} reply&&reply.RequestOpcode==opcode,"actual accepted saved2107 "+opcode+":"+client.Starter261.Error);}
 void Tasks(int active,int step,int completed){var p=host.Store.State.AdventurePlayers[character];Check(p.Tasks[2968]==active&&p.Tasks[3359]==step&&p.Tasks[3016]==completed,"actual persisted task261 state");int[]? actual=null;host.BeforeHandle=packet=>{if(packet.Opcode==3)actual=new[]{registry!.InspectPlayerCurrentTaskValue(handle!,2968),registry.InspectPlayerCurrentTaskValue(handle!,3359),registry.InspectPlayerCurrentTaskValue(handle!,3016)};};try{Fence();}finally{host.BeforeHandle=null;}Check(actual is not null&&actual.SequenceEqual(new[]{active,step,completed}),"actual bound task storage sees current replacement dictionary under real request gate");}
 try
 {
  host.StartAsync().GetAwaiter().GetResult();if(fault)capture=new AttributeCaptureProxy(host.Port);Check(client.ConnectAsync("127.0.0.1",capture?.Port??host.Port).GetAwaiter().GetResult(),"actual TCP");
  Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"actual independent growth/starter capabilities");
  var role=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="成长乙",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(role.Accepted&&role.Saved,"actual fresh marked creation");character=role.CharacterId;Ready();Tasks(0,0,0);
  var path=client.RepeatedPath!;var nav=NavigationMesh.Load(navigation);var start=path.Motion.Position;
  var target=nav.Closest(new(74.4160003662f,0,79.4822998047f));
  Check(Math.Sqrt(Math.Pow(target.X-74.4160003662,2)+Math.Pow(target.Z-79.4822998047,2))<=2,"real nav endpoint within24849 contact radius");
  var route=nav.FindPath(new(start.X,0,start.Z),target)??throw new Exception("actual NPC navigation route missing");
  foreach(var point in route){var current=path.Motion.Position;if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;
   Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual47 clear navigation segment");
   Until(()=>{client.AdvanceRepeated(.056);return !path.Motion.Moving&&client.MovementWritesCompleted;},"client approach49 tail");Fence();}
  Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);
  Check(client.Starter261.Reply!.Menu!.SourceSpawnId==24849,"actual named NPC receipt");
  Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Tasks(261,1,0);
  Story(client.TryFinishStarter261,StarterStoryOp.Finish);Tasks(0,1,4096);
  Check(host.Store.State.AdventurePlayers[character].Experience==10&&host.Store.State.Gameplay.Actors[character].Level==1,"original261 prize earns actual10 EXP before upgrade");
  Check(client.Starter261.Reply!.State!.Experience==10,"2107 reports actual earned EXP");
  Story(client.TryCloseStarter261,StarterStoryOp.Close);Fence();
  if(fault){Check(witness.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"second live TCP peer before recovery");Fence();host.Store.AfterWholeTransitionReplace=()=>throw new IOException("fixture_after_growth_replace");}
  int beforeUpdates=capture?.Attributes.Count??0;
  Check(client.TryRequestManualLevelUp(),"actual622 after earned10");
  if(fault)
  {
   Until(()=>host.UnpublishedRecoveryRequired&&!client.Connection.Connected&&!witness.Connection.Connected,"global recovery retires all connected peers");
   Check(host.Store.WholeTransitionUnpublished,"uncertain saved prefix remains latched");
   var after=capture!.Attributes.ToArray().Skip(beforeUpdates).ToArray();
   bool growthFrame=false;
   foreach(var packet in after){var guid=new PacketReader(packet.Payload).Guid();var update=AttributeCodec.Decode(new(packet.Opcode,packet.Payload),guid.TypeId==10?ObjectPropertyType.Creature:guid==ObjGuid.Create(character,11)?ObjectPropertyType.Hero:ObjectPropertyType.Player);
    Console.WriteLine($"CAPTURE opcode={packet.Opcode} guid={guid} slots={string.Join(',',update.Values.Select(v=>v.Index))}");
    if(guid.Uid==character&&guid.TypeId==11&&update.Values.Any(v=>packet.Opcode is 84 or 86?v.Index==4:v.Index==22))growthFrame=true;}
   Check(!growthFrame,"decoded actual TCP has no successful hero level4 or EXP22 frames after failed publication");
   Check(host.Store.State.Gameplay.Actors[character].Level==1&&host.Store.State.AdventurePlayers[character].Experience==10,"unpublished live state remains prior complete owner");
  }
  else
  {
   Until(()=>client.Presentation.CurrentLevel==2&&client.Presentation.CurrentExperience==0,"actual level/EXP notification");
   var p=host.Store.State.AdventurePlayers[character];var a=host.Store.State.Gameplay.Actors[character];var receipt=p.OrdinaryGrowth!.Receipts.Single();
   Check(a.Level==2&&a.Potential==3&&p.Experience==0&&receipt.TargetLevel==2&&receipt.Cost==10&&receipt.PotentialGain==3,"actual Lua upgrade and one durable earned-cost receipt");
   Check(!receipt.Timer.Completed,"source timer remains pending before due");
   clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(receipt.Timer.DueUnixMs));
   Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"actual original one-shot callback");
   Check(MobileMetricGrowthPolicy.Eligible(host.Store.State,character),"complete grown timer snapshot inside finite policy");
   Check(!client.TryRequestManualLevelUp(),"finite level2 facade refuses another622");
   Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave after growth");Ready();
   Check(client.Presentation.CurrentLevel==2&&client.Presentation.CurrentExperience==0,"actual reentry82 loads grown owner");
  }
 }
 finally
 {
  host.Store.AfterWholeTransitionReplace=null;client.Disconnect();witness.Disconnect();capture?.Dispose();
  try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(InvalidOperationException error)when(fault&&host.UnpublishedRecoveryRequired&&error.Message=="ordinary_unpublished_snapshot_shutdown"){Check(true,"cold-recovery shutdown refuses stale overwrite");}
 }
 var cold=new BusinessServer(Options(),clock);
 try
 {
  var p=cold.Store.State.AdventurePlayers[character];var a=cold.Store.State.Gameplay.Actors[character];
  Check(MobileMetricGrowthPolicy.Eligible(cold.Store.State,character),"actual complete coldload finite policy");
  Check(a.Level==2&&a.Potential==3&&p.Experience==0&&p.OrdinaryGrowth!.Receipts.Count==1,"coldload reads actual committed grown prefix");
  Check(p.Tasks[3016]==4096&&p.Tasks[3359]==1&&p.Tasks[2968]==0,"coldload retains source reward receipt");
  Check(p.OrdinaryGrowth!.Receipts[0].Timer.Completed==!fault,"coldload preserves actual timer pending/completed boundary");
  host=cold;cold.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",cold.Port).GetAwaiter().GetResult(),"actual reconnect to cold server");
  Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual new login to persisted grown role");Ready();
  Check(client.Presentation.CurrentLevel==2&&client.Presentation.CurrentExperience==0,"cold-login82 projects actual level2 owner");
  client.Disconnect();
 }
 finally {cold.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
Console.WriteLine($"FINALPASS {checks} actual task261 earned10 to level2 and uncertain-save recovery checks");
