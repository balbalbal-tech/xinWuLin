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
Check(!MobileRemoteCombatJiayePreviewLaunchOptions.Parse([],true,true),"flag defaults off");
Check(MobileRemoteCombatJiayePreviewLaunchOptions.Parse(["--mobile-remote-combat-jiaye-preview","true"],true,true),"explicit preview flag");
Reject(()=>MobileRemoteCombatJiayePreviewLaunchOptions.Parse(["--mobile-remote-combat-jiaye-preview","true"],true,false),"mobile_remote_combat_jiaye_preview_profile_conflict","practice dependency");
Reject(()=>MobileRemoteCombatJiayePreviewLaunchOptions.Parse(["--mobile-remote-combat-jiaye-preview-extra","true"],true,true),"mobile_remote_combat_jiaye_preview_flag_invalid","lookalike rejected");
Reject(()=>MobileRemoteCombatJiayePreviewLaunchOptions.Parse(["--mobile-remote-combat-jiaye-preview","True"],true,true),"mobile_remote_combat_jiaye_preview_boolean_required","strict lower-case boolean");
Check(!Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("remoteCombatJiayePreview",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new ResumeRequest())).Contains("remoteCombatJiayePreview",StringComparison.OrdinalIgnoreCase)&&
 !Encoding.UTF8.GetString(WireJson.Encode(new AuthResult())).Contains("remoteCombatJiayePreview",StringComparison.OrdinalIgnoreCase),"default false omitted in all old JSON");
long clock=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>clock,
 enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,
 enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableRemoteCombatPreview:true,enableRemoteCombatJiayePreview:true);
