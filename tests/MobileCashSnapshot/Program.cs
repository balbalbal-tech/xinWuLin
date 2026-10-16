using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),save=Path.GetFullPath(args[2]);
if(Directory.Exists(save))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();long ms=0;int checks=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms);
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
NewMobileRuntimeRegistry? registry=null;NewMobileRuntimeHandle? handle=null;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{registry=r;handle=h;};
void Check(bool b,string label){if(!b)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
void Unknown(string label){Check(client.Presentation.CurrentMp is null&&client.Presentation.CurrentMaxMp is null&&client.Presentation.CurrentMpRatio is null,label);Check(client.Presentation.CurrentAp is null&&client.Presentation.CurrentMaxAp is null&&client.Presentation.CurrentApRatio is null,label+"; AP also unknown");Check(client.Presentation.CurrentCash is null,label+"; Cash also unknown");}
void Ready(uint id){Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"real selected role");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Unknown("loading before82 has unknown MP");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"actual82/ready");}
void Verify(uint id,string label)
{
 Until(()=>!client.NativeClock.Pending,"clock idle");
 NewMobileMetricSnapshot? actual=null;LearningActor? actor=null;
 host.BeforeHandle=p=>{if(p.Opcode==3){actual=registry!.CaptureMetric(handle!);actor=host.Npc.ActorSnapshot(new ActorToken(id,host.Store.State.Gameplay.Actors[id].Generation));}};
 try{long n=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>n&&actual is not null,"actual gated resource read");}
 finally{host.BeforeHandle=null;}
 Check(actor is not null&&actor.Id==id&&actor.Generation==host.Store.State.Gameplay.Actors[id].Generation&&actor.Revision>=1&&actor.Economy?.Cash==0,label+" actual complete actor snapshot has known Cash0");
 Check(host.Store.State.Gameplay.Actors[id].Economy?.Cash==actor!.Economy!.Cash,label+" persisted Cash equals complete actor snapshot");
 var resource=actual!.Resources;var stored=host.Store.State.MobileMetricRecords[id].Resources;
 Check(resource.Mp==stored.Mp&&resource.MaxMp==stored.MaxMp,label+" actual resource equals persisted record");
 Check(resource.Third==stored.Third&&resource.MaxThird==stored.MaxThird,label+" actual AP resource equals persisted record");
 var hero=(HeroCreateBody)client.Objects[client.HeroGuid].Body;
 Check(hero.Values64[27]==actor!.Economy!.Cash,label+" exact82 slot27 equals actual Cash");
 Check(client.Presentation.CurrentCash==actor!.Economy!.Cash,label+" nullable held Cash known0");
 Check(hero.Values64[5]==resource.Mp&&hero.Values64[6]==resource.MaxMp,label+" exact82 slots5/6 equal actual owner");
 Check(hero.Values64[11]==resource.Third&&hero.Values64[12]==resource.MaxThird,label+" exact82 slots11/12 equal actual owner");
 Check(client.Presentation.CurrentAp==resource.Third&&client.Presentation.CurrentMaxAp==resource.MaxThird,label+" client held AP equals actual owner");
 Check(client.Presentation.CurrentApRatio is {} apRatio&&Math.Abs(apRatio-(double)resource.Third/resource.MaxThird)<1e-12,label+" finite AP ratio");
 Check(client.Presentation.CurrentMp==resource.Mp&&client.Presentation.CurrentMaxMp==resource.MaxMp,label+" client held MP equals actual owner");
 Check(client.Presentation.CurrentMpRatio is {} ratio&&Math.Abs(ratio-(double)resource.Mp/resource.MaxMp)<1e-12,label+" finite MP ratio");
}
Unknown("new connection MP unknown");await host.StartAsync();Check(await client.ConnectAsync("127.0.0.1",host.Port),"actual TCP");
var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="mp"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")});Check(auth.Success,"actual auth");
var role=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="余额甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(role.Accepted&&role.Saved,"actual fresh role persisted");
Ready(role.CharacterId);Check(host.Store.State.MobileMetricRecords[role.CharacterId].Resources is {Mp:100,MaxMp:100,Third:100,MaxThird:100},"actual fresh NEW metric MP/AP policy100/100");Verify(role.CharacterId,"first");var firstHandle=handle;var firstAttributes=client.HeroAttributes;
Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave ACK");Unknown("leave retires MP");Check(firstAttributes is null||!firstAttributes.Active,"old attribute owner retired");
Ready(role.CharacterId);Check(!ReferenceEquals(handle,firstHandle),"reselect has fresh actual lease");Verify(role.CharacterId,"reselect");var secondAttributes=client.HeroAttributes;var secondHandle=handle;
client.Disconnect();Unknown("disconnect retires MP");Check(secondAttributes is null||!secondAttributes.Active,"disconnected attribute owner retired");
Check(await client.ConnectAsync("127.0.0.1",host.Port),"actual new TCP");Check(Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=auth.Token}).Success,"actual resume on connected phase");Unknown("resumed auth alone does not manufacture MP");
Ready(role.CharacterId);Check(!ReferenceEquals(handle,secondHandle),"reconnect owns fresh actual lease");Verify(role.CharacterId,"reconnect");
Console.WriteLine($"FINALPASS {checks} actual MP/AP/Cash initial/reentry82 snapshot checks");
