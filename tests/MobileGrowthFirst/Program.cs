using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
if(args.Length!=5)throw new ArgumentException("source maps fresh-output growth-root experience-root");
string root=Path.GetFullPath(args[0]),save=Path.GetFullPath(args[2]);
if(Directory.Exists(save))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();long ms=0;int checks=0;uint character=0;
BusinessServerOptions Options()=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:navigation,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true));
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
using(var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true))
{
 await using var host=new BusinessServer(Options(),clock);
 void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
 T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
 void Ready(){Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"real selected role");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(!client.CanRequestManualLevelUp,"loading has no manual authority");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.CanRequestManualLevelUp,"actual82 owner");}
 Check(!client.CanRequestManualLevelUp&&!client.TryRequestManualLevelUp(),"unconnected request refused");
 await host.StartAsync();Check(await client.ConnectAsync("127.0.0.1",host.Port),"actual TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="grow"+Guid.NewGuid().ToString("N")[..10],Password=Guid.NewGuid().ToString("N")});Check(auth.Success,"real authenticated capability");
 var role=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="成长甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(role.Accepted&&role.Saved,"actual fresh creation committed");character=role.CharacterId;
 Check(host.Store.State.MobileMetricRecords[character].GrowthPolicy==MobileMetricGrowthPolicy.Id,"fresh same-transaction explicit marker");
 Ready();
 long revision=host.Store.State.Gameplay.Actors[character].Revision;
 Check(client.Presentation.CurrentLevel==1&&client.Presentation.CurrentExperience==0,"actual first82 level1 EXP0");
 Check(client.NextLevelExperienceCost==10,"paired finite next cost");
 Check(client.TryRequestManualLevelUp(),"actual622 submitted with insufficient EXP");
 Until(()=>host.MobileLastGrowthResult=="ordinary_growth_experience_insufficient"&&client.SystemAnnouncements.Contains("经验不足，升级需要10点经验。"),"actual source refusal+75");
 var player=host.Store.State.AdventurePlayers[character];var actor=host.Store.State.Gameplay.Actors[character];
 Check(actor.Level==1&&actor.Potential==0&&actor.Revision==revision,"refusal leaves actual actor business values/revision unchanged");
 Check(player.Experience==0&&player.OrdinaryGrowth is null,"refusal produces no spent EXP or upgrade receipt");
 Check(player.Tasks[3359]==0&&player.Tasks[3016]==0&&player.Tasks[2968]==0,"no manufactured task261 reward");
 Check(client.Presentation.CurrentLevel==1&&client.Presentation.CurrentExperience==0,"no successful level notification on refusal");
 Until(()=>!client.NativeClock.Pending,"clock idle");long pong=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>pong,"live native ping after refusal");Check(client.Phase==MobileBootstrapPhase.InMap,"connection remains live after valid refusal");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave ACK");
 Check(!client.CanRequestManualLevelUp&&client.Presentation.CurrentLevel is null,"role retirement clears authority and values");
 Ready();Check(client.Presentation.CurrentLevel==1&&client.Presentation.CurrentExperience==0,"actual reentry82 unchanged owner");
 client.Disconnect();Check(!client.CanRequestManualLevelUp,"disconnect clears request authority");
}
// Actual stopped server reload of the same complete persisted snapshot.
await using(var cold=new BusinessServer(Options(),clock))
{
 var player=cold.Store.State.AdventurePlayers[character];var actor=cold.Store.State.Gameplay.Actors[character];
 Check(cold.Store.State.MobileMetricRecords[character].GrowthPolicy==MobileMetricGrowthPolicy.Id,"coldload preserves explicit marker");
 Check(MobileMetricGrowthPolicy.Eligible(cold.Store.State,character),"coldload complete validators accept fresh finite domain");
 Check(actor.Level==1&&actor.Potential==0&&player.Experience==0&&player.OrdinaryGrowth is null,"coldload has no invented growth receipt");
}
Console.WriteLine($"FINALPASS {checks} actual fresh622 refusal and persistent marker checks");
