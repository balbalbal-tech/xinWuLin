using Jianxia2.Shared;
using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;

// Production network receivers and exact visual/death-route methods. Inbound
// packets are synthetic, owner setup uses reflection, and actors are call doubles.
// This is neither a live Host combat run nor a rendered node/GUI acceptance.
int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("FAIL "+name);checks++;Console.WriteLine("PASS "+name);}
void Field(MobileBootstrapClient c,string name,object? value)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(c,value);
object? Get(MobileBootstrapClient c,string name)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(c);
object? Invoke(MobileBootstrapClient c,string name,params object[] values)
{
    try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(c,values);}
    catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}
}
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
    enableEquipmentCrossMap:true,enableNativeClock:true,enableManualLevelUp:true,enableStarter261:true,
    enableCombatPractice:true,enableCombatRetaliation:true,enableCombatRevive:true);
using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();var accept=listener.AcceptTcpClientAsync();
Check(await client.Connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"facade_connected");
using var peer=await accept;
var hero=ObjGuid.Create(42,11);var npc=ObjGuid.Create(28732,10);var map=InstGuid.Create(1,8,1);
var scope=new New_OrdinaryRenderScope(hero,map,2,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true);
MobilePacket Create()
{
    var d=MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true).Single(x=>x.SpawnId==npc.Uid);
    var body=new CreatureCreateBody { Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(d.X,d.Y,d.Z),Direction=new(-1,0,0),ModelId=d.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=d.PrototypeId},Creature=new(){SpawnId=npc.Uid,NameOverride=d.Name} };
    body.Values32[4]=1;body.Values64[3]=body.Values64[4]=144;
    return MobileWorldCodec.EncodeCreateObject(new(npc,body),hero);
}
scope.Receive(Create());var target=scope.Registry.FindController(npc)!;
Field(client,"<Phase>k__BackingField",MobileBootstrapPhase.InMap);
Field(client,"<EnteredMap>k__BackingField",new PlayerEnterMap(hero,map,default,new(0,0,1)));
Field(client,"<RepeatedPath>k__BackingField",new MobileRepeatedPathState(hero,default,new(0,0,1)));
Field(client,"<OrdinaryScope>k__BackingField",scope);Field(client,"_selectingCharacter",42u);
var presentation=new MobileHeroPresentation(hero,map,default,1011,"fixture",1,100,100,0,false);
var hb=new HeroCreateBody();hb.Values64[3]=hb.Values64[4]=100;
var attrs=new MobileAttributeState(new(client.InstanceId,client.ConnectionGeneration,client.ScopeEpoch,hero,presentation),ObjectPropertyType.Hero,hb.Values64,hb.Values32);
Field(client,"<HeroAttributes>k__BackingField",attrs);
Field(client,"<Presentation>k__BackingField",new MobileBootstrapSnapshot(null,true,presentation,new Dictionary<ObjGuid,MobileNpcPresentation>(),attrs));
((Dictionary<ObjGuid,CreateObjectMessage>)Get(client,"_objects")!).Add(hero,new(hero,hb));
var ownerType=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;
Field(client,"_worldOwner",Activator.CreateInstance(ownerType,client.InstanceId,0L,0L,hero));
foreach(string f in new[]{"_starter261Accepted","_combatPracticeAccepted","_combatRetaliationAccepted","_combatReviveAccepted"})Field(client,f,true);
Invoke(client,"InstallHeroLife",false);
void Hurt(long damage,long hp)=>Invoke(client,"ReceiveCombatPracticeWorld",MobileWorldCodec.EncodeUnitHurt(new(hero,npc,2,damage,hp,0)));
void Hp(long value)=>Invoke(client,"HandleWorld",AttributeCodec.Encode(AttributeCodec.CreateMasked(85,hero,ObjectPropertyType.Hero,[new(3,(ulong)value)])));
void Life(ushort op)
{var w=new PacketWriter();w.Guid(hero);if(op==171){w.String16("dead");w.Guid(npc);w.String16("fixture attacker");}Invoke(client,"ReceiveHeroLife",new MobilePacket(op,w.ToArray()));}
Hurt(10,90);
var livingVisual=new AdventureView();livingVisual.Configure(client,false);var ordinary=client.CombatRetaliationEvents.Single();
Check(livingVisual.ObserveMobileCombatRetaliation(client,ordinary)&&livingVisual.Attacker.AttackCalls==1&&livingVisual.Hero.HurtCalls==1,"positive_alive_receipt_keeps_existing_attack_and_hurt");
Hurt(90,0);
Check(client.CombatRetaliationEvents.Count==1&&Get(client,"_pendingLethalRetaliation") is MobileCombatRetaliationEvent,"actual176_final0_held_single_before171");
Check(client.HeroLife.State==MobileHeroLifeState.Alive&&client.CanMutateLivingHero&&client.Presentation.CurrentHp==100,"176_does_not_infer_death_or_write_hp");
Hp(0);
Check(client.Presentation.CurrentHp==0&&client.HeroLife.State==MobileHeroLifeState.Alive&&client.CombatRetaliationEvents.Count==1,"actual85_health_does_not_publish_or_mark_death");
Life(171);
var lethal=client.CombatRetaliationEvents.Single();var death=client.HeroLife.DeathIdentity;
Check(lethal.FinalHp==0&&ReferenceEquals(lethal.HeroDeathIdentity,death)&&ReferenceEquals(lethal.HeroCreation,presentation)&&Get(client,"_pendingLethalRetaliation") is null,"actual171_retains_only_current_lethal_receipt_with_death_identity");
Check(client.HeroLife.State==MobileHeroLifeState.Dead&&!client.CanMutateLivingHero&&client.CombatPracticeEvents.Count==0,"171_still_retires_casts_and_blocks_input");
Life(171);
Check(client.CombatRetaliationEvents.Count==1&&ReferenceEquals(client.HeroLife.DeathIdentity,death),"duplicate171_cannot_rebind_or_republish");
var visual=new AdventureView();visual.Configure(client,true);var route=new BusinessMain(visual);
route.Discard(client);
Check(route.Cursor==0&&visual.Attacker.AttackCalls==0,"early_death_gate_does_not_swallow_or_present_final176");
route.Discard(client,true);
Check(route.Cursor==lethal.Sequence&&visual.Attacker.AttackCalls==1&&visual.Hero.HurtCalls==0&&visual.Hero.Dead,"post_scene_route_plays_live_attacker_once_preserving_Hero_death");
route.Discard(client,true);
Check(visual.Attacker.AttackCalls==1&&client.Presentation.CurrentHp==0,"duplicate_frame_does_not_replay_or_change_hp");
void Reject(MobileCombatRetaliationEvent receipt,string name)
{var v=new AdventureView();v.Configure(client,true);Check(!v.ObserveMobileCombatRetaliation(client,receipt)&&v.Attacker.AttackCalls==0&&v.Hero.HurtCalls==0,name);}
Reject(lethal with{HeroCreation=new object()},"different_Hero_creation_rejected");
Reject(lethal with{AttackerCreation=new object()},"different_attacker_creation_rejected");
Reject(lethal with{ScopeEpoch=lethal.ScopeEpoch+1},"different_scope_rejected");
Reject(lethal with{HeroDeathIdentity=new object()},"old_or_different_death_identity_rejected");
var deadAttacker=new AdventureView();deadAttacker.Configure(client,true);deadAttacker.Attacker.Dead=true;
Check(!deadAttacker.ObserveMobileCombatRetaliation(client,lethal),"dead_attacker_not_reanimated");
Check(client.TryRequestDefaultRevive(),"actual_revive_request_admitted");Life(172);
Check(client.HeroLife.State==MobileHeroLifeState.AwaitingHealth&&client.CombatRetaliationEvents.Count==0,"actual172_retires_retained_completion");
Hp(100);
Check(client.HeroLife.State==MobileHeroLifeState.Alive&&client.CanMutateLivingHero,"only172_and_actual85_restore_living_state");
var revivedVisual=new AdventureView();revivedVisual.Configure(client,false);
Check(!revivedVisual.ObserveMobileCombatRetaliation(client,lethal)&&revivedVisual.Attacker.AttackCalls==0,"old_final176_cannot_present_after_revive");
Hurt(100,0);Life(171);var second=client.CombatRetaliationEvents.Single();
Check(!ReferenceEquals(second.HeroDeathIdentity,death)&&second.Sequence>lethal.Sequence,"new_death_binds_only_new_actual176");
Reject(lethal,"old_final176_cannot_present_in_new_death");
scope.Receive(MobileWorldCodec.EncodeRemoveObject(npc));scope.Receive(Create());
Reject(second,"83_then_new82_cannot_attach_old_completion_to_replacement");
Invoke(client,"RetireHeroLife");
Check(client.CombatRetaliationEvents.Count==0&&Get(client,"_pendingLethalRetaliation") is null,"scope_life_retirement_clears_completion");
Console.WriteLine($"FINALPASS {checks} production176/85/171/172 consumers plus exact death-route and presentation calls; synthetic admitted owner; no live Host or GUI");
