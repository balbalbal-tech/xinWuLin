using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
// Production facade/router and actual registry/codec, synthetic server receipts.
// Reflection installs admitted scopes; this is not a Host battle or GUI test.
int checks = 0;
void Check(bool yes, string label) { if (!yes) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Field(MobileBootstrapClient c, string n, object? v) => typeof(MobileBootstrapClient).GetField(n, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(c,v);
object? Call(MobileBootstrapClient c, string n, params object[] args)
{
    try { return typeof(MobileBootstrapClient).GetMethod(n, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(c,args); }
    catch (TargetInvocationException e) when (e.InnerException is not null) { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw(); throw; }
}
void Reject(Action a, string code, string label) { bool yes=false; try { a(); } catch(InvalidDataException e) { yes=e.Message==code; } Check(yes,label); }
Check(!MobileRemoteCombatFuhuPreviewLaunchOptions.Parse([],true,true),"flag defaults off");
Check(MobileRemoteCombatFuhuPreviewLaunchOptions.Parse(["--mobile-remote-combat-fuhu-preview","true"],true,true),"explicit preview flag");
Reject(()=>MobileRemoteCombatFuhuPreviewLaunchOptions.Parse(["--mobile-remote-combat-fuhu-preview","true"],true,false),"mobile_remote_combat_fuhu_preview_profile_conflict","practice dependency");
Reject(()=>MobileRemoteCombatFuhuPreviewLaunchOptions.Parse(["--mobile-remote-combat-fuhu-preview-extra","true"],true,true),"mobile_remote_combat_fuhu_preview_flag_invalid","lookalike rejected");
Reject(()=>MobileRemoteCombatFuhuPreviewLaunchOptions.Parse(["--mobile-remote-combat-fuhu-preview","True"],true,true),"mobile_remote_combat_fuhu_preview_boolean_required","strict lower-case boolean");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("remoteCombatFuhuPreview",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new ResumeRequest())).Contains("remoteCombatFuhuPreview",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new AuthResult())).Contains("remoteCombatFuhuPreview",StringComparison.OrdinalIgnoreCase),"default false omitted in all old JSON");
long clock=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>clock,
 enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,
 enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableRemoteCombatPreview:true,enableRemoteCombatFuhuPreview:true);