var auth=(AuthRequest)Call(client,"PrepareRemoteCombatPreviewAuthentication",Op.AuthLogin,new AuthRequest())!;
var resume=(ResumeRequest)Call(client,"PrepareRemoteCombatPreviewAuthentication",Op.AuthResume,new ResumeRequest())!;
Check(auth.RemoteCombatPreview&&resume.RemoteCombatPreview&&auth.RemoteCombatJiayePreview&&resume.RemoteCombatJiayePreview&&!auth.CombatSecond&&!auth.CombatJiayeTiming,"auth and resume request preview without observer timing");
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
MobileSpellStage Stage(uint serial=1,ulong instance=77,uint duration=0)=>new(caster,default,new(0,0,1),instance,11070,1,npc,default,serial,0,duration,0,1);
void Emit(ushort op,uint serial=1,ulong instance=77)=>World(MobileWorldCodec.EncodeSpellStage(op,Stage(serial,instance,op switch{194=>166,195=>300,_=>0})));
void Hurt(long damage=54,long finalHp=90)=>World(MobileWorldCodec.EncodeUnitHurt(new(npc,caster,2,damage,finalHp,11070)));
MobileSpellStop Stop(uint serial=1,ulong instance=77,bool cancel=false)=>new(caster,default,new(0,0,1),instance,11070,1,npc,default,serial,0,cancel,cancel?1:0);
void End(uint serial=1,ulong instance=77,bool cancel=false)=>World(MobileWorldCodec.EncodeSpellStop(Stop(serial,instance,cancel)));
int Count()=>client.RemoteCombatEvents.Count;
Reject(()=>Emit(193),"mobile_remote_combat_preview_capability","flag alone cannot grant preview");
Field(client,"_remoteCombatPreviewAccepted",true);
Emit(193); Check(Count()==0 && !client.CanUseRemoteCombatJiayePreview,"old35 capability alone cannot admit11070");
Field(client,"_remoteCombatJiayePreviewAccepted",true);
Check(client.CanUseRemoteCombatJiayePreview&&!client.CanUseCombatJiayeTiming&&!client.EnableCombatSecond&&client.CombatPractice.Lesson is null,"accepted observer has no learned/timing state");
World(MobileWorldCodec.EncodeSpellStage(193,Stage() with{Caster=ObjGuid.Create(44,11)}));Check(Count()==0,"unknown caster ignored");
World(MobileWorldCodec.EncodeSpellStage(193,Stage() with{Target=ObjGuid.Create(28733,10)}));Check(Count()==0,"unknown target ignored");
World(MobileWorldCodec.EncodeSpellStage(193,Stage() with{SpellId=11072}));Check(Count()==0,"other skills not widened");
World(MobileWorldCodec.EncodeSpellStage(193,Stage() with{InstanceId=0}));Check(Count()==0,"zero root identity ignored");
Emit(193);Check(Count()==1&&client.RemoteCombatContextCount==1&&client.RemoteCombatEvents[0].DisplaySkillId==11070,"193 creates independent current remote36 context");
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
World(MobileWorldCodec.EncodeSpellStage(194,Stage() with {SpellId=11069,AnimationTime=166}));Check(Count()==1,"old35 stage cannot advance new36 root");
Emit(194);Emit(194);Emit(195);Emit(195);Check(Count()==3,"194195 once and ordered");
World(MobileWorldCodec.EncodeUnitHurt(new(npc,caster,2,54,90,11069)));Check(Count()==3,"old35 hurt cannot enter new36 root");
Hurt(54,90);Hurt(54,36);Check(Count()==5&&client.RemoteCombatEvents.TakeLast(2).All(e=>e.Damage==54),"equal damage actual176 are two events");
Hurt(54,0);Check(Count()==5,"bounded36 at most two impacts");
clock=100000;Call(client,"PruneRemoteCombatPreview");Check(client.RemoteCombatContextCount==1,"time and two hits do not guess terminal");
World(MobileWorldCodec.EncodeSpellStop(Stop() with {SpellId=11069}));Check(client.RemoteCombatContextCount==1,"old35 stop cannot retire new36 root");
End(2);Check(client.RemoteCombatContextCount==1,"mismatched197 cannot clear current root");
End();Check(client.RemoteCombatContextCount==0&&client.RemoteCombatEvents[^1] is{Kind:MobileRemoteCombatEventKind.Stop,IsCanceled:false},"matching normal197 ends root");
Check(client.RemoteCombatEvents[^1].DisplaySkillId==11070,"terminal retains11070 identity");
int completed=Count();Hurt();Emit(193);End();Check(Count()==completed,"post-terminal176 duplicate193197 ignored");
Check(client.CombatPractice==lesson&&client.CombatPracticeEvents.Count==0&&ordinary.Registry.FindController(npc)!.Snapshot().Body.Values64[3]==hp,"preview never writes owner combat or target health");
Emit(193,2,78);Emit(194,2,78);Emit(195,2,78);End();Check(client.RemoteCombatContextCount==1,"old197 cannot clear new root");
End(2,78,true);Check(client.RemoteCombatEvents[^1].IsCanceled&&client.RemoteCombatContextCount==0,"197 movement cancellation ends root with zero hits");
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
World(MobileWorldCodec.EncodeSpellStage(193,Stage(9,85) with {SpellId=11069}));
World(MobileWorldCodec.EncodeSpellStage(194,Stage(9,85,166) with {SpellId=11069}));
World(MobileWorldCodec.EncodeSpellStage(195,Stage(9,85,300) with {SpellId=11069}));
World(MobileWorldCodec.EncodeSpellStop(Stop(9,85) with {SpellId=11069}));
Check(client.RemoteCombatEvents.TakeLast(4).All(e=>e.DisplaySkillId==11069)&&client.RemoteCombatContextCount==0,"new36 peer retains original35 root and terminal identity");
Call(client,"RetireMapScope");Check(client.RemoteCombatContextCount==0&&Count()==0&&!client.CanUseRemoteCombatPreview,"map or disconnect retirement clears cache");
Check(MobileWorldCodec.DecodeSpellStop(MobileWorldCodec.EncodeSpellStop(Stop(99,123,true)))==Stop(99,123,true),"original197 twelve fields roundtrip");
// Actual production renderer dispatcher with resource/engine doubles: selection,
// separate ownership, combined capacity and cleanup are checked without pixels/audio.
var visual = new Jianxia2.Client.SkillVisual.RemoteCombatUnityVisuals();
var fence = new Jianxia2.Client.SkillVisual.SkillVisualFence(43,1,1);
var actor = new Jianxia2.Client.World.ActorView();
Check(visual.Activate(fence),"production renderer activates bounded dual resources");
Check(visual.PlayChant(11070,fence,1,1,actor)&&Jianxia2.Client.SkillVisual.JiayeUnityVisuals.Last!.Chants==1&&Jianxia2.Client.SkillVisual.LuohanUnityVisuals.Last!.Chants==0,"11070 dispatches only original Jiaye chant");
Check(visual.PlayImpact(11070,fence,1,2,actor,actor)&&Jianxia2.Client.SkillVisual.JiayeUnityVisuals.Last!.Hits==1,"11070 hit selects Jiaye sound and effect owner");
visual.RetireChant(11070,1);
Check(Jianxia2.Client.SkillVisual.JiayeUnityVisuals.Last!.Retired==1&&Jianxia2.Client.SkillVisual.JiayeUnityVisuals.Last!.Hits==1,"normal197 retires exact chant and retains confirmed tail");
Check(visual.PlayChant(11069,fence,2,3,actor)&&Jianxia2.Client.SkillVisual.LuohanUnityVisuals.Last!.Chants==1&&Jianxia2.Client.SkillVisual.JiayeUnityVisuals.Last!.Hits==1,"next35 uses independent owner without relabeling36 tail");
Check(!visual.PlayChant(11072,fence,3,4,actor)&&!visual.PlayChant(11070,fence with{SelectionEpoch=2},3,4,actor),"unsupported skill and stale fence rejected by renderer");
visual.CancelCast(11070,1);Check(Jianxia2.Client.SkillVisual.JiayeUnityVisuals.Last!.Cancelled==1&&Jianxia2.Client.SkillVisual.LuohanUnityVisuals.Last!.Cancelled==0,"cancel stays within selected renderer owner");
Jianxia2.Client.SkillVisual.JiayeUnityVisuals.Last!.ActiveCount=31;Jianxia2.Client.SkillVisual.LuohanUnityVisuals.Last!.ActiveCount=1;
Check(!visual.PlayImpact(11070,fence,3,5,actor,actor),"both renderers share original32 active node bound");
visual.Invalidate();Check(Jianxia2.Client.SkillVisual.JiayeUnityVisuals.Last!.Invalidated&&Jianxia2.Client.SkillVisual.LuohanUnityVisuals.Last!.Invalidated&&!visual.PlayChant(11070,fence,3,5,actor),"scope retirement invalidates both resource owners");
Console.WriteLine($"FINALPASS {checks} remote36 production consumer checks; synthetic receipts, no GUI");
