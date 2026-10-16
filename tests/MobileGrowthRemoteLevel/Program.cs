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
string save=Path.Combine(output,"save");
 MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
 var clock=new TestClock();long ms=0;uint character=0;
 BusinessServerOptions Options()=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
  AdventureNavigationPath:navigation,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
  MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
   EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true));
 MobileBootstrapClient Client()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
  enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true);
 using var client=Client();using var witness=Client();
 var host=new BusinessServer(Options(),clock);
void Until(Func<bool> done,string label){long end=Environment.TickCount64+12000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();witness.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+" observer="+witness.Phase+":"+witness.Failure);Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
void Fence(MobileBootstrapClient c){Until(()=>!c.NativeClock.Pending,"clock idle");long count=c.NativeClock.PongCount;ms+=1001;Until(()=>c.NativeClock.PongCount>count,"native3/4 FIFO");}
void Ready(MobileBootstrapClient c,uint id){Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"actual select");Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"82/56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(navigation));Fence(c);}
uint Create(MobileBootstrapClient c,string name){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"real TCP");Check(Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="remote"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"actual authenticated capability");var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"actual fresh role");Ready(c,r.CharacterId);return r.CharacterId;}
void Walk(MobileBootstrapClient c){var path=c.RepeatedPath!;var nav=NavigationMesh.Load(navigation);var start=path.Motion.Position;var target=nav.Closest(new(74.4160003662f,0,79.4822998047f));var route=nav.FindPath(new(start.X,0,start.Z),target)??throw new Exception("actual nav route missing");foreach(var point in route){var current=path.Motion.Position;if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;Check(c.RequestRepeatedPath(new(point.X,0,point.Z)),"real47 clear segment");Until(()=>{c.AdvanceRepeated(.056);return !path.Motion.Moving&&c.MovementWritesCompleted;},"49 arrival");Fence(c);}}
void Story(Func<bool> submit,ushort op){Check(submit(),"actual task intent "+op);Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"2107");Check(client.Starter261.Reply is {Accepted:true,Saved:true} r&&r.RequestOpcode==op,"actual task saved "+op+":"+client.Starter261.Error);}
try
{
 host.StartAsync().GetAwaiter().GetResult();character=Create(client,"升级甲");Walk(client);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);
 Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"real original261 earned10");
 uint observer=Create(witness,"观察乙");Walk(witness);Fence(client);Fence(witness);
 var guid=ObjGuid.Create(character,11);Until(()=>witness.RemotePlayerScope?.Registry.FindController(guid) is not null,"observer actually knows target82");
 var scope=witness.RemotePlayerScope!;var remote=scope.Registry.FindController(guid)!;var creation=remote.CreationIdentity;
 Check(scope.Project(remote).Level==1&&remote.Snapshot().Body.Values32[4]==1,"actual remote82 held initial level1");
 Check(client.TryRequestManualLevelUp(),"real622 from earned10");
 Until(()=>scope.Project(remote).Level==2&&client.Presentation.CurrentLevel==2,"actual remote84 slot4 and own result");
 Check(ReferenceEquals(creation,remote.CreationIdentity)&&remote.Snapshot().Body.Values32[4]==2,"same real remote instance updated to level2");
 Check(host.Store.State.Gameplay.Actors[observer].Level==1&&witness.Presentation.CurrentLevel==1,"observer own level remains1");
 void Reject(Action action,string label){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected&&scope.Project(remote).Level==2&&remote.Snapshot().Body.Values32[4]==2,label);}
 var good=AttributeCodec.Encode(AttributeCodec.CreateMasked(84,guid,ObjectPropertyType.Player,[new(4,2)]));
 Reject(()=>scope.ReceiveRemoteAttributes(good),"default receiver domain rejects level field without mutating held value");
 foreach(uint bad in new uint[]{3,uint.MaxValue}){var packet=AttributeCodec.Encode(AttributeCodec.CreateMasked(84,guid,ObjectPropertyType.Player,[new(4,bad)]));Reject(()=>scope.ReceiveRemoteAttributes(packet,allowLevel:true),"unsupported signed level rejected before mutation");}
 var receipt=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(receipt.Timer.DueUnixMs));
 Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original timer completed");
 Check(Call<ActionResult>(client,Op.CharacterLeave,new EmptyRequest()).Success,"actual target leave");
 Until(()=>scope.Registry.FindController(guid) is null,"observer actual83 retirement");
 Ready(client,character);Until(()=>scope.Registry.FindController(guid) is {} next&&next.CreationIdentity!=creation,"observer new82 instance after reentry");
 var replacement=scope.Registry.FindController(guid)!;Check(scope.Project(replacement).Level==2&&replacement.Snapshot().Body.Values32[4]==2,"reentry82 retains actual grown level2 with new creation");
}
finally{client.Disconnect();witness.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"FINALPASS {checks} actual dual-player level notification and reentry checks");