var auth=(AuthRequest)Call(client,"PrepareRemoteCombatPreviewAuthentication",Op.AuthLogin,new AuthRequest())!;
var resume=(ResumeRequest)Call(client,"PrepareRemoteCombatPreviewAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(auth.RemoteCombatPreview&&resume.RemoteCombatPreview&&auth.RemoteCombatFuhuPreview&&resume.RemoteCombatFuhuPreview&&!auth.CombatFuhu&&!auth.CombatFuhuTiming,"auth and resume request preview without observer timing");
using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accept=listener.AcceptTcpClientAsync();
Check(await client.Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"transport connected");
using var peer=await accept;
var hero=ObjGuid.Create(42,11);var caster=ObjGuid.Create(43,11);var npc=ObjGuid.Create(28732,10);var map=InstGuid.Create(1,8,1);
var ordinary=new New_OrdinaryRenderScope(hero,map,2,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true);
var remote=new New_OrdinaryRenderScope(hero,map,1,OrdinaryAdmissionPolicy.RemotePlayerV1,true,allowCrossMapRemote:true,allowEquipment:true);
MobilePacket CreateNpc()
{
 var d=MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true).Single(x=>x.SpawnId==npc.Uid);
 var body=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(d.X,d.Y,d.Z),Direction=new(-1,0,0),ModelId=d.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=d.PrototypeId},Creature=new(){SpawnId=npc.Uid,NameOverride=d.Name}};
 body.Values32[4]=1;body.Values64[3]=body.Values64[4]=144;return MobileWorldCodec.EncodeCreateObject(new(npc,body),hero);
}
MobilePacket CreateRemote()
{
 var body=new PlayerCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){Name="observer caster",CreateConfigId=1011}};
 body.Values32[4]=1;body.Values32[9]=BitConverter.SingleToInt32Bits(2);body.Values64[3]=body.Values64[4]=100;
 return MobileWorldCodec.EncodeCreateObject(new(caster,body),hero);
}
ordinary.Receive(CreateNpc());remote.Receive(CreateRemote());
Field(client,"<Phase>k__BackingField",MobileBootstrapPhase.InMap);Field(client,"<EnteredMap>k__BackingField",new PlayerEnterMap(hero,map,default,new(0,0,1)));
Field(client,"<OrdinaryScope>k__BackingField",ordinary);Field(client,"<RemotePlayerScope>k__BackingField",remote);
var ownerType=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;
Field(client,"_worldOwner",Activator.CreateInstance(ownerType,client.InstanceId,0L,0L,hero));
Field(client,"_starter261Accepted",true);Field(client,"_combatPracticeAccepted",true);
var lesson=client.CombatPractice;var hp=ordinary.Registry.FindController(npc)!.Snapshot().Body.Values64[3];
void World(MobilePacket p)=>Call(client,"HandleWorld",p);
MobileSpellStage Stage(uint serial=1,ulong instance=77,uint duration=633)=>new(caster,default,new(0,0,1),instance,11046,1,npc,default,serial,0,duration,0,1);
void Emit(ushort op,uint serial=1,ulong instance=77)=>World(MobileWorldCodec.EncodeSpellStage(op,Stage(serial,instance,op switch{194=>0,195=>433,_=>633})));
void Hurt(long damage=54,long finalHp=90)=>World(MobileWorldCodec.EncodeUnitHurt(new(npc,caster,2,damage,finalHp,11046)));
MobileSpellStop Stop(uint serial=1,ulong instance=77,bool cancel=false)=>new(caster,default,new(0,0,1),instance,11046,1,npc,default,serial,0,cancel,cancel?1:0);
void End(uint serial=1,ulong instance=77,bool cancel=false)=>World(MobileWorldCodec.EncodeSpellStop(Stop(serial,instance,cancel)));
int Count()=>client.RemoteCombatEvents.Count;
Reject(()=>Emit(193),"mobile_remote_combat_preview_capability","flag alone cannot grant preview");
Field(client,"_remoteCombatPreviewAccepted",true);
Emit(193); Check(Count()==0 && !client.CanUseRemoteCombatFuhuPreview,"old35 capability alone cannot admit11046");
Field(client,"_remoteCombatFuhuPreviewAccepted",true);
Check(client.CanUseRemoteCombatFuhuPreview&&!client.CanUseCombatFuhuTiming&&!client.EnableCombatFuhu&&client.CombatPractice.Lesson is null,"accepted observer has no learned/timing state");
World(MobileWorldCodec.EncodeSpellStage(193,Stage() with{Caster=ObjGuid.Create(44,11)}));Check(Count()==0,"unknown caster ignored");
World(MobileWorldCodec.EncodeSpellStage(193,Stage() with{Target=ObjGuid.Create(28733,10)}));Check(Count()==0,"unknown target ignored");
World(MobileWorldCodec.EncodeSpellStage(193,Stage() with{SpellId=11072}));Check(Count()==0,"other skills not widened");
World(MobileWorldCodec.EncodeSpellStage(193,Stage() with{InstanceId=0}));Check(Count()==0,"zero root identity ignored");
Emit(193);Check(Count()==1&&client.RemoteCombatContextCount==1&&client.RemoteCombatEvents[0].DisplaySkillId==11046,"193 creates independent current remote46 context");
var remoteEntry=remote.Registry.FindController(caster)!;
var adapter=new Jianxia2.Client.Business.OrdinaryObjectActorAdapter(remote,remoteEntry);
var headingReceipt=client.RemoteCombatEvents[0] with{Direction=new(1,0,0)};bool headingCurrent=true;
adapter.BindRemoteCombatHeading(headingReceipt,()=>headingCurrent);
Check(adapter.InspectHeading(remoteEntry)==90,"production adapter uses actual193 heading over old82 direction");
adapter.ClearRemoteCombatHeading(headingReceipt.CastId+1);Check(adapter.InspectHeading(remoteEntry)==90,"old root cannot clear new heading");
headingCurrent=false;Check(adapter.InspectHeading(remoteEntry) is null,"retired root cannot retain actor heading");
headingCurrent=true;adapter.BindRemoteCombatHeading(headingReceipt,()=>headingCurrent);adapter.ClearRemoteCombatHeading(headingReceipt.CastId);
Check(adapter.InspectHeading(remoteEntry) is null,"matching197 clears only its heading override");
Check(adapter.CurrentRemoteCombatActor(remoteEntry,remoteEntry.CreationIdentity) is not null&&adapter.CurrentRemoteCombatActor(remoteEntry,new object()) is null,"production remote actor accessor enforces actual creation");
Check(client.RemoteCombatEvents[0].Kind==MobileRemoteCombatEventKind.Chant&&!client.CombatFuhuCastbar.Active,"remote chant creates no Hero castbar");
Emit(193);Emit(193,2,78);Check(Count()==1,"duplicate and overlapping193 cannot replace root");
Emit(195);Hurt();Check(Count()==1,"195 or176 before194 rejected");
Emit(194,2);Check(Count()==1,"wrong stage serial ignored");
World(MobileWorldCodec.EncodeSpellStage(194,Stage() with {SpellId=11069,AnimationTime=166}));Check(Count()==1,"old35 stage cannot advance new46 root");
Emit(194);Emit(194);Emit(195);Emit(195);Check(Count()==3,"194195 once and ordered");
World(MobileWorldCodec.EncodeUnitHurt(new(npc,caster,2,54,90,11069)));Check(Count()==3,"old35 hurt cannot enter new46 root");
Hurt(144,0);Hurt(0,0);Check(Count()==4&&client.RemoteCombatEvents[^1].Damage==144,"46 admits exactly one actual176, including its final health");
Hurt(54,0);Check(Count()==4,"bounded46 at most one impact");
clock=100000;Call(client,"PruneRemoteCombatPreview");Check(client.RemoteCombatContextCount==1,"time and one hit do not guess terminal");
World(MobileWorldCodec.EncodeSpellStop(Stop() with {SpellId=11069}));Check(client.RemoteCombatContextCount==1,"old35 stop cannot retire new46 root");
End(2);Check(client.RemoteCombatContextCount==1,"mismatched197 cannot clear current root");
End();Check(client.RemoteCombatContextCount==0&&client.RemoteCombatEvents[^1] is{Kind:MobileRemoteCombatEventKind.Stop,IsCanceled:false},"matching normal197 ends root");
Check(client.RemoteCombatEvents[^1].DisplaySkillId==11046,"terminal retains11046 identity");
int completed=Count();Hurt();Emit(193);End();Check(Count()==completed,"post-terminal176 duplicate193197 ignored");
Check(client.CombatPractice==lesson&&client.CombatPracticeEvents.Count==0&&ordinary.Registry.FindController(npc)!.Snapshot().Body.Values64[3]==hp,"preview never writes owner combat or target health");
Emit(193,2,78);End();Check(client.RemoteCombatContextCount==1,"old197 cannot clear new root");
End(2,78,true);Check(client.RemoteCombatEvents[^1].IsCanceled&&client.RemoteCombatContextCount==0,"197 pre194 chant cancellation ends root with zero hits");
Emit(193,3,79);Emit(194,3,79);ordinary.ApplyDead(npc,true);Emit(195,3,79);Hurt(0,0);End(3,79);
Check(client.RemoteCombatEvents.TakeLast(2).First() is{Kind:MobileRemoteCombatEventKind.Hurt,Damage:0}&&!client.RemoteCombatEvents[^1].IsCanceled,"same target corpse accepts final zero176 and normal197");
ordinary.ApplyDead(npc,false);Emit(193,4,80);var beforeRefresh=client.RemoteCombatEvents[^1];
Call(client,"ObserveRemoteCombatLifecycle",CreateRemote());remote.Receive(CreateRemote());
Check(client.RemoteCombatContextCount==0&&!client.CurrentRemoteCombatEvent(beforeRefresh)&&Count()==0,"full82 refresh retires existing remote action even reused registry entry");
Emit(194,4,80);Check(Count()==0,"old stage after82 cannot restart");
Emit(193,5,81);var deathReceipt=client.RemoteCombatEvents[^1];remote.Registry.ApplyDead(caster,true);remote.Registry.ApplyDead(caster,false);Call(client,"PruneRemoteCombatPreview");
Check(client.RemoteCombatContextCount==0&&!client.CurrentRemoteCombatEvent(deathReceipt),"same-Pump death revive cannot revive old action");
Emit(193,6,82);var oldEntry=remote.Registry.FindController(caster)!;var oldReceipt=client.RemoteCombatEvents[^1];
var removal=new PacketWriter();removal.Guid(caster);var remove=new MobilePacket(83,removal.ToArray());
Call(client,"ObserveRemoteCombatLifecycle",remove);remote.Receive(remove);Emit(193,7,83);Check(Count()==0,"83 removes caster and unknown new193 does not create it");
remote.Receive(CreateRemote());Check(!ReferenceEquals(oldEntry.CreationIdentity,remote.Registry.FindController(caster)!.CreationIdentity)&&!client.CurrentRemoteCombatEvent(oldReceipt),"same GUID recreated actor gets new creation fence");
Emit(193,8,84);Emit(194,8,84);Emit(195,8,84);End(8,84);Check(Count()==4,"fresh root after recreated actor is admitted");
Reject(()=>World(MobileWorldCodec.EncodeSpellStage(193,Stage() with{Caster=hero})),"mobile_combat_fuhu_timing_capability","Hero owner gate remains unchanged");
World(MobileWorldCodec.EncodeSpellStage(193,Stage(9,85,0) with {SpellId=11069}));
World(MobileWorldCodec.EncodeSpellStage(194,Stage(9,85,166) with {SpellId=11069}));
World(MobileWorldCodec.EncodeSpellStage(195,Stage(9,85,300) with {SpellId=11069}));
World(MobileWorldCodec.EncodeSpellStop(Stop(9,85) with {SpellId=11069}));
Check(client.RemoteCombatEvents.TakeLast(4).All(e=>e.DisplaySkillId==11069)&&client.RemoteCombatContextCount==0,"new46 peer retains original35 root and terminal identity");
// Real Networking receipt and production Fuhu lifecycle, resource/engine leaves doubled.
Emit(193,10,86);var chant=client.RemoteCombatEvents[^1];
ordinary.ApplyDead(npc,true); // Later171 in the same Pump must not erase this actual193.
var visual=new Jianxia2.Client.SkillVisual.RemoteCombatUnityVisuals();
var fence=new Jianxia2.Client.SkillVisual.SkillVisualFence(caster.Uid,1,client.ScopeEpoch);
var visualCaster=new Jianxia2.Client.World.ActorView{EntityId=caster.Uid};
var visualTarget=new Jianxia2.Client.World.ActorView{EntityId=npc.Uid,ModelPath=Jianxia2.Client.SkillVisual.HumanoidImpactTargets.Model,Dead=true};
Check(visual.Activate(fence),"remote46 renderer context active");
Check(MobileRemoteFuhuChantAdmission.IsCurrent(client,chant,caster.Uid,npc.Uid,client.ScopeEpoch,chant.CastId,chant.Sequence,false),"remote46 proof accepts actual193 with same-Pump target corpse");
Check(!MobileRemoteFuhuChantAdmission.IsCurrent(client,chant with{},caster.Uid,npc.Uid,client.ScopeEpoch,chant.CastId,chant.Sequence,false),"fabricated equal record is not a received remote193 proof");
Check(!MobileRemoteFuhuChantAdmission.IsCurrent(client,chant,caster.Uid,npc.Uid,client.ScopeEpoch,chant.CastId,chant.Sequence,true),"dead caster cannot use remote proof");
Check(!visual.PlayChant(11046,fence,chant.CastId,chant.Sequence,visualCaster),"generic unproved visual path cannot start46");
var fuhu=new Jianxia2.Client.SkillVisual.Fuhu.FuhuUnityVisuals();
Check(fuhu.Activate(fence),"independent Fuhu resource owner activated");
Check(fuhu.PlayRemoteChant(fence,chant.CastId,chant.Sequence,visualCaster,visualTarget,client,chant),"production independent Fuhu entry starts same-creation corpse cast without owner188");
Check(fuhu.RemoteActiveCount==1&&fuhu.Children.OfType<Godot.AudioStreamPlayer>().Count()==0,"193 has original action only and no missile or194 sound");
Emit(194,10,86);Emit(195,10,86);Hurt(144,0);var hurt=client.RemoteCombatEvents[^1];
Check(fuhu.PlayImpact(fence,hurt.CastId,hurt.Sequence,visualCaster,visualTarget),"actual positive176 dispatches production Fuhu damage audio");
Check(fuhu.Children.OfType<Godot.AudioStreamPlayer>().Count()==1&&fuhu.RemoteActiveCount==2,"46 creates one bwqC audio owner and no substitute hit particle");
End(10,86);fuhu.RetireRemoteChant(fence,chant.CastId);
var audio=fuhu.Children.OfType<Godot.AudioStreamPlayer>().Single();
Check(fuhu.RemoteActiveCount==1&&!audio.Stopped,"197 retires action while preserving confirmed damage audio tail");
fuhu.Invalidate();visual.Invalidate();Check(audio.Stopped&&fuhu.RemoteActiveCount==0,"scope retirement still stops Fuhu damage audio");
Check(!client.CanUseRemoteCombatJiayePreview&&!client.CanUseCombatFuhuTiming&&client.CombatPractice==lesson,"remote46 needs no Jiaye or owner Fuhu timing and leaves Hero state unchanged");
Call(client,"RetireMapScope");Check(client.RemoteCombatContextCount==0&&Count()==0&&!client.CanUseRemoteCombatPreview,"map or disconnect retirement clears cache");
Check(MobileWorldCodec.DecodeSpellStop(MobileWorldCodec.EncodeSpellStop(Stop(99,123,true)))==Stop(99,123,true),"original197 twelve fields roundtrip");
Console.WriteLine($"FINALPASS {checks} remote46 production consumer and lifecycle; synthetic receipts/resource doubles, no GUI");
