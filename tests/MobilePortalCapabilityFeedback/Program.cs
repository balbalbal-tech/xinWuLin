using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),outputRoot=Path.GetFullPath(args[2]);
if(Directory.Exists(outputRoot))throw new IOException("fresh output required");Directory.CreateDirectory(outputRoot);
int total=0;
Run(false);Run(true);
Console.WriteLine($"FINALPASS {total} two actual capability refusals, original75 feedback, no transfer admission");
void Run(bool density)
{
string output=Path.Combine(outputRoot,density?"density":"single");Directory.CreateDirectory(output);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
int checks=0;long ms=0;uint character=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
MobileBootstrapClient NewClient()=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatRetaliation:true,enableCombatWander:true,enableCombatChase:density,enableCombatDensity:true,enableCombatDensityWander:true,enableCombatDensityChase:false);
var client=NewClient();
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatRetaliation:true,EnableCombatWander:true,EnableCombatChase:true,EnableCombatDensity:true,EnableCombatDensityWander:true,EnableCombatDensityChase:density)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
// Drain real TCP at the current controlled server time; do not advance gameplay merely to receive its packets.
void UntilTransport(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+client.CombatPractice.Error);Thread.Yield();}}
T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
void Fence(){Until(()=>!client.NativeClock.Pending,"clock idle");long count=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>count,"native3/4 FIFO");}
void Enter(){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"82/56");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.Presentation.Map!.InstanceGuid.MapId==8?west:east));Fence();}
void WalkTo(float x,float z,double trim=0)
{
 var path=client.RepeatedPath!;uint map=client.Presentation.Map!.InstanceGuid.MapId;var nav=NavigationMesh.Load(map==8?west:east);
 var start=path.Motion.Position;var route=(nav.FindPath(new(start.X,0,start.Z),nav.Closest(new(x,0,z)))??throw new Exception("actual navigation route missing")).ToList();
 double remaining=trim;while(remaining>0&&route.Count>0){var b=route[^1];var a=route.Count>1?route[^2]:new Vec3(start.X,0,start.Z);double n=Math.Sqrt(Math.Pow(b.X-a.X,2)+Math.Pow(b.Z-a.Z,2));if(n<=remaining){remaining-=n;route.RemoveAt(route.Count-1);continue;}float f=(float)((n-remaining)/n);route[^1]=new(a.X+(b.X-a.X)*f,0,a.Z+(b.Z-a.Z)*f);break;}
 foreach(var point in route){var current=path.Motion.Position;if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual47 route segment");Until(()=>client.MovementWritesCompleted,"47 writer completion");Fence();Until(()=>{client.AdvanceRepeated(.056);return !path.Motion.Moving&&client.MovementWritesCompleted;},"49 arrival");Fence();}
}


try
{
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.CombatChaseAccepted==density&&!auth.CombatDensityChaseAccepted,"actual old peer negotiated intended missing capability");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=density?"三目标拒绝提示":"追近拒绝提示",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh role saved");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"real select");Enter();
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);
 var runtime=host.MobileAdmissionDiagnostics.Handle;long scope=client.ScopeEpoch;
 int packets=client.ObservedOpcodes.Count;int notices=client.SystemAnnouncements.Count;
 string code=density?"mobile_density_chase_map_requires_capability":"mobile_chase_map_requires_capability";
 string expected=density?"此练习地图需要三目标受击追近能力，当前客户端尚未协商。请使用与服务器匹配的测试入口重新连接。":"此练习地图需要受击追近能力，当前客户端尚未协商。请使用与服务器匹配的测试入口重新连接。";
 Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual final47 approaches portal");
 Until(()=>{client.AdvanceRepeated(.056);return host.MobileAdmissionDiagnostics.LastFailure?.Contains(code,StringComparison.Ordinal)==true;},"actual capability rejection");
 UntilTransport(()=>client.SystemAnnouncements.Count>notices,"actual original75 received by production client");
 Check(client.SystemAnnouncements.Skip(notices).SequenceEqual(new[]{expected}),"exact fixed server refusal received once without exception details");
 Check(client.ObservedOpcodes.Skip(packets).Count(x=>x==75)==1&&!client.ObservedOpcodes.Skip(packets).Any(x=>x is 43 or 44),"one original75, no load/leave-map publication");
 Check(client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Map!.InstanceGuid.MapId==25&&client.ScopeEpoch==scope,"refusal preserves actual client map and scope");
 Check(ReferenceEquals(runtime,host.MobileAdmissionDiagnostics.Handle)&&host.InspectMobileCombatChaseOwners().Length==0,"refusal preserves live root and creates no chase owner");
 var disk=JsonSerializer.Deserialize<OnlineState>(File.ReadAllText(Path.Combine(save,"business-world.json")),BusinessStore.Json)!;
 Check(MobileMetricStorePolicy.MapOf(disk.MobileMetricRecords[character]).MobileMapId==25&&disk.Gameplay.Actors[character].Level==1&&disk.MobileMetricRecords[character].PracticeSkill is null,"saved source map retained with no implicit level or learning");
 Check(!host.Store.WholeTransitionReplacementAttempted&&!host.Store.WholeTransitionUnpublished&&!host.UnpublishedRecoveryRequired,"no pending replacement or recovery latch");
 // Keep the original exact guard before all transfer proposals and its exception diagnostic.
 string source=File.ReadAllText(Path.Combine(root,"server-business/Online/BusinessServer.MobilePortalTravel.cs"));
 int guard=source.IndexOf("throw new InvalidOperationException(\""+code+"\")",StringComparison.Ordinal);
 Check(guard>=0&&guard<source.IndexOf("var proposal=_store.PrepareMobilePortal",StringComparison.Ordinal),"original denial remains before portal transaction preparation");
 Console.WriteLine("CASEPASS "+(density?"density":"single")+" "+checks);total+=checks;
}
finally{client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
